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
    /// </summary>
    public static class PxTechniqueTable
    {
        private static readonly Dictionary<string, PxLayerSpec[]> Table =
            new Dictionary<string, PxLayerSpec[]>(56, StringComparer.Ordinal)
        {
            // ── 引火 ──
            { "tq_furan", new[] { new PxLayerSpec("px-tech-furan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_liaoren", new[] { new PxLayerSpec("px-tech-liaoren", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_liushi", new[] { new PxLayerSpec("px-tech-liushi", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_tuihuo", new[] { new PxLayerSpec("px-tech-tuihuo", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_yinran", new[] { new PxLayerSpec("px-tech-yinran", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_yuwen", new[] { new PxLayerSpec("px-tech-yuwen", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_huozhong", new[] { new PxLayerSpec("px-tech-huozhong", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_wenyang", new[] { new PxLayerSpec("px-tech-wenyang", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_liuwen", new[] { new PxLayerSpec("px-tech-liuwen", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── 薪火 ──
            { "tq_yanghuo", new[] { new PxLayerSpec("px-tech-yanghuo", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_tianxin", new[] { new PxLayerSpec("px-tech-tianxin", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_shouxin", new[] { new PxLayerSpec("px-tech-shouxin", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_yaxin", new[] { new PxLayerSpec("px-tech-yaxin", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_zhuohuan", new[] { new PxLayerSpec("px-tech-zhuohuan", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_chouxin", new[] { new PxLayerSpec("px-tech-chouxin", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_xuxin", new[] { new PxLayerSpec("px-tech-xuxin", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── 焚风 ──
            { "tq_fenfeng", new[] { new PxLayerSpec("px-tech-fenfeng", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_fengren", new[] { new PxLayerSpec("px-tech-fengren", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_fengyin", new[] { new PxLayerSpec("px-tech-fengyin", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_fengkou", new[] { new PxLayerSpec("px-tech-fengkou", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_huibu", new[] { new PxLayerSpec("px-tech-huibu", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_fenglie", new[] { new PxLayerSpec("px-tech-fenglie", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_nifeng", new[] { new PxLayerSpec("px-tech-nifeng", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_jiaofeng", new[] { new PxLayerSpec("px-tech-jiaofeng", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── 熔骨 ──
            { "tq_ronggu", new[] { new PxLayerSpec("px-tech-ronggu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_cuigu", new[] { new PxLayerSpec("px-tech-cuigu", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_hengsao", new[] { new PxLayerSpec("px-tech-hengsao", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_tieshui", new[] { new PxLayerSpec("px-tech-tieshui", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_xiaogu", new[] { new PxLayerSpec("px-tech-xiaogu", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_rongku", new[] { new PxLayerSpec("px-tech-rongku", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── 燎原 ──
            { "tq_liaoyuan", new[] { new PxLayerSpec("px-tech-liaoyuan", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_bohuo", new[] { new PxLayerSpec("px-tech-bohuo", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yanshao", new[] { new PxLayerSpec("px-tech-yanshao", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_shaohuang", new[] { new PxLayerSpec("px-tech-shaohuang", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_yehuo", new[] { new PxLayerSpec("px-tech-yehuo", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_yuanhuo", new[] { new PxLayerSpec("px-tech-yuanhuo", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── 心火 ──
            { "tq_xinhuo", new[] { new PxLayerSpec("px-tech-xinhuo", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_xinyan", new[] { new PxLayerSpec("px-tech-xinyan", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_xuefei", new[] { new PxLayerSpec("px-tech-xuefei", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_pingxin", new[] { new PxLayerSpec("px-tech-pingxin", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_fennian", new[] { new PxLayerSpec("px-tech-fennian", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_xinlu", new[] { new PxLayerSpec("px-tech-xinlu", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── 焚天 ──
            { "tq_fentian", new[] { new PxLayerSpec("px-tech-fentian", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_huozhao", new[] { new PxLayerSpec("px-tech-huozhao", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_rizhuo", new[] { new PxLayerSpec("px-tech-rizhuo", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_yunfen", new[] { new PxLayerSpec("px-tech-yunfen", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            { "tq_tianfen", new[] { new PxLayerSpec("px-tech-tianfen", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── 余烬不熄 ──
            { "tq_yujin", new[] { new PxLayerSpec("px-tech-yujin", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_maihui", new[] { new PxLayerSpec("px-tech-maihui", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_bohui", new[] { new PxLayerSpec("px-tech-bohui", 0f, 1f, 0f, 1f, PxAnchor.Target, true) } },
            { "tq_shijin", new[] { new PxLayerSpec("px-tech-shijin", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_buxi", new[] { new PxLayerSpec("px-tech-buxi", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
            // ── 涅槃 ──
            { "tq_niepan", new[] { new PxLayerSpec("px-tech-niepan", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_huisheng", new[] { new PxLayerSpec("px-tech-huisheng", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_fenshen", new[] { new PxLayerSpec("px-tech-fenshen", 0f, 1f, 0f, 1f, PxAnchor.Self, true) } },
            { "tq_guiwei", new[] { new PxLayerSpec("px-tech-guiwei", 0f, 1f, 0f, 1f, PxAnchor.Ground, true) } },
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
