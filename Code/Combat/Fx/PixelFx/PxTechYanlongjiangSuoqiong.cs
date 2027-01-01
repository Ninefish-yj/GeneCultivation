using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎龙降·锁穹（tq_yanlongjiang_suoqiong）：sprite_122「炎龙降」·「龙影落定前先竖起四柱顶环，把方圆困在龙身阴影里」。
    /// 手绘帧书版（228×150 / 2.6s / 30fps / 贴地）。
    ///
    /// 实现：主形态直接用 slash8 真帧切件的盘卷龙身帧书 dragon_coil（6 帧、索引色按本条 8 阶色板现染），
    /// 龙身自脚下地面盘起收拢成圈、把目标围在圈内，尾段渐暗消散；只补细小俯冲余烬与笼内烬屑。
    /// 不再用 SolidFlame / Ring / GroundBand 自绘柱环等程序化粗糙图元。
    /// </summary>
    public sealed class PxTechYanlongjiangSuoqiong : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanlongjiang_suoqiong", "炎龙降·锁穹", 228, 150, 114, 124, 2.6f, 30, "ground");

        private const float CenterX = 114f;
        private const float CenterY = 74f;
        private const float BaseSx = 0.62f;
        private const float BaseSy = 0.45f;

        private static readonly uint C1 = PxColor.Hex("#320C04");
        private static readonly uint C2 = PxColor.Hex("#4C0E04");
        private static readonly uint C3 = PxColor.Hex("#861905");
        private static readonly uint C4 = PxColor.Hex("#BB2104");
        private static readonly uint C5 = PxColor.Hex("#E01E00");
        private static readonly uint C6 = PxColor.Hex("#F4A989");
        private static readonly uint C7 = PxColor.Hex("#FBE0D0");
        /// <summary>本条 8 阶色板：dragon_coil 帧书里存的是亮度序号（最大 6），这里按序号现染成炎龙降火色。</summary>
        private static readonly uint[] Pal =
        {
            PxColor.Hex("#100402"), C1, C2, C3, C4, C5, C6, C7,
        };
        private static readonly uint[] Spark = { C7, PxColor.Hex("#F07F30"), C5, PxColor.Hex("#CA2807") };

        private readonly int _seed = 1068;
        private float _t;

        private static PxFrameBook _coil;
        private static bool _checked;

        private static void EnsureBook()
        {
            if (_checked) return;
            _coil = PxFrameBook.Get(PxFireAtlas.DragonCoil);
            _checked = _coil != null && _coil.Ready;
        }

        public void Update(float dt)
        {
            EnsureBook();
            _t += dt;
        }

        private float Open { get { return PxMath.OutCubic(PxMath.Seg(_t, 0f, 0.42f)); } }
        private float FadeOut { get { return 1f - PxMath.Smooth(2.08f, 2.60f, _t); } }
        /// <summary>收拢：顶环/龙圈自 0.9s 起缓缓勒紧，到 1.9s 最紧。</summary>
        private float Crush { get { return PxMath.Smooth(0.9f, 1.9f, _t); } }

        public void DrawBack(PxPainter p)
        {
            EnsureBook();
            float t = _t;
            if (t < 0.03f) return;
            float fade = FadeOut;
            if (fade <= 0.01f) return;
            // 龙身压在笼内地面的一层柔和暗红火光（无硬边、无柱环图元）
            p.Glow(CenterX, CenterY + 10f, 50f, C4, 0.16f * Open * fade);
        }

        public void Draw(PxPainter p)
        {
            EnsureBook();
            float t = _t;
            if (t < 0.02f) return;
            float fade = FadeOut;
            if (fade <= 0.01f) return;
            float open = Open;
            float inA = InAlpha(t);

            // ① 盘卷龙身帧书：自地面盘起收拢成圈，围住目标；随收拢略缩紧、尾段渐暗。
            if (_coil != null && _coil.Ready)
            {
                int fi = (int)Math.Floor(PxMath.Seg(t, 0.02f, 2.30f) * _coil.Count);
                if (fi < 0) fi = 0;
                if (fi > _coil.Count - 1) fi = _coil.Count - 1;
                float k = (0.78f + 0.22f * open) * (1f - 0.05f * Crush);
                float sx = BaseSx * k;
                float sy = BaseSy * k;
                _coil.BlitIndexed(p, fi, PxFireAtlas.AnchorX(PxFireAtlas.DragonCoil),
                                  PxFireAtlas.AnchorY(PxFireAtlas.DragonCoil),
                                  CenterX, CenterY, sx, sy, Pal, inA * fade);
            }

            DrawDive(p, t, fade);
        }

        /// <summary>俯冲余烬自上方落下 + 笼内打转烬屑（细小火粒，不画柱体/顶环）。</summary>
        private void DrawDive(PxPainter p, float t, float fade)
        {
            for (int i = 0; i < 8; i++)
            {
                float cyc = PxMath.Fract(t * 0.85f + i / 8f);
                float x = CenterX - 38f + 76f * PxStick.H(_seed, i, 51);
                float y = CenterY - 66f + 66f * cyc;
                PxEmberBrush.Ember(p, x, y, (1f - cyc) * InAlpha(t) * fade, 1.5f, Spark, 0.4f);
            }
            PxStick.Sparks(p, CenterX, CenterY - 4f, t, 0.40f, 0.70f, 10, 0f, PxMath.TAU, 20f, 48f, -16f,
                _seed + 11, Spark, InAlpha(t) * fade, 1f, 0f);
        }

        private static float InAlpha(float t) { return PxMath.Smooth(0f, 0.18f, t); }
    }
}
