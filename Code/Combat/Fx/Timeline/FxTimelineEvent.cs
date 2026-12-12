using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 相位事件不可变快照：发布时点把消费所需上下文拷入只读字段，运行期不再回写。
    /// 字段取既有闭包实际用到的最小集；不含音效/截图/慢动作等现成机制之外的负载。
    /// 不适用字段传默认值/null。
    /// </summary>
    internal readonly struct FxTimelineEvent
    {
        /// <summary>出手者/施法锚点 Actor，可为 null。</summary>
        public readonly Actor Caster;

        /// <summary>目标 Actor，可为 null。</summary>
        public readonly Actor Target;

        /// <summary>事件落点（世界坐标）。</summary>
        public readonly Vector2 Point;

        /// <summary>相位染色。</summary>
        public readonly Color Tint;

        /// <summary>条目层放大系数。</summary>
        public readonly float Scale;

        /// <summary>条目层时间倍率。</summary>
        public readonly float Time;

        /// <summary>条目形态。</summary>
        public readonly AbilityFxPattern Pattern;

        /// <summary>条目规格快照。</summary>
        public readonly CodexStageFx StageFx;

        /// <summary>条目/序列段位。</summary>
        public readonly int Tier;

        public FxTimelineEvent(Actor caster, Actor target, Vector2 point, Color tint,
            float scale, float time, AbilityFxPattern pattern, CodexStageFx stageFx,
            int tier)
        {
            Caster = caster;
            Target = target;
            Point = point;
            Tint = tint;
            Scale = scale;
            Time = time;
            Pattern = pattern;
            StageFx = stageFx;
            Tier = tier;
        }
    }
}
