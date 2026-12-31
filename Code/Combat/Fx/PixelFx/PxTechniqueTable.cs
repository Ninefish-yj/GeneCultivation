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
    /// 每条技巧只有一层自绘特效（px-tech-&lt;suffix&gt;），四拍节奏（起手/主体/命中定帧/余韵）
    /// 已经画在该特效类内部，所以这里不再拼装多层库内特效。
    /// 锚点口径：自身增益/身法（Boon/Mobility）贴施法者；贴地铺场（Field/Wave/Dot/Terrain）贴落点地面；
    /// 其余（斩击/穿刺/投射/连线/咒蚀）贴落点。改数据先改 verification/ability/tech_roster.json 再同步这里。
    /// 数据分部：基底 RowsBase1/RowsBase2 + 雷系样板 RowsThunder + 雷系全篇/驭雷/驭火 RowsThunderFire，在静态构造里合并。
    /// </summary>
    public static partial class PxTechniqueTable
    {
        private static Dictionary<string, PxLayerSpec[]> _table;

        private static Dictionary<string, PxLayerSpec[]> Table
        {
            get
            {
                if (_table == null) _table = BuildTable();
                return _table;
            }
        }

        private static Dictionary<string, PxLayerSpec[]> BuildTable()
        {
            var t = new Dictionary<string, PxLayerSpec[]>(StringComparer.Ordinal);
            foreach (KeyValuePair<string, PxLayerSpec[]> kv in RowsBase1) t[kv.Key] = kv.Value;
            foreach (KeyValuePair<string, PxLayerSpec[]> kv in RowsBase2) t[kv.Key] = kv.Value;
            foreach (KeyValuePair<string, PxLayerSpec[]> kv in RowsThunder) t[kv.Key] = kv.Value;
            foreach (KeyValuePair<string, PxLayerSpec[]> kv in RowsThunderFire) t[kv.Key] = kv.Value;
            return t;
        }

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
        /// 表自检：每条引用都必须真在注册集里、t 非负、缩放为正、透明度在 (0,1]、主层恰好一个。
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
