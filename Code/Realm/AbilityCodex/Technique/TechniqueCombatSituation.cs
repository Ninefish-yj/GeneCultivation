using System;
using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 技巧在战斗情境下的意图分类：决定它在当前战局里优先扮演什么角色。
    /// 由 <see cref="TechniqueCombatSituationRules.IntentOf"/> 依据行内已有字段推导，不新增数据列。
    /// </summary>
    public enum TechniqueIntent
    {
        /// <summary>普通单点打击（低 Power / 小半径伤害）。</summary>
        Strike = 0,
        /// <summary>爆发打击（高 Power 或大半径伤害）。</summary>
        Burst = 1,
        /// <summary>控制 / 削弱 / 持续伤害。</summary>
        Control = 2,
        /// <summary>恢复生命（治疗）。</summary>
        Sustain = 3,
        /// <summary>防护 / 增益（护盾、buff、自身向 Utility）。</summary>
        Guard = 4,
        /// <summary>身法位移。</summary>
        Mobility = 5,
        /// <summary>召唤协战 / 地形留场。</summary>
        Support = 6
    }

    /// <summary>
    /// 一次战斗决策时的情境快照（纯数值 + 标志，不引用 Unity / Actor）。
    /// 供情境选招打分使用；字段全为值类型，可在无头单测里直接构造。
    /// </summary>
    public struct TechniqueCombatSituation
    {
        /// <summary>施法者当前境界（1~13）。</summary>
        public int SelfTier;
        /// <summary>施法者当前气血比例（0~1）。</summary>
        public float SelfHpRatio;
        /// <summary>目标敌人当前气血比例（0~1）。</summary>
        public float EnemyHpRatio;
        /// <summary>目标敌人距离（格）。</summary>
        public float EnemyDistance;
        /// <summary>目标敌人是否处于眩晕 / 失能状态。</summary>
        public bool EnemyStunned;
        /// <summary>近身可波及的敌人数量（群伤加成参考）。</summary>
        public int NearbyEnemies;
        /// <summary>上一条已释放技巧 id；无则为 null。</summary>
        public string LastCastId;
        /// <summary>上一条技巧连续重复释放次数（不含本次）。</summary>
        public int ConsecutiveRepeats;
    }

    /// <summary>
    /// 情境选招纯规则：把名册行按战局意图分类、打分并在合格候选里择优。
    /// 与 <see cref="TechniqueCombatRule"/> 同一资格口径（<see cref="TechniqueCombatRule.IsCombatCandidate"/>
    /// + <see cref="TechniqueCombatRule.CanCast"/>），但不修改其行为与签名。
    /// 纯逻辑：只依赖 System / System.Collections.Generic 与本行表类型，不碰 UnityEngine、不碰 Actor。
    /// </summary>
    public static class TechniqueCombatSituationRules
    {
        /// <summary>同分判定容差：得分差小于该值视为平手。</summary>
        public const float ScoreTieEpsilon = 1e-4f;

        /// <summary>
        /// 推导一条技巧的战斗意图（只看行内已有字段，不新增数据列）。
        /// 判定顺序（前者命中即返回）：
        /// <list type="number">
        /// <item><see cref="AbilityEffectKind.Heal"/> → <see cref="TechniqueIntent.Sustain"/>；</item>
        /// <item><see cref="AbilityEffectKind.Shield"/> / <see cref="AbilityEffectKind.Buff"/>，
        /// 或 <see cref="AbilityEffectKind.Utility"/> 且 Pattern 为 Buff / Field → <see cref="TechniqueIntent.Guard"/>；</item>
        /// <item><see cref="AbilityEffectKind.Control"/> / <see cref="AbilityEffectKind.Debuff"/> / <see cref="AbilityEffectKind.Dot"/> → <see cref="TechniqueIntent.Control"/>；</item>
        /// <item><see cref="TechniqueId.Mobility"/> → <see cref="TechniqueIntent.Mobility"/>；</item>
        /// <item><see cref="AbilityEffectKind.Summon"/> / <see cref="AbilityEffectKind.Terrain"/> → <see cref="TechniqueIntent.Support"/>；</item>
        /// <item>其余（Damage / Move / Utility）：Power ≥ 1.25 或 Radius ≥ 2.5 → <see cref="TechniqueIntent.Burst"/>；否则 <see cref="TechniqueIntent.Strike"/>。</item>
        /// </list>
        /// 领域行也照常推导，不抛异常。
        /// </summary>
        public static TechniqueIntent IntentOf(TechniqueRow pRow)
        {
            AbilityEffectKind eff = pRow.EffectKind;
            if (eff == AbilityEffectKind.Heal) return TechniqueIntent.Sustain;

            if (eff == AbilityEffectKind.Shield
                || eff == AbilityEffectKind.Buff
                || (eff == AbilityEffectKind.Utility
                    && (pRow.Pattern == AbilityFxPattern.Buff || pRow.Pattern == AbilityFxPattern.Field)))
            {
                return TechniqueIntent.Guard;
            }

            if (eff == AbilityEffectKind.Control || eff == AbilityEffectKind.Debuff || eff == AbilityEffectKind.Dot)
                return TechniqueIntent.Control;

            if (pRow.Kind == TechniqueId.Mobility) return TechniqueIntent.Mobility;

            if (eff == AbilityEffectKind.Summon || eff == AbilityEffectKind.Terrain)
                return TechniqueIntent.Support;

            // 其余（Damage / Move / Utility）：高 Power 或大半径算爆发，否则算单点打击。
            if (pRow.Power >= 1.25f || pRow.Radius >= 2.5f) return TechniqueIntent.Burst;
            return TechniqueIntent.Strike;
        }

        /// <summary>
        /// 按当前情境给一条技巧打分（范围约 0.05~6；合格候选最小值不为 0，便于调试）。
        /// 非战斗候选（领域技 / id 为空）直接返回 0。
        /// <para>
        /// 基础权重表（意图 × 情境）：
        /// <list type="bullet">
        /// <item>Sustain：自身气血 &lt; 0.4 → 4.0；&lt; 0.75 → 2.2；否则 0.05（满血不浪费治疗）。</item>
        /// <item>Guard：自身气血 &lt; 0.5 → 2.4；&lt; 0.75 → 1.6；否则 0.4。</item>
        /// <item>Mobility：敌距 &gt; 5 → 2.0；否则 0.8。</item>
        /// <item>Control：敌眩晕 → 0.6；敌人气血 &gt; 0.5 → 1.8；否则 1.0。</item>
        /// <item>Burst：敌人气血 &lt; 0.35 → 3.0；敌眩晕 → 2.2；否则 1.2。</item>
        /// <item>Strike：1.2。</item>
        /// <item>Support：0.9。</item>
        /// </list>
        /// 乘区（在基础权重之上累乘）：
        /// <list type="bullet">
        /// <item>射程适配（非自身向）：敌距 ≤ 射程 → ×1.15；&gt; 射程 → ×0.15；自身向技巧不做射程乘区。</item>
        /// <item>终结加成：敌人气血 &lt; 0.25 且意图为 Burst / Strike → ×1.6。</item>
        /// <item>破绽加成：敌眩晕且意图为 Burst → ×1.5。</item>
        /// <item>群伤加成：Radius ≥ 2.5 且近身敌人 ≥ 2 → ×1.3。</item>
        /// <item>重复惩罚：与 <see cref="TechniqueCombatSituation.LastCastId"/> 同招：连续重复 ≥ 2 → ×0.15；否则 ×0.55。</item>
        /// </list>
        /// 末了加确定性扰动：<c>(Id 稳定字符哈希 &amp; 7) × 0.01</c>，用于打破平手；本方法不读 rotation，平手轮转由 <see cref="SelectBestIndex"/> 处理。
        /// </para>
        /// </summary>
        public static float Score(TechniqueRow pRow, TechniqueCombatSituation pSit)
        {
            if (!TechniqueCombatRule.IsCombatCandidate(pRow) || string.IsNullOrEmpty(pRow.Id)) return 0f;

            TechniqueIntent intent = IntentOf(pRow);
            float weight = BaseWeight(intent, pSit);

            // 射程适配：自身向技巧不检查距离。
            if (!TechniqueCombatRule.IsSelfCentered(pRow))
            {
                float range = TechniqueCombatRule.RangeTiles(pRow);
                weight *= pSit.EnemyDistance <= range ? 1.15f : 0.15f;
            }

            // 终结加成：低血敌人补刀（Burst / Strike）。
            if (pSit.EnemyHpRatio < 0.25f && (intent == TechniqueIntent.Burst || intent == TechniqueIntent.Strike))
                weight *= 1.6f;

            // 破绽加成：眩晕敌人吃爆发。
            if (pSit.EnemyStunned && intent == TechniqueIntent.Burst)
                weight *= 1.5f;

            // 群伤加成：大半径且身边敌人扎堆。
            if (pRow.Radius >= 2.5f && pSit.NearbyEnemies >= 2)
                weight *= 1.3f;

            // 重复惩罚：同招连放降权。
            if (pRow.Id == pSit.LastCastId)
                weight *= pSit.ConsecutiveRepeats >= 2 ? 0.15f : 0.55f;

            // 确定性扰动：同一 Id 恒定，不读 rotation。
            weight += (IdHash(pRow.Id) & 7) * 0.01f;
            return weight;
        }

        /// <summary>
        /// 在合格候选（与 <see cref="TechniqueCombatRule.SelectIndex"/> 同一资格口径）中按 <see cref="Score"/> 择优；
        /// 同分（差值 &lt; <see cref="ScoreTieEpsilon"/>）按 <paramref name="pRotation"/> 轮转顺序稳定打破平手。
        /// 无合格候选、列表为空或 null 返回 -1；同输入必同输出。
        /// </summary>
        /// <param name="pRows">候选技巧行。</param>
        /// <param name="pSit">当前情境。</param>
        /// <param name="pCooldownReady">冷却是否已好；null 视为满足。</param>
        /// <param name="pCostOk">气血代价是否付得起；null 视为满足。</param>
        /// <param name="pRotation">轮转序号，用于平手打破与候选轮换。</param>
        public static int SelectBestIndex(IReadOnlyList<TechniqueRow> pRows, TechniqueCombatSituation pSit,
            Func<TechniqueRow, bool> pCooldownReady, Func<TechniqueRow, bool> pCostOk, int pRotation)
        {
            if (pRows == null || pRows.Count == 0) return -1;

            var eligible = new List<int>(pRows.Count);
            var scores = new List<float>(pRows.Count);
            for (int i = 0; i < pRows.Count; i++)
            {
                TechniqueRow row = pRows[i];
                if (!TechniqueCombatRule.IsCombatCandidate(row)) continue;
                bool ready = pCooldownReady == null || pCooldownReady(row);
                bool cost = pCostOk == null || pCostOk(row);
                if (!TechniqueCombatRule.CanCast(row, true, pSit.SelfTier, ready, cost, true, pSit.EnemyDistance)) continue;
                eligible.Add(i);
                scores.Add(Score(row, pSit));
            }
            if (eligible.Count == 0) return -1;

            int best = 0;
            for (int i = 1; i < scores.Count; i++)
            {
                if (scores[i] > scores[best] + ScoreTieEpsilon) best = i;
            }

            // 平手集合：与最高分差值在容差内的合格候选。
            float top = scores[best];
            var tied = new List<int>(eligible.Count);
            for (int i = 0; i < eligible.Count; i++)
            {
                if (top - scores[i] < ScoreTieEpsilon) tied.Add(i);
            }
            if (tied.Count == 1) return eligible[tied[0]];

            // 轮转：从 (rotation % 合格数) 起循环扫合格表，第一个平手候选即确定结果。
            int n = eligible.Count;
            int start = ((pRotation % n) + n) % n;
            for (int step = 0; step < n; step++)
            {
                int k = (start + step) % n;
                if (top - scores[k] < ScoreTieEpsilon) return eligible[k];
            }
            return eligible[start];
        }

        /// <summary>按意图取基础权重（纯情境查表，不含乘区与扰动）。</summary>
        private static float BaseWeight(TechniqueIntent pIntent, TechniqueCombatSituation pSit)
        {
            switch (pIntent)
            {
                case TechniqueIntent.Sustain:
                    if (pSit.SelfHpRatio < 0.4f) return 4.0f;
                    if (pSit.SelfHpRatio < 0.75f) return 2.2f;
                    return 0.05f;

                case TechniqueIntent.Guard:
                    if (pSit.SelfHpRatio < 0.5f) return 2.4f;
                    if (pSit.SelfHpRatio < 0.75f) return 1.6f;
                    return 0.4f;

                case TechniqueIntent.Mobility:
                    return pSit.EnemyDistance > 5f ? 2.0f : 0.8f;

                case TechniqueIntent.Control:
                    if (pSit.EnemyStunned) return 0.6f;
                    if (pSit.EnemyHpRatio > 0.5f) return 1.8f;
                    return 1.0f;

                case TechniqueIntent.Burst:
                    if (pSit.EnemyHpRatio < 0.35f) return 3.0f;
                    if (pSit.EnemyStunned) return 2.2f;
                    return 1.2f;

                case TechniqueIntent.Strike:
                    return 1.2f;

                case TechniqueIntent.Support:
                    return 0.9f;

                default:
                    return 1.0f;
            }
        }

        /// <summary>Id 的稳定字符哈希（乘法 31 累加，跨平台确定；与运行时文化环境无关）。</summary>
        private static int IdHash(string pId)
        {
            int h = 0;
            for (int i = 0; i < pId.Length; i++)
            {
                h = unchecked(h * 31 + pId[i]);
            }
            return h;
        }
    }
}
