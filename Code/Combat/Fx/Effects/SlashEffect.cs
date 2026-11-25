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
        public static void SlashArc(Actor attacker, Vector2 targetPos, float pScale = 1f)
        {
            try
            {
                if (attacker == null) return;
                Vector2 from = AnchorOf(attacker, attacker.current_position);
                if (!CanFull(targetPos) || !CanFull(from)) return;
                SlashArcCore(from, targetPos, attacker, 0.075f, true, null, -1, pScale);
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
            bool terrain, Color? tintOverride = null, int tierOverride = -1, float pScale = 1f)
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
                float radius = (Mathf.Clamp(dist * 0.55f, 0.55f, 1.7f) + 0.2f) * pScale;
                float sweep = 88f + st * 6f;
                WeaponArc(mid, dir, tint, radius, sweep, st, sweepTime);

                // v0.59.27：连续主刀光帧书——薄而锋利的弧刃，起笔生长→最亮带电光→散逸淡出，
                // 叠在 WeaponArc 拖尾弧之上；帧间连续、末帧全透明，不做静态弧段错峰式的形状跳变。
                // 外部手绘帧书优先：按主导原素选换色目录；素材未入库 Play 返回 null，回退程序化帧书。
                string extFxId = SelectSlashArcFxId(attacker);
                bool extBlade = extFxId != null
                    && ExternalFxPlayer.Play(extFxId, mid, radius * 1.2f, order: 35) != null;

                if (!extBlade)
                {
                    var slash = CombatFxArt.Flipbook(FxFlipKind.SlashArc);
                    if (slash.Ready)
                    {
                        Sprite f0 = slash.Frames[0];
                        float designW = f0.rect.width * 100f / Mathf.Max(1f, f0.pixelsPerUnit);
                        float px = designW > 1f ? 1f / designW : 0.1f;
                        float slashLife = slash.Frames.Length / Mathf.Max(0.01f, slash.Fps);
                        // v0.59.31：剑气从攻击者身前往目标飞（带初速+阻力），
                        //   不再钉在中点原地播放——"飞出去"是贴纸感最直接的解法。
                        Vector2 start = from + dir * Mathf.Min(dist * 0.25f, 1.2f);
                        float flySpd = Mathf.Clamp(dist * 2.2f, 3f, 14f);
                        var blade = FxEase.SpawnThrow(slash.Frames, start, px, slashLife, FxLayer.Top, 35, tint,
                            radius * 0.55f, radius * 0.68f, dir * flySpd, 0.15f, 2.6f, 0f);
                        if (blade != null)
                        {
                            blade.Fps = slash.Fps;
                            blade.Loop = slash.Loop;
                            blade.Rot = baseAng;
                        }
                    }
                }

                // 命中点：v0.59.33 外部帧书优先（gc_blast_burst，Additive 中性白底，
                // 运行时按元素 tint 染色）；素材缺失回退程序化 BlastBurst 帧书，再回退静态 Burst。
                Vector2 sparkPos = targetPos + new Vector2(0f, FxAnchors.BodyCenterOffset);
                if (ExternalFxPlayer.Play("gc_blast_burst", sparkPos, 0.85f, FxLayer.Top, tint: tint, order: 72) == null)
                {
                    var sparkBook = CombatFxArt.Flipbook(FxFlipKind.BlastBurst);
                    CombatFxParticle spark = sparkBook.Ready
                        ? CombatFxCore.Spawn(sparkBook.Frames, sparkPos, 1f / 21f, 0.20f, FxLayer.Top, 72)
                        : CombatFxCore.Spawn(CombatFxArt.Burst, sparkPos, 1f / 21f, 0.20f, FxLayer.Top, 72);
                    if (spark != null)
                    {
                        spark.Fps = 0f;   // 帧书全长贴合 0.20s 寿命
                        spark.Sized(0.04f, 0.22f + Mathf.Min(0.14f, st * 0.012f));
                        spark.Punch();
                        spark.Color(tint, new Color(tint.r, tint.g, tint.b, 0f));
                        // 落点火花顺着刀势推一下：接上"刀锋还在往前走"的动量
                        spark.Moving(dir * 1.4f, 0.45f, 3.2f, 0f);
                    }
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

        /// <summary>
        /// 弧形斩外部手绘帧书选色：按主导原素映射换色目录。素材未入库时 Play 返回 null，自动回退程序化帧书。
        /// 青系（风/冰/水）→ cyan；血 → red；魂/暗/雷 → purple；金 → gray；其余不挂外部帧书。
        /// </summary>
        private static string SelectSlashArcFxId(Actor attacker)
        {
            string el;
            try { el = ElementTraceFx.ElementId(attacker); }
            catch (System.Exception) { return null; }
            switch (el)
            {
                case "wind":
                case "ice":
                case "water": return "gc_slash_arc_cyan";
                case "blood": return "gc_slash_arc_red";
                case "spirit":
                case "dark":
                case "thunder": return "gc_slash_arc_purple";
                case "metal": return "gc_slash_arc_gray";
                default: return null;
            }
        }
    }
}
