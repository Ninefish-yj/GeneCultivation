
namespace Code.Realm.AbilityCodex
{
    public static class AbilityCodexEffect
    {
        public const string SkillPrefix = "cx_";

        public static bool IsCodexSkill(string pId)
        {
            return !string.IsNullOrEmpty(pId) && pId.StartsWith(SkillPrefix);
        }

        public static AbilityCodexEntry EntryOf(ProtoSkill pSkill)
        {
            if (pSkill == null || !IsCodexSkill(pSkill.Id)) return null;
            return pSkill.Entry;
        }

        public static bool Cast(Actor pCaster, ProtoSkill pSkill, out string pReason)
        {
            return AbilitySystemManager.Cast(pCaster, pSkill, null, out pReason);
        }

        public static bool Cast(Actor pCaster, ProtoSkill pSkill, Actor pPreferredTarget, out string pReason)
        {
            return AbilitySystemManager.Cast(pCaster, pSkill, pPreferredTarget, out pReason);
        }
    }
}
