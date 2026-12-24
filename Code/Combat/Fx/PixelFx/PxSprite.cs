using UnityEngine;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 把 PxFrame 贴成世界里的精灵：一张点采样 Texture2D + 一个 Sprite，
    /// 每帧 Composite 到字节缓冲后 SetPixels32/Apply，SpriteRenderer 直接显示。
    /// 像素风必须点采样、不压 mipmap，否则放大就糊成一片。
    /// </summary>
    public sealed class PxSprite : System.IDisposable
    {
        private readonly Texture2D _tex;
        private readonly Sprite _sprite;
        private readonly Color32[] _pixels;
        private readonly byte[] _rgba;
        private readonly int _w, _h;

        public PxSprite(PxFrame frame, float pixelsPerUnit = 1f, float pivotY = 0.5f, float pivotX = 0.5f)
        {
            _w = frame.W;
            _h = frame.H;
            _rgba = new byte[_w * _h * 4];
            _pixels = new Color32[_w * _h];
            _tex = new Texture2D(_w, _h, TextureFormat.RGBA32, false);
            _tex.filterMode = FilterMode.Point;
            _tex.wrapMode = TextureWrapMode.Clamp;
            _tex.hideFlags = HideFlags.DontSave;
            _sprite = Sprite.Create(_tex, new Rect(0f, 0f, _w, _h),
                new Vector2(Mathf.Clamp01(pivotX), Mathf.Clamp01(pivotY)), Mathf.Max(0.01f, pixelsPerUnit), 0, SpriteMeshType.FullRect);
            _sprite.name = "pxfx_" + _w + "x" + _h;
        }

        public Sprite Sprite { get { return _sprite; } }

        public Texture2D Texture { get { return _tex; } }

        /// <summary>把帧合成进纹理并上传（每帧一次，缓冲小，开销可以忽略）。</summary>
        public void Upload(PxFrame frame, uint bg = PxColor.None, float lightK = 1f)
        {
            frame.Composite(_rgba, bg, lightK);
            UploadRgba(_rgba);
        }

        /// <summary>
        /// 把 RGBA 缓冲写进纹理。帧缓冲是自顶向下逐行的（第一行是画布顶边），
        /// 而 Texture2D.SetPixels32 的索引 0 是左下角，所以必须按行上下翻一次，
        /// 否则整层图元在游戏里是上下镜像的（看着就像"飘到头顶"）。
        /// </summary>
        public void UploadRgba(byte[] pRgba)
        {
            for (int y = 0; y < _h; y++)
            {
                int src = y * _w * 4;
                int dst = (_h - 1 - y) * _w;
                for (int x = 0; x < _w; x++, src += 4, dst++)
                    _pixels[dst] = new Color32(pRgba[src], pRgba[src + 1], pRgba[src + 2], pRgba[src + 3]);
            }
            _tex.SetPixels32(_pixels);
            _tex.Apply(false, false);
        }

        public void Dispose()
        {
            if (_sprite != null) Object.Destroy(_sprite);
            if (_tex != null) Object.Destroy(_tex);
        }
    }
}
