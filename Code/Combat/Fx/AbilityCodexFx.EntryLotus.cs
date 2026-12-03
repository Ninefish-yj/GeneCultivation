using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class AbilityCodexFx
    {
        /// <summary>
        /// 高阶「步步生莲」落点印记（#418 样板）：仅修炼境界 >= <see cref="HighTierRealm"/> 的单位，
        /// 在施法/命中落点留下一枚淡入淡出的莲环印记。区别于出手残像（EntryTrail）与破空风线
        /// （EntrySwoosh），本层是高阶身份奇观的地面锚点。
        /// 样板期走施法落点版；沿行走路径留痕的移动轨迹版挂账，后续接 AbilityShift 漏斗。
        /// 节流走 PerfGovernor.FxAllowed；图元复用现有程序化环（CompositeShockRings/Shocks/Rings），
        /// 不臆造手绘贴图；高倍速降密度、缩寿命。
        /// pStage/pPlan 本期不参与印记选型，仅保留段位/变体差异化扩展位。
        /// </summary>
        internal const int HighTierRealm = 9;

        internal static void EntryLotusTrail(Actor pCaster, Vector2 pPos, AbilityCodexEntry pEntry,
            Actor pTarget, int pStage, CodexVariantPlan pPlan, bool pHighTier)
        {
            if (!pHighTier || pCaster == null || pEntry == null) return;
            if (!Code.Core.PerfGovernor.FxAllowed) return;

            bool highSpeed = Code.Core.AnnualTickManager.IsHighSpeed;
            if (highSpeed && UnityEngine.Random.value > 0.5f) return;

            Sprite ring = CombatFxArt.DetailedCompositeShockRings;
            if (ring == null && CombatFxArt.Shocks != null && CombatFxArt.Shocks.Length > 1)
                ring = CombatFxArt.Shocks[1];
            if (ring == null && CombatFxArt.Rings != null && CombatFxArt.Rings.Length > 0)
                ring = CombatFxArt.Rings[0];
            if (ring == null) return;

            Color tint = pEntry.Rgb != 0u ? RgbColor(pEntry.Rgb) : AbilityCodexArt.Tint(pEntry);

            int realmTier = 1;
            try { realmTier = Code.Data.CultivationData.GetRealmTier(pCaster); }
            catch (System.Exception) { realmTier = HighTierRealm; }

            float life = (realmTier >= 11 ? 0.90f : 0.70f) * (highSpeed ? 0.6f : 1f);
            float alpha = 0.34f;
            float scale = Mathf.Max(0.6f, TierScale(pEntry.Tier));

            CombatFxParticle p = CombatFxCore.Spawn(ring, pPos, Px, life, FxLayer.Ground, 17);
            if (p == null) return;
            p.Sized(0.30f * scale, 0.78f * scale);
            ApplyFade(p, tint, alpha, 0f);
            p.Spin = 0f;
        }
    }
}
