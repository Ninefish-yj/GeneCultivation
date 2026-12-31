using System;
using System.Collections.Generic;
using Code.Realm.AbilityCodex;
using UnityEngine;

// 超能被动显化：途径不出手，世界里最多留一层常驻（或命中/受击一瞬间反馈）。
// 口径（九律被动「三拍演出」）：
//   命中/受击一瞬间按 PxPassiveFxTable 投递 3 层内容（起手：持有者手/脚下 → 落点：按机制半径铺开 → 余韵：留痕）
//   + 1 层律名落印（law-seal：余韵拍在落点脚前地面落 1 枚律名小篆，2 字小档、微上浮渐淡，不铺环不绕圈），
//   每次触发共 4 层，一律不加 highPriority。小篆环属于领域场（PxTechDomainField 外环），不在被动里。
//   常驻一条途径最多 1 层、只贴自己单位、不铺常驻地面格（既有 4 条：003 热尘 / 004 手雾 / 006 光核 / 008 灰壳）。
//   演出规格全部由纯逻辑表 PxPassiveFxTable 给出（可单测），本文件只负责锚点换算、镜像/跟随/按格拟合与常驻预算。
using Code.Combat.Fx.PixelFx;

namespace Code.Combat.Fx
{
    internal static class PxPassiveFx
    {
        /// <summary>同时在播的被动常驻层上限（4 条常驻途径 × 少量承用者，给技巧主演出留足舞台）。</summary>
        private const int MaxPassiveLive = 8;

        /// <summary>躯干锚点（脚上 0.20 格）。</summary>
        private const float BodyLift = 0.20f;
        /// <summary>胸口锚点（脚上 0.40 格）。</summary>
        private const float ChestLift = 0.40f;
        /// <summary>手位锚点：持有者脚 + 朝向 0.35 格 / 上 0.55 格。</summary>
        private const float HandFwd = 0.35f;
        private const float HandUp = 0.55f;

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
                PxPassiveSpec spec;
                if (string.IsNullOrEmpty(entryId) || !PxPassiveFxTable.TryGet(entryId, out spec) || !spec.Live.HasValue) continue;
                PxPassiveFxSpec live = spec.Live.Value;

                float due;
                if (NextAt.TryGetValue(actor, out due) && now < due) continue;
                if (passiveLive >= MaxPassiveLive) { NextAt[actor] = now + 0.3f; continue; }

                Vector2 pos = FootOf(actor) + new Vector2(0f, live.OffsetY);
                if (!CombatFxCore.OnScreen(pos, 0.6f)) { NextAt[actor] = now + 0.5f; continue; }

                PxEffectMeta meta = PxEffects.MetaOf(live.Fx);
                if (meta == null) continue;
                if (PxStage.Play(live.Fx, pos, live.Scale, 0f, live.Alpha, live.T, 0f, live.Layer,
                        null, false, live.Follow ? actor : null))
                {
                    passiveLive++;
                    // 提前 10% 续上，避免首尾空档；同一单位同一时刻只有一层。
                    NextAt[actor] = now + Mathf.Max(0.4f, meta.Duration * 0.9f);
                }
                else { NextAt[actor] = now + 0.5f; }
            }
        }

        private static Vector2 FootOf(Actor pActor)
        {
            return FxAnchors.GroundFootOf(pActor, pActor.current_position);
        }

        /// <summary>锚点换算：OwnerFoot/OwnerHand 以持有者脚为基准；Ground/Body/Chest 以受击者脚为基准。</summary>
        private static Vector2 AnchorPos(PxPassiveAnchor pAnchor, Vector2 pOwnerFoot, Vector2 pVictimFoot,
            float pFace, float pOffsetY)
        {
            switch (pAnchor)
            {
                case PxPassiveAnchor.OwnerFoot:
                    return pOwnerFoot + new Vector2(0f, pOffsetY);
                case PxPassiveAnchor.OwnerHand:
                    return pOwnerFoot + new Vector2(HandFwd * pFace, HandUp + pOffsetY);
                case PxPassiveAnchor.Ground:
                    return pVictimFoot + new Vector2(0f, pOffsetY);
                case PxPassiveAnchor.Body:
                    return pVictimFoot + new Vector2(0f, BodyLift + pOffsetY);
                case PxPassiveAnchor.Chest:
                    return pVictimFoot + new Vector2(0f, ChestLift + pOffsetY);
                default:
                    return pVictimFoot + new Vector2(0f, pOffsetY);
            }
        }

        private static void Deliver(PxPassiveFxSpec s, Vector2 pOwnerFoot, Vector2 pVictimFoot, float pFace,
            bool pFlip, Actor pVictim, PxSealText pSeal)
        {
            Vector2 at = AnchorPos(s.Anchor, pOwnerFoot, pVictimFoot, pFace, s.OffsetY);
            if (!CombatFxCore.OnScreen(at, 0.8f)) return;
            // 跟随只跟受击者/自身（起手层的持有者位置在命中瞬间取一次即可，起手层不允许 Follow，见表校验）。
            Actor follow = s.Follow ? pVictim : null;
            bool mirror = s.Mirror && pFlip;
            PxStage.Play(s.Fx, at, s.FitRadiusTiles > 0f ? 1f : s.Scale, 0f, s.Alpha, s.T, 0f, s.Layer,
                null, false, follow, mirror, s.FitRadiusTiles, pSeal);
        }

        private static void DeliverSeal(PxPassiveSealSpec s, Vector2 pVictimFoot, Actor pVictim)
        {
            Vector2 at = AnchorPos(s.Anchor, pVictimFoot, pVictimFoot, 1f, 0f);
            if (!CombatFxCore.OnScreen(at, 0.8f)) return;
            var seal = new PxSealText { Text = s.Text, Water = s.Water };
            PxStage.Play(PxPassiveFxTable.SealFx, at, 1f, 0f, s.Alpha, s.T, 0f, s.Layer,
                null, false, null, false, 0f, seal);
        }

        /// <summary>命中瞬间：按表投递三拍（起手 / 落点 / 余韵）+ 律名小篆。
        /// 失律斩断期内该系被动全禁：命中演出一并停播；虚弱期照播。</summary>
        internal static void OnHit(Actor pAttacker, Actor pVictim, string pEntryId)
        {
            if (pVictim == null || !pVictim.isAlive() || World.world == null) return;
            if (NineLawSeverRegistry.IsBroken(pAttacker, pEntryId)) return;
            Track(pAttacker);
            PxPassiveSpec spec;
            if (!PxPassiveFxTable.TryGet(pEntryId, out spec)) return;
            if (spec.Hit.Count == 0) return;
            Vector2 ownerFoot = pAttacker != null ? FootOf(pAttacker) : FootOf(pVictim);
            Vector2 victimFoot = FootOf(pVictim);
            bool flip = pVictim.current_position.x < ownerFoot.x;
            float face = flip ? -1f : 1f;
            for (int i = 0; i < spec.Hit.Count; i++)
                Deliver(spec.Hit[i], ownerFoot, victimFoot, face, flip, pVictim, default(PxSealText));
            DeliverSeal(spec.Seal, victimFoot, pVictim);

            // 整屏演出能力层：火 005 燎原·焦土 → 地面焦土圈；水 143 倾天·大潮 → 整屏浪弧 + 水面改写（直接调用，不做运行时兜底）。
            Code.Combat.Fx.BigFx.BigFxCastHook.OnPassiveHit(pAttacker, pVictim, pEntryId);
        }

        /// <summary>受击瞬间：按表在自身投递三拍（护身 / 回聚 / 余韵）+ 律名小篆，不做天幕常驻。
        /// 失律斩断期内该系被动全禁：受击演出一并停播；虚弱期照播。</summary>
        internal static void OnStruck(Actor pVictim, string pEntryId)
        {
            if (pVictim == null || !pVictim.isAlive() || World.world == null) return;
            if (NineLawSeverRegistry.IsBroken(pVictim, pEntryId)) return;
            Track(pVictim);
            PxPassiveSpec spec;
            if (!PxPassiveFxTable.TryGet(pEntryId, out spec)) return;
            if (spec.Struck.Count == 0) return;
            Vector2 foot = FootOf(pVictim);
            for (int i = 0; i < spec.Struck.Count; i++)
                Deliver(spec.Struck[i], foot, foot, 1f, false, pVictim, default(PxSealText));
            DeliverSeal(spec.Seal, foot, pVictim);
        }
    }
}