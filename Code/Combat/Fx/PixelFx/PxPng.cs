using System;
using System.IO;
using System.IO.Compression;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 极简 PNG 解码（只支持本项目自己产出的两种：8bit 灰度+alpha / 8bit RGBA，非隔行）。
    ///
    /// 为什么不引第三方库：图集运行时要在 WorldBox（net48/Unity）与离线渲染器（net8）**同一份代码**里跑，
    /// 不能依赖 UnityEngine.Texture2D，也不想为一张图引 zlib/ImageSharp 之类的大依赖。
    /// .NET 自带的 DeflateStream 正好能吃 PNG 的 IDAT（zlib 流去掉 2 字节头即可），
    /// 于是解码器只有解块 + 反滤波两件事，一百多行搞定。
    /// </summary>
    public static class PxPng
    {
        public sealed class Image
        {
            public int W;
            public int H;
            public byte[] Data;   // 灰度+alpha 时 2 字节/像素（L,A）；RGBA 时 4 字节/像素
            public bool IsLA;
        }

        public static Image Decode(string pPath)
        {
            byte[] all = File.ReadAllBytes(pPath);
            if (all.Length < 8 || all[0] != 0x89 || all[1] != 0x50 || all[2] != 0x4E || all[3] != 0x47)
                throw new InvalidDataException("not a png: " + pPath);
            int w = 0, h = 0, depth = 0, ctype = -1, interlace = 0;
            var idat = new MemoryStream();
            int p = 8;
            while (p + 8 <= all.Length)
            {
                int len = (all[p] << 24) | (all[p + 1] << 16) | (all[p + 2] << 8) | all[p + 3];
                string tag = "" + (char)all[p + 4] + (char)all[p + 5] + (char)all[p + 6] + (char)all[p + 7];
                p += 8;
                if (len < 0 || p + len > all.Length) break;
                if (tag == "IHDR")
                {
                    w = (all[p] << 24) | (all[p + 1] << 16) | (all[p + 2] << 8) | all[p + 3];
                    h = (all[p + 4] << 24) | (all[p + 5] << 16) | (all[p + 6] << 8) | all[p + 7];
                    depth = all[p + 8];
                    ctype = all[p + 9];
                    interlace = all[p + 12];
                }
                else if (tag == "IDAT")
                {
                    idat.Write(all, p, len);
                }
                else if (tag == "IEND")
                {
                    break;
                }
                p += len + 4;
            }
            if (w <= 0 || h <= 0) throw new InvalidDataException("bad png header: " + pPath);
            if (depth != 8 || interlace != 0) throw new InvalidDataException("unsupported png depth/interlace: " + pPath);
            if (ctype != 4 && ctype != 6) throw new InvalidDataException("unsupported png color type " + ctype + ": " + pPath);

            int bpp = ctype == 4 ? 2 : 4;
            byte[] idatBytes = idat.ToArray();
            byte[] raw = Inflate(idatBytes, h * (w * bpp + 1));
            byte[] px = new byte[w * h * bpp];
            int stride = w * bpp;
            int prev = -1;
            for (int y = 0; y < h; y++)
            {
                int src = y * (stride + 1);
                int filter = raw[src];
                int dst = y * stride;
                for (int x = 0; x < stride; x++)
                {
                    int[] v = new int[1];
                    switch (filter)
                    {
                        case 0: px[dst + x] = raw[src + 1 + x]; break;
                        case 1: px[dst + x] = (byte)(raw[src + 1 + x] + (x >= bpp ? px[dst + x - bpp] : 0)); break;
                        case 2: px[dst + x] = (byte)(raw[src + 1 + x] + (prev >= 0 ? px[prev + x] : 0)); break;
                        case 3:
                            v[0] = (x >= bpp ? px[dst + x - bpp] : 0) + (prev >= 0 ? px[prev + x] : 0);
                            px[dst + x] = (byte)(raw[src + 1 + x] + (v[0] >> 1));
                            break;
                        case 4:
                            px[dst + x] = (byte)(raw[src + 1 + x] + Paeth(
                                x >= bpp ? px[dst + x - bpp] : 0,
                                prev >= 0 ? px[prev + x] : 0,
                                (prev >= 0 && x >= bpp) ? px[prev + x - bpp] : 0));
                            break;
                        default: throw new InvalidDataException("bad png filter " + filter);
                    }
                }
                prev = dst;
            }
            return new Image { W = w, H = h, Data = px, IsLA = ctype == 4 };
        }

        private static int Paeth(int a, int b, int c)
        {
            int pp = a + b - c;
            int pa = Math.Abs(pp - a), pb = Math.Abs(pp - b), pc = Math.Abs(pp - c);
            if (pa <= pb && pa <= pc) return a;
            return pb <= pc ? b : c;
        }

        /// <summary>zlib → raw deflate：跳过 2 字节头，后面交给 DeflateStream。</summary>
        private static byte[] Inflate(byte[] pZlib, int pExpect)
        {
            using (var ms = new MemoryStream(pZlib, 2, Math.Max(0, pZlib.Length - 2)))
            using (var ds = new DeflateStream(ms, CompressionMode.Decompress))
            {
                var outBuf = new byte[pExpect];
                int got = 0;
                while (got < pExpect)
                {
                    int n = ds.Read(outBuf, got, pExpect - got);
                    if (n <= 0) break;
                    got += n;
                }
                if (got < pExpect)
                {
                    var trim = new byte[got];
                    Buffer.BlockCopy(outBuf, 0, trim, 0, got);
                    return trim;
                }
                return outBuf;
            }
        }
    }
}
