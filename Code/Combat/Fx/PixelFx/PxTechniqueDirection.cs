using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 技巧「定向飞行」接入表（纯逻辑，无 UnityEngine 依赖）：命中帧延迟与最大射程（画布像素，1 格 = 32px）。
    /// 落入此表的技巧在运行时改走 <c>PxStage.PlayAimed</c>：特效锚在施法者脚下、朝目标方向镜像，
    /// 逐帧追踪目标单位；命中帧才结算伤害（TechniqueCaster 延迟 AbilityKit.ExecuteDefault 到 HitDelay）。
    /// 无目标时沿施法者朝向飞满 MaxRangePx 后在末端爆开，不允许空中自消散。
    /// 新增定向技巧只需在此登记 id + 命中时刻 + 最大射程即可复用整条管线（特效类实现 IPxAimEffect）。
    /// </summary>
    public static class PxTechniqueDirection
    {
        public const string YanlongLongkou = "tq_yanlongjiang_longkou";
        public const string YanlongZhuiying = "tq_yanlongjiang_zhuiying";
        public const string ChuyanKuaishi = "tq_chuyan_kuaishi";
        public const string TanbaoCai = "tq_tanbao_cai";

        /// <summary>
        /// 通用「定向投射」自动登记：母题 Projectile 的常规模板（变体 0/1/2，单发直飞型）。
        /// 它们统一改播 PxTechAimedBolt（手位聚焰 → 锁定目标直线飞行 → 命中帧炸开），命中帧结算由本表延迟。
        /// 变体 3/4/5（散射/绕行/天落）形态特殊，留待专属批处理，不在此列。
        /// </summary>
        private static readonly string[] AutoBoltIds =
        {
            "tq_dengxin_dianzhang", "tq_changming_yinran", "tq_suishi_jianxing", "tq_rongdi_tanzhuo",
            "tq_douyan_tanpi", "tq_youyan_raoxing", "tq_dieyan_lvehuo", "tq_huozhong_tanhui",
            "tq_randian_baomang", "tq_luxing_xingzhao", "tq_zaohuo_dianhong", "tq_tanxing_douxing",
            "tq_songming_juzhao", "tq_huozhe_kaiyan", "tq_xinghuo_cuocuan", "tq_huoyin_tanlian",
            "tq_dengyou_di", "tq_yinghuo_dian", "tq_fuzhi_ran", "tq_chuyu_zhanyu",
            "tq_jieyan_shiyan", "tq_yanpei_danpei", "tq_zhongyan_yubai",
            "tq_fenshi_yuhuo",
        };

        private static readonly Dictionary<string, string> FxOverride = new Dictionary<string, string>(32, System.StringComparer.Ordinal);

        private static readonly Dictionary<string, float[]> Table = new Dictionary<string, float[]>(40, System.StringComparer.Ordinal);

        static PxTechniqueDirection()
        {
            // 专属定向特效（如 ⑦ 一斩成龙）
            Table[YanlongLongkou] = new[] { PxTechYanlongjiangLongkou.HitTime, PxTechYanlongjiangLongkou.MaxAimPx };
            // 肢体驱动样板（专属定向特效，不改播通用火弹）
            Table[ChuyanKuaishi] = new[] { PxTechChuyanKuaishi.HitTime, PxTechChuyanKuaishi.MaxAimPx };
            Table[TanbaoCai] = new[] { PxTechTanbaoCai.HitTime, PxTechTanbaoCai.MaxAimPx };
            // 通用投射：改播 PxTechAimedBolt，命中帧=0.36s，最大射程 208px
            for (int i = 0; i < AutoBoltIds.Length; i++)
            {
                string id = AutoBoltIds[i];
                Table[id] = new[] { PxTechAimedBolt.HitTime, PxTechAimedBolt.MaxAimPx };
                FxOverride[id] = PxTechAimedBolt.Meta.Id;
            }
        }

        /// <summary>定向运行时实际要播的特效 id（通用投射→px-tech-aimed_bolt）；专属特效返回 null 表示用表里原 id。</summary>
        public static string FxOf(string pTechniqueId)
        {
            string fx;
            return !string.IsNullOrEmpty(pTechniqueId) && FxOverride.TryGetValue(pTechniqueId, out fx) ? fx : null;
        }

        /// <summary>自动登记为通用定向投射的技巧数量（不含专属特效）。</summary>
        public static int AutoBoltCount { get { return AutoBoltIds.Length; } }

        public static IEnumerable<string> AimedIds { get { return Table.Keys; } }

        public static bool IsAimed(string pTechniqueId)
        {
            return !string.IsNullOrEmpty(pTechniqueId) && Table.ContainsKey(pTechniqueId);
        }

        /// <summary>命中帧相对施法帧的延迟（秒）；非定向技巧返回 0（保持施放当下即时结算）。</summary>
        public static float HitDelayOf(string pTechniqueId)
        {
            float[] v;
            return !string.IsNullOrEmpty(pTechniqueId) && Table.TryGetValue(pTechniqueId, out v) ? v[0] : 0f;
        }

        /// <summary>无目标时的最大飞行距离（画布像素）；非定向技巧返回 0。</summary>
        public static float MaxRangePxOf(string pTechniqueId)
        {
            float[] v;
            return !string.IsNullOrEmpty(pTechniqueId) && Table.TryGetValue(pTechniqueId, out v) ? v[1] : 0f;
        }
    }
}
