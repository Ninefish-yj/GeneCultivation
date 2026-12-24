using System;
using System.Collections.Generic;
using Code.Realm.AbilityCodex;
using UnityEngine;

// 超能被动显化：途径不出手，世界里最多留一层常驻（或命中一瞬间）。
// 口径按设计决定落表：一条途径最多 1 层、只贴自己单位、永不画地面格、不把隐藏机制亮给对手。
using Code.Combat.Fx.PixelFx;

namespace Code.Combat.Fx
{
    internal static class PxPassiveFx
    {
        /// <summary>常驻层规格：哪条途径、用哪个 loop 特效、缩放/透明度/排序。</summary>
        private sealed class Spec
        {
            internal readonly string Fx;
            internal readonly float Scale;
            internal readonly float Alpha;
            internal readonly float OffsetY;
            internal readonly PxRenderLayer Layer;

            internal Spec(string pFx, float pScale, float pAlpha, float pOffsetY, PxRenderLayer pLayer)
            {
                Fx = pFx; Scale = pScale; Alpha = pAlpha; OffsetY = pOffsetY; Layer = pLayer;
            }
        }

        /// <summary>
        /// 设计已拍板的常驻显形（其余途径一律不显形）：
        /// 003 焚风=热尘 fireflies α0.35；004 熔骨=手部热雾 dissolve-burn α0.5；
        /// 006 心火=心口光核 energy-core；008 余烬不熄=灰壳 divine-shield α0.45（亮度不随折灰次数变）。
        /// 001/007 只在命中瞬间出现，走 OnHit/OnStruck，不常驻。
        /// </summary>
        private static readonly Dictionary<string, Spec> Table =
            new Dictionary<string, Spec>(4, StringComparer.Ordinal)
        {
            { "sprite_003", new Spec("fireflies", 0.35f, 0.35f, 0.15f, PxRenderLayer.Passive) },
            { "sprite_004", new Spec("dissolve-burn", 0.40f, 0.50f, 0.30f, PxRenderLayer.Passive) },
            { "sprite_006", new Spec("energy-core", 0.40f, 0.85f, 0.32f, PxRenderLayer.Passive) },
            { "sprite_008", new Spec("divine-shield", 0.50f, 0.45f, 0.30f, PxRenderLayer.PassiveBack) }
        };

        /// <summary>同时在播的被动常驻层上限（4 条常驻途径 × 少量承用者，给技巧主演出留足舞台）。</summary>
        private const int MaxPassiveLive = 8;

        private static readonly List<Actor> Tracked = new List<Actor>(16);
        private static readonly Dictionary<Actor, float> NextAt = new Dictionary<Actor, float>(16);
        private static MapBox _boundWorld;
        private static int _frame;

        /// <summary>
        /// 登记一个可能常驻显形的承用者。只在它参与战斗（命中/受击/施放技巧）时登记，
        /// 不做全单位轮询——这是「不扩成全单位扫描」的落点。
        /// </summary>
        internal static void Track(Actor pActor)
        {
            if (pActor == null) return;
            for (int i = 0; i < Tracked.Count; i++)
                if (ReferenceEquals(Tracked[i], pActor)) return;
            if (Tracked.Count >= 64) Tracked.RemoveAt(0);
            Tracked.Add(pActor);
        }

        public static void Tick(float pDt)
        {
            MapBox world = World.world;
            if (!ReferenceEquals(world, _boundWorld))
            {
                _boundWorld = world;
                Tracked.Clear();
                NextAt.Clear();
            }
            if (pDt <= 0f || Tracked.Count == 0) return;
            // 常驻层每 3 帧合成一次，且每次只允许铺 1 层。
            if ((++_frame % 3) != 0) return;

            float now = Time.realtimeSinceStartup;
            // 被动常驻层并发封顶：每层一张贴图每帧整张上传，混战里几十个单位同时挂常驻会把手机压垮。
            int passiveLive = 0;
            for (int i = 0; i < Tracked.Count; i++)
            {
                float dueT;
                if (Tracked[i] != null && NextAt.TryGetValue(Tracked[i], out dueT) && dueT > now) passiveLive++;
            }
            for (int i = Tracked.Count - 1; i >= 0; i--)
            {
                Actor actor = Tracked[i];
                if (actor == null || !actor.isAlive())
                {
                    NextAt.Remove(actor);
                    Tracked.RemoveAt(i);
                    continue;
                }
                string entryId = AbilityCodexIdentity.GetId(actor);
                Spec spec;
                if (string.IsNullOrEmpty(entryId) || !Table.TryGetValue(entryId, out spec)) continue;

                float due;
                if (NextAt.TryGetValue(actor, out due) && now < due) continue;
                if (passiveLive >= MaxPassiveLive) { NextAt[actor] = now + 0.3f; continue; }

                Vector2 pos = actor.current_position + new Vector2(0f, spec.OffsetY);
                if (!CombatFxCore.OnScreen(pos, 0.6f)) { NextAt[actor] = now + 0.5f; continue; }

                PxEffectMeta meta = PxEffects.MetaOf(spec.Fx);
                if (meta == null) continue;
                if (PxStage.Play(spec.Fx, pos, spec.Scale, 0f, spec.Alpha, 0f, 0f, spec.Layer))
                {
                    passiveLive++;
                    // 提前 10% 续上，避免首尾空档；同一单位同一时刻只有一层。
                    NextAt[actor] = now + Mathf.Max(0.4f, meta.Duration * 0.9f);
                }
                else { NextAt[actor] = now + 0.5f; }
            }
        }

        /// <summary>命中瞬间：001 引火在命中处重放 burning 作出手反馈（余温标记不显形）；007 焚天短促神光一次。</summary>
        internal static void OnHit(Actor pAttacker, Actor pVictim, string pEntryId)
        {
            if (pVictim == null || !pVictim.isAlive() || World.world == null) return;
            Track(pAttacker);
            Vector2 at = pVictim.current_position + new Vector2(0f, 0.2f);
            if (!CombatFxCore.OnScreen(at, 0.8f)) return;
            if (pEntryId == "sprite_001")
            {
                PxStage.Play("burning", at, 0.55f, 0f, 1f, 0f, 0f, PxRenderLayer.Overlay);
            }
            else if (pEntryId == "sprite_007")
            {
                PxStage.Play("god-rays", at, 1.0f, 0f, 0.20f, 0f, 0.6f, PxRenderLayer.Overlay);
            }
        }

        /// <summary>受击瞬间：007 焚天只在被打的这一刻闪一次神光，不做天幕常驻。</summary>
        internal static void OnStruck(Actor pVictim, string pEntryId)
        {
            if (pVictim == null || !pVictim.isAlive() || World.world == null) return;
            Track(pVictim);
            if (pEntryId != "sprite_007") return;
            Vector2 at = pVictim.current_position + new Vector2(0f, 0.2f);
            if (!CombatFxCore.OnScreen(at, 0.8f)) return;
            PxStage.Play("god-rays", at, 1.0f, 0f, 0.20f, 0f, 0.6f, PxRenderLayer.Overlay);
        }
    }
}
