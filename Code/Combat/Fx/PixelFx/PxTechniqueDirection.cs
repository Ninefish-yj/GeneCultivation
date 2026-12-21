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

        private static readonly Dictionary<string, float[]> Table = new Dictionary<string, float[]>(4, System.StringComparer.Ordinal)
        {
            // id → { 命中时刻(秒), 最大射程(画布px, 32px=1格) }
            { YanlongLongkou, new[] { PxTechYanlongjiangLongkou.HitTime, PxTechYanlongjiangLongkou.MaxAimPx } },
        };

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
