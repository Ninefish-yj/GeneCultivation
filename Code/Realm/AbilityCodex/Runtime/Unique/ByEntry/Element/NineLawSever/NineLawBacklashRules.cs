using System;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 九律「反噬（火·反卷 / 水·倒灌）」纯逻辑规则（不依赖 UnityEngine / Actor，可直接单测）。
    /// 口径出处：
    /// <list type="bullet">
    ///   <item>《火本源论篇章》§四 第二律·薪火 失律：「体温扣空者，火场反卷，先烧自己」；§七 反噬：「火会从最近的可燃物开始收——包括承用者的身体」。</item>
    ///   <item>《水本源论篇章》§四 第二律·汇流 失律：「体温扣空，浅流自收」；§七 反噬（倒灌）：「水会从最近的可含湿之物开始收——包括承用者的身体与寿数」。</item>
    /// </list>
    /// 触发点统一为「失律斩断」：气血 / 体温类代价付不起、<see cref="NineLawSeverRules.RegisterBreak"/> 已登记之后，
    /// 把未结清的账反卷一记到承用者本人。寿数代偿（燎原 / 漫潮失律转向寿数、心火 / 沉渊按年扣、涅槃 / 归墟以寿数为薪）
    /// 原版无剩余年数字段支撑，属硬例外，不在本规则内（见两份《九律途径被动表》§三 缺口）。
    /// </summary>
    public static class NineLawBacklashRules
    {
        /// <summary>反卷 / 倒灌一记的伤害倍率（折 <c>DamageOf</c> 基数）；落在现役九律被动命中带内：起手 0.08、场域每跳 0.06、心火命中 0.12。</summary>
        public const float DamageMul = 0.12f;

        /// <summary>反卷附挂状态时长倍率：1 = 取条目自身标注的状态时长，不另造时长表。</summary>
        public const float StatusDurationMul = 1f;

        /// <summary>
        /// 接入身体反噬的条目：火第二律·薪火（sprite_002）、水第二律·汇流（sprite_138）——以自身为源的跟身场域律。
        /// 燎原 / 漫潮的失律条文是「转向承用者寿数」（寿数代偿，硬例外）；心火 / 沉渊为寿数折算代价；涅槃 / 归墟为寿数设定层免死代价，均不在身体反卷范围。
        /// </summary>
        private static readonly string[] EligibleEntryIds = { "sprite_002", "sprite_138" };

        /// <summary>该条目是否接入反噬自伤（按条目 id 精确匹配）。</summary>
        public static bool IsEligible(string pEntryId)
        {
            if (string.IsNullOrEmpty(pEntryId)) return false;
            for (int i = 0; i < EligibleEntryIds.Length; i++)
            {
                if (string.Equals(EligibleEntryIds[i], pEntryId, StringComparison.Ordinal)) return true;
            }
            return false;
        }

        /// <summary>反噬结算结果（纯数值 DTO）：伤害折 <c>DamageOf</c> 基数；状态取条目自身状态；伤害 ≤0 / 状态为空时对应项不落地。</summary>
        public sealed class Plan
        {
            /// <summary>反卷伤害（绝对值，尚未扣气血下限保护）。</summary>
            public float Damage;

            /// <summary>附挂状态 id（取条目自身 StatusId）；空串表示不挂状态。</summary>
            public string StatusId;

            /// <summary>附挂状态时长（秒）。</summary>
            public float StatusDuration;

            public bool HasDamage { get { return Damage > 0f; } }
            public bool HasStatus { get { return !string.IsNullOrEmpty(StatusId); } }
        }

        /// <summary>按基数与条目状态计算反噬结算计划；纯计算，不触碰 Actor。</summary>
        public static Plan PlanBacklash(float pBaseDamage, string pStatusId, float pStatusDuration)
        {
            var plan = new Plan
            {
                Damage = pBaseDamage * DamageMul,
                StatusId = pStatusId,
                StatusDuration = pStatusDuration * StatusDurationMul,
            };
            return plan;
        }
    }
}
