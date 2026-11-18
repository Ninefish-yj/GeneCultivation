// ============================================================
// 文件: AbilityFx.Entry.cs
// 职责: 超能演出入口与索引（门禁、播放规模、形态帧、标签→图元映射）。
// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Realm.Prototype;

namespace Code.Combat.Fx
{
    public static partial class AbilityFx
    {
        public static void PlayAbilityFx(Actor self, Actor other, PrototypeDef def, bool attack, bool force = false)
        {
            if (!Enabled || def == null || self == null) return;
            // v0.47.0：高倍速下超能演出整体跳过（单次 25~32 个粒子，按命中数放大）
            if (Code.Core.AnnualTickManager.IsHighSpeed) return;
            // v0.26.111：表现层可降级——帧率低时按 PerfGovernor 档位少播/不播（数据层不受影响）
            if (!force && !Code.Core.PerfGovernor.SpawnHitVfx) return;
            if (!attack && !self.isAlive()) return;
            Actor anchor = attack ? (other != null && other.isAlive() ? other : self) : self;
            Vector2 pos = FlyAnchor(anchor);
            if (World.world == null || World.world.GetTileSimple((int)pos.x, (int)pos.y) == null) return;
            if (!force && UnityEngine.Random.value > 0.5f) return;   // 50% 出镜率

            float scale = UnitScale(anchor);
            // v0.26.81：超能特效尺寸跟随境界「作用范围」放大——低阶小而精、高阶大而压迫；
            // 上限 1.8 倍（再大就遮视野）；命中爆本身已有自己的 tierScale，避免二次放大
            int fxTier = Code.Data.CultivationData.GetRealmTier(self);
            float rangeScale = Mathf.Clamp(1f + (fxTier - 1) * 0.06f, 1f, 1.8f);
            float scaleArea = scale * rangeScale;
            Color tint = DeriveTint(def, self);   // v0.18.92 超能专属派生色（基准标签色×超能id哈希）

            // v0.27.17 海水蒸发（用户反馈"你怎么不会蒸发海水"）：命中水面（液体地块）时附加蒸发演出
            // ——蒸汽腾起 + 白雾环 + 水面白化沸腾，程序化图元零素材成本
            try
            {
                WorldTile gTile = World.world.GetTileSimple((int)pos.x, (int)pos.y);
                if (gTile != null && gTile.Type != null && gTile.Type.liquid)
                {
                    SpawnWaterEvaporate(pos, scale, tint);
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[AbilityFx] liquid: " + dsEx.Message); }

            if (attack)
            {
                // ---- 攻击：v0.21.27 超能级规格分发（每超能专属形态×特效类型）----
                // Kind: 0爆发 1投射 2领域 3召唤 4附着 5强化（攻击时强化也按爆发表现）
                AbilityFxSpec spec = LookupSpec(def);
                GlyphShape? gIdx = spec != null ? spec.GlyphIdx : (GlyphShape?)null;
                Sprite[] glyph = PrototypeFramesFor(def, gIdx);
                int seed = StableSeed(def.Id);
                int kind = spec != null ? spec.Kind : 0;
                // v0.25.83 高品阶分级（冲击环/大场面/尺寸放大共用）
                int hitTier = Code.Data.CultivationData.GetRealmTier(self);
                if (glyph != null)
                {
                    if (kind == 1)
                    {
                        SpawnProjectile(def, FlyAnchor(self), pos, scaleArea, tint);
                        SpawnGlyphBurst(glyph, pos, scale, tint, seed, kind, hitTier);
                    }
                    else if (kind == 2)
                    {
                        SpawnField(glyph, pos, scaleArea, tint, seed);
                        SpawnGlyphBurst(glyph, pos, scale, tint, seed, kind, hitTier);
                    }
                    else if (kind == 3)
                    {
                        SpawnSummon(glyph, pos, scaleArea, tint, seed);
                        SpawnGlyphBurst(glyph, pos, scale, tint, seed, kind, hitTier);
                    }
                    else if (kind == 4)
                    {
                        SpawnGlyphBurst(glyph, pos, scale, tint, seed, kind, hitTier);
                        SpawnAttach(glyph, anchor, scaleArea, tint, seed);
                    }
                    else
                    {
                        SpawnGlyphBurst(glyph, pos, scale, tint, seed, kind, hitTier);
                    }
                }

                // v0.27.29 超能流派印记：命中脚下短暂浮现专属形态印记（每超能形态唯一，派生色，
                // 与浮光膜同源但铺在地面、随命中一闪——超能单位区别于修炼流的独特标识）
                try
                {
                    if (glyph != null && glyph.Length > 0)
                    {
                        float iw = glyph[0].rect.width;
                        float ipx = iw > 0f ? 1f / iw : 1f / 128f;
                        var imprint = CombatFxCore.Spawn(glyph, pos, ipx, 0.9f, FxLayer.Ground, 9);
                        if (imprint != null)
                        {
                            imprint.Sized(scaleArea * 1.6f, scaleArea * 1.6f);
                            imprint.Color(tint, new Color(tint.r, tint.g, tint.b, 0f));
                            imprint.Spin = 25f;                     // 印记成形旋转
                        }
                    }
                }
                catch (System.Exception dsExImprint) { Code.Core.DSDebug.Verbose("[AbilityFx] 流派印记: " + dsExImprint.Message); }

                // v0.25.83：命中冲击环降频——专属形态已足够辨识，环仅作点缀
                // （轻击约 45% 出环，7 阶+ 必出保打击感），解决"满屏圈圈"观感。
                bool showRing = hitTier >= 7 || UnityEngine.Random.value <= 0.45f;
                if (showRing)
                {
                    // 命中冲击环（扩张淡出，贴合目标体型，细环不遮视野）
                    var ring = CombatFxCore.Spawn(CombatFxArt.Rings[0], pos, 0.09f, 0.35f, FxLayer.Top, 30);
                    if (ring != null)
                    {
                        // v0.18.91：命中冲击环按帧宽归一化（世界宽=px×帧宽×size，px=0.09/帧宽17→1.53×size），
                        // 目标 0.9→0.35 世界单位（≈1.5 倍单位宽扩散），原 1.7 世界单位偏大
                        // v0.18.92：环色跟随超能专属派生色
                        ring.Color(new Color(tint.r, tint.g, tint.b, 0.85f), new Color(tint.r, tint.g, tint.b, 0f))
                            .Sized(0.59f * scale, 0.23f * scale);
                    }
                }
                // v0.25.84 顶级大场面分级：7 阶+ 爆裂环阵 / 10 阶+ 光柱星爆——
                // 让"大场面式"震撼演出在可玩战斗中可见（原 11+/13+ 才触发，普通战斗看不到）
                if (hitTier >= 10)
                {
                    SpawnHeavenBlast(pos, scaleArea, tint, hitTier);
                }
                else if (hitTier >= 7)
                {
                    SpawnRingBurst(pos, scaleArea, tint, hitTier);
                }
                // v0.21.7 高品阶大招电影化（登神 11+ / 真神 13+）：短击停 + 慢动作 + 全屏爆炸波
                // 纯表现层（HitStop/SlowMo/Shock 扩散环），不碰原版 AI；对应"神级对轰撕裂大地"世界观
                if (hitTier >= 13)
                {
                    CombatFxHitStop.Request(pos, 0.08f);                      // 真神命中：更长击停
                    CombatFxCinema.SlowMo(0.4f, 0.22f);                       // 慢动作 0.4×
                    SpawnShockWave(pos, scaleArea * 6f, tint);                    // 全屏爆炸波（掀地级）
                }
                else if (hitTier >= 11)
                {
                    CombatFxHitStop.Request(pos, 0.05f);
                    CombatFxCinema.SlowMo(0.55f, 0.14f);
                    SpawnShockWave(pos, scaleArea * 3.6f, tint);
                }
                // v0.21.1 地图融合：攻击命中后按超能标签铺贴地持续域 + 分级地形响应
                // （不再"所有特效都只是砸过去"；火→地面起火、冰→地面结霜、雷→劈焦大地、
                //   登神+真实炸坑/岩浆、超神命中"陆地打没"，复用 DSTerrainDestruction 分级破坏）
                try { if (def != null) CombatMapFx.OnHit(self, pos, def.MainTag, def.SubTag, def); }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[CombatMapFx] " + dsEx.Message); }
            }
            else
            {
                // ---- 防守：超能专属程序化护盾环 + Buff 特效（v0.21.27 按超能规格）----
                AbilityFxSpec spec = LookupSpec(def);
                GlyphShape? gIdx = spec != null ? spec.GlyphIdx : (GlyphShape?)null;
                Sprite[] glyph = PrototypeFramesFor(def, gIdx);
                int seed = StableSeed(def.Id);
                if (glyph != null)
                {
                    var g = CombatFxCore.Spawn(glyph, pos + new Vector2(0f, 0.17f * scale),
                        1f / 64f, 0.35f, FxLayer.Over, 22);
                    if (g != null)
                    {
                        g.Sized(0.2f * scale, 0.26f * scale);         // 微扩散环（0.8~1 倍单位宽）
                        g.Spin = ((seed % 2 == 0) ? 1f : -1f) * 0.9f;  // 慢转 51°/s
                        g.Color(new Color(tint.r, tint.g, tint.b, 0.5f), new Color(tint.r, tint.g, tint.b, 0f));
                    }
                    // v0.21.27 强化/Buff 超能（治愈/护盾/狂化…）防守时上浮专属粒子——语义可辨
                    if (spec != null && spec.Kind == 5) SpawnBuff(glyph, self, scale, tint, seed);
                }
            }

            // 家族氛围层：v0.21.24 停用（元素系/冰=magic_ice_a、火=vfx_fastfire 等家族素材
            // 让"好多超能都用大冰块大火焰"——同系超能防守时叠同一个大素材。
            // 防守观感统一由超能专属图元弱环承担，不再叠家族大素材。）
        }

        /// <summary>单位体型缩放系数（ActorSize 0-17 / 13，Human=1.0，下限 0.3 防虫级过小）</summary>
        internal static float UnitScale(Actor a)
        {
            if (a == null || a.asset == null) return 1f;
            return Mathf.Max(0.3f, (float)a.asset.actor_size / 13f);
        }

        // ================================================================
        // v0.21.6 每超能独立特效核心：超能专属程序化图元
        // 主形态 = MainTag 意象，副形态 = SubTag 点缀，seed = 超能Id 稳定哈希，
        // 颜色 = DeriveTint（标签基准色×Id 哈希）。同标签超能靠 seed 形变+副形态+色区分，
        // 398 超能每超能唯一。懒生成 + 缓存，首次播放才建纹理（非每帧）。
        // ================================================================

        /// <summary>取超能专属帧序列（CombatFxArt 内按形态统一缓存并做预算回收；失败返回 null 走素材兜底）。</summary>
        private static Sprite[] PrototypeFramesFor(PrototypeDef def, GlyphShape? overrideGlyph = null)
        {
            if (def == null || string.IsNullOrEmpty(def.Id)) return null;
            try
            {
                CombatFxArt.EnsureInit();
                int seed = StableSeed(def.Id);
                // 小类语义优先定形态（火衣出火苗/冰封出冰晶/死亡宣告出骨镰），
                // 小类未命中（抽象小类）回退主标签；超能级规格覆盖优先。
                // v0.48.6：映射统一收敛到 FxGlyphMap 显式表，不再用 Index 反查。
                GlyphShape mainShape = overrideGlyph
                    ?? FxGlyphMap.SubShape(def.SubCategory)
                    ?? FxGlyphMap.Shape(def.MainTag);
                GlyphShape? subShape = def.SubTag == def.MainTag ? null : FxGlyphMap.Shape(def.SubTag);   // 副标签同主标签不重复叠加
                // v0.21.8 形态演化帧（生长→峰值→爆散→有序消散）
                return CombatFxArt.MakePrototypeFrames(seed, mainShape, subShape, def.Tier);
            }
            catch (System.Exception dsEx)
            {
                Code.Core.DSDebug.Verbose("[AbilityFx] glyph " + def.Id + ": " + dsEx.Message);
                return null;
            }
        }

        /// <summary>查超能级特效规格（v0.21.27）；无则 null → 回退小类/标签形态。</summary>
        private static AbilityFxSpec LookupSpec(PrototypeDef def)
        {
            if (def == null || string.IsNullOrEmpty(def.Id)) return null;
            AbilityFxSpec spec;
            if (AbilityFxSpecs.All.TryGetValue(def.Id, out spec)) return spec;
            return null;
        }

        /// <summary>超能 Id 稳定哈希（与 DeriveTint 同一算法，保证色/形同源）。</summary>
        internal static int StableSeed(string id)
        {
            unchecked
            {
                int h = 17;
                foreach (char ch in id) h = h * 31 + ch;
                return h < 0 ? -h : h;
            }
        }

        // v0.21.46 移除 ReferencedFxIds()：原版素材审计已无意义（全模组零特效图）。
        // v0.48.6 移除 TagGlyphIndex / SubCategoryGlyphIndex：
        //   标签/小类映射统一收敛到 Effects/FxGlyphMap.cs 的显式表。

        /// <summary>命中附着（v0.21.27 Kind=4）：命中后目标身上挂超能形态环 1.2s 循环——
        /// 御木缠绕/冰封冻结/诅咒噬魂/狼群吸血等"效果持续"的视觉，不再一闪而过。</summary>
    }
}
