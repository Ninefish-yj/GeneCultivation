using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class AbilityCodexFx
    {
        /// <summary>
        /// 条目层「破空风线」普及：挥砍(Slash)/突进(Projectile)类出手沿施法者→目标方向补一条
        /// 短寿命破空线，只负责破空速度感；月牙弧刃由既有 SpawnSlash/SlashArc 路径负责，
        /// 本方法不叠画斩弧，也不改既有弧面生成。
        /// 其余 Pattern（Field/Attach/Buff/Burst/Beam/Chain/Summon）为原地自面，不挂风线；
        /// Wave 并无专属方向线体，当前仅 sprite_028「焚风」一条样板经 EntryWaveLine 单独接通风线，尚未普及。
        /// 节流(PerfGovernor.FxAllowed)、高倍速跳过(IsHighSpeed)、短方向向量判空、点位判空
        /// 均由 CombatFxDirector.SwooshLine 门面内部完成，这里不重复判定。
        /// pStage/pPlan 本期不参与风线结算，仅保留给后续段位/变体差异化扩展。
        /// </summary>
        internal static void EntrySwoosh(Actor pCaster, Vector2 pPos, AbilityCodexEntry pEntry,
            Actor pTarget, int pStage, CodexVariantPlan pPlan)
        {
            if (pCaster == null || pEntry == null) return;

            AbilityFxPattern pattern = pEntry.Pattern;
            if (pattern != AbilityFxPattern.Slash && pattern != AbilityFxPattern.Projectile) return;

            // 锚点口径与 Play 内 SpawnSlash/SpawnProjectile 一致：from 取施法者锚点，
            // to 取目标锚点；无目标时退回出手落点 pPos。
            Vector2 from = FxAnchors.Of(pCaster, pPos);
            Vector2 to = pTarget != null ? FxAnchors.Of(pTarget, pPos) : pPos;

            // 着色沿用 Play 条目兜底口径：条目 Rgb 优先，缺省回退 AbilityCodexArt.Tint。
            Color tint = pEntry.Rgb != 0u ? RgbColor(pEntry.Rgb) : AbilityCodexArt.Tint(pEntry);

            // 缩放取 Play scale 流水线中的段位分量 TierScale(tier)；刻意不叠 ScaleBoost(1.8)、
            // skillPower，也不乘条目 Radius（该字段是射程半径 1.2–4.5，非图元尺寸）。
            // 封顶 1.15，避免风线被放大到常驻单位变形；门面内部已按 tier 做寿命/厚度分级。
            float pScale = Mathf.Clamp(TierScale(pEntry.Tier), 0.9f, 1.15f);

            CombatFxDirector.SwooshLine(pCaster, from, to, tint, pEntry.Tier, pScale);
        }
    }
}
