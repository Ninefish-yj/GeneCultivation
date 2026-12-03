
namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 单个技巧槽：承载一个使用方式及其 3 个境界阶段技能（元素可 null）。
    /// 槽位直接持有 <see cref="CodexSkill"/> 记录，不跨层引用。
    /// </summary>
    public sealed class CodexTechniqueSlot
    {
        public readonly TechniqueId Technique;
        public readonly string Name;
        public readonly CodexSkill[] Skills;

        public CodexTechniqueSlot(TechniqueId pTechnique, string pName,
            CodexSkill pS1, CodexSkill pS2, CodexSkill pS3)
        {
            Technique = pTechnique;
            Name = pName;
            Skills = new[] { pS1, pS2, pS3 };
        }

        /// <summary>槽内是否存在任一非空阶段技能；全空槽不参与亲和绑定，运行时 <see cref="SkillAt"/> 仍空安全回落 null。</summary>
        public bool HasAnySkill
        {
            get
            {
                if (Skills == null) return false;
                for (int i = 0; i < Skills.Length; i++)
                    if (Skills[i] != null) return true;
                return false;
            }
        }

        /// <summary>
        /// 按阶段下标（0/1/2）取技能。空槽/空技能/越界一律返回 null；
        /// 技巧层不做首尾越界钳制，空值不跨技巧顶替。
        /// </summary>
        public CodexSkill SkillAt(int pStageIndex)
        {
            if (Skills == null) return null;
            if (pStageIndex < 0 || pStageIndex >= Skills.Length) return null;
            return Skills[pStageIndex];
        }
    }

    /// <summary>
    /// 一个超能（条目）开放的技巧子集。槽位按 <see cref="TechniqueId"/> 枚举序下标存放，
    /// <see cref="TechniqueId.None"/> 位不用。
    /// </summary>
    public sealed class CodexTechniqueSet
    {
        public readonly string EntryId;
        public readonly CodexTechniqueSlot[] Slots;

        public CodexTechniqueSet(string pEntryId, CodexTechniqueSlot[] pSlots)
        {
            EntryId = pEntryId;
            Slots = pSlots ?? System.Array.Empty<CodexTechniqueSlot>();
        }

        /// <summary>按技巧枚举序落位各槽，便于数据文件以参数表形式书写。</summary>
        public static CodexTechniqueSet Of(string pEntryId, params CodexTechniqueSlot[] pSlots)
        {
            var slots = new CodexTechniqueSlot[TechniqueCount];
            if (pSlots != null)
            {
                for (int i = 0; i < pSlots.Length; i++)
                {
                    CodexTechniqueSlot slot = pSlots[i];
                    if (slot == null || slot.Technique == TechniqueId.None) continue;
                    int idx = (int)slot.Technique;
                    if (idx >= 1 && idx < slots.Length) slots[idx] = slot;
                }
            }
            return new CodexTechniqueSet(pEntryId, slots);
        }

        public CodexTechniqueSlot SlotAt(TechniqueId pTechnique)
        {
            if (pTechnique == TechniqueId.None || Slots == null) return null;
            int i = (int)pTechnique;
            return i >= 1 && i < Slots.Length ? Slots[i] : null;
        }

        private static int TechniqueCount
        {
            get { return System.Enum.GetValues(typeof(TechniqueId)).Length; }
        }
    }

    /// <summary>
    /// 技巧归属的纯逻辑规则：在开放子集内按打分取最高；平分按枚举序确定性落定，避免同一单位重算漂移。
    /// 打分信号由运行时亲和层提供，本类只负责确定性选择，不接触 Actor / 存档。
    /// </summary>
    internal static class TechniqueAffinityRules
    {
        public static TechniqueId Pick(System.Collections.Generic.IReadOnlyList<System.Collections.Generic.KeyValuePair<TechniqueId, float>> pScored)
        {
            TechniqueId best = TechniqueId.None;
            float bestScore = float.NegativeInfinity;
            if (pScored == null) return best;

            for (int i = 0; i < pScored.Count; i++)
            {
                TechniqueId id = pScored[i].Key;
                if (id == TechniqueId.None) continue;
                float score = pScored[i].Value;
                // 打分更高则替换；平分按枚举序（ordinal 更小）确定性落定，与入参顺序无关。
                if (score > bestScore || (score == bestScore && (int)id < (int)best))
                {
                    best = id;
                    bestScore = score;
                }
            }
            return best;
        }
    }
}
