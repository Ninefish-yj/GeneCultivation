// ============================================================
// 文件: Effects/CastEffect.cs
// 归属: CombatFxDirector（战斗演出门面，partial）
// 职责: 施法爆发与地形冲击波。
// ============================================================
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {
        public static void SpellBurst(Actor actor, Vector2 pos, int tier)
        {
            if (_suppressSpellBurst > 0) return;
            if (!Code.Core.PerfGovernor.FxAllowed) return;   // v0.47.26：UltraLow 档省掉演出计算
            try
            {
                EnsureArt();
                if (actor != null) Code.Core.DSDebug.Verbose($"[FX] SpellBurst {actor.getName()} pos=({pos.x:F1},{pos.y:F1}) tier={tier}");
                if (!CanFull(pos)) return;
                // v0.18.91：技能释放从单位身体中心爆开（脚底+0.17），原贴脚底/悬头顶
                pos.y += FxAnchors.BodyCenterOffset;
                // v0.28.37：技能演出回归"基因原素"路线——有原素就用原素主色
                Color c = ElementTraceFx.ColorFor(actor, TierColor(tier));
        // v0.28.98：再叠一层"该超能专属"的签名演出
        try { CombatFx.PlayForPrototype(actor, pos, tier, TierColor(tier)); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                // v0.28.32：12 阶以上叠"碎片风暴"（原创碎片图元 + 三段式汇聚）
                try { if (tier >= 12) ShardStormFx.Play(pos, c, tier); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                // v0.28.26：按原素选动漫图元（火→火焰、冰→冰爆、雷→电弧），高阶追加光束                // v0.28.26：按原素选动漫图元（火→火焰、冰→冰爆、雷→电弧），高阶追加光束
                try
                {
                    string elId = ElementTraceFx.ElementId(actor);
                    // v0.40.0：普通攻击命中不再铺法阵——物理打击用命中图元/碎屑即可，
                    // 法阵只留给"施法型技能 / 领域型技能 / 常驻光环"（见 PrototypeSkillTable 与 DomainAuraFx）
                    // 元素爆点缩到主体内，避免遮挡
                    CombatFxManga.ElementBurst(pos, c, tier, elId);
                    if (tier >= 12) CombatFxManga.Beam(pos, c, tier);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                // v0.28.24：漫画分镜语法——高阶/大伤害叠"白闪 + 集中线 + 强调记号"
                try
                {
                    if (tier >= 9) CombatFxManga.Emphasis(pos, c, tier);
                    if (tier >= 11) CombatFx.Shockwave(pos, c, tier, 2.2f);   // v0.37.2: no white flash
                    CombatFxManga.Sparkle(pos, c, tier);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            // v0.28.0：基因原素路线——纹路 + 元素残留
                // 中心光斑（快速收缩；px=0.08×帧宽21→1.68×size，目标 1.6→0.6 世界单位，v0.26.18 ×2）
                CombatFxCore.Spawn(CombatFxArt.Burst, pos, 0.08f, 0.25f, FxLayer.Over, 30)
                    .Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.2f, 0.12f);
                // 命中星 2-3 颗（旋转发散；px=0.1×帧宽17→1.7×size，目标 1.0→0.4，v0.26.18 ×2）
                int stars = 2 + Mathf.Min(1, tier / 6);
                for (int i = 0; i < stars; i++)
                {
                    float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    float spd = UnityEngine.Random.Range(4f, 9f);
                    CombatFxCore.Spawn(CombatFxArt.HitStars[UnityEngine.Random.Range(0, CombatFxArt.HitStars.Length)],
                        pos, 0.1f, 0.4f, FxLayer.Top, 40)
                        .Color(c).Sized(0.058f, 0.024f)
                        .Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * spd, 0f, 2f, 0f);
                }
                // 火花迸发（数量随境界；px=0.1×帧宽9→0.9×size，目标 0.7→0.3，v0.26.18 ×2）
                int sparks = 3 + Mathf.Min(6, tier / 2);
                for (int i = 0; i < sparks; i++)
                {
                    float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    float spd = UnityEngine.Random.Range(2f, 7f + tier);
                    float life = UnityEngine.Random.Range(0.2f, 0.5f);
                    CombatFxCore.Spawn(CombatFxArt.Sparks[UnityEngine.Random.Range(0, CombatFxArt.Sparks.Length)],
                        pos, 0.1f, life, FxLayer.Top, 45)
                        .Color(c, new Color(c.r, c.g, c.b, 0f))
                        .Sized(0.02f, 0.01f)
                        .Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * spd, UnityEngine.Random.Range(1f, 3f), 1.5f, 0f);
                }
                CombatFxSound.Play(tier >= 6 ? CombatFxSound.Powerup : CombatFxSound.Whoosh, pos);
                if (tier >= 8)
                {
                    CombatFxHitStop.Request(pos, Mathf.Min(0.16f, 0.06f + 0.01f * tier));
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] SpellBurst: " + e.Message);
            }
        }

        public static void Shockwave(Vector2 pos, float radius)
        {
            // v0.28.26：碎裂图元 + 网点底纹（重击/地形破坏的分镜感）
            try { CombatFxManga.Shatter(pos, new Color(0.95f, 0.9f, 0.8f), radius); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }   // v0.33.2：网点底纹移除
            try
            {
                EnsureArt();
                if (!CanFull(pos)) return;
                float cap = Mathf.Min(radius, 60f); // 演出尺寸封顶（v0.18.88 40→60，破坏规模同步放大，特效跟上破坏力）
            // v0.21.30 尺寸重标：Sized=世界宽起止，px×100 换算后命中爆炸环 1.2~3 世界单位（掀地不遮屏）
            float capW = Mathf.Min(4f, 1.4f + cap * 0.2f);
                // 地面细环（扩张淡出）
                int ringIdx = cap >= 25f ? 2 : (cap >= 12f ? 1 : 0);
                CombatFxCore.Spawn(CombatFxArt.Rings[ringIdx], pos, 0.1f, 0.55f, FxLayer.Ground, 10)
                    .Color(new Color(0.85f, 0.75f, 0.5f, 0f), new Color(0.6f, 0.5f, 0.3f, 0f))
                    .Sized(capW * 0.1f, capW * 0.16f);
                // 粗冲击环（高亮、快速扩张）
                int shkIdx = cap >= 25f ? 2 : (cap >= 12f ? 1 : 0);
                CombatFxCore.Spawn(CombatFxArt.Shocks[shkIdx], pos, 0.1f, 0.4f, FxLayer.Top, 30)
                    .Color(new Color(1f, 0.95f, 0.6f), new Color(1f, 0.75f, 0.3f, 0f))
                    .Sized(capW * 0.1f, capW * 0.15f);
                // 碎石扬起（带重力回落）
                for (int i = 0; i < 6 + (int)(cap * 0.4f); i++)
                {
                    float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    float spd = UnityEngine.Random.Range(1.5f, 4f);
                    CombatFxCore.Spawn(CombatFxArt.Debris[UnityEngine.Random.Range(0, CombatFxArt.Debris.Length)],
                        pos, 0.09f, UnityEngine.Random.Range(0.3f, 0.7f), FxLayer.Top, 40)
                        .Color(new Color(0.7f, 0.6f, 0.45f)).Sized(0.06f, 0.03f)
                        .Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * spd, UnityEngine.Random.Range(3f, 7f), 0.8f, 8f);
                }
                // 尘土软斑
                CombatFxCore.Spawn(CombatFxArt.Dust[3], pos, 0.1f, 0.7f, FxLayer.Behind, 5)
                    .Color(new Color(0.8f, 0.75f, 0.65f, 0f), new Color(0.6f, 0.55f, 0.45f, 0f))
                    .Sized(capW * 0.1f, capW * 0.2f);
                CombatFxSound.Play(radius >= 20f ? CombatFxSound.ExplosionSmall : CombatFxSound.DropImpact, pos);
                if (radius >= 20f) CombatFxHitStop.Request(pos, 0.12f);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] Shockwave: " + e.Message);
            }
        }
    }
}
