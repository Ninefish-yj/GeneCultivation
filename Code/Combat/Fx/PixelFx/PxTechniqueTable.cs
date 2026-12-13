using System;
using System.Collections.Generic;

// 性能与移植说明：本文件只放技巧演出的序列表与纯判定，不引 UnityEngine，便于单元测试直接跑。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>演出锚点：一次技巧释放里各层贴在哪个位置。</summary>
    public enum PxAnchor
    {
        /// <summary>施法者自身脚下（起手/铺场）。</summary>
        Self = 0,
        /// <summary>落点（命中处）。</summary>
        Target = 1,
        /// <summary>施法者手位（起手聚气、贴手残火）。</summary>
        Hand = 2,
        /// <summary>落点地面（余韵留痕）。</summary>
        Ground = 3
    }

    /// <summary>一层演出：一个已移植特效 + 相对施法帧的延时 + 缩放/色相/透明度。</summary>
    public struct PxLayerSpec
    {
        public readonly string Fx;
        public readonly float T;
        public readonly float Scale;
        public readonly float Hue;
        public readonly float Alpha;
        public readonly PxAnchor Anchor;
        public readonly bool Main;

        public PxLayerSpec(string pFx, float pT, float pScale, float pHue, float pAlpha, PxAnchor pAnchor, bool pMain)
        {
            Fx = pFx;
            T = pT;
            Scale = pScale;
            Hue = pHue;
            Alpha = pAlpha;
            Anchor = pAnchor;
            Main = pMain;
        }
    }

    /// <summary>
    /// 技巧演出表：主键是技巧 id（TechniqueDef.Id，与运行时 ctx.Entry.Id 一致）。
    /// 与 verification/ability/mapping_techniques_fire.json 一一对应，改数据先改 JSON 再同步这里。
    /// 当前只接线「燎刃」一条（其余 7 条待该条实机验收后按同一结构铺开）。
    /// 四拍语义沿用 TechniqueShow：起手聚气 → 释放主形态 → 命中定帧 → 余韵残痕；
    /// 时间锚只有施法帧 t=0，所谓「命中定帧」由编排内的显式延时表达，不存在逐帧命中。
    /// </summary>
    public static class PxTechniqueTable
    {
        private static readonly Dictionary<string, PxLayerSpec[]> Table =
            new Dictionary<string, PxLayerSpec[]>(4, StringComparer.Ordinal)
        {
            {
                "tq_liaoren", new[]
                {
                    // 起手：手位聚气
                    new PxLayerSpec("spell-charge", 0.00f, 0.45f, 8f, 1f, PxAnchor.Hand, false),
                    // 主体：过顶斩落（落点）
                    new PxLayerSpec("sword-slash", 0.10f, 1.20f, -6f, 1f, PxAnchor.Target, true),
                    // 命中定帧：定帧 + 火花
                    new PxLayerSpec("impact-frame", 0.16f, 1.00f, -4f, 0.90f, PxAnchor.Target, false),
                    new PxLayerSpec("hit-spark", 0.16f, 0.80f, -8f, 1f, PxAnchor.Target, false),
                    // 余韵：焦痕余火 + 扬灰
                    new PxLayerSpec("burning", 0.35f, 0.50f, 0f, 1f, PxAnchor.Ground, false),
                    new PxLayerSpec("poof", 0.40f, 0.60f, 10f, 0.60f, PxAnchor.Ground, false)
                }
            }
        };

        /// <summary>已接线的技巧 id（顺序稳定，供 UI/诊断列举）。</summary>
        public static IReadOnlyCollection<string> Ids
        {
            get { return Table.Keys; }
        }

        public static bool TryGet(string pTechniqueId, out PxLayerSpec[] pLayers)
        {
            pLayers = null;
            return !string.IsNullOrEmpty(pTechniqueId) && Table.TryGetValue(pTechniqueId, out pLayers);
        }

        /// <summary>该技巧演出的总时长（秒）= max(t + 该层时长)，由 meta 折算；表里没有返回 0。</summary>
        public static float TotalOf(string pTechniqueId)
        {
            PxLayerSpec[] layers;
            if (!TryGet(pTechniqueId, out layers)) return 0f;
            float end = 0f;
            for (int i = 0; i < layers.Length; i++)
            {
                PxEffectMeta meta = PxEffects.MetaOf(layers[i].Fx);
                if (meta == null) continue;
                float e = layers[i].T + meta.Duration;
                if (e > end) end = e;
            }
            return end;
        }

        /// <summary>
        /// 表自检：每条引用都必须真在 244 条注册集里、t 非负、缩放为正、透明度在 (0,1]、主层恰好一个。
        /// 返回 false 时 reason 写明第一处问题——用来在冒烟里替代「看起来没问题」。
        /// </summary>
        public static bool Validate(out string pReason)
        {
            pReason = null;
            foreach (KeyValuePair<string, PxLayerSpec[]> kv in Table)
            {
                PxLayerSpec[] layers = kv.Value;
                if (layers == null || layers.Length == 0)
                {
                    pReason = kv.Key + ": 空编排";
                    return false;
                }
                int mains = 0;
                for (int i = 0; i < layers.Length; i++)
                {
                    PxLayerSpec s = layers[i];
                    if (string.IsNullOrEmpty(s.Fx) || PxEffects.MetaOf(s.Fx) == null)
                    {
                        pReason = kv.Key + ": 未注册的特效 id " + s.Fx;
                        return false;
                    }
                    if (s.T < 0f)
                    {
                        pReason = kv.Key + ": 负延时 " + s.Fx;
                        return false;
                    }
                    if (!(s.Scale > 0f) || s.Scale > 8f)
                    {
                        pReason = kv.Key + ": 缩放越界 " + s.Fx;
                        return false;
                    }
                    if (!(s.Alpha > 0f) || s.Alpha > 1f)
                    {
                        pReason = kv.Key + ": 透明度越界 " + s.Fx;
                        return false;
                    }
                    if (s.Hue < -180f || s.Hue > 180f)
                    {
                        pReason = kv.Key + ": 色相偏移越界 " + s.Fx;
                        return false;
                    }
                    if (s.Main) mains++;
                }
                if (mains != 1)
                {
                    pReason = kv.Key + ": 主层数量 " + mains + "（应恰好 1）";
                    return false;
                }
            }
            return true;
        }
    }
}
