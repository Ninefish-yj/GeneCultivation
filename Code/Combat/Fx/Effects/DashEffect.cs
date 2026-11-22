// ============================================================
// 文件: Effects/DashEffect.cs
// 归属: CombatFxDirector（战斗演出门面，partial）
// 职责: 突进、残影与拖影。
// ============================================================
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {
        /// <summary>超能战斗动作演出（v0.18.66，突进/残影/受击反应编排，纯特效模拟不碰 AI）：
        /// 攻击者→目标 冲刺拖影光点链 + 攻击者原位置残影淡出 + 目标命中环。
        /// 出镜率由调用方（AbilityFx 50% 门禁）控制，这里只做门禁 + 预算。
        /// </summary>
        public static void DashStrike(Actor attacker, Vector2 targetPos)
        {
            try
            {
                if (attacker == null) return;
                Vector2 from = AnchorOf(attacker, attacker.current_position);
                if (!CanFull(targetPos) || !CanFull(from)) return;
                // v0.18.91：演出高度对准身体中心（脚底+0.17），拖影/残影/命中环不再贴地或悬头顶
                from.y += FxAnchors.BodyCenterOffset;
                targetPos.y += FxAnchors.BodyCenterOffset;
                // v0.28.37：突进取攻击者原素色
                Color c = ElementTraceFx.ColorFor(attacker, new Color(1f, 0.95f, 0.75f));
                // v0.28.36：突进改走编排表（刀光 + 速度线 + 尾迹 + 命中环）
                CombatFx.Play(FxForm.Lunge, targetPos, c, Code.Data.CultivationData.GetRealmTier(attacker), ElementTraceFx.ElementId(attacker));
                try { CombatFx.ApplyTerrain(targetPos, Code.Data.CultivationData.GetRealmTier(attacker), ElementTraceFx.PrimaryElement(attacker), attacker, 1f); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                CombatFxSound.Play(CombatFxSound.Whoosh, targetPos);
                // v0.28.39：突进沿途直线破坏（顺着冲刺方向撕开一条）
                try
                {
                    int dt = Code.Data.CultivationData.GetRealmTier(attacker);
                    if (dt >= 7) Code.Combat.DSTerrainDestruction.DestroyTerrain(targetPos, Mathf.Max(1.6f, (targetPos - from).magnitude * 0.6f), 0.25f,
                        Code.Combat.TerrainDestructionType.Generic, attacker, Code.Combat.DestructionShape.Line,
                        Mathf.Atan2((targetPos - from).y, (targetPos - from).x) * Mathf.Rad2Deg);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                // 真突进：攻击者本体朝目标前冲（视觉偏移，AI 无感）
                ActorDash(attacker, targetPos - from, Mathf.Min(0.55f, (targetPos - from).magnitude * 0.35f));
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] DashStrike: " + e.Message);
            }
        }

        public static void Smear(Actor a, Vector2 from, Vector2 to, Color tint)
        {
            try
            {
                if (a == null || a.asset == null) return;
                Vector2 d = to - from;
                if (d.sqrMagnitude < 0.04f) return;
                float ang = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg - 90f;
                Sprite s = UnitSprite(a);
                if (s == null) return;
                float ppu = s.pixelsPerUnit > 1f ? s.pixelsPerUnit : 100f;
                float scale = Mathf.Max(0.3f, (float)a.asset.actor_size / 13f);
                for (int i = 0; i < 3; i++)
                {
                    float k = 1f - i * 0.3f;
                    Vector2 p = Vector2.Lerp(from, to, k);
                    if (!CanFull(p)) continue;
                    var p2 = CombatFxCore.Spawn(s, p + new Vector2(0f, FxAnchors.BodyCenterOffset), 1f / ppu, 0.14f + 0.05f * i, FxLayer.Behind, 2);
                    if (p2 == null) continue;
                    p2.Rot = ang;
                    p2.Color(new Color(tint.r, tint.g, tint.b, 0.45f * k), new Color(tint.r, tint.g, tint.b, 0f));
                    p2.Sized(scale * (1f + 0.1f * i), scale * (0.85f));
                }
            }
            catch (Exception) { }
        }

        /// <summary>单位剪影残影（Ghost/Afterimage）：单位当前精灵做半透明淡出幻影。
        /// 与 DashStrike 的光点拖影不同——这是"单位本体形状"的残影，突进/闪现最出效果。</summary>
        public static void Afterimage(Actor a, Vector2 pos, float alpha, float life, Color tint)
        {
            try
            {
                if (a == null || a.asset == null) return;
                if (!CanFull(pos)) return;
                Sprite s = UnitSprite(a);
                if (s == null) return;
                float ppu = s.pixelsPerUnit > 1f ? s.pixelsPerUnit : 100f;
                float px = 1f / ppu;
                float scale = Mathf.Max(0.3f, (float)a.asset.actor_size / 13f);   // 与 AbilityFx 同口径
                pos.y += FxAnchors.BodyCenterOffset;                                                     // 身体中心对齐
                var p = CombatFxCore.Spawn(s, pos, px, life, FxLayer.Behind, 3);
                if (p == null) return;
                p.Color(new Color(tint.r, tint.g, tint.b, alpha), new Color(tint.r, tint.g, tint.b, 0f));
                p.Sized(scale, scale);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] Afterimage: " + e.Message);
            }
        }

        public static void AfterimageTrail(Actor a, Vector2 from, Vector2 to, int count, float alpha, Color tint)
        {
            try
            {
                if (a == null || count <= 0) return;
                float dist = Vector2.Distance(from, to);
                if (dist < 0.35f) return;
                int n = Mathf.Min(count, 5);
                for (int i = 0; i < n; i++)
                {
                    float t = 1f - (float)i / n;
                    Vector2 p = Vector2.Lerp(from, to, t);
                    Afterimage(a, p, alpha * (0.22f + 0.78f * t), 0.3f + 0.18f * t, tint);
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] AfterimageTrail: " + e.Message);
            }
        }

        /// <summary>v0.57.0 武器弧光拖尾：沿挥击扇形铺 5~7 段加法弧，形成动漫式刀光轨迹。</summary>
        public static void WeaponArc(Vector2 center, Vector2 dir, Color tint, float radius, float sweepDeg, int tier,
            float sweepTime = 0f)
        {
            try
            {
                if (!CanFull(center)) return;
                Sprite arc = CombatFxArt.AtomArc;
                if (arc == null) return;
                float designW = arc.rect.width * 100f / Mathf.Max(1f, arc.pixelsPerUnit);
                float px = designW > 1f ? 1f / designW : 0.1f;
                float baseAng = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                int n = tier >= 11 ? 7 : (tier >= 7 ? 6 : 5);
                for (int i = 0; i < n; i++)
                {
                    float t = n > 1 ? i / (n - 1f) : 0f;
                    float ang = (baseAng - sweepDeg * 0.5f + sweepDeg * t) * Mathf.Deg2Rad;
                    Vector2 off = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * radius * 0.55f;
                    CombatFxParticle p = CombatFxCore.Spawn(arc, center + off, px, 0.10f + 0.12f * (1f - t),
                        FxLayer.Top, 40 + i);
                    if (p == null) continue;
                    p.Rot = ang * Mathf.Rad2Deg + 90f;
                    p.Sized(radius * 0.45f, radius * (0.65f + 0.25f * t));
                    // v0.59.21 扫掠模式：sweepTime>0 时按扇形顺序错峰点亮，
                    //   前段先亮、后段跟上，读起来是"刀锋扫过"而不是"扇形同时闪一下"。
                    if (sweepTime > 0f)
                    {
                        p.Delay = sweepTime * t;
                        p.Color(new Color(tint.r, tint.g, tint.b, 0.30f + 0.40f * t),
                                new Color(tint.r, tint.g, tint.b, 0f));
                    }
                    else
                    {
                        p.Color(new Color(tint.r, tint.g, tint.b, 0.55f * (1f - t * 0.5f)),
                                new Color(tint.r, tint.g, tint.b, 0f));
                    }
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] WeaponArc: " + e.Message);
            }
        }
    }
}
