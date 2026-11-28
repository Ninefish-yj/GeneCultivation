// ============================================================
// 文件: Code/Combat/Fx/Choreography/UltimateDirector.cs
// 归属: CombatFx（大招相位时间轴）
// 职责: 大招时间轴的注册表与运行时调度——播放序列、每帧推进状态机、
//       并发上限收敛、换世界清理。序列具体演出由各 PhaseTrack 回调挂载。
// 挂载: 由 CombatFxDirector.Tick() 每帧调用 Tick()；ClearAll() 调用 Clear()。
// ============================================================
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>大招相位时间轴管理器。</summary>
    public static class UltimateDirector
    {
        private const int MaxConcurrent = 4;
        private static readonly List<UltimateSequence> _sequences = new List<UltimateSequence>(8);
        private static readonly List<UltimateSequence> _removeBuf = new List<UltimateSequence>(8);

        /// <summary>当前在播大招时间轴数量（调试面板只读监控）。</summary>
        public static int LiveCount => _sequences.Count;

        /// <summary>播放一条大招时间轴。超出并发上限时丢弃。</summary>
        public static void Play(Actor actor, Vector2 point, Color color, int tier, PhaseTrack[] tracks)
        {
            if (tracks == null || tracks.Length == 0) return;
            if (_sequences.Count >= MaxConcurrent) return;

            var seq = new UltimateSequence(actor, point, color, tier, tracks);
            _sequences.Add(seq);
            seq.Start();
        }

        /// <summary>每帧驱动（CombatFxDirector.Tick 调用）。</summary>
        public static void Tick()
        {
            if (_sequences.Count == 0) return;
            float dt = Time.unscaledDeltaTime;

            _removeBuf.Clear();
            for (int i = 0; i < _sequences.Count; i++)
            {
                if (!_sequences[i].Update(dt)) _removeBuf.Add(_sequences[i]);
            }
            for (int i = 0; i < _removeBuf.Count; i++) _sequences.Remove(_removeBuf[i]);
        }

        /// <summary>换世界 / 存档切换清空。</summary>
        public static void Clear()
        {
            _sequences.Clear();
            _removeBuf.Clear();
        }
    }
}
