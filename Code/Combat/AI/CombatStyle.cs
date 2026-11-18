// ============================================================
// 超能战斗风格判定：按图鉴条目的效果类型、演出形态与半径判定站位。
//   控制/削弱/持续伤害 = 中距游走
//   投射/光束/链式/波/场/召唤 = 远程拉开
//   斩击/附着/爆发/增益 = 近战压制（大半径爆发视为远程）
// 供 CombatMoveDirector 与 CombatStanceAI 共用。
// ============================================================
using System;
using Code.Realm.AbilityCodex;

namespace Code.Combat.AI
{
    public enum CombatStance
    {
        Ranged,   // 投射：保持 3~5 格距离
        Melee,    // 近战：贴脸 0~1.5 格
        Control   // 控制：中距游走 2.5~4 格
    }

    public static class CombatStyle
    {
        /// <summary>该图鉴超能的战斗站位风格。</summary>
        public static CombatStance StanceOf(AbilityCodexEntry entry)
        {
            if (entry == null) return CombatStance.Melee;

            switch (entry.EffectKind)
            {
                case AbilityEffectKind.Control:
                case AbilityEffectKind.Debuff:
                case AbilityEffectKind.Dot:
                    if (entry.Radius >= 2.5f
                        || entry.Pattern == AbilityFxPattern.Field
                        || entry.Pattern == AbilityFxPattern.Wave)
                        return CombatStance.Control;
                    return CombatStance.Melee;
            }

            switch (entry.Pattern)
            {
                case AbilityFxPattern.Projectile:
                case AbilityFxPattern.Beam:
                case AbilityFxPattern.Chain:
                case AbilityFxPattern.Wave:
                case AbilityFxPattern.Field:
                case AbilityFxPattern.Summon:
                    return CombatStance.Ranged;
                case AbilityFxPattern.Buff:
                case AbilityFxPattern.Slash:
                case AbilityFxPattern.Attach:
                case AbilityFxPattern.Burst:
                    return entry.Radius >= 4f ? CombatStance.Ranged : CombatStance.Melee;
                default:
                    return CombatStance.Melee;
            }
        }

        /// <summary>该单位当前绑定的超能是否投射/远程。</summary>
        public static bool IsRanged(Actor by)
        {
            try
            {
                return StanceOf(AbilityCodexBinding.ForActor(by)) == CombatStance.Ranged;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>理想战斗距离（世界单位）：投射 4、控制 3、近战 0.6。</summary>
        public static float IdealDistance(CombatStance stance)
        {
            switch (stance)
            {
                case CombatStance.Ranged: return 4f;
                case CombatStance.Control: return 3f;
                default: return 0.6f;
            }
        }
    }
}
