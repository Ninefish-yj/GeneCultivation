// ============================================================
// 特效统一入口（v0.28.67）
// 目的：终结"特效调用散落在 10+ 文件、改一处漏三处"的结构问题。
// 新代码只允许调用本门面；旧代码逐步改为转发（本文件已接管
// FxChoreography 的编排入口与原素化图元）。
// ============================================================

using UnityEngine;

namespace Code.Combat.Fx
{
    public static class CombatFx
    {
        /// <summary>唯一编排入口：招式形态 + 原素 + 阶位 + 位置</summary>
        public static void Play(FxForm pForm, Vector2 pPos, Color pColor, int pTier, string pElement = null)
        {
            FxChoreography.Play(pForm, pPos, pColor, pTier, pElement);
            VanillaBase(pPos, pColor, pTier, pElement);   // v0.28.91：原版特效兜底，确保一定看得见
        }

        /// <summary>能力职能（v0.28.68）：决定"这套特效该不该出现"</summary>
        public enum Role { Attack, Heal, Buff, Shield, Summon, Domain, Mobility }

        /// <summary>按职能分派特效——治疗/护盾/召唤/位移不再放爆炸、碎裂、白闪</summary>
        public static void PlayForRole(Role pRole, Vector2 pPos, Color pColor, int pTier, string pElement)
        {
            try
            {
                switch (pRole)
                {
                    case Role.Heal:
                    case Role.Buff:
                        {
                            // 柔光上升 + 低频环，无碎裂无白闪
                            var ring = CombatFxCore.Spawn(ElementFxArt.Ring(pElement), pPos, 1f / 96f, 0.7f, FxLayer.Ground, 30);
                            if (ring != null)
                            {
                                ring.Sized(0.6f, 1.4f);
                                ring.Color(new Color(pColor.r, pColor.g, pColor.b, 0.55f), new Color(pColor.r, pColor.g, pColor.b, 0f));
                            }
                            int n = 3 + pTier / 2;
                            for (int i = 0; i < n; i++)
                            {
                                float ox = UnityEngine.Random.Range(-0.8f, 0.8f);
                                var m = CombatFxCore.Spawn(ElementFxArt.Sparks(pElement)[i % 3],
                                    pPos + new Vector2(ox, -0.2f), 1f / 32f, 0.9f, FxLayer.Top, 18);
                                if (m == null) continue;
                                m.Sized(0.16f, 0.05f);
                                m.Color(new Color(pColor.r, pColor.g, pColor.b, 0.85f), new Color(pColor.r, pColor.g, pColor.b, 0f));
                                m.Moving(new Vector2(0f, 1.1f), 0f, 1.2f, 0f);
                            }
                            break;
                        }
                    case Role.Shield:
                        {
                            // 波纹护壳：只允许环，不允许爆点
                            for (int i = 0; i < 2; i++)
                            {
                                var r = CombatFxCore.Spawn(ElementFxArt.Ring(pElement), pPos, 1f / 96f, 0.5f + i * 0.15f, FxLayer.Behind, 24 - i);
                                if (r == null) continue;
                                r.Sized(0.8f + i * 0.3f, 1.2f + i * 0.4f);
                                r.Color(new Color(pColor.r, pColor.g, pColor.b, 0.5f), new Color(pColor.r, pColor.g, pColor.b, 0f));
                            }
                            break;
                        }
                    case Role.Summon:
                    case Role.Domain:
                        {
                            // 地面纹路 + 缓升粒子；禁止集中线/碎裂
                            SigilDomain(pPos, pElement, pColor, pTier, 1.2f + pTier * 0.25f, 1.4f);   // v0.28.69：场域法阵按半径铺开
                            int n = 4 + pTier;
                            for (int i = 0; i < n; i++)
                            {
                                float ang = Mathf.PI * 2f / n * i;
                                Vector2 sp = pPos + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * (1.2f + pTier * 0.05f);
                                var m = CombatFxCore.Spawn(ElementFxArt.Sparks(pElement)[i % 3], sp, 1f / 32f, 0.85f, FxLayer.Over, 16);
                                if (m == null) continue;
                                m.Sized(0.14f, 0.04f);
                                m.Color(new Color(pColor.r, pColor.g, pColor.b, 0.8f), new Color(pColor.r, pColor.g, pColor.b, 0f));
                                m.Moving(new Vector2(0f, 0.8f), 0f, 1f, 0f);
                            }
                            break;
                        }
                    case Role.Mobility:
                        {
                            Focus(pPos, pColor, pTier, pElement, 1.2f);
                            try { CombatFxManga.Poof(pPos, pColor); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }   // v0.28.96：接上原本没被调用的 Poof
                            var dashRing = CombatFxCore.Spawn(ElementFxArt.Ring(pElement), pPos, 1f / 96f, 0.3f, FxLayer.Ground, 22);
                            if (dashRing != null)
                            {
                                dashRing.Sized(0.5f, 0.9f);
                                dashRing.Color(new Color(pColor.r, pColor.g, pColor.b, 0.4f), new Color(pColor.r, pColor.g, pColor.b, 0f));
                            }
                            break;
                        }
                    default:
                        Play(FxForm.Heavy, pPos, pColor, pTier, pElement);
                        break;
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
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
                        u.getHit(pDamage * mul, false, AttackType.Other, pAttacker, true, false, false);
                        hits++;
                    }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            return hits;
        }
        /// <summary>场域/纹路解锁阶位：6 阶"场域者"起才有场地类表现</summary>
        public const int DomainUnlockTier = 6;

        /// <summary>v0.28.72：**每阶都有地形改动**——半径/概率按阶位给定，纹理用该阶特效图元</summary>
        public static void ApplyTerrain(Vector2 pPos, int pTier, string pElement, Actor pCaster, float pScale = 1f)
        {
            // v0.47.0：高倍速下地形演出整体跳过（每次命中都要全图遮罩采样 + 多趟格子遍历，
            // 是命中链上最重的一块；高倍速玩家看的是世界演化而不是地面焦痕）
            if (Code.Core.AnnualTickManager.IsHighSpeed) return;
            try
            {
                int t = Mathf.Clamp(pTier, 1, 13);
                // v0.28.76：节流——同一格 1.5s 内只破坏一次，且 40% 概率直接跳过（否则每击都算遮罩会拖垮粒子预算）
                int cellKey = Mathf.RoundToInt(pPos.x) * 73856093 ^ Mathf.RoundToInt(pPos.y) * 19349663;
                float nowT = Time.realtimeSinceStartup;
                float lastT;
                if (DSTerrainDestruction.TerrainCooldown.TryGetValue(cellKey, out lastT) && nowT - lastT < 0.6f) return;
                if (UnityEngine.Random.value < 0.1f) return;  // v0.44.2：从40%降到10%——玩家反馈"地形破坏太差了"
                DSTerrainDestruction.TerrainCooldown[cellKey] = nowT;
                // 逐阶半径（格）：1 阶只有焦痕，13 阶才有大坑
                // v0.28.82：半径与特效尺寸统一来自 CombatBalance 定义表
                float radius = CombatBalance.Of(t).TerrainRadius * Mathf.Max(0.5f, pScale) * 1.5f;  // v0.44.2：放大1.5倍
                float chance = 0.50f + t * 0.04f;  // v0.44.2：提高破坏概率——1阶50%，高阶必破坏
                // v0.44.3：火系元素打出去直接变岩浆
                var destroyType = pElement == "fire" ? TerrainDestructionType.FireLava : TerrainDestructionType.Generic;
                Sprite mask = ElementFxArt.Burst(pElement ?? "");
                if (mask != null)
                    DSTerrainDestruction.DestroyTerrainMasked(mask, pPos, radius, chance, destroyType, pCaster);
                else
                    DSTerrainDestruction.DestroyTerrain(pPos, radius, chance, destroyType, pCaster);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
        /// <summary>v0.29.5：按原素借用不同原版天灾——火→陨石（真实 Meteorite），雷/光→闪电，土→陨石，风/水→闪电（近似）
        /// 天灾本身会改地形/点燃/伤害，属于"世界状态"，在 2D 与 3D 视角都有效。</summary>
        public static void VanillaDisasterByElement(Vector2 pPos, int pTier, string pElement, Actor pCaster)
        {
            try
            {
                if (World.world == null) return;
                // v0.30.2：天灾**必须落在目标身上**，绝不落在施法者脚下（否则就是"自己砸自己"）
                Vector2 at = pPos;
                Actor atk = pCaster;
                if (atk != null)
                {
                    Actor tgt = atk.attack_target as Actor;
                    if (tgt == null || !tgt.isAlive()) return;        // 没有真实目标就不放天灾
                    bool hostile = atk.kingdom != null && tgt.kingdom != null && atk.kingdom.isEnemy(tgt.kingdom);
                    if (!hostile) return;                              // 只对敌对目标放
                    at = tgt.current_position;
                }
                WorldTile tile = World.world.GetTileSimple((int)at.x, (int)at.y);
                if (tile == null) return;
                string el = pElement ?? "";
                if (el == "fire" || el == "earth" || el == "metal")
                {
                    Meteorite.spawnMeteoriteDisaster(tile, null);      // 不传施法者：避免伤害归属与自我命中
                    return;
                }
                VanillaDisaster(at, pTier, el);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>v0.28.87：借用原版天灾做演出（目前接闪电；雷系/11 阶+ 的终极技调用）</summary>
        public static void VanillaDisaster(Vector2 pPos, int pTier, string pElement)
        {
            try
            {
                if (World.world == null) return;
                bool thunder = pElement == "thunder" || pElement == "light";
                if (!thunder && pTier < 11) return;   // 非雷系只在 11 阶+ 借用
                WorldTile tile = World.world.GetTileSimple((int)pPos.x, (int)pPos.y);
                if (tile == null) return;
                // v0.41.2：用户要求去掉原版闪电（MapBox.spawnLightning*）
                // if (pTier >= 12) MapBox.spawnLightningBig(tile, 0.9f);
                // else MapBox.spawnLightningMedium(tile, 0.7f);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
        /// <summary>v0.28.88：陨石造陆（"陨石填海"）——原版陨石只会砸出坑/烧焦，**不会造陆**；
        /// 这里先复用原版陨石的伤害与火焰，再把冲击圈的液体/深坑抬成陆地，
        /// 于是观感是"一块陆地被砸出来"。</summary>
        public static void MeteorFill(Vector2 pPos, int pTier, Actor pCaster)
        {
            try
            {
                if (World.world == null) return;
                WorldTile tile = World.world.GetTileSimple((int)pPos.x, (int)pPos.y);
                if (tile == null) return;

                // ① 原版陨石冲击（坑 + 火 + 烟）
                try
                {
                    TerraformOptions opt = AssetManager.terraform.get("meteorite");
                    if (opt != null) MapAction.damageWorld(tile, 3 + pTier / 3, opt, pCaster);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                // ② 把冲击圈抬成陆地（这就是"造陆"的部分）
                int radius = Mathf.Clamp(3 + pTier / 2, 4, 12);
                Code.Realm.RealmAbilities.ReshapeLandAt(pPos, radius);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
        /// <summary>v0.28.91：用**原版特效系统**播一层（保证可见，不依赖我们自定义排序层/精灵）。
        /// 自家图元负责形状，原版负责"一定看得见"。</summary>
        /// <summary>
        /// v0.35.0：**受击专用**演出（与"施法/被动/突破"完全分开）。
        /// 特征：短、碎、向外炸的小火花 + 一圈急促冲击环 + 地面裂纹，没有光束/纹章/白闪。
        /// </summary>
        public static void PlayHit(Vector2 pPos, Color pColor, int pTier, float pDamage)
        {
            try
            {
                int tier = Mathf.Clamp(pTier, 1, 13);
                float s = 0.55f + tier * 0.055f;
                int sparks = pDamage >= 800f ? 7 : 4;
                for (int i = 0; i < sparks; i++)
                {
                    float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    var p = FxEase.SpawnEased(CombatFxArt.Sparks[i % CombatFxArt.Sparks.Length],
                        pPos, 0.05f, 0.22f, FxLayer.Top, 30, pColor, 0.03f, 0.01f, 0.1f);
                    if (p == null) continue;
                    p.Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * (1.6f + s), 0f, 0.2f, 0f);
                }
                FxEase.Ring(CombatFxArt.Shocks[0], pPos, 0.06f, 0.20f, FxLayer.Top, 16, pColor, 0.35f, 0.9f * s);
                // 地面小裂纹（受击落地感），与施法的纹章不同
                FxEase.SpawnEased(CombatFxArt.Crack, pPos, 0.05f, 0.35f, FxLayer.Ground, 4,
                    new Color(0.30f, 0.26f, 0.24f, 0.65f), 0.35f, 0.8f * s, 0f);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>
        /// v0.35.5: deep-awakening seal - a single hexagon glyph, no white bars, no spark spam.
        /// One-shot, follows the actor for a short fade, size is body-scaled.
        /// </summary>
        public static void HexSeal(Vector2 pPos, Color pColor, int pTier, float pScaleMul = 1f)
        {
            try
            {
                var glyph = CombatFxGlyphs.Get("art_glyph_hexseal");
                if (glyph == null) return;
                float s = (0.85f + Mathf.Clamp(pTier, 1, 13) * 0.05f) * Mathf.Max(0.5f, pScaleMul);
                var p = CombatFxCore.Spawn(glyph, pPos + new Vector2(0f, 0.18f), 1f / 64f, 1.15f, FxLayer.Top, 32);
                if (p == null) return;
                p.Sized(s, s);
                p.Color(new Color(pColor.r, pColor.g, pColor.b, 0.85f), new Color(pColor.r, pColor.g, pColor.b, 0f));
                p.Spin = 18f;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>v0.33.1：空间撕裂演出——纵向锯齿缝 + 碎屑向内吸 + 缝口高光。</summary>
        public static void SpaceTear(Vector2 pPos, Color pColor, int pTier)
        {
            try
            {
                var glyph = CombatFxGlyphs.Get("art_glyph_spacetear");
                if (glyph == null) return;
                float s = 1.1f + Mathf.Clamp(pTier, 1, 13) * 0.07f;
                var p = CombatFxCore.Spawn(glyph, pPos + new Vector2(0f, 0.2f), 1f / 64f, 0.9f, FxLayer.Cine, 40);
                if (p != null)
                {
                    p.Sized(s * 0.85f, s * 1.35f);          // 竖长：像被撕开的缝
                    p.Color(new Color(pColor.r, pColor.g, pColor.b, 0.9f), new Color(pColor.r, pColor.g, pColor.b, 0f));
                    p.Spin = 0f;
                }
                // 碎屑向缝里吸（不是向外炸）
                for (int i = 0; i < 10; i++)
                {
                    var sh = FxEase.SpawnEased(CombatFxArt.Sparks[i % CombatFxArt.Sparks.Length],
                        pPos + new Vector2(UnityEngine.Random.Range(-1.1f, 1.1f), UnityEngine.Random.Range(-1.3f, 1.3f)),
                        0.05f, 0.5f, FxLayer.Cine, 26, pColor, 0.05f, 0.01f, 0.2f);
                    if (sh == null) continue;
                    Vector2 toSeam = (pPos - sh.Pos) * 0.9f;
                    sh.Moving(toSeam, 0f, 0.45f, 0f);
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        public static void VanillaBase(Vector2 pPos, Color pColor, int pTier, string pElement)
        {
            try
            {
                if (World.world == null) return;
                if (pTier < 6) return;   // v0.29.1：低阶不再叠原版爆炸，降低光污染
                // v0.33.2：彻底移除原版 cast_top_*（竖向红色/蓝色光柱，丑且不合语境）→ 只用爆炸型
                string fx = pTier >= 12 ? "fx_plasma_ball_explosion" : "fx_fireball_explosion";
                EffectsLibrary.spawnAt(fx, new Vector3(pPos.x, pPos.y, 0f), Mathf.Lerp(0.35f, 0.85f, Mathf.Clamp01(pTier / 13f)));
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
        /// <summary>v0.28.98：按"超能身份 × 阶位"播一套签名演出（方案 B 的表现层）。
        /// 不同超能即使同阶同原素，形态/纹路/规模也不同。</summary>
        public static void PlayForPrototype(Actor pActor, Vector2 pPos, int pTier, Color pFallback)
        {
            try
            {
                var prof = PrototypeFxProfileTable.For(pActor, pTier);
                Color c = ElementTraceFx.ColorFor(pActor, pFallback);
                Play(prof.Form, pPos, c, pTier, prof.Element);
                if (pTier >= DomainUnlockTier) SigilDomain(pPos, prof.Motif, c, pTier, 1.3f + pTier * 0.22f, 1.2f);

                // v0.29.5：小类二级图元——同大类的火/冰/雷…各有独立第二层形状
                try
                {
                    string sub = null;
                    var def = Code.Realm.Prototype.PrototypeRegistry.GetForActor(pActor);
                    if (def != null) sub = def.SubCategory;
                    var v = PrototypeVariantArt.Variant(sub, pTier);
                    if (v != null)
                    {
                        var vp = CombatFxCore.Spawn(v, pPos, 1f / 96f, 0.5f, FxLayer.Over, 46);
                        if (vp != null)
                        {
                            float s = 1.0f + pTier * 0.06f;
                            // v0.36.0：高频超能的专属细化 —— 同一小类里，不同超能也有各自的朝向/旋向/尺寸
                            int pid = (def != null && def.Id != null) ? def.Id.GetHashCode() : 0;   // v0.36.0: stable per-prototype seed
                            uint h = unchecked((uint)(pid * 2654435761));
                            vp.Sized(s * (0.72f + (h % 7) * 0.02f), s * (1.10f + (h >> 3) % 5 * 0.03f));
                            vp.Color(new Color(c.r, c.g, c.b, 0.72f), new Color(c.r, c.g, c.b, 0f));
                            vp.Rot = (h % 360);
                            vp.Spin = ((h >> 8) % 2 == 0 ? 1f : -1f) * (22f + (h >> 4) % 24);
                        }
                    }
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
        /// <summary>原素碎裂（替代共用 MangaShatter）</summary>
        public static void Shatter(Vector2 pPos, Color pColor, int pTier, string pElement, float pRadius)
        {
            try
            {
                var p = CombatFxCore.Spawn(ElementFxArt.Shatter(pElement), pPos, 1f / 128f,
                    0.3f + Mathf.Min(0.25f, pTier * 0.015f), FxLayer.Ground, 60);
                if (p == null) return;
                p.Sized(pRadius * 0.8f, pRadius * 1.1f);
                p.Color(pColor, new Color(pColor.r, pColor.g, pColor.b, 0f));
                p.Rot = UnityEngine.Random.Range(0f, 360f);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>原素集中线（替代共用 SpeedLine）</summary>
        public static void Focus(Vector2 pPos, Color pColor, int pTier, string pElement, float pScale = 1.6f)
        {
            // v0.37.2: "集中线"改成真正的冲击波——两圈由内向外扩散的环，不再画放射白线
            Shockwave(pPos, pColor, pTier, pScale);
            Shockwave(pPos, pColor, pTier, pScale * 0.62f);
        }

        /// <summary>
        /// v0.37.2: 冲击波（扩散环）。半径从 0.2 格扩到 pScale，0.45 秒内淡出，两层厚度不同。
        /// 这才是"爆炸/重击"该有的形状：环向外推，而不是从中心射出一堆直线。
        /// </summary>
        public static void Shockwave(Vector2 pPos, Color pColor, int pTier, float pScale = 1.6f)
        {
            try
            {
                float s0 = Mathf.Clamp(pScale, 0.4f, 3.2f);
                FxEase.Ring(CombatFxArt.Shocks[1], pPos, 0.06f, 0.45f, FxLayer.Top, 18,
                    new Color(pColor.r, pColor.g, pColor.b, 0.55f), s0 * 0.22f, s0);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>网点底纹（保留原版网点，但由门面统一发）</summary>
        public static void Halftone(Vector2 pPos, Color pColor, float pRadius)
        {
            // v0.30.7：网点底纹已停用——大面积圆点非常抢眼、把画面糊成灰底，用户明确不要
            return;
        }

        /// <summary>场域法阵（半径可控）；pCategory = 超能大类，决定基础纹样（v0.40.0）</summary>
        public static void SigilDomain(Vector2 pPos, string pElement, Color pColor, int pTier, float pRadius, float pLife = 1.4f, string pCategory = null)
        {
            try { ElementSigilFx.ShowDomain(pPos, pElement, pColor, pTier, pRadius, pLife, pCategory); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>地面纹路；pCategory = 超能大类，决定基础纹样（v0.40.0）</summary>
        public static void Sigil(Vector2 pPos, string pElement, Color pColor, int pTier, float pLife = 0.9f, string pCategory = null)
        {
            try { ElementSigilFx.Show(pPos, pElement, pColor, pTier, pLife, pCategory); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }
}
