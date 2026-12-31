using Code.Combat;
using Code.Combat.Fx;
using Code.Combat.Moves;
using Code.Data;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 招式施放：校验前置途径、境界与冷却，付代价，然后走既有演出与结算管线。
    /// 不复制第二套结算——把招式折成一次性目录条目，交给 <see cref="AbilityKit"/> 结算，演出统一由
    /// <see cref="Code.Combat.Fx.PxTechniqueFx"/> 像素层承担（名册 1444 条全在 PxTechniqueTable，领域走 PxDomainFieldFx）。
    /// 动作层：施放当下按招式 id 起「真实单位姿态轨」（见 ActorPosture / PostureTracks：前倾/后仰、挤压拉伸、前探/侧移/腾空），
    /// 位移类在落位后按真实挪动方向起轨；姿态表里没有该招式时才回退旧的 ActorMotion 近战补间/闪身回位；
    /// 结算期间置 <see cref="ResolvingTechnique"/>，命中回调据此对受击者施加受击姿态（见 CombatImpactPose）。
    /// </summary>
    public static class TechniqueCaster
    {
        /// <summary>技巧结算中（含范围伤害回调的同步窗口）；只有这段时间里的命中才套受击姿态。</summary>
        internal static bool ResolvingTechnique;

        private enum CastMode { Normal, Demo }

        public static bool Cast(Actor pCaster, TechniqueDef pDef, Actor pTarget, out string pReason)
        {
            return Core(pCaster, pDef, pTarget, CastMode.Normal, out pReason);
        }

        /// <summary>演武演示专用：跳过途径/境界/冷却/代价校验，只播演出与动作，不结算伤害。</summary>
        internal static bool CastDemo(Actor pCaster, TechniqueDef pDef, Actor pTarget, out string pReason)
        {
            return Core(pCaster, pDef, pTarget, CastMode.Demo, out pReason);
        }

        private static bool Core(Actor pCaster, TechniqueDef pDef, Actor pTarget, CastMode pMode, out string pReason)
        {
            bool pDemo = pMode == CastMode.Demo;
            pReason = null;
            if (pCaster == null || !pCaster.isAlive()) { pReason = Code.UI.UILocalization.Tr("单位无效", "Invalid unit"); return false; }
            if (pDef == null) { pReason = Code.UI.UILocalization.Tr("招式无效", "Invalid technique"); return false; }
            if (World.world == null || World.world.isPaused()) { pReason = Code.UI.UILocalization.Tr("世界暂停", "World paused"); return false; }

            if (!pDemo && !TechniqueDb.CanUse(pCaster, pDef))
            {
                pReason = CultivationData.GetRealmTier(pCaster) < pDef.RequireRealmTier
                    ? Code.UI.UILocalization.Tr("境界不足", "Realm tier too low")
                    : Code.UI.UILocalization.Tr("未持有该招式的前置途径", "Required source path not owned");
                return false;
            }

            AbilityRuntimeState state = AbilityRuntimeState.Of(pCaster, pDef.Id);
            float now = Time.realtimeSinceStartup;
            if (!pDemo && state != null && pDef.Cooldown > 0f && state.LastCastAt > 0f
                && now - state.LastCastAt < pDef.Cooldown)
            {
                pReason = Code.UI.UILocalization.Tr("冷却中", "On cooldown");
                return false;
            }

            if (!pDemo)
            {
                float hpRatio = AbilityKit.HealthCostRatio(pDef.ToEntry());
                if (hpRatio > 0f && pCaster.getHealthRatio() <= hpRatio + 0.12f)
                { pReason = Code.UI.UILocalization.Tr("气血不足，无法支付代价", "Not enough HP to pay the cost"); return false; }
                if (pDef.RageCost > 0f
                    && !RageSystemCore.CanSpend(RageSystem.Current(pCaster, now), pDef.RageCost))
                { pReason = Code.UI.UILocalization.Tr("怒气不足，无法施放", "Not enough rage"); return false; }
            }

            // 目标解析：显式目标 → 攻击目标 → 射程内最近敌人。玩家从技能栏施放时前两者都为空，
            // 这里必须补就近锁定，否则落点退化成身前空地、敌人完全不掉血（见 TechniqueAim）。
            Actor target = TechniqueAim.Resolve(pCaster, pDef, pTarget);

            AbilityCodexEntry entry = pDef.ToEntry();
            // 场域类招式一律在自身脚下铺开（<see cref="AbilityAnchor"/> 的跟随口径之外再补一条）。
            bool selfCentered = AbilityAnchor.IsSelfCentered(entry) || entry.Pattern == AbilityFxPattern.Field;
            Vector2 casterFoot = FxAnchors.Of(pCaster, pCaster.current_position);
            float faceSign = pCaster.flip ? 1f : -1f; // WorldBox：flip=true 面向 +x（右）
            Vector2 center = selfCentered
                ? casterFoot
                : target != null
                    ? FxAnchors.Of(target, target.current_position) + new Vector2(0f, 0.35f)
                    : casterFoot + new Vector2(faceSign * 1.2f, 0.2f);

            int stage = 1;
            try { stage = AbilityCodexStages.StageOf(pCaster); }
            catch (System.Exception ex) { Code.Core.Safe.Report("TechniqueCaster", ex); }

            // 场域类不是一次性炸开：环撑开的这几秒里要持续续伤续火，否则环还在、人走进来没事。
            // 领域资格统一走 <see cref="TechniqueDomainScope.IsDomain"/> 唯一入口（435 条注册表合成领域白名单）。
            float fieldRadius = Mathf.Max(pDef.Radius, 1.4f);
            bool isField = !pDemo && TechniqueDomainScope.IsDomain(pDef);
            AbilitySystem fieldSystem = isField
                ? new TechniqueFieldSystem(entry, pDef, fieldRadius)
                : null;

            var ctx = new AbilityCastContext(pCaster, target, center, entry, fieldSystem, state, stage);

            // ---------- 动作层：近战/远程/场域/增益等一次性招式在施放当下起「真实单位姿态轨」 ----------
            // 姿态轨按招式 id 取关键姿态（PostureTracks），直接写真实 Actor 的渲染字段（前倾/挤压拉伸/前探/腾空），
            // 由 CombatFxFramePatch 推进、ActorPosturePatch 在渲染前再盖章。表里没有该招式时才回退旧的 ActorMotion 补间。
            // 位移类（Mobility）要等真挪完位置才定方向，放到 PlayMobilityJuke 里起轨。
            bool isMelee = pDef.Kind == TechniqueId.Melee;
            bool isMobility = pDef.Kind == TechniqueId.Mobility;
            Vector2 posBefore = pCaster.current_position;
            if (!isMobility)
            {
                Vector2 castDir = center - pCaster.current_position;
                if (castDir.sqrMagnitude < 0.0001f) castDir = pCaster.flip ? new Vector2(1f, 0f) : new Vector2(-1f, 0f);
                bool postureOn = false;
                try { postureOn = ActorPosture.PlayKind(pCaster, pDef.Id, pDef.Kind.ToString(), castDir); }
                catch (System.Exception ex) { Code.Core.Safe.Report("TechniqueCaster", ex); }
                if (postureOn)
                {
                    // 姿态轨接管了本次位移表现：把同单位上一段旧补间先退回，避免两个通道叠位移。
                    try { ActorMotion.Cancel(pCaster); }
                    catch (System.Exception ex) { Code.Core.Safe.Report("TechniqueCaster", ex); }
                    // 动作演出层：已登记演出单的技巧在同一时间轴上排残影/顿帧/局部压暗（没登记则什么都不做）。
                    try { ActionShow.Play(pCaster, pDef.Id, castDir); }
                    catch (System.Exception ex) { Code.Core.Safe.Report("TechniqueCaster", ex); }
                }
                if (isMelee)
                {
                    if (postureOn)
                    {
                        try { pCaster.startShake(0.12f, 0.045f, true, true); }
                        catch (System.Exception ex) { Code.Core.Safe.Report("TechniqueCaster", ex); }
                    }
                    else PlayMeleeStrike(pCaster, pDef, center);
                }
            }

            if (!pDemo && pDef.RageCost > 0f)
            {
                float rageLeft;
                if (!RageSystem.TrySpend(pCaster, pDef.RageCost, now, out rageLeft))
                { pReason = Code.UI.UILocalization.Tr("怒气不足，无法施放", "Not enough rage"); return false; }
            }

            if (!pDemo) AbilityCostEngine.Pay(pCaster, entry);

            // 演出先行，结算紧随：与途径释放保持同一顺序。
            // 名册 1444 条技巧全在 PxTechniqueTable（一条一层已注册像素 fx），领域技术走 PxDomainFieldFx；
            // 不再回落任何旧程序化图元或超能自身施放特效（超能自身不单独出施放画面）。
            bool pxShown = false;
            try { pxShown = Code.Combat.Fx.PxTechniqueFx.Show(ctx, pDef); }
            catch (System.Exception ex) { Code.Core.Safe.Report("TechniqueCaster", ex); }

            // 定向飞行类（一斩成龙等）：命中帧延迟；伤害/受击反馈延后到飞行体撞上目标那一刻结算，
            // 期间锁定目标单位并在命中瞬间按目标当时位置重算落点；排不进调度（暂停/高速/队满）则回退即时结算。
            float hitDelay = pxShown ? Code.Combat.Fx.PixelFx.PxTechniqueDirection.HitDelayOf(pDef.Id) : 0f;

            if (!pDemo)
            {
                // 途径常驻显化的登记点：只在真正参与战斗的单位上登记，不做全单位轮询。
                try { Code.Combat.Fx.PxPassiveFx.Track(pCaster); }
                catch (System.Exception ex) { Code.Core.Safe.Report("TechniqueCaster", ex); }

                bool deferred = false;
                if (hitDelay > 0.005f)
                {
                    Vector2 castFoot = FxAnchors.Of(pCaster, pCaster.current_position);
                    Vector2 aimDir;
                    if (target != null)
                    {
                        Vector2 d = FxAnchors.Of(target, target.current_position) - castFoot;
                        aimDir = d.sqrMagnitude > 0.0025f ? d.normalized : (pCaster.flip ? Vector2.right : Vector2.left);
                    }
                    else aimDir = pCaster.flip ? Vector2.right : Vector2.left;
                    float aimSign = aimDir.x >= 0f ? 1f : -1f;
                    Vector2 fallbackCenter = castFoot + new Vector2(aimSign * (Code.Combat.Fx.PixelFx.PxTechniqueDirection.MaxRangePxOf(pDef.Id) / 32f), 0.35f);
                    Actor capturedTarget = target;
                    try
                    {
                        deferred = Code.Combat.Fx.CombatFxDirector.TrySchedule(hitDelay, () =>
                        {
                            Actor liveTarget = null;
                            Vector2 impactCenter = fallbackCenter;
                            try
                            {
                                if (capturedTarget != null && capturedTarget.isAlive())
                                {
                                    liveTarget = capturedTarget;
                                    impactCenter = FxAnchors.Of(capturedTarget, capturedTarget.current_position) + new Vector2(0f, 0.35f);
                                }
                            }
                            catch (System.Exception ex) { Code.Core.Safe.Report("TechniqueCaster", ex); }
                            var impactCtx = new AbilityCastContext(pCaster, liveTarget, impactCenter, entry, null, state, stage);
                            bool prevR = ResolvingTechnique;
                            ResolvingTechnique = true;
                            try { AbilityKit.ExecuteDefault(impactCtx); }
                            catch (System.Exception ex) { Code.Core.Safe.Report("TechniqueCaster", ex); }
                            finally { ResolvingTechnique = prevR; }
                            if (isField)
                            {
                                try
                                {
                                    AbilityField field2 = AbilityKit.SpawnField(impactCtx, fieldRadius, pDef.Duration, 0.5f);
                                    if (field2 != null) field2.Element = AbilityResolutionPlan.ElementOf(entry);
                                }
                                catch (System.Exception ex) { Code.Core.Safe.Report("TechniqueCaster", ex); }
                            }
                        });
                    }
                    catch (System.Exception ex) { Code.Core.Safe.Report("TechniqueCaster", ex); deferred = false; }
                }

                if (!deferred)
                {
                    bool prevResolving = ResolvingTechnique;
                    ResolvingTechnique = true;
                    try { AbilityKit.ExecuteDefault(ctx); }
                    catch (System.Exception ex) { Code.Core.Safe.Report("TechniqueCaster", ex); }
                    finally { ResolvingTechnique = prevResolving; }

                    // 首跳已由上一步打全额，这里只登记驻留，后续跳由场域节拍补。
                    if (isField)
                    {
                        try
                        {
                            AbilityField field = AbilityKit.SpawnField(ctx, fieldRadius, pDef.Duration, 0.5f);
                            if (field != null) field.Element = AbilityResolutionPlan.ElementOf(entry);   // 场域主元素按技巧所属超能分支解析
                        }
                        catch (System.Exception ex) { Code.Core.Safe.Report("TechniqueCaster", ex); }
                    }
                }
            }

            // ---------- 动作层：位移类落位后的闪身回位 ----------
            if (isMobility) PlayMobilityJuke(pCaster, posBefore, center, pDef);

            if (state != null && !pDemo)
            {
                state.CastCount++;
                state.LastCastAt = now;
            }
            return true;
        }

        /// <summary>近战出手：朝目标方向做一段「回拉蓄力 → 前探 → 顿住 → 收步」的本体补间 + 出手一颤。</summary>
        private static void PlayMeleeStrike(Actor pCaster, TechniqueDef pDef, Vector2 pCenter)
        {
            try
            {
                Vector2 dir = pCenter - pCaster.current_position;
                if (dir.sqrMagnitude < 0.0001f) dir = new Vector2(1f, 0f);
                float dist = pDef.Pattern == AbilityFxPattern.Slash ? ActorMotion.SlashDist : ActorMotion.BurstDist;
                ActorMotion.Strike(pCaster, dir, dist);
                pCaster.startShake(0.12f, 0.045f, true, true);
            }
            catch (System.Exception ex) { Code.Core.Safe.Report("TechniqueCaster", ex); }
        }

        /// <summary>
        /// 位移类：真的挪了位置就朝挪动方向走该招式的姿态轨（滑步/侧移/压身），没挪动就朝目标反方向后撤半步；
        /// 只有姿态表里没有该招式时才回退旧的 ActorMotion.Juke 窜步。
        /// </summary>
        private static void PlayMobilityJuke(Actor pCaster, Vector2 pPosBefore, Vector2 pCenter, TechniqueDef pDef)
        {
            try
            {
                Vector2 moved = pCaster.current_position - pPosBefore;
                Vector2 dir = moved;
                if (dir.sqrMagnitude < 0.04f)
                {
                    dir = pPosBefore - pCenter;
                    if (dir.sqrMagnitude < 0.0001f) dir = new Vector2(-1f, 0f);
                }
                bool postureOn = pDef != null && ActorPosture.PlayKind(pCaster, pDef.Id, pDef.Kind.ToString(), dir);
                if (postureOn)
                {
                    try { ActorMotion.Cancel(pCaster); }
                    catch (System.Exception ex) { Code.Core.Safe.Report("TechniqueCaster", ex); }
                    try { ActionShow.Play(pCaster, pDef.Id, dir); }
                    catch (System.Exception ex) { Code.Core.Safe.Report("TechniqueCaster", ex); }
                }
                else
                {
                    ActorMotion.Juke(pCaster, dir, ActorMotion.JukeDist);
                }
                pCaster.startShake(0.10f, 0.035f, true, true);
            }
            catch (System.Exception ex) { Code.Core.Safe.Report("TechniqueCaster", ex); }
        }
    }
}