// ============================================================
// 文件: Effects/SlashEffect.cs
// 归属: CombatFxDirector（战斗演出门面，partial）
// 职责: 速度线与挥击刀光。
// ============================================================
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {
        /// <summary>速度线（CineKit.SpeedLines）：沿打击方向拉出细长光线并反向掠动，冲击速度感。
        /// White 1×1 拉伸 + YRatio 压扁成细条，Rot 定向，Moving 反向制造"高速掠过"。</summary>
        public static void SpeedLines(Vector2 center, Vector2 dir, int n, float life, Color c)
        {
            try
            {
                if (n <= 0) return;
                if (!CanFull(center)) return;
                Vector2 d = dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector2.right;
                Vector2 side = new Vector2(-d.y, d.x);
                float ang = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg - 90f;
                int count = Mathf.Min(n, 10);
                for (int i = 0; i < count; i++)
                {
                    float off = ((i / (float)count) - 0.5f) * 0.5f;   // 垂直方向散布（世界单位）
                    Vector2 p0 = center + side * off - d * UnityEngine.Random.Range(0f, 0.45f);
                    var ln = CombatFxCore.Spawn(CombatFxArt.White, p0, 1f, life * UnityEngine.Random.Range(0.7f, 1.1f), FxLayer.Over, 4);
                    if (ln == null) continue;
                    ln.Color(c, new Color(c.r, c.g, c.b, 0f));
                    ln.Sized(0.55f + UnityEngine.Random.Range(0f, 0.3f), 0.1f);   // X 长度 0.55~0.85 世界单位
                    ln.YRatio = 0.16f;                                             // Y 压扁成细条
                    ln.Rot = ang;
                    ln.Moving(-d * (6f + UnityEngine.Random.Range(0f, 3f)), 0f, 2.5f, 0f);  // 朝反向掠过
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] SpeedLines: " + e.Message);
            }
        }

        /// <summary>御剑剑气斩：攻击者→目标中点横扫月牙剑弧（旋转扫过，修仙剑光），
        /// 再向目标飞射 2 道剑气。适配 MultiShot/Execute 等斩系标签，
        /// 纯特效模拟不碰 AI，与 DashStrike 同级门禁。
        /// </summary>
        public static void SlashArc(Actor attacker, Vector2 targetPos)
        {
            try
            {
                if (attacker == null) return;
                Vector2 from = AnchorOf(attacker, attacker.current_position);
                if (!CanFull(targetPos) || !CanFull(from)) return;
                SlashArcCore(from, targetPos, attacker, 0.075f, true);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] SlashArc: " + e.Message);
            }
        }

        /// <summary>
        /// v0.59.22 指定起点的斩击弧（分身/召唤物从侧向出手用）：
        /// 不读 attacker 的实际站位，只借它的境界与元素色，且默认不挖地形（幻影不该留下真实破坏）。
        /// </summary>
        public static void SlashArcAt(Vector2 from, Vector2 to, Actor owner, Color tint, int tier, bool terrain = false)
        {
            try
            {
                if (!CanFull(to) || !CanFull(from)) return;
                SlashArcCore(from, to, owner, 0.075f, terrain, tint, tier);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] SlashArcAt: " + e.Message);
            }
        }

        private static void SlashArcCore(Vector2 from, Vector2 targetPos, Actor attacker, float sweepTime,
            bool terrain, Color? tintOverride = null, int tierOverride = -1)
        {
            Vector2 dir = targetPos - from;
            float dist = dir.magnitude;
            if (dist < 0.5f) dist = 1f;
            dir /= dist;
            Vector2 mid = (from + targetPos) * 0.5f;
            mid.y += FxAnchors.BodyCenterOffset;
            float baseAng = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            CombatFxSound.Play(CombatFxSound.Whoosh, mid);

            int st = tierOverride >= 0 ? tierOverride : 0;
            if (tierOverride < 0)
            {
                try { st = Code.Data.CultivationData.GetRealmTier(attacker); }
                catch (System.Exception) { }
            }

            // v0.59.21：刀光图元在早前重构中被移除，斩击只剩音效和地形破坏——
            //   这里用程序化弧光补回：扇形沿挥击方向错峰扫出（sweep）+ 命中点一下爆点。
            try
            {
                Color tint = tintOverride ?? Code.Combat.Fx.ElementTraceFx.Primary(attacker);
                float radius = Mathf.Clamp(dist * 0.55f, 0.55f, 1.7f) + 0.2f;
                float sweep = 88f + st * 6f;
                WeaponArc(mid, dir, tint, radius, sweep, st, sweepTime);

                // 命中点：中心爆点先小后过冲（与节拍同帧，作为"刀刃落点"）
                var spark = CombatFxCore.Spawn(CombatFxArt.Burst, targetPos + new Vector2(0f, FxAnchors.BodyCenterOffset),
                    1f / 21f, 0.20f, FxLayer.Top, 72);
                if (spark != null)
                {
                    spark.Sized(0.04f, 0.22f + Mathf.Min(0.14f, st * 0.012f));
                    spark.Punch();
                    spark.Color(tint, new Color(tint.r, tint.g, tint.b, 0f));
                }
            }
            catch (System.Exception e2) { Code.Core.DSDebug.Verbose("[CombatFx] SlashArc art: " + e2.Message); }

            if (!terrain) return;
            try
            {
                if (st >= 5) Code.Combat.DSTerrainDestruction.DestroyTerrain(mid, 2.2f + st * 0.12f, 0.22f,
                    Code.Combat.TerrainDestructionType.Generic, attacker, Code.Combat.DestructionShape.Arc, baseAng);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }
}
