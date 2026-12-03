
using System.Collections.Generic;
using Code.Data;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 技巧归属绑定：觉醒/进化/神造定条目后，在该条目开放技巧子集内按亲和打分落定 1 个技巧。
    /// 打分复用既有超能亲和信号（稀有度 × 元素解锁 × 系列档位），不引入新随机源；
    /// 平分按枚举序确定性落定；子集为空则清技巧 key（回落未绑定）。
    /// </summary>
    public static class AbilityCodexTechniqueAffinity
    {
        public static void BindForActor(Actor pActor, AbilityCodexEntry pEntry)
        {
            if (pActor == null || pEntry == null) return;

            CodexTechniqueSet set = AbilityCodexTechniques.Of(pEntry);
            if (set == null || set.Slots == null || set.Slots.Length == 0)
            {
                AbilityCodexIdentity.SetTechnique(pActor, TechniqueId.None);
                return;
            }

            int realmTier = CultivationData.GetRealmTier(pActor);
            var scored = new List<KeyValuePair<TechniqueId, float>>(8);
            for (int i = 1; i < set.Slots.Length; i++)
            {
                CodexTechniqueSlot slot = set.Slots[i];
                // 全空槽（三阶段技能均未填）永不落定：绑定后 SkillAt 必回落 null，等价未绑定，
                // 不如直接跳过，把亲和名额让给子集内已填技能的槽位。
                if (slot == null || slot.Technique == TechniqueId.None || !slot.HasAnySkill) continue;
                scored.Add(new KeyValuePair<TechniqueId, float>(
                    slot.Technique, AbilityCodexAffinity.WeightOf(pActor, pEntry, realmTier)));
            }

            TechniqueId picked = TechniqueAffinityRules.Pick(scored);
            AbilityCodexIdentity.SetTechnique(pActor, picked);
        }
    }
}
