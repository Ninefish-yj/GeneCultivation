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
                bool domain = false, shock = false, slowMo = false;

                // 五级境界演出（贴合境界名与定义；v0.27.58 整体缩小两倍）
                if (tier <= 3)      { scale = 0.275f; pillar = new Color(1f, 0.9f, 0.5f); }   // 2-3 入门·E级/D级：小光柱（1阶觉醒走 PlayAwakeningGlimmer）
                else if (tier <= 6) { scale = 0.5f;   pillar = new Color(0.55f, 0.8f, 1f); domain = true; }  // 4-6 蜕变·基因突变/B级/场域：蓝柱+场域环
                else if (tier <= 9) { scale = 0.625f; pillar = new Color(1f, 0.95f, 0.7f); shock = true; }   // 7-9 升华·具象/加冕/天灾：金白大柱+冲击波
                else if (tier <= 12){ scale = 0.75f;  pillar = new Color(0.75f, 0.7f, 1f); shock = true; slowMo = true; } // 10-12 权能·使徒/登神/不朽：紫金柱+慢动作
                else                { scale = 0.95f; pillar = new Color(1f, 0.85f, 0.25f); shock = true; slowMo = true; } // 13 超神降世：白金光柱+慢动作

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

                // 场域扩散环（4-6阶：基因突变/场域定义 → 蓝色场域环）
                if (domain)
                {
                    Code.Combat.Fx.CombatFxDirector.DomainCircle(pos, 1.2f * scale, pillar);
                }

                // 冲击波（7阶+：能量具象/加冕称号/天灾降临 → 大地冲击）
                if (shock)
                {
                    Code.Combat.Fx.CombatFxDirector.Shockwave(pos, 1.6f * scale);
                }

                // 慢动作仪式感（10阶+：使徒进化/登神圣化/真神不朽/超神降世）。
                // 突破不再请求相机震屏；天地异象级震屏仅留给陨石/撕裂等大场面。
                if (slowMo)
                {
                    Code.Combat.Fx.CombatFxCinema.SlowMo(0.35f, 0.28f);
                    // v1.0.4：镜头单程推近到突破者身上，到位即停、结束不回拉（配置可关）。
                    // 屏外单位由 Play 内部自行跳过，避免把镜头推到一个空画面。
                    Code.Combat.Fx.BreakthroughCameraFx.Play(actor, tier);
                }

                // 13阶超神降世：二次冲击波错开（天地级威压）
                if (tier >= 13)
                {
                    Code.Combat.Fx.CombatFxDirector.Schedule(0.18f, () =>
                    {
                        if (World.world == null) return;
                        Code.Combat.Fx.CombatFxDirector.Shockwave(pos, 2.2f * scale);
                    });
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
                var sparksArr = Code.Combat.Fx.CombatFxArt.Sparks;
                if (sparksArr == null || sparksArr.Length == 0) return;

                // 双螺旋与星芒图元已随旧线描图元移除，仅保留贴身星点
                // 3 颗基因星点贴螺旋上升（短距离，不冲天）
                for (int i = 0; i < 3; i++)
                {
                    var sp = Code.Combat.Fx.CombatFxCore.Spawn(
                        sparksArr[UnityEngine.Random.Range(0, sparksArr.Length)],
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
