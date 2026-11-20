// ============================================================
// 三段进阶状态（v0.54.0）
// 口径统一：段位与段名一律以「当前持有的图鉴条目」为锚点，
// 不再回溯觉醒初始超能——否则进化换条目后，单位窗/战斗/特效会显示上一代超能的段名，
// 与技能树/图鉴里的当前条目对不上（视觉跳级）。
// 段位 = 当前条目内已满足门槛（境界/觉醒年数）的最高段，1~3。
// 进化换条目后段位按新条目重算（从该条目一段起），名字随条目一起换代。
// 只读派生，不新增存档字段。
// ============================================================

namespace Code.Realm.AbilityCodex
{
    public static class AbilityCodexStages
    {
        /// <summary>觉醒初始超能 Id（历史锚点，仅存档兼容/追溯用；不再参与段位与段名）。</summary>
        public static string BaseId(Actor pActor)
        {
            AbilityCodexEntry entry = AbilityCodexIdentity.Get(pActor);
            if (entry == null) return null;
            string baseId = AbilityCodexIdentity.GetBaseId(pActor);
            return string.IsNullOrEmpty(baseId) ? entry.Id : baseId;
        }

        /// <summary>当前持有条目的三段技能组；无超能或数据缺失返回 null。</summary>
        public static CodexSkillSet SetOf(Actor pActor)
        {
            AbilityCodexEntry entry = AbilityCodexIdentity.Get(pActor);
            return entry == null ? null : AbilityCodexSkills.Of(entry.Id);
        }

        /// <summary>
        /// 当前段位 1~3：取当前条目内「境界 ≥ RealmMin 且 觉醒年数 ≥ YearsMin」的最高段。
        /// 门槛在数据里严格递增，遇到不满足即停，避免三段门槛低于二段时跳段。
        /// </summary>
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
