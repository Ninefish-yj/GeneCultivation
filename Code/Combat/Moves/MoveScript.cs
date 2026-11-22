// ============================================================
// 文件: MoveScript.cs
// 职责: 招式演出节拍表——把「一次性喷完」的特效拆成按时间推进的拍子
//
// 参考:
//   仙道纪元 Code/Choreo/Beat.cs：Beat + Tempo（Wind/Act/Follow/Impact/Recover）
//     + Cue（拍内 0..1 的回调点）；高境界起手更快、命中定格更久。
//   天人武道 MartialFxSlashLease：hitFrameIndex 命中帧回调 + 逐帧缩放曲线
//     + 租约看门狗（超时强杀、世界重置清理）。
//
// 本类只解决"什么时候放"，不放"放什么"——具体图元仍由 CombatFxDirector 负责，
// 保持表现层分层：数据（CombatMove）→ 节拍（本类）→ 图元（Fx*）。
//
// 时间基准：与既有 FX 一致走 unscaledDeltaTime（击停/暂停时演出继续，
//   否则命中定格画面会僵住）；世界销毁时由 CombatFxDirector.ClearAll 统一清空。
// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Moves
{
    /// <summary>节拍类型：决定该拍时长随境界如何缩放。</summary>
    public enum MoveTempo
    {
        /// <summary>原样，不做境界缩放。</summary>
        Free = 0,
        /// <summary>起手/蓄力：境界越高越快（超神不需要慢慢举手）。</summary>
        Wind = 1,
        /// <summary>出招本体：境界越高略快。</summary>
        Act = 2,
        /// <summary>收势与多段之间的停顿：随境界收紧。</summary>
        Follow = 3,
        /// <summary>命中定格：境界越高停得越久（重击的"沉"）。</summary>
        Impact = 4,
        /// <summary>招式结束后的收尾空档：境界越高越干脆。</summary>
        Recover = 5
    }

    /// <summary>一个演出节拍：等待 <see cref="Delay"/> 秒后执行 <see cref="Do"/>，Delay 按 Tempo 缩放。</summary>
    public struct MoveCue
    {
        public float Delay;
        public MoveTempo Tempo;
        public Action Do;

        public MoveCue(float delay, MoveTempo tempo, Action action)
        {
            Delay = Mathf.Max(0f, delay);
            Tempo = tempo;
            Do = action;
        }
    }

    /// <summary>
    /// 每个单位一条演出脚本；新脚本覆盖旧脚本（同一时刻只演一套动作，
    /// 避免连招时两套特效互相抢节拍）。
    /// </summary>
    public static class MoveScript
    {
        private sealed class Track
        {
            public Actor By;
            public MoveCue[] Cues;
            public int Next;
            public float Timer;
            public float Age;
            public int Tier;
        }

        private static readonly Dictionary<Actor, Track> _tracks = new Dictionary<Actor, Track>(32);
        private static readonly List<Actor> _finished = new List<Actor>(8);

        // ------------------------------------------------------ 编排 --

        /// <summary>播放一段节拍脚本。第一个 cue 的 Delay 从"现在"起算。</summary>
        public static void Play(Actor by, int tier, params MoveCue[] cues)
        {
            if (by == null || cues == null || cues.Length == 0) return;
            Track tr;
            if (!_tracks.TryGetValue(by, out tr))
            {
                tr = new Track();
                _tracks[by] = tr;
            }
            tr.By = by;
            tr.Cues = cues;
            tr.Next = 0;
            tr.Age = 0f;
            tr.Tier = Mathf.Clamp(tier, 1, 13);
            tr.Timer = cues[0].Delay * Scale(cues[0].Tempo, tr.Tier);
        }

        /// <summary>
        /// 追加节拍：不打断正在播的脚本（用于主击之后的余波/收势）。
        /// 已有脚本时把剩余拍与追加拍拼成一条，计时不重置。
        /// </summary>
        public static void Append(Actor by, int tier, params MoveCue[] cues)
        {
            if (by == null || cues == null || cues.Length == 0) return;
            Track tr;
            if (!_tracks.TryGetValue(by, out tr) || tr.Next >= tr.Cues.Length)
            {
                Play(by, tier, cues);
                return;
            }
            int remain = tr.Cues.Length - tr.Next;
            MoveCue[] merged = new MoveCue[remain + cues.Length];
            Array.Copy(tr.Cues, tr.Next, merged, 0, remain);
            Array.Copy(cues, 0, merged, remain, cues.Length);
            tr.Cues = merged;
            tr.Next = 0;
        }

        /// <summary>取消某单位的剩余节拍（死亡/被缴械/新招覆盖）。</summary>
        public static void Cancel(Actor by)
        {
            if (by != null) _tracks.Remove(by);
        }

        /// <summary>是否还有未播完的节拍。</summary>
        public static bool IsPlaying(Actor by)
        {
            Track tr;
            return by != null && _tracks.TryGetValue(by, out tr) && tr.Next < tr.Cues.Length;
        }

        // ------------------------------------------------------ 驱动 --

        /// <summary>每帧推进（CombatFxDirector.Tick 调用，与其它演出同一时钟）。</summary>
        public static void Tick(float dt)
        {
            if (_tracks.Count == 0 || dt <= 0f) return;
            _finished.Clear();

            foreach (var kv in _tracks)
            {
                Track tr = kv.Value;
                if (tr.By == null || !tr.By.isAlive())
                {
                    _finished.Add(kv.Key);
                    continue;
                }

                tr.Age += dt;
                tr.Timer -= dt;
                // 一帧内可能连续跨过 0 延迟的拍子（例如同一时刻的多个图元）
                int guard = 0;
                while (tr.Timer <= 0f && tr.Next < tr.Cues.Length && guard++ < 16)
                {
                    MoveCue cue = tr.Cues[tr.Next];
                    tr.Next++;
                    try { if (cue.Do != null) cue.Do(); }
                    catch (Exception e) { Code.Core.DSDebug.Verbose("[MoveScript] cue: " + e.Message); }
                    if (tr.Next >= tr.Cues.Length) break;
                    tr.Timer += tr.Cues[tr.Next].Delay * Scale(tr.Cues[tr.Next].Tempo, tr.Tier);
                }

                if (tr.Next >= tr.Cues.Length && tr.Timer <= 0f)
                    _finished.Add(kv.Key);
            }

            for (int i = 0; i < _finished.Count; i++) _tracks.Remove(_finished[i]);
            _finished.Clear();
        }

        /// <summary>世界销毁/读档：清空全部节拍。</summary>
        public static void ClearAll()
        {
            _tracks.Clear();
            _finished.Clear();
        }

        // ------------------------------------------------------ 节奏换算 --

        /// <summary>
        /// 境界对节拍的缩放（对齐参考模组的 Tempo 语义）：
        /// 低阶慢起手、慢收势；高阶起手极快、命中定格更久——同一套动作读起来"更狠"。
        /// </summary>
        public static float Scale(MoveTempo tempo, int tier)
        {
            if (tempo == MoveTempo.Free) return 1f;
            float k = Mathf.Clamp01((tier - 1) / 12f);
            switch (tempo)
            {
                case MoveTempo.Wind: return Mathf.Lerp(1.10f, 0.62f, k);
                case MoveTempo.Act: return Mathf.Lerp(1.00f, 0.78f, k);
                case MoveTempo.Follow: return Mathf.Lerp(1.00f, 0.82f, k);
                case MoveTempo.Impact: return Mathf.Lerp(1.00f, 1.55f, k);
                case MoveTempo.Recover: return Mathf.Lerp(1.05f, 0.70f, k);
                default: return 1f;
            }
        }

        /// <summary>按招式轻重给"多段追打"的间隔基准（秒，未乘缩放）。</summary>
        public static float BeatGap(MoveWeight weight)
        {
            switch (weight)
            {
                case MoveWeight.Ultimate: return 0.16f;   // 大招两段之间留白，读得清
                case MoveWeight.Heavy: return 0.12f;
                default: return 0.09f;
            }
        }
    }
}
