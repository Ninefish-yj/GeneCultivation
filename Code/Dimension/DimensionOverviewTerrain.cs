using System;
using System.IO;
using System.IO.Compression;

namespace Code.Dimension
{
    /// <summary>只读打开原版 map.wbox 的 zlib 数据，避免为预览写入存档或临时目录。</summary>
    internal static class DimensionOverviewTerrain
    {
        internal static Stream OpenMap(byte[] map)
        {
            // RFC 1950：两个头字节，DEFLATE 数据，四字节大端 Adler-32。原版保存不使用预置字典。
            if (map == null || map.Length < 8 || (map[0] & 15) != 8 || (map[0] >> 4) > 7 ||
                ((map[0] << 8) + map[1]) % 31 != 0 || (map[1] & 32) != 0)
                throw new InvalidDataException("维度地图的 zlib 头无效");

            int end = map.Length - 4;
            uint checksum = ((uint)map[end] << 24) | ((uint)map[end + 1] << 16) |
                ((uint)map[end + 2] << 8) | map[end + 3];
            using (var input = new MemoryStream(map, 2, end - 2, false))
            using (var inflater = new DeflateStream(input, CompressionMode.Decompress))
            using (var output = new MemoryStream())
            {
                inflater.CopyTo(output);
                var bytes = output.GetBuffer();
                int length = checked((int)output.Length);
                if (length == 0 || Adler32(bytes, length) != checksum)
                    throw new InvalidDataException("维度地图内容为空或校验失败");
                return new MemoryStream(bytes, 0, length, false);
            }
        }

        private static uint Adler32(byte[] bytes, int length)
        {
            uint low = 1, high = 0;
            for (int i = 0; i < length;)
            {
                // 每个分块至多 5552 字节，累加值在 UInt32 范围内。
                int end = i + Math.Min(length - i, 5552);
                while (i < end)
                {
                    low += bytes[i++];
                    high += low;
                }
                low %= 65521;
                high %= 65521;
            }
            return (high << 16) | low;
        }
    }
}
