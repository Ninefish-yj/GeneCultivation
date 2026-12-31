using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 律名落印小篆（law-seal，九律被动余韵拍的轻量落印）：
    /// 只在落点（受击者脚前地面）落 1 枚律名小篆 —— 2 字并排、小档 12×14、字心落在脚下一行（不压单位本体），
    /// 0.14s 淡入 → 微上浮 7px → 1.5s 渐淡收尽。不铺环带、不绕圈、不浮字。
    /// 被动余韵只留这一枚克制的落印，画面干净、不再被误认成领域法阵。
    /// 文本由宿主（PxPassiveFx 按表）起层时经 <see cref="IPxSealTextEffect.SetSeal"/> 写入：
    /// 火律 = 域称前 2 字（余温/续薪/焦风/销骨/原火/心炉/焚天/不熄/归位）；水律 = 律名 2 字（引露…归墟）。
    /// 字形底本崇羲篆體（CC-BY-ND-3.0-TW）二值点阵，不重绘不造字；颜色只取本色板（火暖金 / 水冷青）。
    /// 画布 44×26、原点 (22,8)：锚点 (0,0) 即落点（受击者脚底），字心在其下方 3~10px；Scale=1 时 1 画布像素 = 1 世界像素；时长 1.5s 一次性。
    /// </summary>
    public sealed class PxLawSeal : IPxEffect, IPxSealTextEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("law-seal", "律名落印", 44, 26, 22, 8, 1.5f, 30, "ground");

        /// <summary>淡入时长（秒）。</summary>
        public const float FadeIn = 0.14f;
        /// <summary>开始渐淡的时刻（秒），到 <see cref="PxEffectMeta.Duration"/> 收尽。</summary>
        public const float FadeOutStart = 0.95f;
        /// <summary>字心相对锚点（落点 = 受击者脚底）的下沉像素：落在脚前地面，不压单位本体。</summary>
        public const float DropY = 10f;
        /// <summary>两字横向字距（px）：小档字宽 12，留 4px 间隙。</summary>
        public const float GlyphStep = 16f;
        /// <summary>余韵微上浮总高（px）。</summary>
        public const float LiftPx = 7f;

        // 火：暖金/浅黄；水：冷青/冰白。只在本类内部取色，传给 PxSealGlyphs.Draw 的永远是这里的色。
        private static readonly uint[] FirePal =
        {
            PxColor.Hex("#fff8dc"), PxColor.Hex("#ffd76a"), PxColor.Hex("#e8862c"), PxColor.Hex("#8a2c12")
        };

        private static readonly uint[] WaterPal =
        {
            PxColor.Hex("#f2ffff"), PxColor.Hex("#a6ecff"), PxColor.Hex("#3f9fd8"), PxColor.Hex("#1c4a7c")
        };

        private int[] _glyphs = Array.Empty<int>();
        private bool _water;
        private float _t;

        public void SetSeal(string pText, bool pWater)
        {
            _water = pWater;
            _glyphs = Compact(PxSealGlyphs.Indices(pText));
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > Meta.Duration) _t = Meta.Duration;
        }

        private uint[] Pal { get { return _water ? WaterPal : FirePal; } }

        private static int[] Compact(int[] pIdx)
        {
            int n = 0;
            for (int i = 0; i < pIdx.Length; i++) if (pIdx[i] >= 0) n++;
            var o = new int[n];
            int k = 0;
            for (int i = 0; i < pIdx.Length; i++) if (pIdx[i] >= 0) o[k++] = pIdx[i];
            return o;
        }

        public void DrawBack(PxPainter p) { }

        // 落印：0–0.14s 淡入；全程缓升 7px；0.95–1.5s 渐淡收尽
        public void Draw(PxPainter p)
        {
            if (_glyphs.Length == 0) return;
            float k = PxMath.Smooth(0f, FadeIn, _t) * (1f - PxMath.Smooth(FadeOutStart, Meta.Duration, _t));
            if (k <= 0.01f) return;
            uint col = Pal[0];
            float lift = LiftPx * PxMath.Seg(_t, 0f, Meta.Duration);
            int n = _glyphs.Length;
            for (int i = 0; i < n; i++)
            {
                float x = (i - (n - 1) * 0.5f) * GlyphStep;
                PxSealGlyphs.Draw(p, _glyphs[i], false, x, DropY - lift, col, k);
            }
        }
    }
}