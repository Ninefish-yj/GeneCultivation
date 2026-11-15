// ============================================================
// 文件: Code/Realm/RealmBreakthroughFx.cs
// 职责: 突破/觉醒的纯演出（光柱、符文法阵、粒子、镜头）；不含任何业务判定。
// 说明: v0.47.21 从 RealmJudge 整块抽出，RealmJudge.PlayBreakthroughAscension 保留门面。
// ============================================================

using System.Collections.Generic;
using Code.Core;
using Code.UI;
using UnityEngine;

namespace Code.Realm
{
    public static class RealmBreakthroughFx
    {        public static void PlayBreakthroughAscension(Actor actor, int tier)
        {
            try
            {
                if (actor == null || !actor.isAlive()) return;
                if (World.world == null || !MapBox.isRenderGameplay()) return;
                // v0.47.9：高倍速下突破/觉醒演出整体跳过（纯观感）。
                // 觉醒在高倍速下会连续发生，每次都要构造多段图元/精灵数组，是 GC 与单帧尖刺的来源之一。
                if (Code.Core.AnnualTickManager.IsHighSpeed) return;

                Vector2 pos = actor.current_position;

                // v0.27.52 觉醒（1阶）：基因双螺旋初醒微光——非圆贴身，不复用冲天光柱/法阵/圆环
                if (tier == 1)
                {
                    PlayAwakeningGlimmer(pos);
                    return;
                }

                float scale;
                Color pillar;
                bool domain = false, shock = false, shake = false;
                bool sigil = false; // v0.27.52 2-3阶：基因双螺旋光带（非圆图案）

                // 五级境界演出（贴合境界名与定义；v0.27.58 整体缩小两倍）
                if (tier <= 3)      { scale = 0.275f; pillar = new Color(1f, 0.9f, 0.5f); sigil = true; }   // 2-3 入门·E级/D级：小光柱+脚下符文法阵（1阶觉醒走 PlayAwakeningGlimmer）
                else if (tier <= 6) { scale = 0.5f;   pillar = new Color(0.55f, 0.8f, 1f); domain = true; }  // 4-6 蜕变·基因突变/B级/场域：蓝柱+场域环
                else if (tier <= 9) { scale = 0.625f; pillar = new Color(1f, 0.95f, 0.7f); shock = true; }   // 7-9 升华·具象/加冕/天灾：金白大柱+冲击波
                else if (tier <= 12){ scale = 0.75f;  pillar = new Color(0.75f, 0.7f, 1f); shock = true; shake = true; } // 10-12 权能·使徒/登神/不朽：紫金柱+震屏慢动作
                else                { scale = 0.95f; pillar = new Color(1f, 0.85f, 0.25f); shock = true; shake = true; } // 13 超神降世：白金光柱+天地级

                // 中央白核光柱（Burst 竖直拉伸，光柱核心）
                var core = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.Burst,
                    pos + new Vector2(0f, 0.2f), 0.08f, 0.55f, Code.Combat.Fx.FxLayer.Over, 11);
                if (core != null)
                {
                    core.Sized(0.18f * scale, 1.5f * scale);
                    core.Color(new Color(1f, 1f, 1f, 0.95f), pillar, new Color(0f, 0f, 0f, 0f));
                    core.Spin = (UnityEngine.Random.value - 0.5f) * 40f;
                    core.Fps = 10f;
                }

                // v0.27.59 漫画爆裂星芒：白核锯齿长芒爆开（2-13阶主爆发核心，随境界缩放）
                var manga = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.MangaBurstStar,
                    pos + new Vector2(0f, 0.15f), 0.012f, 0.5f, Code.Combat.Fx.FxLayer.Over, 13);
                if (manga != null)
                {
                    manga.Sized(0.6f * scale, 1.2f * scale);
                    manga.Spin = (UnityEngine.Random.value - 0.5f) * 60f;
                    manga.Fps = 12f;
                    manga.Color(new Color(1f, 1f, 1f, 0.95f), pillar, new Color(0f, 0f, 0f, 0f));
                }

                // 主光柱：火焰升腾（SoulFlame 竖长上升）
                var pillarP = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.SoulFlame,
                    pos + new Vector2(0f, 0.3f), 1f / 31f, 1.4f, Code.Combat.Fx.FxLayer.Over, 9);
                if (pillarP != null)
                {
                    pillarP.Sized(0.5f * scale, 2.8f * scale);
                    pillarP.Moving(new Vector2(0f, 1.6f * scale), 0.5f, 0.9f, 0f);
                    pillarP.Color(pillar, new Color(pillar.r, pillar.g, pillar.b, 0.35f), new Color(0f, 0f, 0f, 0f));
                    pillarP.Spin = (UnityEngine.Random.value - 0.5f) * 60f;
                }

                // 外层光雾（更大更淡，光柱轮廓）
                var halo = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.SoulFlame,
                    pos + new Vector2(0f, 0.4f), 1f / 31f, 1.2f, Code.Combat.Fx.FxLayer.Over, 8);
                if (halo != null)
                {
                    halo.Sized(1.0f * scale, 3.2f * scale);
                    halo.Moving(new Vector2(0f, 0.8f * scale), 0.4f, 0.9f, 0f);
                    halo.Color(new Color(pillar.r, pillar.g, pillar.b, 0.5f), new Color(pillar.r, pillar.g, pillar.b, 0.12f), new Color(0f, 0f, 0f, 0f));
                    halo.Spin = (UnityEngine.Random.value - 0.5f) * 30f;
                }

                // 星屑（上升粒子，数量随境界）
                int sparks = 4 + Mathf.Min(6, tier / 2);
                for (int i = 0; i < sparks; i++)
                {
                    var sp = Code.Combat.Fx.CombatFxCore.Spawn(
                        Code.Combat.Fx.CombatFxArt.Sparks[UnityEngine.Random.Range(0, Code.Combat.Fx.CombatFxArt.Sparks.Length)],
                        pos + new Vector2((UnityEngine.Random.value - 0.5f) * scale, 0.1f),
                        0.1f, UnityEngine.Random.Range(0.6f, 1.1f), Code.Combat.Fx.FxLayer.Over, 12);
                    if (sp != null)
                    {
                        sp.Sized(0.03f * scale, 0.015f * scale);
                        sp.Moving(new Vector2((UnityEngine.Random.value - 0.5f) * 1.5f, UnityEngine.Random.Range(2.5f, 5f) * scale), 0f, 0.6f, 0f);
                        sp.Color(pillar, new Color(pillar.r, pillar.g, pillar.b, 0f));
                    }
                }

                // v0.27.52 2-3阶：基因双螺旋光带贴身升起（非圆图案，替代符文法阵环）
                if (sigil)
                {
                    var sig = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.GeneHelix,
                        pos + new Vector2(0f, 0.06f), 0.004f, 0.55f, Code.Combat.Fx.FxLayer.Over, 10);
                    if (sig != null)
                    {
                        sig.Sized(0.5f, 0.675f); // v0.27.58 缩小两倍
                        sig.Moving(new Vector2(0f, 0.225f), 0f, 0.8f, 0f); // v0.27.58 上升距离同步减半
                        sig.Spin = 0f;
                        sig.Fps = 13f;
                        sig.Color(new Color(1f, 0.92f, 0.55f, 0.9f), new Color(1f, 0.88f, 0.5f, 0.2f), new Color(0f, 0f, 0f, 0f));
                    }
                }

                // 场域扩散环（4-6阶：基因突变/场域定义 → 蓝色场域环）
                if (domain)
                {
                    Code.Combat.Fx.CombatFxDirector.DomainCircle(pos, 1.2f * scale, pillar);

                    // v0.27.59 漫画集中线：领域威压背景（24 根聚焦放射线，淡）
                    var fc = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.MangaFocusLines,
                        pos, 0.01f, 0.6f, Code.Combat.Fx.FxLayer.Ground, 4);
                    if (fc != null)
                    {
                        fc.Sized(1.0f * scale, 1.6f * scale);
                        fc.Spin = (UnityEngine.Random.value - 0.5f) * 40f;
                        fc.Fps = 10f;
                        fc.Color(new Color(pillar.r, pillar.g, pillar.b, 0.45f), new Color(pillar.r, pillar.g, pillar.b, 0f), new Color(0f, 0f, 0f, 0f));
                    }
                }

                // 冲击波（7阶+：能量具象/加冕称号/天灾降临 → 大地冲击）
                if (shock)
                {
                    Code.Combat.Fx.CombatFxDirector.Shockwave(pos, 1.6f * scale);

                    // v0.27.59 漫画冲击环+速度线：震荡波叠加日漫冲击符号
                    var ir = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.MangaImpactRing,
                        pos, 0.012f, 0.45f, Code.Combat.Fx.FxLayer.Over, 14);
                    if (ir != null)
                    {
                        ir.Sized(0.9f * scale, 1.4f * scale);
                        ir.Spin = 10f;
                        ir.Fps = 12f;
                        ir.Color(new Color(1f, 1f, 1f, 0.8f), pillar, new Color(0f, 0f, 0f, 0f));
                    }
                    var sl = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.MangaSpeedLines[1],
                        pos, 0.01f, 0.4f, Code.Combat.Fx.FxLayer.Ground, 5);
                    if (sl != null)
                    {
                        sl.Sized(0.8f * scale, 1.3f * scale);
                        sl.Spin = (UnityEngine.Random.value - 0.5f) * 60f;
                        sl.Fps = 14f;
                        sl.Color(new Color(pillar.r, pillar.g, pillar.b, 0.5f), new Color(pillar.r, pillar.g, pillar.b, 0f), new Color(0f, 0f, 0f, 0f));
                    }
                }

                // 震屏+慢动作（10阶+：使徒进化/登神圣化/真神不朽/超神降世 → 天地异象级）
                if (shake)
                {
                    Code.Realm.RealmAbilities.BigSceneFxAt(pos, 1.8f * scale);

                    // v0.27.59 卡通闪电：登神级天雷（粗锯齿折线+双分支）
                    var bolt = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.ToonBolt,
                        pos + new Vector2(0f, 0.3f), 0.008f, 0.35f, Code.Combat.Fx.FxLayer.Over, 15);
                    if (bolt != null)
                    {
                        bolt.Sized(0.5f * scale, 1.3f * scale);
                        bolt.Spin = (UnityEngine.Random.value - 0.5f) * 25f;
                        bolt.Fps = 15f;
                        bolt.Color(new Color(1f, 1f, 1f, 0.9f), new Color(1f, 0.9f, 0.5f, 0f), new Color(0f, 0f, 0f, 0f));
                    }
                }

                // 13阶超神降世：二次冲击波错开（天地级威压）+ 漫画烟云 + 拟声框
                if (tier >= 13)
                {
                    Code.Combat.Fx.CombatFxDirector.Schedule(0.18f, () =>
                    {
                        if (World.world == null) return;
                        Code.Combat.Fx.CombatFxDirector.Shockwave(pos, 2.2f * scale);
                    });
                    // 漫画烟云（爆炸余烬）
                    var cld = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.MangaCloud,
                        pos + new Vector2(0f, 0.25f), 0.015f, 0.8f, Code.Combat.Fx.FxLayer.Over, 12);
                    if (cld != null)
                    {
                        cld.Sized(0.7f * scale, 1.1f * scale);
                        cld.Moving(new Vector2(0f, 0.3f * scale), 0.2f, 0.5f, 0f);
                        cld.Fps = 10f;
                        cld.Color(new Color(1f, 1f, 1f, 0.7f), new Color(1f, 0.9f, 0.5f, 0f), new Color(0f, 0f, 0f, 0f));
                    }
                    // 拟声框（大招定格边框）
                    var fr = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.ImpactFrame,
                        pos, 0.01f, 0.4f, Code.Combat.Fx.FxLayer.Over, 16);
                    if (fr != null)
                    {
                        fr.Sized(0.8f * scale, 1.5f * scale);
                        fr.Spin = (UnityEngine.Random.value - 0.5f) * 30f;
                        fr.Fps = 12f;
                        fr.Color(new Color(1f, 1f, 1f, 0.85f), pillar, new Color(0f, 0f, 0f, 0f));
                    }
                }
            }
            catch (System.Exception ascEx)
            {
                Code.Core.DSDebug.Warning("[GeneCultivation] 突破升级动画异常: " + ascEx.Message);
            }
        }

        /// <summary>v0.27.52 觉醒初醒微光（1阶）：基因双螺旋光带从脚下升起（DNA 双链+碱基对，非圆贴身图案）+ 3 基因星点——完全去掉环/法阵/光晕，收敛且贴"基因觉醒"主题。</summary>
        internal static void PlayAwakeningGlimmer(Vector2 pos)
        {
            try
            {
                // v0.27.52 核心：基因双螺旋光带（非圆图案，从脚下升到胸口，总视觉高度≈0.6 世界单位）
                var helix = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.GeneHelix,
                    pos + new Vector2(0f, 0.06f), 0.004f, 0.55f, Code.Combat.Fx.FxLayer.Over, 10);
                if (helix != null)
                {
                    helix.Sized(0.425f, 0.55f); // v0.27.58 缩小两倍（宽≈0.22→0.28 单位，贴身）
                    helix.Moving(new Vector2(0f, 0.16f), 0f, 0.75f, 0f); // v0.27.58 上升距离同步减半
                    helix.Spin = 0f;
                    helix.Fps = 15f;
                    helix.Color(new Color(1f, 0.93f, 0.6f, 0.95f), new Color(1f, 0.88f, 0.5f, 0.25f), new Color(0f, 0f, 0f, 0f));
                }

                // v0.27.59 漫画觉醒微闪：贴身白核星芒（极小不铺屏，收敛在角色身周）
                var mg = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.MangaBurstStar,
                    pos + new Vector2(0f, 0.10f), 0.01f, 0.35f, Code.Combat.Fx.FxLayer.Over, 13);
                if (mg != null)
                {
                    mg.Sized(0.24f, 0.36f);
                    mg.Spin = (UnityEngine.Random.value - 0.5f) * 90f;
                    mg.Fps = 14f;
                    mg.Color(new Color(1f, 0.95f, 0.7f, 0.85f), new Color(1f, 0.9f, 0.5f, 0f), new Color(0f, 0f, 0f, 0f));
                }

                // 3 颗基因星点贴螺旋上升（短距离，不冲天）
                for (int i = 0; i < 3; i++)
                {
                    var sp = Code.Combat.Fx.CombatFxCore.Spawn(
                        Code.Combat.Fx.CombatFxArt.Sparks[UnityEngine.Random.Range(0, Code.Combat.Fx.CombatFxArt.Sparks.Length)],
                        pos + new Vector2((UnityEngine.Random.value - 0.5f) * 0.30f, 0.12f),
                        0.03f, UnityEngine.Random.Range(0.5f, 0.8f), Code.Combat.Fx.FxLayer.Over, 12);
                    if (sp != null)
                    {
                        sp.Sized(0.3f, 0.15f); // v0.27.58 缩小两倍
                        sp.Moving(new Vector2((UnityEngine.Random.value - 0.5f) * 0.3f, UnityEngine.Random.Range(0.275f, 0.45f)), 0f, 0.6f, 0f); // v0.27.58 上升距离同步减半
                        sp.Color(new Color(1f, 0.9f, 0.5f), new Color(1f, 0.85f, 0.4f, 0f));
                    }
                }
            }
            catch (System.Exception glEx)
            {
                Code.Core.DSDebug.Warning("[GeneCultivation] 觉醒初醒微光异常: " + glEx.Message);
            }
        }
    }
}
