// ============================================================
// 文件: Effects/FormEffect.cs
// 归属: CombatFx（元素/形态演出门面，partial）
// 职责: 招式形态、角色职能与原型演出入口。
// ============================================================
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFx
    {
        public static void Play(FxForm pForm, Vector2 pPos, Color pColor, int pTier, string pElement = null)
        {
            FxChoreography.Play(pForm, pPos, pColor, pTier, pElement);
            VanillaBase(pPos, pColor, pTier, pElement);   // v0.28.91：原版特效兜底，确保一定看得见
        }

        /// <summary>用**原版特效系统**播一层（保证可见，不依赖我们自定义排序层/精灵）。
        /// 自家图元负责形状，原版负责"一定看得见"。</summary>
        public static void VanillaBase(Vector2 pPos, Color pColor, int pTier, string pElement)
        {
            try
            {
                if (World.world == null) return;
                if (pTier < 6) return;   // v0.29.1：低阶不再叠原版爆炸，降低光污染
                // v0.33.2：彻底移除原版 cast_top_*（竖向红色/蓝色光柱，丑且不合语境）→ 只用爆炸型
                string fx = pTier >= 12 ? "fx_plasma_ball_explosion" : "fx_fireball_explosion";
                EffectsLibrary.spawnAt(fx, new Vector3(pPos.x, pPos.y, 0f), Mathf.Lerp(0.35f, 0.85f, Mathf.Clamp01(pTier / 13f)));
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }
}
