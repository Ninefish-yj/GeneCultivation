using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Combat.Fx;
using Code.Combat.Fx.PixelFx;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 终极技三段演出导演（存档 §2.5）：持有在跑序列，按相位轨把现役已注册像素特效交给 <see cref="PxStage"/> 起层。
    /// 不新造外部美术、不搬旧帧书；不做全局压暗 / 闪白频闪（遵守现役特效验收禁令）。
    /// 帧推进由 <see cref="CombatFxFramePatch"/> 既有帧拍驱动，不另起轮询。
    /// </summary>
    public static class UltimateDirector
    {
        /// <summary>同时在跑的终极技序列上限（保守取值，避免大混战挤占像素层预算）。</summary>
        private const int MaxConcurrent = 4;

        private static readonly List<UltimateSequence> _sequences = new List<UltimateSequence>(8);
        private static readonly List<UltimateSequence> _removeBuf = new List<UltimateSequence>(8);

        public static int LiveCount { get { return _sequences.Count; } }

        /// <summary>
        /// 起一条终极技演出。返回 false 表示招式无编排 / 序列已满，调用方不补旧图元演出。
        /// </summary>
        public static bool Play(Actor pActor, Vector2 pPoint, Color pColor, int pTier, string pMoveId)
        {
            UltimateTrackSpec[] tracks = UltimateChoreography.TracksOf(pMoveId);
            if (tracks == null || tracks.Length == 0) return false;
            if (_sequences.Count >= MaxConcurrent) return false;

            var seq = new UltimateSequence(pActor, pPoint, pColor, pTier, tracks);
            seq.OnEnter = EnterTrack;
            _sequences.Add(seq);
            seq.Start();
            return true;
        }

        /// <summary>帧推进：由战斗帧拍调用；结束序列摘除。</summary>
        public static void Tick(float pDt)
        {
            if (_sequences.Count == 0) return;
            if (pDt <= 0f) return;

            _removeBuf.Clear();
            for (int i = 0; i < _sequences.Count; i++)
            {
                UltimateSequence seq = _sequences[i];
                if (seq == null) { _removeBuf.Add(seq); continue; }
                if (!seq.Advance(pDt)) _removeBuf.Add(seq);
            }
            for (int i = 0; i < _removeBuf.Count; i++) _sequences.Remove(_removeBuf[i]);
        }

        /// <summary>世界切换 / 清场时摘除全部序列。</summary>
        public static void Clear()
        {
            _sequences.Clear();
            _removeBuf.Clear();
        }

        private static void EnterTrack(UltimateSequence pSeq, UltimateTrackSpec pTrack)
        {
            Vector2 anchor = AnchorOf(pSeq, pTrack.Anchor);
            PxRenderLayer layer = pTrack.Anchor == UltimateAnchor.Ground
                ? PxRenderLayer.UnitGround
                : PxRenderLayer.Main;
            Actor follow = pTrack.Anchor == UltimateAnchor.Self || pTrack.Anchor == UltimateAnchor.Hand
                ? pSeq.AnchorActor
                : null;

            Vector2 pos = anchor;
            if (pTrack.Anchor == UltimateAnchor.Hand && pSeq.AnchorActor != null)
                pos = anchor + new Vector2(0.15f, 0.35f);

            try
            {
                PxStage.Play(pTrack.FxId, pos, pTrack.Scale, 0f, pTrack.Alpha, 0f, 0f,
                    layer, pTrack.Anchor != UltimateAnchor.Hand, true, follow);
            }
            catch (Exception ex) { Code.Core.Safe.Report("UltimateDirector", ex); }
        }

        private static Vector2 AnchorOf(UltimateSequence pSeq, UltimateAnchor pAnchor)
        {
            Vector2 basePos = pSeq.AnchorPos();
            switch (pAnchor)
            {
                case UltimateAnchor.Self:
                case UltimateAnchor.Hand:
                    return pSeq.AnchorActor != null
                        ? FxAnchors.Of(pSeq.AnchorActor, basePos)
                        : basePos;
                case UltimateAnchor.Ground:
                    return basePos;
                default:
                    return basePos;
            }
        }
    }
}
