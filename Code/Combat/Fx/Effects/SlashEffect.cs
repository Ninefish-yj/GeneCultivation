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
            // v0.28.26：真·新月刀光图元（MangaSlash），角度对齐攻击方向
            try
            {
                Vector2 _sd = targetPos - AnchorOf(attacker, attacker.current_position);
                if (_sd.sqrMagnitude > 0.0001f)
                    CombatFxManga.Slash(targetPos, Mathf.Atan2(_sd.y, _sd.x) * Mathf.Rad2Deg, ElementTraceFx.ColorFor(attacker, TierColor(Code.Data.CultivationData.GetRealmTier(attacker))), Code.Data.CultivationData.GetRealmTier(attacker));
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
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
                // v0.18.91：剑弧/剑气对准身体中心高度（脚底+0.17），不再悬在头顶
                mid.y += FxAnchors.BodyCenterOffset;
                // v0.28.37：剑气取攻击者原素色（冰=青、火=橙、雷=紫）
                Color c = ElementTraceFx.ColorFor(attacker, new Color(0.82f, 0.93f, 1f));
                float baseAng = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                // v0.27.60 漫画斩击：主弧用 MangaSlash（粗月牙+尾部速度线），2 段叠扫（大→小）
                for (int i = 0; i < 2; i++)
                {
                    float t = i / 2f;
                    var arc = CombatFxCore.Spawn(CombatFxArt.MangaSlash, mid, 0.08f, 0.3f - t * 0.1f, FxLayer.Over, 32);
                    if (arc == null) continue;
                    arc.Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.13f, 0.05f);
                    arc.Rot = baseAng - 90f + (t - 0.5f) * 70f;     // 弧面朝向目标，从一侧扫向另一侧
                    arc.Spin = (1f - t) * 55f;
                }
                // 旧版 Slash 补第 3 段细弧（保留厚度感）
                var arc3 = CombatFxCore.Spawn(CombatFxArt.Slash, mid, 0.08f, 0.2f, FxLayer.Over, 32);
                if (arc3 != null)
                {
                    arc3.Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.13f, 0.05f);
                    arc3.Rot = baseAng - 90f + 35f;
                    arc3.Spin = 25f;
                }
                // v0.27.60 漫画速度线（斩击轨迹尾流，贴斩击方向）
                var sl = CombatFxCore.Spawn(CombatFxArt.MangaSpeedLines[1], mid, 0.07f, 0.25f, FxLayer.Behind, 4);
                if (sl != null)
                {
                    sl.Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.10f, 0.16f);
                    sl.Rot = baseAng + 90f;
                    sl.Spin = 20f;
                }
                // 剑气飞射：2 道 Blade 朝目标（从身体中上部飞出）
                Vector2 origin = from + new Vector2(0f, FxAnchors.BodyCenterOffset);
                for (int i = 0; i < 2; i++)
                {
                    Vector2 off = new Vector2(dir.y, -dir.x) * (i == 0 ? -0.35f : 0.35f);
                    Vector2 bFrom = origin + off;
                    Vector2 bDir = targetPos - bFrom;
                    if (bDir.magnitude < 0.2f) bDir = dir;
                    var blade = CombatFxCore.Spawn(CombatFxArt.Blade, bFrom, 0.1f, 0.42f, FxLayer.Over, 35);
                    if (blade == null) continue;
                    blade.Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.042f, 0.016f)
                         .Moving(bDir.normalized * (Mathf.Max(0.6f, bDir.magnitude) / 0.4f), 0f, 1.2f, 0f);
                    blade.Rot = Mathf.Atan2(bDir.y, bDir.x) * Mathf.Rad2Deg - 90f;
                }
                CombatFxSound.Play(CombatFxSound.Whoosh, mid);
                // v0.28.39：地形破坏顺着刀光——扇形弧，不再是一个圆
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
