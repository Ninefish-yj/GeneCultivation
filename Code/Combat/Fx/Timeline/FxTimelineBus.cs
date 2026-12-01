using System;
using System.Collections.Generic;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 编排轴相位事件静态分发器：发布方按相位广播不可变快照，订阅方按相位分桶消费。
    /// 只做事件广播，不反向接管任何既有 cinema/条目选型逻辑；不持有运行期特效状态。
    /// </summary>
    internal static class FxTimelineBus
    {
        private static readonly List<Action<FxTimelineEvent>>[] _buckets;

        static FxTimelineBus()
        {
            int count = Enum.GetValues(typeof(FxTimelinePhase)).Length;
            _buckets = new List<Action<FxTimelineEvent>>[count];
            for (int i = 0; i < count; i++)
                _buckets[i] = new List<Action<FxTimelineEvent>>(2);
        }

        /// <summary>按相位订阅回调；同一回调重复注册仅保留一份。</summary>
        public static void Subscribe(FxTimelinePhase phase, Action<FxTimelineEvent> handler)
        {
            if (handler == null) return;
            List<Action<FxTimelineEvent>> bucket = _buckets[(int)phase];
            if (!bucket.Contains(handler)) bucket.Add(handler);
        }

        /// <summary>取消相位订阅；未注册时 no-op。</summary>
        public static void Unsubscribe(FxTimelinePhase phase, Action<FxTimelineEvent> handler)
        {
            if (handler == null) return;
            _buckets[(int)phase].Remove(handler);
        }

        /// <summary>
        /// 同步遍历该相位全部订阅方。逐订阅方 try/catch：单个订阅方异常走
        /// DSDebug.Verbose 并继续后续订阅方（对齐既有闭包错误隔离口径）；
        /// 无订阅方时 no-op。
        /// </summary>
        public static void Publish(FxTimelinePhase phase, in FxTimelineEvent evt)
        {
            List<Action<FxTimelineEvent>> bucket = _buckets[(int)phase];
            if (bucket.Count == 0) return;
            for (int i = 0; i < bucket.Count; i++)
            {
                Action<FxTimelineEvent> handler = bucket[i];
                if (handler == null) continue;
                try { handler(evt); }
                catch (Exception e)
                {
                    Code.Core.DSDebug.Verbose("[FxTimelineBus] " + phase + " " + e.Message);
                }
            }
        }

        // 订阅桶只持有静态委托引用，不存世界绑定的 Actor/粒子句柄，故世界换绑 ClearAll 无需清桶：
        // 内置订阅方在静态构造中注册一次，静态构造不会随世界换绑重跑，清桶会导致其永久丢失。
        // 后续若引入世界绑定的瞬态订阅方，须在世界离开时按 Unsubscribe 逐个退订，不要整桶 Clear。
    }
}
