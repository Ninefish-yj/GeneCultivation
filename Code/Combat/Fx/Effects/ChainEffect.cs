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
                CombatFxSound.Play(CombatFxSound.HitMetal, pos);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] ChainArc: " + e.Message);
            }
        }
    }
}
