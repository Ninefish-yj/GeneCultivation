using System.Collections.Generic;
using Code.Data;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 领域判定（#498 修正三）：境界是修炼主道路，超能是这条主道路上的分支。
    /// 领域是主道路修出来的形态，不是某条超能自带的属性；也不按"把这条超能练到某段"来解锁。
    ///
    /// 口径：
    /// 1. 资格只看境界：<see cref="MinRealmTier"/> 阶起拥有领域。
    ///    单位只持有一条分支（#408 身份绑定），不存在"挑哪条超能当领域"。
    /// 2. 域是状态，不是招式附件：同一单位同时只有一个域；域一旦展开就按境界持续 <see cref="DomainDuration"/> 秒，
    ///    期间再出招不会重新开域，招式效果都发生在自己的域内。
    /// 3. 域的外形取自分支：地面图元 / 元素 / 名字来自该单位那一条超能——分支长什么样，域就长什么样。
    /// 4. 境界越深域越大越久：<see cref="DomainRadiusScale"/> 与 <see cref="DomainDuration"/> 只读境界阶。
    /// 门槛与数值只改本类，不在各条目里散标。
    /// </summary>
    internal static class AbilityDomainRules
    {
        /// <summary>拥有领域的最低境界阶数（与战斗特效的领域解锁阶一致）。</summary>
        internal const int MinRealmTier = 6;

        private const float BaseDuration = 6f;
        private const float DurationPerTier = 1.2f;
        private const float MaxDuration = 18f;
        private const float RadiusPerTier = 0.1f;
        private const float MaxRadiusScale = 1.8f;

        /// <summary>施法者当前境界阶（异常/未入道按 0 计）。</summary>
        internal static int TierOf(Actor pCaster)
        {
            if (pCaster == null || !pCaster.isAlive()) return 0;
            try { return CultivationData.GetRealmTier(pCaster); }
            catch (System.Exception) { return 0; }
        }

        /// <summary>
        /// 领域视觉规格按境界区间选段（1/2/3，未达领域境界返回 0）。纯阈值映射见 <see cref="DomainBandStage"/>；
        /// 分界与终极技档位、描边分档一致。
        /// </summary>
        internal static int VisualSpecStage(int pTier) => DomainBandStage.Of(pTier);

        /// <summary>该单位是否已修出领域（只看主道路的境界，与具体超能无关）。</summary>
        internal static bool HasDomain(Actor pCaster)
        {
            return TierOf(pCaster) >= MinRealmTier;
        }

        /// <summary>域按境界持续多久：初成 6 秒，每高一阶 +1.2 秒，上限 18 秒。</summary>
        internal static float DomainDuration(int pTier)
        {
            float extra = (pTier - MinRealmTier) * DurationPerTier;
            return Mathf.Clamp(BaseDuration + Mathf.Max(0f, extra), BaseDuration, MaxDuration);
        }

        /// <summary>域按境界铺多大：初成 1.0 倍，每高一阶 +10%，上限 1.8 倍。</summary>
        internal static float DomainRadiusScale(int pTier)
        {
            float extra = (pTier - MinRealmTier) * RadiusPerTier;
            return Mathf.Clamp(1f + Mathf.Max(0f, extra), 1f, MaxRadiusScale);
        }

        /// <summary>本次场域是否开成"领域"：境界达标，且该单位此刻没有正在维持的域。</summary>
        internal static bool IsDomainCast(AbilityCastContext pCtx)
        {
            if (pCtx == null || pCtx.Entry == null) return false;
            Actor caster = pCtx.Caster;
            if (!HasDomain(caster)) return false;
            return !HasActiveDomain(caster);
        }

        /// <summary>该单位是否已有一片属于自己的域在场（同时只维持一个）。</summary>
        internal static bool HasActiveDomain(Actor pCaster)
        {
            if (pCaster == null) return false;
            IReadOnlyList<AbilityField> fields = AbilitySystemManager.FieldsView;
            for (int i = 0; i < fields.Count; i++)
            {
                AbilityField field = fields[i];
                if (field == null || !field.DomainVisual || field.Ctx == null) continue;
                if (ReferenceEquals(field.Ctx.Caster, pCaster)) return true;
            }
            return false;
        }
    }
}
