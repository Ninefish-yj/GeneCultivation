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
        public static void GroundSlam(Actor attacker, Vector2 targetPos, float pScale = 1f)
        {
            if (pScale <= 0f) pScale = 1f;
            try
            {
                if (attacker == null) return;
                if (!CanFull(targetPos)) return;
                Color c = new Color(0.96f, 0.84f, 0.58f);           // 大地土黄
                // 击停（重击定帧）
                CombatFxHitStop.Request(targetPos, 0.1f);
                // 粗冲击波环（扩张淡出）
                CombatFxCore.Spawn(CombatFxArt.Shocks[2], targetPos, 0.09f, 0.55f, FxLayer.Over, 30)
                    .Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.12f * pScale, 0.26f * pScale);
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
                // v0.59.31：贴地尘浪——4 团软斑向外推并抬升，把"砸下去挤开的空气"画出来。
                //   过去震地只有环 + 石子，中间那层"尘"是空的，所以看起来像两张贴纸叠在一起。
                if (CombatFxArt.Dust != null && CombatFxArt.Dust.Length > 0)
                {
                    Sprite puff = CombatFxArt.Dust[CombatFxArt.Dust.Length - 1];
                    for (int i = 0; i < 4; i++)
                    {
                        float a = (Mathf.PI * 2f / 4f) * i + UnityEngine.Random.Range(-0.25f, 0.25f);
                        Vector2 outv = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                        var dust = FxEase.SpawnThrow(puff, targetPos + outv * 0.2f, 0.3f, 0.5f,
                            FxLayer.Behind, 6, new Color(0.78f, 0.70f, 0.55f, 0.30f),
                            0.22f * pScale, 0.75f * pScale, outv * (1.6f + UnityEngine.Random.Range(0f, 1f)),
                            0.35f, 2.4f, 0f);
                        if (dust != null) dust.YRatio = 0.72f;
                    }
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
