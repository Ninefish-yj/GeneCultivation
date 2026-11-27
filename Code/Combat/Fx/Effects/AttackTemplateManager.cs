// ============================================================
// 文件: AttackTemplateManager.cs
// 职责: 六系异能专属攻击模板（表现层）
// 说明: 按主导原素选择弹道/命中/配色；技能只声明数值与系别，
//       不在招式里手写特效。本期先落地火系与雷系，其余系回退既有演出。
// ============================================================

using System;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class AttackTemplateManager
    {
        private static readonly Color FireCore = new Color(1f, 0.72f, 0.22f);
        private static readonly Color FireEdge = new Color(1f, 0.32f, 0.08f);
        private static readonly Color ThunderCore = new Color(0.92f, 0.97f, 1f);
        private static readonly Color ThunderEdge = new Color(0.35f, 0.62f, 1f);

        public static bool IsFire(Actor by) => ElementTraceFx.ElementId(by) == "fire";
        public static bool IsThunder(Actor by) => ElementTraceFx.ElementId(by) == "thunder";

        /// <summary>招式演出主色：火/雷用专属色，其余沿用原素色→境界色。</summary>
        public static Color FxColor(Actor by, int tier)
        {
            if (IsFire(by)) return FireEdge;
            if (IsThunder(by)) return ThunderEdge;
            return ElementTraceFx.ColorFor(by, new Color(0.85f, 0.90f, 1f));
        }

        private static bool Allowed(Vector2 at)
        {
            if (!Code.Core.PerfGovernor.FxAllowed) return false;
            if (Code.Core.AnnualTickManager.IsHighSpeed) return false;
            return CombatFxDirector.CanFull(at);
        }

        // Sized 使用世界格数时，px 必须按素材帧宽归一化；传 0 会让粒子完全不可见。
        private static float WorldPx(Sprite sprite)
        {
            return sprite != null && sprite.rect.width > 1f ? 1f / sprite.rect.width : 0.01f;
        }

        private static float WorldPx(Sprite[] frames)
        {
            return frames != null && frames.Length > 0 ? WorldPx(frames[0]) : 0.01f;
        }

        /// <summary>
        /// 火系重击：火球弹道（拖尾火星）→ 命中爆炸 + 地面燃烧环。
        /// 返回 true 表示已接管本次演出；不改任何伤害数值。
        /// </summary>
        public static bool TryFireBlast(Actor by, Vector2 from, Vector2 to, int tier)
        {
            if (!IsFire(by)) return false;
            if (!Allowed(to)) return true;

            try
            {
                Vector2 delta = to - from;
                float dist = Mathf.Max(0.5f, delta.magnitude);
                Vector2 dir = delta / dist;
                float travel = Mathf.Clamp(dist / 14f, 0.08f, 0.28f);
                float scale = 0.75f + Mathf.Clamp(tier, 1, 13) * 0.06f;

                // 火球本体：面向飞行方向，前端亮黄、尾端橙红
                Sprite fireballSprite = ElementFxArt.Burst("fire");
                var ball = CombatFxCore.Spawn(fireballSprite, from, WorldPx(fireballSprite), travel + 0.04f, FxLayer.Top, 92);
                if (ball != null)
                {
                    ball.Moving(dir * (dist / travel));
                    ball.FaceVel = true;
                    ball.Sized(0.22f * scale, 0.34f * scale);
                    ball.Color(FireCore, FireEdge, new Color(0.6f, 0.12f, 0.02f, 0f));
                }

                // 拖尾火星：速度略慢、寿命短，形成一条橘红尾迹
                int embers = Mathf.Clamp(4 + tier / 2, 4, 10);
                for (int i = 0; i < embers; i++)
                {
                    Vector2 jitter = new Vector2(UnityEngine.Random.Range(-0.08f, 0.08f), UnityEngine.Random.Range(-0.08f, 0.08f));
                    Sprite[] sparkFrames = ElementFxArt.Sparks("fire");
                    var spark = CombatFxCore.Spawn(sparkFrames, from + jitter, WorldPx(sparkFrames),
                        UnityEngine.Random.Range(travel * 0.5f, travel), FxLayer.Over, 60);
                    if (spark == null) continue;
                    spark.Moving(dir * (dist / travel) * UnityEngine.Random.Range(0.55f, 0.85f)
                                 + new Vector2(-dir.y, dir.x) * UnityEngine.Random.Range(-0.6f, 0.6f));
                    spark.Sized(0.10f * scale, 0.02f);
                    spark.Color(FireCore, FireEdge);
                }

                CombatFxDirector.Schedule(travel, () => FireExplosion(to, scale));
            }
            catch (Exception e) { Code.Core.DSDebug.Verbose("[AttackTemplate] FireBlast: " + e.Message); }
            return true;
        }

        /// <summary>
        /// 通用元素弹道：非火/雷专属模板时，补一枚元素弹丸匀速飞向目标 + 拖尾火星。
        /// 纯表现，不改伤害；抵达命中爆发由编排层现有演出承担。返回 true 表示已补飞行体。
        /// </summary>
        public static bool TryElementProjectile(Actor by, Vector2 from, Vector2 to, int tier)
        {
            if (by == null || !Allowed(to)) return false;
            try
            {
                string el = ElementTraceFx.ElementId(by);
                Sprite body = ElementFxArt.Burst(el);
                if (body == null) return false;

                Vector2 delta = to - from;
                float dist = Mathf.Max(0.5f, delta.magnitude);
                Vector2 dir = delta / dist;
                float travel = Mathf.Clamp(dist / 14f, 0.08f, 0.28f);
                float scale = 0.75f + Mathf.Clamp(tier, 1, 13) * 0.06f;
                Color c = ElementTraceFx.ColorFor(by, new Color(0.85f, 0.90f, 1f));
                Color edge = new Color(c.r, c.g, c.b, 1f);
                Color tail = new Color(c.r, c.g, c.b, 0f);

                var ball = CombatFxCore.Spawn(body, from, WorldPx(body), travel + 0.04f, FxLayer.Top, 92);
                if (ball != null)
                {
                    ball.Moving(dir * (dist / travel));
                    ball.FaceVel = true;
                    ball.Sized(0.22f * scale, 0.34f * scale);
                    ball.Color(c, edge, tail);
                }

                Sprite[] sparks = ElementFxArt.Sparks(el);
                int embers = Mathf.Clamp(3 + tier / 3, 3, 7);
                for (int i = 0; i < embers; i++)
                {
                    Vector2 jitter = new Vector2(UnityEngine.Random.Range(-0.08f, 0.08f), UnityEngine.Random.Range(-0.08f, 0.08f));
                    var spark = CombatFxCore.Spawn(sparks, from + jitter, WorldPx(sparks),
                        UnityEngine.Random.Range(travel * 0.5f, travel), FxLayer.Over, 60);
                    if (spark == null) continue;
                    spark.Moving(dir * (dist / travel) * UnityEngine.Random.Range(0.55f, 0.85f)
                                 + new Vector2(-dir.y, dir.x) * UnityEngine.Random.Range(-0.6f, 0.6f));
                    spark.Sized(0.10f * scale, 0.02f);
                    spark.Color(c, edge);
                }
                return true;
            }
            catch (Exception e) { Code.Core.DSDebug.Verbose("[AttackTemplate] ElementProjectile: " + e.Message); }
            return false;
        }

        private static void FireExplosion(Vector2 at, float scale)
        {
            if (!Allowed(at)) return;
            try
            {
                var burst = FxEase.SpawnEased(ElementFxArt.Burst("fire"), at, 0f, 0.32f, FxLayer.Top, 100,
                    FireCore, 0.35f * scale, 1.15f * scale, 0f);
                if (burst != null) burst.Color(FireCore, FireEdge, new Color(0.5f, 0.1f, 0f, 0f));

                // 地面燃烧环：橙红渐熄，读作"这片地还在烧"
                FxEase.Ring(ElementFxArt.Ring("fire"), at, 0.02f, 0.6f, FxLayer.Ground, 6,
                    new Color(1f, 0.42f, 0.1f, 0.8f), 0.4f * scale, 1.6f * scale);

                for (int i = 0; i < 6; i++)
                {
                    float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    Vector2 vel = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * UnityEngine.Random.Range(1.5f, 3.5f);
                    Sprite[] debrisFrames = ElementFxArt.Sparks("fire");
                    var debris = CombatFxCore.Spawn(debrisFrames, at, WorldPx(debrisFrames), 0.4f, FxLayer.Over, 55);
                    if (debris == null) continue;
                    debris.Moving(vel, 0f, 2.5f);
                    debris.Sized(0.12f, 0.02f);
                    debris.Color(FireCore, FireEdge);
                }
            }
            catch (Exception e) { Code.Core.DSDebug.Verbose("[AttackTemplate] FireExplosion: " + e.Message); }
        }

        /// <summary>
        /// 雷系轰击：抬手 → 天降折线电弧 → 命中麻痹闪光 + 环形电弧。
        /// 返回 true 表示已接管本次演出；不改任何伤害数值。
        /// </summary>
        public static bool TryThunderStrike(Actor by, Vector2 from, Vector2 to, int tier)
        {
            if (!IsThunder(by)) return false;
            if (!Allowed(to)) return true;

            try
            {
                float scale = 0.8f + Mathf.Clamp(tier, 1, 13) * 0.05f;

                // 命中：麻痹白闪 + 雷暴 + 环
                FxEase.SpawnEased(CombatFxArt.White, to, 0f, 0.08f, FxLayer.Top, 98,
                    new Color(0.9f, 0.96f, 1f, 0.85f), 0.3f * scale, 0.7f * scale, 0f);
                FxEase.SpawnEased(ElementFxArt.Burst("thunder"), to, 0f, 0.24f, FxLayer.Top, 100,
                    ThunderCore, 0.3f * scale, 1.0f * scale, 0f);
                FxEase.Ring(ElementFxArt.Ring("thunder"), to, 0.01f, 0.35f, FxLayer.Ground, 6,
                    ThunderEdge, 0.3f * scale, 1.4f * scale);

                // 旁支电弧：向四周弹跳，读作"麻痹扩散"
                Sprite[] arcFrames = ElementFxArt.Sparks("thunder");
                for (int i = 0; i < 4; i++)
                {
                    float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    Vector2 vel = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * UnityEngine.Random.Range(2f, 4f);
                    var arc = CombatFxCore.Spawn(arcFrames, to, WorldPx(arcFrames), 0.22f, FxLayer.Over, 70);
                    if (arc == null) continue;
                    arc.Moving(vel, 0f, 4f);
                    arc.Sized(0.14f, 0.02f);
                    arc.Color(ThunderCore, ThunderEdge);
                }
            }
            catch (Exception e) { Code.Core.DSDebug.Verbose("[AttackTemplate] ThunderStrike: " + e.Message); }
            return true;
        }
    }
}
