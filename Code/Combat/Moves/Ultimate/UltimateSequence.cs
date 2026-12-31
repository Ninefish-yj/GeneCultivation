using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 一条终极技演出序列（存档 §2.5）：持锚点单位 / 锚点坐标 / 颜色 / 境界档与相位轨，按轨推进，
    /// <see cref="Done"/> 后由 <see cref="UltimateDirector"/> 摘除。三段相位：起手 / 中段 / 收尾。
    /// 本类只做时间推进与轨道进入通知，不直接起层；起层复用 <c>PxStage</c>。
    /// </summary>
    public sealed class UltimateSequence
    {
        /// <summary>锚点单位（可空；空则固定锚点坐标）。</summary>
        public readonly Actor AnchorActor;

        /// <summary>固定锚点坐标（锚点单位失效时兜底）。</summary>
        public readonly Vector2 AnchorPoint;

        /// <summary>演出基调色（预留；当前三段编排复用现役像素特效，不做全局压暗 / 闪白）。</summary>
        public readonly Color Color;

        /// <summary>施法者境界（1~13）。</summary>
        public readonly int Tier;

        private readonly UltimateTrackSpec[] _tracks;
        private int _cursor;
        private float _phaseAge;
        private bool _done;

        /// <summary>轨道进入回调（导演层注入）：进入某相位时触发。</summary>
        public Action<UltimateSequence, UltimateTrackSpec> OnEnter;

        public UltimateSequence(Actor pActor, Vector2 pPoint, Color pColor, int pTier,
            UltimateTrackSpec[] pTracks)
        {
            AnchorActor = pActor;
            AnchorPoint = pPoint;
            Color = pColor;
            Tier = pTier;
            _tracks = pTracks ?? Array.Empty<UltimateTrackSpec>();
        }

        public bool Done { get { return _done; } }

        /// <summary>当前相位轨；序列结束返回 null。</summary>
        public UltimateTrackSpec CurrentTrack
        {
            get { return _cursor < _tracks.Length ? _tracks[_cursor] : default(UltimateTrackSpec); }
        }

        /// <summary>当前锚点坐标：锚点单位存活时跟随其当前位置，否则用固定坐标。</summary>
        public Vector2 AnchorPos()
        {
            if (AnchorActor != null)
            {
                try { if (AnchorActor.isAlive()) return AnchorActor.current_position; }
                catch (Exception) { /* 落到固定锚点 */ }
            }
            return AnchorPoint;
        }

        /// <summary>序列起始：进入第一条轨。</summary>
        public void Start()
        {
            if (_tracks.Length == 0) { _done = true; return; }
            EnterTrack(_cursor);
        }

        /// <summary>推进一个相位步长；返回 false 表示序列已结束。</summary>
        public bool Advance(float pDt)
        {
            if (_done) return false;
            if (_tracks.Length == 0) { _done = true; return false; }
            if (AnchorActor != null)
            {
                try { if (!AnchorActor.isAlive()) { Finish(); return false; } }
                catch (Exception) { /* 锚点失效仍按固定坐标演完 */ }
            }

            _phaseAge += pDt;
            UltimateTrackSpec track = _tracks[_cursor];
            if (_phaseAge >= track.Duration)
            {
                _cursor++;
                if (_cursor >= _tracks.Length) { Finish(); return false; }
                _phaseAge = 0f;
                EnterTrack(_cursor);
            }
            return true;
        }

        private void EnterTrack(int pIndex)
        {
            _phaseAge = 0f;
            UltimateTrackSpec track = _tracks[pIndex];
            if (OnEnter != null)
            {
                try { OnEnter(this, track); }
                catch (Exception ex) { Code.Core.Safe.Report("UltimateSeq", ex); }
            }
        }

        private void Finish()
        {
            _done = true;
        }
    }
}
