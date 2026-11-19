// ============================================================
// 文件: AbilityCodexEffect.cs
// 职责: 超能施法的兼容门面——具体调度已移交 AbilitySystemManager。
// 说明: 保留旧入口，避免技能栏/AI/存档逻辑改动。
// ============================================================

namespace Code.Realm.AbilityCodex
{
    public static class AbilityCodexEffect
    {
        /// <summary>图鉴技能 Id 前缀：cx_ + sprite_NNN</summary>
        public const string SkillPrefix = "cx_";

        public static bool IsCodexSkill(string pId)
        {
            return !string.IsNullOrEmpty(pId) && pId.StartsWith(SkillPrefix);
        }

        /// <summary>取回技能对应的图鉴条目；非图鉴技能返回 null。</summary>
        public static AbilityCodexEntry EntryOf(ProtoSkill pSkill)
        {
            if (pSkill == null || !IsCodexSkill(pSkill.Id)) return null;
            return pSkill.Entry;
        }

        public static bool Cast(Actor pCaster, ProtoSkill pSkill, out string pReason)
        {
            return AbilitySystemManager.Cast(pCaster, pSkill, null, out pReason);
        }

        /// <summary>释放一条图鉴超能：代价 → 演出 → 子系统结算。</summary>
        public static bool Cast(Actor pCaster, ProtoSkill pSkill, Actor pPreferredTarget, out string pReason)
        {
            return AbilitySystemManager.Cast(pCaster, pSkill, pPreferredTarget, out pReason);
        }
    }
}
