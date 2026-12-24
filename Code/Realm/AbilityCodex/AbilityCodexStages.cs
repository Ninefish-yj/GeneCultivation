
namespace Code.Realm.AbilityCodex
{
    public static class AbilityCodexStages
    {
        public static string BaseId(Actor pActor)
        {
            AbilityCodexEntry entry = AbilityCodexIdentity.Get(pActor);
            if (entry == null) return null;
            string baseId = AbilityCodexIdentity.GetBaseId(pActor);
            return string.IsNullOrEmpty(baseId) ? entry.Id : baseId;
        }

        public static CodexSkillSet SetOf(Actor pActor)
        {
            AbilityCodexEntry entry = AbilityCodexIdentity.Get(pActor);
            return entry == null ? null : AbilityCodexSkills.Of(entry.Id);
        }

        public static int StageOf(Actor pActor)
        {
            CodexSkillSet set = SetOf(pActor);
            if (set == null) return 1;

            int tier = Code.Data.CultivationData.GetRealmTier(pActor);
            int years = YearsSinceAwaken(pActor);
            int best = 1;
            for (int order = 2; order <= set.Stages.Length; order++)
            {
                CodexSkillStage stage = set.StageAt(order);
                if (tier < stage.RealmMin) break;
                if (years >= 0 && years < stage.YearsMin) break;
                best = order;
            }
            return best;
        }

        private static int YearsSinceAwaken(Actor pActor)
        {
            if (World.world == null || World.world.map_stats == null) return -1;
            return World.world.map_stats.year - AbilityCodexIdentity.GetAwakenYear(pActor);
        }

        public static CodexSkillStage Current(Actor pActor)
        {
            CodexSkillSet set = SetOf(pActor);
            return set == null ? null : set.StageAt(StageOf(pActor));
        }

        public static string NameOf(Actor pActor)
        {
            return NameOf(pActor, StageOf(pActor));
        }

        public static string NameOf(Actor pActor, int pOrder)
        {
            AbilityCodexEntry entry = AbilityCodexIdentity.Get(pActor);
            if (Code.UI.UILocalization.IsEnglishUI && entry != null && !string.IsNullOrEmpty(entry.NameEn))
                return entry.NameEn;
            CodexSkillSet set = SetOf(pActor);
            if (set != null) return set.StageAt(pOrder).Name;
            return entry != null ? entry.Name : string.Empty;
        }
    }
}
