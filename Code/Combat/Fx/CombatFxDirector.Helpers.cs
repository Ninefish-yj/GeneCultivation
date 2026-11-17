// ============================================================
// 文件: CombatFxDirector.Helpers.cs
// 职责: 门面内部共享辅助（单道锯齿电弧生成）。
// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {
        /// <summary>单道锯齿电弧：Zap 图元旋转朝向连线（宽=线长，高≈0.35 世界单位）。</summary>
        private static void SpawnZap(Vector2 from, Vector2 to, Color c)
        {
            Vector2 d = to - from;
            float dist = Mathf.Max(0.3f, d.magnitude);
            Vector2 dir = d / dist;
            var zap = CombatFxCore.Spawn(CombatFxArt.Zap, (from + to) * 0.5f, 0.09f, 0.22f, FxLayer.Over, 36);
            if (zap == null) return;
            zap.Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(dist / 9f, dist * 0.05f);
            zap.Rot = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
        }
    }
}
