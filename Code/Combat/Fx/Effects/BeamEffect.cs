// ============================================================
// 文件: Effects/BeamEffect.cs
// 归属: CombatFx（元素/形态演出门面，partial）
// 职责: 贯穿光束与穿透判定表现。
// ============================================================
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFx
    {
        /// <summary>v0.28.71：光束穿透——沿一条线打穿所有单位。
        /// 新的敌友规则：敌对 100%、同阵营 30%（`EnableFriendlyFire` 关闭时同阵营 0%）、同族野生 0%。</summary>
        public static int BeamPenetrate(Actor pAttacker, Vector2 pFrom, Vector2 pDir, float pLength, float pWidth, float pDamage, int pTier)
        {
            int hits = 0;
            try
            {
                if (pAttacker == null || pLength <= 0f || pDamage <= 0f) return 0;
                Vector2 d = pDir.sqrMagnitude > 0.0001f ? pDir.normalized : Vector2.right;
                var units = World.world != null ? World.world.units.units_only_alive : null;
                if (units == null) return 0;

                foreach (var u in units)
                {
                    if (u == null || !u.isAlive() || u == pAttacker) continue;
                    Vector2 rel = u.current_position - pFrom;
                    float t = Vector2.Dot(rel, d);
                    if (t < 0f || t > pLength) continue;
                    float perp = Mathf.Abs(Vector2.Dot(rel, new Vector2(-d.y, d.x)));
                    if (perp > Mathf.Max(0.4f, pWidth)) continue;

                    float mul;
                    // v0.30.0：只打真正敌对（同王国为友，未敌对的野生/中立不吃穿透）
                    bool hostile = false;
                    try { hostile = pAttacker.kingdom != null && u.kingdom != null && pAttacker.kingdom.isEnemy(u.kingdom); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    if (!hostile) continue;
                    if (!CombatTargeting.SameSide(pAttacker, u)) mul = 1f;
                    else if (Code.Compat.ZergCompat.IsZerg(pAttacker) && Code.Compat.ZergCompat.IsZerg(u)) mul = 0f;  // 同族虫群：不伤
                    else mul = Code.Core.GeneCultivationConfig.EnableFriendlyFire ? 0.3f : 0f;   // 同阵营：三成或零

                    if (mul <= 0f) continue;
                    try
                    {
                        u.getHit(pDamage * mul, false, AttackType.Other, pAttacker, false, false, true);
                        hits++;
                    }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            return hits;
        }
    }
}
