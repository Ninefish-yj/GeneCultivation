using Code.Realm.AbilityCodex;
using UnityEngine;

// 技巧 → 像素演出序列的桥。只读上下文，不参与结算；任何缺失都返回 false 让调用方回退既有四拍。
using Code.Combat.Fx.PixelFx;

namespace Code.Combat.Fx
{
    internal static class PxTechniqueFx
    {
        /// <summary>
        /// 播放该技巧的像素编排。返回 true 表示已按像素层演出（调用方不再跑旧图元演出）；
        /// 表里没有这条技巧、或一层都没起来，返回 false 走既有图元四拍。
        /// </summary>
        internal static bool Show(AbilityCastContext pCtx, TechniqueDef pDef)
        {
            if (pCtx == null || pDef == null) return false;
            if (World.world == null) return false;

            // 技巧 id 走现成路径：TechniqueDef.ToEntry() 把 Id 填成技巧 id（tq_*）。
            string key = pCtx.Entry != null && !string.IsNullOrEmpty(pCtx.Entry.Id)
                ? pCtx.Entry.Id
                : pDef.Id;

            // 全 136 超能领域 · 战斗释放的纯领域场：先于演出表判定（合成领域 dm_sprite_XXX 不在 PxTechniqueTable 里，
            // 其 fx 由 AbilityDomainRegistry 给出）；施放即起脚下领域场（展开 → 存续呼吸循环 → 收域散尽，4.2s 自动收尾；
            // 场域到期/单位死亡由 AbilitySystemManager 经 PxDomainFieldFx.Close 收域；见 PxDomainFieldFx）。同域在场不叠开。
            Actor casterEarly = pCtx.Caster;
            if (casterEarly != null && TechniqueDb.IsDomain(pDef))
            {
                if (!CombatFxCore.OnScreen(pCtx.Center, 1.8f)) return false;
                if (PxDomainFieldFx.BeginCast(casterEarly, pDef)) return true;
            }

            PxLayerSpec[] layers;
            if (!PxTechniqueTable.TryGet(key, out layers) || layers == null) return false;
            if (!CombatFxCore.OnScreen(pCtx.Center, 1.8f)) return false;

            // 锚点口径：一律给「脚下的地面点」。ctx.Center 是给结算用的落点中心：
            //   · 目标向技巧 = 目标脚下 +0.35（胸腹高度）→ 扣掉 0.35 回到目标脚下；
            //   · 自身向 / 场域技巧（TechniqueCaster 里 selfCentered）= 施法者脚下本身 → 不能再扣 0.35，否则整盘沉到脚底。
            Vector2 self = pCtx.Caster != null ? FxAnchors.Of(pCtx.Caster, pCtx.Caster.current_position) : pCtx.Center + new Vector2(0f, -0.35f);
            bool centerAtSelf = (pCtx.Center - self).sqrMagnitude < 0.0001f;
            Vector2 target = centerAtSelf ? self : pCtx.Center + new Vector2(0f, -0.35f);
            Vector2 ground = target;

            // 跟随口径：特效不再画假人，刀光/冲击环要贴着真实单位走——
            // 自身/手位/自身场地层跟施法者；落点/落点地面层跟目标（无目标或自身向落点则跟施法者）。
            Actor caster = pCtx.Caster;
            Actor targetActor = pCtx.Target;

            // 定向飞行类（一斩成龙等）：锚在施法者脚下、朝目标/朝向飞出并逐帧锁定目标，命中帧才炸开结算。
            if (PxTechniqueDirection.IsAimed(key) && layers.Length > 0 && caster != null)
            {
                float dirX = 1f;
                bool hasDir = false;
                try
                {
                    if (targetActor != null && targetActor.isAlive())
                    {
                        float dx = targetActor.current_position.x - caster.current_position.x;
                        if (Mathf.Abs(dx) >= 0.05f) { dirX = dx >= 0f ? 1f : -1f; hasDir = true; }
                    }
                    if (!hasDir) dirX = caster.flip ? 1f : -1f;
                }
                catch (System.Exception) { dirX = 1f; }
                string aimFxId = PxTechniqueDirection.FxOf(key) ?? layers[0].Fx;
                bool aimed = PxStage.PlayAimed(aimFxId, caster, targetActor, dirX,
                    PxTechniqueDirection.MaxRangePxOf(key), layers[0].Scale, layers[0].Hue, layers[0].Alpha,
                    layers[0].T, PxRenderLayer.Main);
                if (aimed) return true;
                // 起层失败则回退既有通用路径（不静默无演出）。
            }
            int started = 0;
            for (int i = 0; i < layers.Length; i++)
            {
                PxLayerSpec s = layers[i];
                Vector2 pos;
                PxRenderLayer layer;
                Actor follow;
                switch (s.Anchor)
                {
                    case PxAnchor.Hand: pos = self + new Vector2(0.15f, 0.35f); layer = s.Main ? PxRenderLayer.Main : PxRenderLayer.Overlay; follow = caster; break;
                    case PxAnchor.Self: pos = self; layer = s.Main ? PxRenderLayer.Main : PxRenderLayer.Overlay; follow = caster; break;
                    case PxAnchor.Ground: pos = ground; layer = PxRenderLayer.UnitGround; follow = centerAtSelf ? caster : (targetActor ?? caster); break;
                    default: pos = target; layer = s.Main ? PxRenderLayer.Main : PxRenderLayer.Overlay; follow = targetActor ?? caster; break;
                }
                if (follow != null && !SafeAlive(follow)) follow = null;
                bool groundAlign = s.Anchor != PxAnchor.Hand;
                // 朝左施放时把目标向像素层水平镜像，避免“人朝左、龙朝右”。
                bool mirrorX = s.Anchor == PxAnchor.Target && caster != null && !caster.flip;
                if (PxStage.Play(s.Fx, pos, s.Scale, s.Hue, s.Alpha, s.T, 0f, layer, groundAlign, true, follow, mirrorX)) started++;
            }
            return started > 0;
        }

        private static bool SafeAlive(Actor pActor)
        {
            try { return pActor != null && pActor.isAlive(); }
            catch (System.Exception) { return false; }
        }
    }
}
