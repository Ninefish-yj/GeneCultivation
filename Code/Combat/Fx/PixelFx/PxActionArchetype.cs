using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>5 类动作原型（量产 B1–B4 的编排单位）。</summary>
    public enum PxArchetype
    {
        WeaponSlash = 0,      // 武器斩击
        PalmFinger = 1,       // 拳掌指
        LegFoot = 2,          // 腿脚
        ProjectileSummon = 3, // 投射召唤
        DomainAura = 4,       // 领域光环
    }

    /// <summary>四段节拍（对应 roster <c>fxDesign.stages</c> 的起手/主体/收束/余韵）。</summary>
    public enum PxBeat
    {
        Windup = 0,
        Main = 1,
        Settle = 2,
        Afterglow = 3,
    }

    /// <summary>
    /// 动作原型节拍轨：把「这条技巧多长」换算成「四段各占多少帧、每段该用图集里的哪些图元」。
    ///
    /// 边界值由 19 条带 <c>fxDesign.stages</c> 的定义归纳而来（见 verification/fx_def_compare_2026-12-21.md）：
    /// 武器斩击起手最短（0.18，刃要快成形）、腿脚起手最长（0.24，要抬脚蓄势）、
    /// 领域光环主体最长（0.20–0.62 占 42%，环/场是主体）。条目若自有 stages 时长划分，可在实现里覆盖，
    /// 这里是**默认轨**：量产时没有特别指定就按它落。
    ///
    /// 纯逻辑，无 UnityEngine 依赖（可直接单测）。
    /// </summary>
    public static class PxActionArchetype
    {
        public const int Count = 5;

        private static readonly string[] NamesCn =
        {
            "武器斩击", "拳掌指", "腿脚", "投射召唤", "领域光环",
        };

        private static readonly string[] NamesEn =
        {
            "Weapon Slash", "Palm & Finger", "Leg & Foot", "Projectile & Summon", "Domain Aura",
        };

        /// <summary>默认四段边界：起手→b0、主体→b1、收束→b2、余韵→1。</summary>
        private static readonly float[][] Bounds =
        {
            new[] { 0.18f, 0.55f, 0.80f }, // 武器斩击
            new[] { 0.22f, 0.50f, 0.78f }, // 拳掌指
            new[] { 0.24f, 0.52f, 0.82f }, // 腿脚
            new[] { 0.16f, 0.45f, 0.78f }, // 投射召唤
            new[] { 0.20f, 0.62f, 0.86f }, // 领域光环
        };

        /// <summary>各原型各段默认使用的共享图元（组合契约，也是 B1 量产的选件依据）。</summary>
        private static readonly string[][][] Units =
        {
            new[] // 武器斩击
            {
                new[] { PxFireAtlas.FlameTongue, PxFireAtlas.EmberGrain },
                new[] { PxFireAtlas.ArcRot, PxFireAtlas.BlastBurst, PxFireAtlas.EmberGrain },
                new[] { PxFireAtlas.EmberGrain, PxFireAtlas.SmokePuff },
                new[] { PxFireAtlas.SmokePuff, PxFireAtlas.EmberGrain },
            },
            new[] // 拳掌指
            {
                new[] { PxFireAtlas.WhiteCore, PxFireAtlas.FlameTongue },
                new[] { PxFireAtlas.StreakThrust, PxFireAtlas.WhiteCore },
                new[] { PxFireAtlas.WhiteCore, PxFireAtlas.EmberGrain },
                new[] { PxFireAtlas.EmberGrain, PxFireAtlas.SmokePuff },
            },
            new[] // 腿脚
            {
                new[] { PxFireAtlas.WhiteCore, PxFireAtlas.FlameTongue },
                new[] { PxFireAtlas.ShockRing, PxFireAtlas.EmberGrain },
                new[] { PxFireAtlas.SmokePuff, PxFireAtlas.ScorchPatch },
                new[] { PxFireAtlas.ScorchPatch, PxFireAtlas.EmberGrain },
            },
            new[] // 投射召唤
            {
                new[] { PxFireAtlas.WhiteCore, PxFireAtlas.FlameTongue },
                new[] { PxFireAtlas.StreakThrust, PxFireAtlas.SmokePuff },
                new[] { PxFireAtlas.WhiteCore, PxFireAtlas.ShockRing },
                new[] { PxFireAtlas.ScorchPatch, PxFireAtlas.SmokePuff },
            },
            new[] // 领域光环
            {
                new[] { PxFireAtlas.ScorchPatch, PxFireAtlas.EmberGrain },
                new[] { PxFireAtlas.ShockRing, PxFireAtlas.FlameTongue },
                new[] { PxFireAtlas.FlameTongue, PxFireAtlas.ScorchPatch },
                new[] { PxFireAtlas.EmberGrain, PxFireAtlas.SmokePuff },
            },
        };

        public static string NameOf(PxArchetype pKind)
        {
            int i = (int)pKind;
            return i >= 0 && i < Count ? NamesCn[i] : "未知";
        }

        public static string NameEnOf(PxArchetype pKind)
        {
            int i = (int)pKind;
            return i >= 0 && i < Count ? NamesEn[i] : "Unknown";
        }

        /// <summary>归一时间 u（0..1）所在的段。</summary>
        public static PxBeat BeatOf(PxArchetype pKind, float pU)
        {
            float[] b = Bounds[(int)pKind];
            if (pU < b[0]) return PxBeat.Windup;
            if (pU < b[1]) return PxBeat.Main;
            if (pU < b[2]) return PxBeat.Settle;
            return PxBeat.Afterglow;
        }

        /// <summary>某段的归一起点。</summary>
        public static float StartOf(PxArchetype pKind, PxBeat pBeat)
        {
            float[] b = Bounds[(int)pKind];
            switch (pBeat)
            {
                case PxBeat.Windup: return 0f;
                case PxBeat.Main: return b[0];
                case PxBeat.Settle: return b[1];
                default: return b[2];
            }
        }

        /// <summary>某段的归一终点。</summary>
        public static float EndOf(PxArchetype pKind, PxBeat pBeat)
        {
            float[] b = Bounds[(int)pKind];
            switch (pBeat)
            {
                case PxBeat.Windup: return b[0];
                case PxBeat.Main: return b[1];
                case PxBeat.Settle: return b[2];
                default: return 1f;
            }
        }

        /// <summary>段内进度（0..1，段外夹紧）。</summary>
        public static float ProgressIn(PxArchetype pKind, PxBeat pBeat, float pU)
        {
            float a = StartOf(pKind, pBeat), z = EndOf(pKind, pBeat);
            if (z - a <= 1e-5f) return 0f;
            float r = (pU - a) / (z - a);
            return r < 0f ? 0f : (r > 1f ? 1f : r);
        }

        /// <summary>段的起始帧号（按总时长与 fps 换算，向上取整避免丢帧）。</summary>
        public static int FirstFrame(PxArchetype pKind, PxBeat pBeat, float pDurationSec, int pFps)
        {
            float u = StartOf(pKind, pBeat);
            int f = (int)Math.Ceiling(u * pDurationSec * pFps - 1e-3f);
            return f < 0 ? 0 : f;
        }

        /// <summary>段占多少帧（末段吃到最后一帧）。</summary>
        public static int FrameCount(PxArchetype pKind, PxBeat pBeat, float pDurationSec, int pFps)
        {
            int total = (int)Math.Round(pDurationSec * pFps);
            int a = FirstFrame(pKind, pBeat, pDurationSec, pFps);
            int z = pBeat == PxBeat.Afterglow
                ? total
                : FirstFrame(pKind, (PxBeat)((int)pBeat + 1), pDurationSec, pFps);
            int n = z - a;
            return n < 0 ? 0 : n;
        }

        /// <summary>该段该用的共享图元（组合契约）。</summary>
        public static string[] UnitsOf(PxArchetype pKind, PxBeat pBeat)
        {
            return Units[(int)pKind][(int)pBeat];
        }
    }
}
