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
                EnsureArt();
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
                EnsureArt();
                if (attacker == null) return;
                Vector2 from = AnchorOf(attacker, attacker.current_position);
                if (!CanFull(targetPos) || !CanFull(from)) return;
                Vector2 dir = targetPos - from;
                float dist = dir.magnitude;
                if (dist < 0.5f) dist = 1f;
                dir /= dist;
                Vector2 mid = (from + targetPos) * 0.5f;
                mid.y += FxAnchors.BodyCenterOffset;
                float baseAng = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                CombatFxSound.Play(CombatFxSound.Whoosh, mid);
                // 刀光图元已随旧线描图元移除，仅保留音效与地形破坏
                try
                {
                    int st = Code.Data.CultivationData.GetRealmTier(attacker);
                    if (st >= 5) Code.Combat.DSTerrainDestruction.DestroyTerrain(mid, 2.2f + st * 0.12f, 0.22f,
                        Code.Combat.TerrainDestructionType.Generic, attacker, Code.Combat.DestructionShape.Arc, baseAng);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] SlashArc: " + e.Message);
            }
        }
    }
}
