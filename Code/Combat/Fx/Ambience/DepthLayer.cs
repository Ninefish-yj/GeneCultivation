using UnityEngine;

namespace Code.Combat.Fx
{
    public enum DepthPlane
    {
        Foreground,

        Midground,

        Background,
    }

    /// <summary>
    /// #430 纵深分层分配结果：选定平面 + 该档底座倍率 + 同组散布偏移提示。
    /// 纯数据结构，不持有粒子引用；调用方自行把倍率套用到图元，本助手不 spawn、不烘焙。
    /// </summary>
    public struct DepthAssignment
    {
        /// <summary>选定的深度平面档。</summary>
        public DepthPlane Plane;

        /// <summary>对应排序层（回查 DepthLayer.ToLayer）。</summary>
        public FxLayer Layer;

        /// <summary>尺寸倍率（底座倍率 × 散布抖动乘子；无抖动时即底座值）。</summary>
        public float Size;

        /// <summary>透明度倍率（底座倍率 × 散布抖动乘子；无抖动时即底座值）。</summary>
        public float Alpha;

        /// <summary>速度倍率（底座倍率 × 散布抖动乘子；无抖动时即底座值）。</summary>
        public float Speed;

        /// <summary>组内建议偏移（归一化组空间单位）；仅为提示，本助手不施加到任何图元。</summary>
        public Vector2 Offset;
    }

    public static class DepthLayer
    {
        public static float SizeScale(DepthPlane plane)
        {
            switch (plane)
            {
                case DepthPlane.Foreground: return 1.15f;
                case DepthPlane.Background: return 1.3f;
                default: return 1f;
            }
        }

        public static float AlphaScale(DepthPlane plane)
        {
            switch (plane)
            {
                case DepthPlane.Foreground: return 0.9f;
                case DepthPlane.Background: return 0.45f;
                default: return 1f;
            }
        }

        public static float SpeedScale(DepthPlane plane)
        {
            switch (plane)
            {
                case DepthPlane.Foreground: return 1.25f;
                case DepthPlane.Background: return 0.6f;
                default: return 1f;
            }
        }

        public static FxLayer ToLayer(DepthPlane plane)
        {
            switch (plane)
            {
                case DepthPlane.Foreground: return FxLayer.Top;
                case DepthPlane.Background: return FxLayer.Behind;
                default: return FxLayer.Over;
            }
        }
    }

    /// <summary>
    /// #430 纵深分层分配 / 视差散布助手：把深度提示归到既有三档平面，并产出配套倍率。
    /// 职责分置：<see cref="DepthLayer"/> 只维护三档倍率底座；本类负责“提示→档位”的分配规则与同组散布，
    /// 倍率一律回查 <see cref="DepthLayer.SizeScale"/> / <see cref="DepthLayer.AlphaScale"/> /
    /// <see cref="DepthLayer.SpeedScale"/> / <see cref="DepthLayer.ToLayer"/>，不在此复制数值表。
    /// 纯计算：不 spawn 粒子、不烘焙图元、不读取运行时随机状态；不新增平面档位。
    /// </summary>
    public static class DepthAssigner
    {
        // 归一化深度口径：0 = 最前（贴镜头），1 = 最后（贴背景）；三档分界 1/3、2/3。
        private const float NearCut = 1f / 3f;
        private const float FarCut = 2f / 3f;

        // 同组散布的确定性抖动带宽（相对底座倍率的乘子波动幅度）：
        // 尺寸 ±8%，透明度 ±10%，速度 ±12%；只在同档底座倍率上小幅波动，不改变三档相对关系。
        private const float SizeJitterBand = 0.08f;
        private const float AlphaJitterBand = 0.10f;
        private const float SpeedJitterBand = 0.12f;

        // 组内散布偏移半径（归一化组空间单位）：Offset 为建议偏移提示，调用方自行换算世界坐标。
        private const float OffsetRadius = 0.25f;

        // 平面轮转序：同组多个图元依次落不同档，避免整组挤在同一层；首元素落中景（中性默认）。
        private static readonly DepthPlane[] SpreadCycle =
        {
            DepthPlane.Midground, DepthPlane.Foreground, DepthPlane.Background,
        };

        // 锚定轮转序：以锚定档为中心向相邻档铺，不跨档。
        // 中景锚：中/前/后轮转，前、后两侧交替；前景锚：以前景为主（2/3）、旁落中景（1/3），不落背景；
        // 背景锚对称：以背景为主、旁落中景，不落前景。
        private static readonly DepthPlane[] ForegroundAnchorCycle =
        {
            DepthPlane.Foreground, DepthPlane.Foreground, DepthPlane.Midground,
        };

        private static readonly DepthPlane[] MidgroundAnchorCycle =
        {
            DepthPlane.Midground, DepthPlane.Foreground, DepthPlane.Background,
        };

        private static readonly DepthPlane[] BackgroundAnchorCycle =
        {
            DepthPlane.Background, DepthPlane.Background, DepthPlane.Midground,
        };

        /// <summary>直接指定平面：回查三档底座倍率与排序层，抖动乘子恒为 1。</summary>
        public static DepthAssignment Assign(DepthPlane plane)
            => Build(plane, Vector2.zero, 1f, 1f, 1f);

        /// <summary>
        /// 关键词深度提示（大小写不敏感）：front/near/fore/close/forward/前/近 → 前景；
        /// back/far/behind/distant/distance/away/rear/remote/后/远 → 背景；
        /// 其余（含空串 / 未知词）回落到中景，与底座 default 口径一致。
        /// </summary>
        public static DepthAssignment Assign(string hint)
            => Build(PlaneFromKeyword(hint), Vector2.zero, 1f, 1f, 1f);

        /// <summary>
        /// 归一化距离口径：depth01 夹取到 [0,1]，0 近 / 1 远；
        /// [0, 1/3) 前景，[1/3, 2/3] 中景，(2/3, 1] 背景。
        /// </summary>
        public static DepthAssignment Assign(float depth01)
            => Build(PlaneFromDepth01(depth01), Vector2.zero, 1f, 1f, 1f);

        /// <summary>
        /// 视差散布：同组 count 个图元按轮转序分到三档平面，并叠加确定性抖动倍率与组内偏移。
        /// 确定性口径：同一 seed 与序号复现同一结果；取样走整数哈希，不依赖 UnityEngine.Random 状态。
        /// count ≤ 0 返回空数组；返回数组长度恒为 count。
        /// </summary>
        public static DepthAssignment[] Spread(int count, int seed = 0)
        {
            int n = Mathf.Max(0, count);
            var result = new DepthAssignment[n];
            for (int i = 0; i < n; i++)
            {
                DepthPlane plane = SpreadCycle[i % SpreadCycle.Length];
                result[i] = BuildSpread(plane, seed, i);
            }
            return result;
        }

        /// <summary>
        /// 锚定散布：以 anchor 档为中心向相邻档铺，不跨档。
        /// 锚中景 → 中/前/后轮转，前、后两侧交替；锚前景 → 以前景为主、旁落中景，不落背景；
        /// 锚背景 → 以背景为主、旁落中景，不落前景。抖动带宽、偏移半径与整数哈希口径同 <see cref="Spread"/>，
        /// 不引入 UnityEngine.Random；count ≤ 0 返回空数组，返回数组长度恒为 count。
        /// </summary>
        public static DepthAssignment[] SpreadAround(DepthPlane anchor, int count, int seed = 0)
        {
            int n = Mathf.Max(0, count);
            var result = new DepthAssignment[n];
            DepthPlane[] cycle = AnchorCycle(anchor);
            for (int i = 0; i < n; i++)
            {
                result[i] = BuildSpread(cycle[i % cycle.Length], seed, i);
            }
            return result;
        }

        // ---- 分配规则（提示 → 档位） ----

        private static DepthPlane[] AnchorCycle(DepthPlane anchor)
        {
            switch (anchor)
            {
                case DepthPlane.Foreground: return ForegroundAnchorCycle;
                case DepthPlane.Background: return BackgroundAnchorCycle;
                default: return MidgroundAnchorCycle;
            }
        }

        // 同组散布项的确定性抖动与偏移：与 Spread 既有哈希取参公式逐字一致，复现口径不变。
        private static DepthAssignment BuildSpread(DepthPlane plane, int seed, int i)
        {
            float hSize = Hash01(seed * 31 + i * 13 + 1);
            float hAlpha = Hash01(seed * 31 + i * 13 + 2);
            float hSpeed = Hash01(seed * 31 + i * 13 + 3);
            float hOx = Hash01(seed * 31 + i * 13 + 4);
            float hOy = Hash01(seed * 31 + i * 13 + 5);

            float sizeMul = 1f + (hSize - 0.5f) * 2f * SizeJitterBand;
            float alphaMul = Mathf.Max(0f, 1f + (hAlpha - 0.5f) * 2f * AlphaJitterBand);
            float speedMul = 1f + (hSpeed - 0.5f) * 2f * SpeedJitterBand;
            Vector2 offset = new Vector2((hOx - 0.5f) * 2f, (hOy - 0.5f) * 2f) * OffsetRadius;

            return Build(plane, offset, sizeMul, alphaMul, speedMul);
        }

        private static DepthPlane PlaneFromKeyword(string hint)
        {
            if (string.IsNullOrWhiteSpace(hint)) return DepthPlane.Midground;
            string k = hint.Trim().ToLowerInvariant();
            if (k.Contains("front") || k.Contains("near") || k.Contains("fore")
                || k.Contains("close") || k.Contains("forward")
                || k.Contains("前") || k.Contains("近")) return DepthPlane.Foreground;
            if (k.Contains("back") || k.Contains("far") || k.Contains("behind")
                || k.Contains("distant") || k.Contains("distance") || k.Contains("away")
                || k.Contains("rear") || k.Contains("remote")
                || k.Contains("后") || k.Contains("远")) return DepthPlane.Background;
            return DepthPlane.Midground;
        }

        private static DepthPlane PlaneFromDepth01(float depth01)
        {
            // 夹取口径：负值视为最前（0），超出 1 视为最后（1），归一化后永不越出 [0,1]。
            float d = Mathf.Clamp01(depth01);
            // 边界归属：NearCut / FarCut 两个分界点均归中景——中央段为两端闭区间 [1/3, 2/3]，
            // 前景段左闭右开 [0, 1/3)，背景段左开右闭 (2/3, 1]；保持三档离散语义，不引入连续过渡。
            if (d < NearCut) return DepthPlane.Foreground;
            if (d > FarCut) return DepthPlane.Background;
            return DepthPlane.Midground;
        }

        private static DepthAssignment Build(DepthPlane plane, Vector2 offset,
            float sizeMul, float alphaMul, float speedMul)
        {
            return new DepthAssignment
            {
                Plane = plane,
                Layer = DepthLayer.ToLayer(plane),
                Size = DepthLayer.SizeScale(plane) * sizeMul,
                Alpha = DepthLayer.AlphaScale(plane) * alphaMul,
                Speed = DepthLayer.SpeedScale(plane) * speedMul,
                Offset = offset,
            };
        }

        // 确定性整数哈希：口径与 CosmicDomainLayout / CelestialArt 既有 Hash01 一致
        //（2654435761 / 2246822519 混合），输出 [0,1)；纯函数，不受 Unity 随机种子影响。
        private static float Hash01(int pV)
        {
            unchecked
            {
                uint x = (uint)pV * 2654435761u;
                x ^= x >> 15;
                x *= 2246822519u;
                x ^= x >> 13;
                return (x & 0xFFFFFF) / 16777216f;
            }
        }
    }
}
