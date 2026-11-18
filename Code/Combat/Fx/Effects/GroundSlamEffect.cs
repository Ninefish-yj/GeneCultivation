// ============================================================
// 文件: Effects/GroundSlamEffect.cs
// 归属: CombatFxDirector（战斗演出门面，partial）
// 职责: 下砸与地面碎裂。
// ============================================================
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {
        /// <summary>
        /// 震地重击：命中点击停定帧 + 地面放射裂纹 + 粗冲击波环 + 碎石飞溅。
        /// 适配 Knockback/Gravity/Petrify 等重击系标签。
        /// </summary>
        public static void GroundSlam(Actor attacker, Vector2 targetPos)
        {
            try
            {
                EnsureArt();
                if (attacker == null) return;
                if (!CanFull(targetPos)) return;
                Color c = new Color(0.96f, 0.84f, 0.58f);           // 大地土黄
                // 击停（重击定帧）
                CombatFxHitStop.Request(targetPos, 0.1f);
                // 地面裂纹（贴地 Behind 层，淡出）
                CombatFxCore.Spawn(CombatFxArt.Crack, targetPos, 0.09f, 0.7f, FxLayer.Behind, 2)
                    .Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.089f, 0.056f);
                // v0.27.60 漫画碎裂纹（护甲碎裂感，贴地）
                CombatFxCore.Spawn(CombatFxArt.MangaShatter, targetPos, 0.09f, 0.6f, FxLayer.Behind, 3)
                    .Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.06f, 0.10f);
                // v0.27.60 漫画爆裂星芒（重击核心）
                CombatFxCore.Spawn(CombatFxArt.MangaBurstStar, targetPos, 0.09f, 0.4f, FxLayer.Over, 29)
                    .Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.14f, 0.14f);
                // 粗冲击波环（扩张淡出）
                CombatFxCore.Spawn(CombatFxArt.Shocks[2], targetPos, 0.09f, 0.55f, FxLayer.Over, 30)
                    .Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.12f, 0.26f);
                // 碎石飞溅（4 块，抛物线）
                for (int i = 0; i < 4; i++)
                {
                    float a = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    float spd = UnityEngine.Random.Range(3f, 6f);
                    CombatFxCore.Spawn(CombatFxArt.Debris[UnityEngine.Random.Range(0, CombatFxArt.Debris.Length)],
                        targetPos, 0.1f, 0.55f, FxLayer.Top, 40)
                        .Color(c, new Color(c.r, c.g, c.b, 0f))
                        .Sized(0.05f, 0.02f)
                        .Moving(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * spd, UnityEngine.Random.Range(2f, 4f), 2f, -4f);
                }
                CombatFxSound.Play(CombatFxSound.DropImpact, targetPos);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] GroundSlam: " + e.Message);
            }
        }
    }
}
