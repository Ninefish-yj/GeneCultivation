using System;
using Code.Combat.Fx;
using Code.Data;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 终极技显式施放入口（存档 §2 / §2.5）。校验 → 选招 → 三段编排演出 → 复用现役结算管线落结算 → 记冷却。
    /// 不复制第二套结算：范围伤害 / 状态 / 自愈 / 自身增益全部走 <see cref="AbilityKit"/> 既有方法；
    /// 演出只复用现役 <c>PxStage</c> 已注册像素特效，不新造外部美术。
    ///
    /// 2026-12-28 用户拍板（A1/B1/C1/D1/E1）：独立槽位由 UI 层接线；不耗怒气（不读 RageSystem）；
    /// 无条件（只看 存活 + 11 阶 + 冷却就绪 + 持有可终极条目）；沿用 11 阶 / 90s；玩家独占——AI 主循环不调用，API 保留。
    /// </summary>
    public static class UltimateCaster
    {
        /// <summary>终极技运行时状态键前缀（每招独立冷却 / 计数）。</summary>
        private const string StatePrefix = "ultimate_";

        /// <summary>只读状态快照：供独立槽位 / 按钮显示可用性、冷却剩余与不可用原因。</summary>
        public sealed class UltimateCastInfo
        {
            /// <summary>准入原因码。</summary>
            public UltimateReason Reason;
            /// <summary>解析到的终极招 id；无登记为 null。</summary>
            public string MoveId;
            /// <summary>招式中文名。</summary>
            public string NameZh;
            /// <summary>当前境界阶位。</summary>
            public int RealmTier;
            /// <summary>冷却剩余秒数（准入通过时为 0）。</summary>
            public float CooldownLeft;
        }

        /// <summary>
        /// 尝试施放终极技。返回 true 表示已通过校验并起演出 / 结算；false 时 <paramref name="pReason"/> 给出人话原因。
        /// </summary>
        public static bool TryCast(Actor pCaster, Actor pTarget, out string pReason)
        {
            pReason = null;
            if (pCaster == null || !pCaster.isAlive())
            {
                pReason = Code.UI.UILocalization.Tr("单位无效", "Invalid unit");
                return false;
            }
            if (World.world == null || World.world.isPaused())
            {
                pReason = Code.UI.UILocalization.Tr("世界暂停", "World paused");
                return false;
            }

            AbilityCodexEntry identity = AbilityCodexIdentity.Get(pCaster);
            int tier = CultivationData.GetRealmTier(pCaster);
            if (!UltimateRule.CanCast(true, tier, CooldownReady(pCaster, identity), identity))
            {
                pReason = !UltimateRule.MeetsRealmGate(tier)
                    ? Code.UI.UILocalization.Tr("境界不足，未达终极技门槛", "Realm tier below ultimate gate")
                    : Code.UI.UILocalization.Tr("冷却中或未持有可终极的超能", "On cooldown or no ultimate ability");
                return false;
            }

            string moveId = UltimateRule.ResolveMoveId(identity.Series);
            UltimateMechanic mechanic = UltimateDb.Get(moveId);
            if (mechanic == null)
            {
                pReason = Code.UI.UILocalization.Tr("该系别无终极技", "No ultimate for this series");
                return false;
            }

            Actor target = ResolveTarget(pCaster, pTarget);
            Vector2 casterFoot = FxAnchors.Of(pCaster, pCaster.current_position);
            Vector2 center = target != null
                ? FxAnchors.Of(target, target.current_position)
                : casterFoot;

            // 三段编排演出（起手 / 中段 / 收尾）；编排表内特效 id 全部取自现役 PxEffects 目录。
            // 演出起层失败不回滚结算：机制参数已通过校验，结算仍按现役管线落下。
            UltimateDirector.Play(pCaster, center, Color.white, tier, moveId);

            Settle(pCaster, target, casterFoot, center, mechanic, tier);

            AbilityRuntimeState state = AbilityRuntimeState.Of(pCaster, StatePrefix + moveId);
            if (state != null)
            {
                state.CastCount++;
                state.LastCastAt = Time.realtimeSinceStartup;
            }

            return true;
        }

        /// <summary>只读状态快照：独立槽位 / 按钮据此显示招式、冷却剩余与不可用原因；不施放。</summary>
        public static UltimateCastInfo Describe(Actor pCaster)
        {
            UltimateCastInfo info = new UltimateCastInfo();
            if (pCaster == null || !pCaster.isAlive())
            {
                info.Reason = UltimateReason.UnitInvalid;
                return info;
            }

            AbilityCodexEntry identity = AbilityCodexIdentity.Get(pCaster);
            int tier = CultivationData.GetRealmTier(pCaster);
            info.RealmTier = tier;
            string moveId = identity == null ? null : UltimateRule.ResolveMoveId(identity.Series);
            info.MoveId = moveId;
            info.NameZh = moveId == null ? null : UltimateDb.NameOf(moveId);

            float lastCastAt = LastCastAt(pCaster, moveId);
            float cooldownLeft = UltimateRule.RemainingCooldown(UltimateRule.DefaultCooldown, lastCastAt, Time.realtimeSinceStartup);
            info.CooldownLeft = cooldownLeft;
            info.Reason = UltimateRule.Evaluate(true, tier, cooldownLeft <= 0f, identity);
            return info;
        }

        /// <summary>纯判定（供独立槽位 / 按钮接入）：当前是否满足终极技准入。</summary>
        public static bool CanCast(Actor pCaster, out string pReason)
        {
            pReason = null;
            UltimateCastInfo info = Describe(pCaster);
            bool ok = info.Reason == UltimateReason.Ok;
            if (!ok) pReason = ReasonText(info.Reason);
            return ok;
        }

        private static bool CooldownReady(Actor pCaster, AbilityCodexEntry pIdentity)
        {
            if (pCaster == null || pIdentity == null) return false;
            string moveId = UltimateRule.ResolveMoveId(pIdentity.Series);
            if (moveId == null) return false;
            AbilityRuntimeState state = AbilityRuntimeState.Of(pCaster, StatePrefix + moveId);
            if (state == null || state.LastCastAt <= 0f) return true;
            return Time.realtimeSinceStartup - state.LastCastAt >= UltimateRule.DefaultCooldown;
        }

        private static float LastCastAt(Actor pCaster, string pMoveId)
        {
            if (pCaster == null || string.IsNullOrEmpty(pMoveId)) return 0f;
            AbilityRuntimeState state = AbilityRuntimeState.Of(pCaster, StatePrefix + pMoveId);
            return state == null ? 0f : state.LastCastAt;
        }

        /// <summary>原因码 → 人话文案（中文优先，英文兜底）。</summary>
        internal static string ReasonText(UltimateReason pReason)
        {
            switch (pReason)
            {
                case UltimateReason.UnitInvalid:
                    return Code.UI.UILocalization.Tr("单位无效", "Invalid unit");
                case UltimateReason.RealmBelowGate:
                    return Code.UI.UILocalization.Tr("境界不足，未达终极技门槛", "Realm tier below ultimate gate");
                case UltimateReason.OnCooldown:
                    return Code.UI.UILocalization.Tr("冷却中", "On cooldown");
                case UltimateReason.NoEntry:
                    return Code.UI.UILocalization.Tr("未持有可终极的超能", "No ultimate ability");
                default:
                    return Code.UI.UILocalization.Tr("不可施放", "Unavailable");
            }
        }

        private static Actor ResolveTarget(Actor pCaster, Actor pExplicit)
        {
            if (IsValid(pCaster, pExplicit)) return pExplicit;
            try
            {
                Actor attackTarget = pCaster.attack_target as Actor;
                if (IsValid(pCaster, attackTarget)) return attackTarget;
            }
            catch (Exception) { /* 无攻击目标时按自身脚下结算 */ }
            return null;
        }

        private static bool IsValid(Actor pCaster, Actor pCandidate)
        {
            try { return pCandidate != null && pCandidate != pCaster && pCandidate.isAlive(); }
            catch (Exception) { return false; }
        }

        /// <summary>
        /// 结算：按交付方式分派；半径 / 倍率 / 时长 / 采样随境界五档缩放（<see cref="UltimateBand"/>）。
        /// 范围边缘保底 <see cref="UltimateBand.EdgeDecay"/>；主目标单体保留 <see cref="UltimateBand.SoloMul"/>。
        /// </summary>
        private static void Settle(Actor pCaster, Actor pTarget, Vector2 pCasterFoot, Vector2 pCenter,
            UltimateMechanic pMechanic, int pTier)
        {
            float worldDiag = UltimateBand.Diagonal(MapBox.width, MapBox.height);
            float radius = Math.Max(1.2f, pMechanic.ScaledRadius(pTier, worldDiag));
            float dmgMul = pMechanic.ScaledDamageMul(pTier);
            float statusDur = pMechanic.ScaledStatusDuration(pTier);
            float selfDur = pMechanic.ScaledSelfDuration(pTier);
            float healPct = pMechanic.ScaledHealPct(pTier);
            int samples = pMechanic.ScaledSamples(pTier);

            float baseDamage = pCaster.getMaxHealth() * 0.15f * (1f + pTier * 0.1f);
            float areaDamage = baseDamage * dmgMul;

            string status = RootedStatusResolver.Derive(pMechanic.Series, pMechanic.Status);

            switch (pMechanic.Deliver)
            {
                case UltimateDeliver.Area:
                    AreaHit(pCaster, pCenter, radius, areaDamage, status, statusDur);
                    SoloHit(pCaster, pTarget, baseDamage);
                    break;

                case UltimateDeliver.Burst:
                    AreaHit(pCaster, pCasterFoot, radius, areaDamage, status, statusDur);
                    SoloHit(pCaster, pTarget, baseDamage);
                    SelfRally(pCaster, healPct, pMechanic.SelfStatus, selfDur);
                    break;

                case UltimateDeliver.Path:
                case UltimateDeliver.Chain:
                    float segRadius = pMechanic.Deliver == UltimateDeliver.Chain ? radius * 0.85f : radius;
                    float segDamage = areaDamage * 0.5f;
                    for (int i = 0; i < samples; i++)
                    {
                        float t = (i + 1f) / samples;
                        Vector2 at = Vector2.Lerp(pCasterFoot, pCenter, t);
                        bool last = i == samples - 1;
                        AreaHit(pCaster, at, segRadius, segDamage, last ? status : null, statusDur);
                    }
                    SoloHit(pCaster, pTarget, baseDamage);
                    break;

                case UltimateDeliver.Rally:
                    SelfRally(pCaster, healPct, pMechanic.SelfStatus, selfDur);
                    AreaHit(pCaster, pCasterFoot, radius, areaDamage, status, statusDur);
                    break;

                default:
                    SoloHit(pCaster, pTarget, baseDamage);
                    break;
            }
        }

        private static void AreaHit(Actor pCaster, Vector2 pCenter, float pRadius, float pDamage,
            string pStatus, float pDuration)
        {
            AbilityKit.AreaDamage(pCaster, pCenter, pRadius, pDamage, UltimateBand.EdgeDecay);
            AbilityKit.AreaStatus(pCaster, pCenter, pRadius, pStatus, pDuration);
        }

        private static void SoloHit(Actor pCaster, Actor pTarget, float pBaseDamage)
        {
            if (!IsValid(pCaster, pTarget)) return;
            try
            {
                pTarget.getHit(pBaseDamage * UltimateBand.SoloMul, false, AttackType.Other, pCaster, false, false, true);
            }
            catch (Exception ex) { Code.Core.Safe.Report("UltimateCaster", ex); }
        }

        private static void SelfRally(Actor pCaster, float pHealPct, string pSelfStatus, float pSelfDuration)
        {
            if (pHealPct > 0f)
            {
                AbilityKit.SelfHeal(pCaster, pCaster.getMaxHealth() * pHealPct);
            }
            if (!string.IsNullOrEmpty(pSelfStatus))
            {
                AbilityKit.SelfStatus(pCaster, pSelfStatus, pSelfDuration);
            }
        }
    }
}
