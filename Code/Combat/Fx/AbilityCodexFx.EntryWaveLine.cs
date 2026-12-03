using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class AbilityCodexFx
    {
        /// <summary>
        /// 样板条目「定向波前风线」（#424）：EntrySwoosh 的通用选型整体排除 Wave（波前扩散属
        /// 原地自面，无专属方向线体需求）；样板期仅对 Element 系 sprite_028「焚风」这一条
        /// 定向朝目标扑出的干风波，按条目 Id 单独接通既有 SwooshLine 门面，沿施法者→目标方向
        /// 补一条短寿命破空线。本方法不改 EntrySwoosh 的 Pattern 通用选型，其余 Wave 条目行为不变。
        /// 节流走 PerfGovernor.FxAllowed；高倍速跳过、方向/点位判空由 SwooshLine 门面内部兜底；
        /// 图元走 CombatFxCore.Spawn 对象池，受 EffectiveMaxLive / BrightnessBudget 预算约束。
        /// pStage/pPlan 本期不参与选型，仅保留段位/变体差异化扩展位。
        /// </summary>
        internal const string DirectedWaveSampleEntryId = "sprite_028";

        internal static void EntryWaveLine(Actor pCaster, Vector2 pPos, AbilityCodexEntry pEntry,
            Actor pTarget, int pStage, CodexVariantPlan pPlan)
        {
            if (pCaster == null || pEntry == null) return;
            if (!Code.Core.PerfGovernor.FxAllowed) return;
            if (!string.Equals(pEntry.Id, DirectedWaveSampleEntryId, System.StringComparison.Ordinal)) return;
            if (pEntry.Pattern != AbilityFxPattern.Wave) return;

            // 锚点/着色/缩放口径与 EntrySwoosh 对齐：from 施法者锚点，to 目标锚点；
            // 着色条目 Rgb 优先，缺省回退 AbilityCodexArt.Tint；缩放只取段位分量 TierScale，
            // 不叠 ScaleBoost/skillPower/Radius，封顶与下限沿用风线既有口径。
            Vector2 from = FxAnchors.Of(pCaster, pPos);
            Vector2 to = pTarget != null ? FxAnchors.Of(pTarget, pPos) : pPos;
            Color tint = pEntry.Rgb != 0u ? RgbColor(pEntry.Rgb) : AbilityCodexArt.Tint(pEntry);
            float pScale = Mathf.Clamp(TierScale(pEntry.Tier), 0.9f, 1.15f);

            CombatFxDirector.SwooshLine(pCaster, from, to, tint, pEntry.Tier, pScale);
        }
    }
}
