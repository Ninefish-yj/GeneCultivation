using Code.Realm.AbilityCodex;
using UnityEngine;

// 技巧 → 像素演出序列的桥。只读上下文，不参与结算；任何缺失都返回 false 让调用方回退既有四拍。
using Code.Combat.Fx.PixelFx;

namespace Code.Combat.Fx
{
    internal static class PxTechniqueFx
    {
        private const int OrderMain = 34;
        private const int OrderAux = 30;
        private const int OrderGround = 8;

        /// <summary>
        /// 播放该技巧的像素编排。返回 true 表示已按像素层演出（调用方不再跑 TechniqueShow）；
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

            PxLayerSpec[] layers;
            if (!PxTechniqueTable.TryGet(key, out layers) || layers == null) return false;
            if (!CombatFxCore.OnScreen(pCtx.Center, 1.8f)) return false;

            Vector2 hand = pCtx.Caster != null && pCtx.Caster.isAlive()
                ? pCtx.Caster.current_position + new Vector2(0.15f, 0.35f)
                : pCtx.Center;
            Vector2 self = pCtx.Caster != null ? pCtx.Caster.current_position : pCtx.Center;
            Vector2 target = pCtx.Center;
            Vector2 ground = pCtx.Center + new Vector2(0f, -0.22f);

            int started = 0;
            for (int i = 0; i < layers.Length; i++)
            {
                PxLayerSpec s = layers[i];
                Vector2 pos;
                int order;
                switch (s.Anchor)
                {
                    case PxAnchor.Hand: pos = hand; order = s.Main ? OrderMain : OrderAux; break;
                    case PxAnchor.Self: pos = self; order = s.Main ? OrderMain : OrderAux; break;
                    case PxAnchor.Ground: pos = ground; order = OrderGround; break;
                    default: pos = target; order = s.Main ? OrderMain : OrderAux; break;
                }
                if (PxStage.Play(s.Fx, pos, s.Scale, s.Hue, s.Alpha, s.T, 0f, order)) started++;
            }
            return started > 0;
        }
    }
}
