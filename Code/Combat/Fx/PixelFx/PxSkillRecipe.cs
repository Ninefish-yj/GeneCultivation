using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>技巧像素演出母题库：每条技巧选一个主母题 + 变体 + 参数，组合出专属动作。</summary>
    public enum PxMotif
    {
        Slash = 0, Thrust, Projectile, Burst, Shield, BuffAura, Field, Cage, Chain, Beam,
        Wave, Dash, Rain, Heal, Mark, Roar, Vortex, Summon, Wall, Corona
    }

    /// <summary>
    /// 一条技巧特效的配方（纯数据 + 每帧时间）：由 394 条技巧各自的参数行构造，
    /// 母题绘制统一走 <see cref="PxSkillKit"/>。不引 UnityEngine，离线渲染器与主工程共用。
    /// Pal 为 hot-first 8 阶：[0] 最亮(近白) → [7] 最暗(炭黑)；Spark 为 4 阶火星色。
    /// </summary>
    public sealed class PxSkillRecipe
    {
        public readonly PxMotif Motif;
        public readonly int Variant;
        public readonly int Seed;
        public readonly float W, H, Ox, Oy, Dur;
        /// <summary>命中/发力拍在总时长中的比例（0.18~0.62）。</summary>
        public readonly float HitU;
        /// <summary>主母题半径（像素）。</summary>
        public readonly float Radius;
        /// <summary>张角/扩散比（弧度或 0~1）。</summary>
        public readonly float Spread;
        /// <summary>倾角/方向（度）。</summary>
        public readonly float Tilt;
        /// <summary>数量参数（火舌/柱/滴数等）。</summary>
        public readonly int Count;
        public readonly uint[] Pal;
        public readonly uint[] Spark;
        /// <summary>辅助母题变体（0~3）：余烬/烟/裂痕/冲击环的叠加方式。</summary>
        public readonly int Accent;
        /// <summary>次要开关：反向/高低位/双拍。</summary>
        public readonly bool Alt;

        private float _t;

        public PxSkillRecipe(PxMotif pMotif, int pVariant, int pSeed,
            float pW, float pH, float pOx, float pOy, float pDur,
            float pHitU, float pRadius, float pSpread, float pTilt, int pCount,
            uint[] pPal, uint[] pSpark, int pAccent = 0, bool pAlt = false)
        {
            Motif = pMotif;
            Variant = pVariant & 7;
            Seed = pSeed;
            W = pW; H = pH; Ox = pOx; Oy = pOy; Dur = pDur;
            HitU = pMathClamp(pHitU, 0.12f, 0.70f);
            Radius = pRadius;
            Spread = pSpread;
            Tilt = pTilt;
            Count = pCount;
            Pal = PxColor.Fit(pPal ?? DefaultPal(), 8);
            Spark = pSpark != null && pSpark.Length >= 4 ? pSpark : DefaultSpark();
            Accent = pAccent;
            Alt = pAlt;
        }

        private static float pMathClamp(float x, float a, float b)
        {
            return x < a ? a : x > b ? b : x;
        }

        private static uint[] DefaultPal()
        {
            return new[]
            {
                PxColor.White, PxColor.Hex("#FFF0D0"), PxColor.Hex("#FFC070"),
                PxColor.Hex("#F07820"), PxColor.Hex("#B03A10"), PxColor.Hex("#6A1E0A"),
                PxColor.Hex("#341008"), PxColor.Hex("#160503")
            };
        }

        private static uint[] DefaultSpark()
        {
            return new[]
            {
                PxColor.Hex("#FFF6C8"), PxColor.Hex("#FFE06A"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#D04A14")
            };
        }

        public float T { get { return _t; } }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p) { PxSkillKit.DrawBack(p, this, _t); }

        public void Draw(PxPainter p) { PxSkillKit.Draw(p, this, _t); }
    }
}