// ============================================================
// 文件: Effects/ChainEffect.cs
// 归属: CombatFxDirector（战斗演出门面，partial）
// 职责: 连锁电弧。
// ============================================================
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {
        /// <summary>雷法电链：命中处放射 2~3 道锯齿电弧（短闪电，表现溅射连锁）。
        /// 适配 Chain 标签（引擎已实现 30% 溅射伤害，这里是溅射的视觉呈现）。
        /// 纯视觉方案，不遍历单位（避免依赖不确定的原版遍历 API）。
        /// </summary>
        public static void ChainArc(Actor victim)
        {
            try
            {
                EnsureArt();
                if (victim == null || !victim.isAlive()) return;
                Vector2 pos = AnchorOf(victim, victim.current_position);
                if (!CanFull(pos)) return;
                // v0.18.91：电弧从身体中心放射（脚底+0.17），原贴脚底弧光被地面截断
                pos.y += FxAnchors.BodyCenterOffset;
                Color c = new Color(0.55f, 0.82f, 1f);              // 雷蓝
                int arcs = 2 + UnityEngine.Random.Range(0, 2);
                for (int i = 0; i < arcs; i++)
                {
                    float a = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    float len = UnityEngine.Random.Range(1.5f, 2.6f);
                    Vector2 dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                    // 每道电弧拆 2 段（中段抖动，贴合 Zap 折线观感）
                    Vector2 mid = pos + dir * len * 0.5f + new Vector2(
                        UnityEngine.Random.Range(-0.4f, 0.4f), UnityEngine.Random.Range(-0.4f, 0.4f));
                    SpawnZap(pos, mid, c);
                    SpawnZap(mid, pos + dir * len, c);
                }
                // v0.27.60 卡通闪电主雷（粗锯齿+分支，垂直劈落点缀）
                var bolt = CombatFxCore.Spawn(CombatFxArt.ToonBolt, pos, 0.09f, 0.25f, FxLayer.Over, 37);
                if (bolt != null)
                {
                    bolt.Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.10f, 0.22f);
                    bolt.Rot = UnityEngine.Random.Range(0f, 360f);
                }
                CombatFxSound.Play(CombatFxSound.HitMetal, pos);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] ChainArc: " + e.Message);
            }
        }
    }
}
