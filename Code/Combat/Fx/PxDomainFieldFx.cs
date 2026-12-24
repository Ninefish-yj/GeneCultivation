using UnityEngine;
using Code.Combat.Fx.PixelFx;
using Code.Realm.AbilityCodex;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 全 136 超能「纯领域场」常驻层接线（战斗释放口径 · 用户 2026-12-24 纠正「应该是战斗的时候释放领域技吧」）。
    ///
    /// 领域技是战斗中主动释放的招式（玩家从技巧栏/技巧库施放；AI 由 <see cref="TechniqueDomainCast"/> 择机施放），
    /// 不再到六阶自动开域、不再无限常驻。一次释放的演出生命周期：
    ///   施放（<see cref="BeginCast"/>）→ 脚下起纯领域场层：展开 1.05s → 存续（循环呼吸，不固定时长，由 DomainSustain 运行时条件决定）；
    ///   任一收域条件成立（死亡/失能/离场/脱战/维持耗尽/被压制/被覆盖/驱散等，见 <see cref="DomainSustain"/>）→ <see cref="Close"/> 发收尾信号（常驻特效 RequestClose），
    ///   播「收域散尽 0.65s」后由 PxStage 自行摘层。实机不按固定名义时长/招式 Duration 自动收域；离线渲染仍按名义 4.2s 整段循环。
    /// 本类只做层的起 / 收 / 查（只读上下文，不参与结算；任一步起不来都不影响开域演出与结算）：
    ///   · <see cref="BeginCast"/>：同域层未在收尾时不叠开；在收尾的旧层先摘掉再起新层；层尺度按 TechniqueFieldSystem 同一口径的领域半径贴合；
    ///   · <see cref="Close"/>：发收尾信号，层演完「收域散尽」后由 PxStage 自行摘掉；
    ///   · <see cref="IsShowing"/>：该单位脚下是否挂着领域场层（旧图元符文节拍据此让位，避免两套叠着画）。
    /// 接管实现 IPxPersistentEffect 的常驻纯领域场：全 136 超能领域（17 个条目沿用真域技行的 px-tech-&lt;术&gt;，119 个条目用注册表合成领域的 px-tech-dm_sprite_XXX）。
    /// </summary>
    internal static class PxDomainFieldFx
    {
        /// <summary>领域场语义层：Field = 地表层（压在真实地表上、单位精灵之下），锚点 = 施法者脚底地面。</summary>
        internal const PxRenderLayer LayerField = PxRenderLayer.Field;

        /// <summary>与 TechniqueFieldSystem 同口径的领域半径（格）：六阶起留场，Radius 下限 1.4。</summary>
        internal static float FieldRadiusOf(TechniqueDef pDef)
        {
            return Mathf.Max(pDef != null ? pDef.Radius : 0f, 1.4f);
        }

        /// <summary>该技巧的常驻领域场 fx id：先查全 136 超能领域注册表（真域技 → px-tech-&lt;术&gt;；合成领域 → px-tech-dm_sprite_XXX），再回退演出表；查不到返回 null。</summary>
        internal static string FxOf(string pTechniqueId)
        {
            string regFx;
            if (AbilityDomainRegistry.TryGetFx(pTechniqueId, out regFx)) return regFx;
            PxLayerSpec[] layers;
            if (!PxTechniqueTable.TryGet(pTechniqueId, out layers) || layers == null || layers.Length == 0) return null;
            return layers[0].Fx;
        }

        /// <summary>该技巧的演出是否为常驻纯领域场（表里那层实现了 IPxPersistentEffect）。</summary>
        internal static bool IsPersistent(string pTechniqueId)
        {
            string fx = FxOf(pTechniqueId);
            return fx != null && PxEffects.IsPersistent(fx);
        }

        /// <summary>
        /// 战斗释放起层：同域已在跑（未在收尾）直接返回 true 不叠开；旧层先摘掉；否则在施法者脚下起一层领域场。
        /// 实机层为常驻层（lifeOverride=0 → PxStage 置 Held=true）：只演「展开 1.05s → 存续呼吸循环」，不按固定 4.2s/招式 Duration 自动截断；
        /// 收域完全由 DomainSustain 运行时条件触发 <see cref="Close"/> → RequestClose 播「收域散尽 0.65s」→ PxStage 摘层。
        /// </summary>
        internal static bool BeginCast(Actor pCaster, TechniqueDef pDef)
        {
            if (pCaster == null || pDef == null) return false;
            string fx = FxOf(pDef.Id);
            if (fx == null || !PxEffects.IsPersistent(fx)) return false;
            if (PxStage.HasFollowing(pCaster, LayerField, fx)) return true;
            // 同语义层（Field 地表层）有旧领域场（收尾中 / 换域）：立即摘掉再起新层，避免两套领域场叠着画。
            PxStage.StopFollowing(pCaster, LayerField);
            Vector2 foot = FxAnchors.GroundFootOf(pCaster, pCaster.current_position);
            return PxStage.Play(fx, foot, 1f, 0f, 1f, 0f, 0f, LayerField, true, true, pCaster, false, FieldRadiusOf(pDef));
        }

        /// <summary>收域：本技巧领域场层转入收尾（演完收域散尽自动摘层）；非常驻层直接摘。pTechniqueId 为空时只收常驻领域场层。</summary>
        internal static bool Close(Actor pCaster, string pTechniqueId = null)
        {
            if (pCaster == null) return false;
            string fx = pTechniqueId != null ? FxOf(pTechniqueId) : null;
            return fx != null
                ? PxStage.CloseFollowing(pCaster, LayerField, fx) > 0
                : PxStage.CloseFollowing(pCaster, LayerField, null, true) > 0;
        }

        /// <summary>该单位脚下是否挂着领域场层（含收尾中）：旧图元符文节拍据此让位。</summary>
        internal static bool IsShowing(Actor pCaster)
        {
            if (pCaster == null) return false;
            return PxStage.HasFollowing(pCaster, LayerField, null, true, true);
        }
    }
}
