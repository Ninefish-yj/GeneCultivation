namespace Code.Realm.Prototype.UnitFrames
{
    /// <summary>PNG 头部（IHDR）判定结果。</summary>
    public sealed class PngHeaderInfo
    {
        /// <summary>签名 + IHDR 结构合法。完整像素解码仍由 Unity <c>Texture2D.LoadImage</c> 负责。</summary>
        public bool Valid;

        public int Width;
        public int Height;

        /// <summary>判定失败原因（签名错 / 截断 / IHDR 缺失 / 尺寸非法）。</summary>
        public string Error;
    }

    /// <summary>
    /// PNG 字节头解析（纯逻辑，无 Unity 依赖）。只校验签名与 IHDR 宽高，提前拦掉截断 / 错格式 / 空图；
    /// 是否能真正解码仍以 <c>LoadImage</c> 返回为准，解码失败由加载器逐帧跳过并告警。
    /// </summary>
    public static class PngHeaderInspector
    {
        private static readonly byte[] Signature = { 137, 80, 78, 71, 13, 10, 26, 10 };

        /// <summary>
        /// 解析 PNG 头。<paramref name="pBytes"/> 为文件全量字节；null / 空 / 过短 / 结构错均返回 <see cref="PngHeaderInfo.Valid"/>=false。
        /// </summary>
        public static PngHeaderInfo Inspect(byte[] pBytes)
        {
            var info = new PngHeaderInfo();
            if (pBytes == null || pBytes.Length == 0)
            {
                info.Error = "空字节";
                return info;
            }

            if (pBytes.Length < 8)
            {
                info.Error = "短于 PNG 签名";
                return info;
            }
            for (int i = 0; i < Signature.Length; i++)
            {
                if (pBytes[i] != Signature[i])
                {
                    info.Error = "PNG 签名不匹配";
                    return info;
                }
            }

            // IHDR 布局：长度(4 BE) + 类型(4) + 宽(4 BE) 高(4 BE) + 位深(1) 颜色类型(1) ……
            // 最小可读长度：8 签名 + 4 长度 + 4 类型 + 8 宽高 = 24 字节。
            if (pBytes.Length < 24)
            {
                info.Error = "IHDR 截断";
                return info;
            }

            if (pBytes[12] != (byte)'I' || pBytes[13] != (byte)'H' || pBytes[14] != (byte)'D' || pBytes[15] != (byte)'R')
            {
                info.Error = "首块不是 IHDR";
                return info;
            }

            int width = BeInt32(pBytes, 16);
            int height = BeInt32(pBytes, 20);
            if (width <= 0 || height <= 0)
            {
                info.Error = "IHDR 宽高非法";
                return info;
            }

            info.Width = width;
            info.Height = height;
            info.Valid = true;
            return info;
        }

        private static int BeInt32(byte[] p, int pOffset)
        {
            return (p[pOffset] << 24) | (p[pOffset + 1] << 16) | (p[pOffset + 2] << 8) | p[pOffset + 3];
        }
    }
}
