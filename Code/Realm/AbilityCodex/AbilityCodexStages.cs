// ============================================================
// 三段进阶状态（v0.50.3）
// 段位 = 1 + 进化次数（夹取 1~3），名称以觉醒初始超能为锚点从多技能表读取。
// 只读派生，不新增存档字段（依赖 ds_codex_base / ds_codex_evolve_count）。
// ============================================================

namespace Code.Realm.AbilityCodex
{
    public static class AbilityCodexStages
    {
        /// <summary>觉醒初始超能 Id；旧存档缺失锚点时回退当前超能。</summary>
        public static string BaseId(Actor pActor)
        {
            AbilityCodexEntry entry = AbilityCodexIdentity.Get(pActor);
            if (entry == null) return null;
            string baseId = AbilityCodexIdentity.GetBaseId(pActor);
            return string.IsNullOrEmpty(baseId) ? entry.Id : baseId;
        }

        /// <summary>该单位的三段技能组；无超能或数据缺失返回 null。</summary>
        public static CodexSkillSet SetOf(Actor pActor)
        {
            string id = BaseId(pActor);
            return string.IsNullOrEmpty(id) ? null : AbilityCodexSkills.Of(id);
        }

        /// <summary>当前段位 1~3：进化次数与设计门槛（境界/觉醒年数）同时满足才进阶。</summary>
        public static int StageOf(Actor pActor)
        {
            int max = 1 + AbilityCodexIdentity.GetEvolveCount(pActor);
            if (max > 3) max = 3;
            if (max < 1) max = 1;

            CodexSkillSet set = SetOf(pActor);
            if (set == null) return max;

            int tier = Code.Data.CultivationData.GetRealmTier(pActor);
            int years = YearsSinceAwaken(pActor);
            for (int order = max; order > 1; order--)
            {
                CodexSkillStage stage = set.StageAt(order);
                if (tier >= stage.RealmMin && (years < 0 || years >= stage.YearsMin)) return order;
            }
            return 1;
        }

        /// <summary>觉醒至今的年份；世界未就绪返回 -1（视为不限制年限）。</summary>
        private static int YearsSinceAwaken(Actor pActor)
        {
            if (World.world == null || World.world.map_stats == null) return -1;
            return World.world.map_stats.year - AbilityCodexIdentity.GetAwakenYear(pActor);
        }

        /// <summary>当前段形态；无数据返回 null。</summary>
        public static CodexSkillStage Current(Actor pActor)
        {
            CodexSkillSet set = SetOf(pActor);
            return set == null ? null : set.StageAt(StageOf(pActor));
        }

        /// <summary>当前应显示的段名；无数据回退图鉴条目本名。</summary>
        public static string NameOf(Actor pActor)
        {
            return NameOf(pActor, StageOf(pActor));
        }

        /// <summary>指定段的名称；无数据回退图鉴条目本名。</summary>
        public static string NameOf(Actor pActor, int pOrder)
        {
            CodexSkillSet set = SetOf(pActor);
            if (set != null) return set.StageAt(pOrder).Name;
            AbilityCodexEntry entry = AbilityCodexIdentity.Get(pActor);
            return entry != null ? entry.Name : string.Empty;
        }
    }
}
