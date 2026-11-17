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
                // v0.21.24 小类语义优先定形态（火衣出火苗/冰封出冰晶/死亡宣告出骨镰），
                // 小类未命中（抽象小类）回退主标签索引；超能级规格覆盖优先
                GlyphShape mainShape = overrideGlyph
                    ?? SubCategoryGlyphIndex(def.SubCategory)
                    ?? TagGlyphIndex(def.MainTag);
                GlyphShape? subShape = def.SubTag == def.MainTag ? null : TagGlyphIndex(def.SubTag);   // 副标签同主标签不重复叠加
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

        /// <summary>标签 → 主形态（主/副形态分发）。</summary>
        internal static GlyphShape TagGlyphIndex(PrototypeTag tag)
        {
            switch (tag)
            {
                case PrototypeTag.Burn:
                case PrototypeTag.Plasma:
                case PrototypeTag.Berserk: return GlyphShape.Star;   // v0.21.42 禁用火苗形态整图：效果走原版 burning 状态机制
                case PrototypeTag.Frost:
                case PrototypeTag.Frostbite:
                case PrototypeTag.Slow: return GlyphShape.Ripple;      // v0.21.42 禁用冰晶形态整图：效果走原版 frozen 状态机制
                case PrototypeTag.TimeSlow: return GlyphShape.Hourglass; // 沙漏（v0.21.15 时缓=时间意象，不再用冰晶）
                case PrototypeTag.Thunder:
                case PrototypeTag.Chain:
                case PrototypeTag.Magnetism:
                case PrototypeTag.Stun: return GlyphShape.Bolt;       // Z 闪电
                case PrototypeTag.Wind:
                case PrototypeTag.MultiShot:
                case PrototypeTag.Crit: return GlyphShape.WindEdge;       // 风刃
                case PrototypeTag.Water: return GlyphShape.Wave;      // 波纹
                case PrototypeTag.Earth:
                case PrototypeTag.Petrify: return GlyphShape.Rock;    // 岩
                case PrototypeTag.Metal:
                case PrototypeTag.ArmorBreak: return GlyphShape.MetalEdge; // 冷刃
                case PrototypeTag.Light:
                case PrototypeTag.Cleanse:
                case PrototypeTag.Blessing:
                case PrototypeTag.Aura: return GlyphShape.HolyRay;       // 光芒星
                case PrototypeTag.Shadow:
                case PrototypeTag.Curse:
                case PrototypeTag.Fear:
                case PrototypeTag.Aging:
                case PrototypeTag.Weakness: return GlyphShape.ShadowArc;   // 暗弧瞳
                case PrototypeTag.Blood:
                case PrototypeTag.Lifesteal:
                case PrototypeTag.Drain:
                case PrototypeTag.ManaDrain: return GlyphShape.BloodDrop;  // 血滴
                case PrototypeTag.Execute:
                case PrototypeTag.Soul: return GlyphShape.BoneScythe;      // 骨镰
                case PrototypeTag.Heal:
                case PrototypeTag.HealAlly:
                case PrototypeTag.Regeneration: return GlyphShape.Heart; // 心
                case PrototypeTag.Telekinesis:
                case PrototypeTag.Illusion: return GlyphShape.Eye;  // 眼瞳
                case PrototypeTag.Summon: return GlyphShape.Claw;    // 爪印
                case PrototypeTag.Sleep: return GlyphShape.Moon;     // 月牙
                case PrototypeTag.Poison: return GlyphShape.Toxic;    // 毒滴
                case PrototypeTag.Entangle: return GlyphShape.Vine;  // 藤蔓
                case PrototypeTag.Knockback:
                case PrototypeTag.Gravity:
                case PrototypeTag.Vibration:
                case PrototypeTag.Sound: return GlyphShape.Ripple;     // 冲击双环
                case PrototypeTag.Shield:
                case PrototypeTag.Reflect:
                case PrototypeTag.ElementResist: return GlyphShape.Shield; // 盾
                case PrototypeTag.Dodge:
                case PrototypeTag.Invisibility:
                case PrototypeTag.Clone: return GlyphShape.Ripple;     // 虚影环
                case PrototypeTag.Teleport: return GlyphShape.WindEdge;  // 风刃三斜（v0.21.15 瞬移=空间撕裂感）
                case PrototypeTag.Domain:
                case PrototypeTag.Mark: return GlyphShape.Sigil;      // 符环
                case PrototypeTag.Thorns: return GlyphShape.Ripple;    // 反弹环
                default: return GlyphShape.Star;                     // 星芒兜底
            }
        }

        // v0.21.46 移除 ReferencedFxIds()：原版素材审计已无意义（全模组零特效图）。

        /// <summary>小类 → 形态（v0.21.24 语义优先；null=未命中，回退主标签）。
        /// 修复系统性根因：原形态跟主标签走——火衣(主=Regeneration)命中爆出心形、
        /// 冰封(主=Stun)出闪电、死亡宣告(主=Telekinesis)出眼瞳，观感与名字语义不符。
        /// 现按小类（火/冰/雷/…）优先定形态：火衣出火苗、冰封出冰晶、死亡宣告出骨镰；
        /// 小类未命中（如"体魄/意志"等抽象小类）回退主标签索引。</summary>
        internal static GlyphShape? SubCategoryGlyphIndex(string sub)
        {
            if (string.IsNullOrEmpty(sub)) return null;
            switch (sub)
            {
                case "火": case "炎": case "焚":                     return GlyphShape.Star;  // v0.21.44 禁用火苗整图(0)：效果走原版 burning 状态机制
                case "冰": case "霜": case "寒": case "雪": case "冻": return GlyphShape.Ripple;  // v0.21.44 禁用冰晶整图(1)：效果走原版 frozen 状态机制
                case "雷": case "电": case "霆": case "电磁":          return GlyphShape.Bolt;   // Z 闪电
                case "风": case "疾": case "飓": case "气象":          return GlyphShape.WindEdge;   // 风刃
                case "水": case "潮": case "海": case "洪":           return GlyphShape.Wave;   // 波纹
                case "土": case "岩": case "山": case "石": case "地": return GlyphShape.Rock;   // 岩
                case "金": case "钢铁": case "金属": case "刃":        return GlyphShape.MetalEdge;   // 冷刃
                case "光": case "圣光": case "晨曦": case "净化":
                case "光刃":                                          return GlyphShape.HolyRay;   // 光芒星
                case "暗": case "暗影": case "夜幕": case "影":
                case "幻影":                                          return GlyphShape.ShadowArc;   // 暗弧瞳
                case "血": case "血咒": case "嗜血": case "血缚":
                case "血蚀":                                          return GlyphShape.BloodDrop;   // 血滴
                case "死亡": case "亡灵": case "凋零": case "腐化":
                case "灾厄": case "百鬼": case "恶魔":                 return GlyphShape.BoneScythe;  // 骨镰
                case "治愈": case "生命": case "再生": case "祝福":
                case "圣灵":                                          return GlyphShape.Heart;  // 心
                case "心灵": case "念力": case "精神": case "操控":
                case "记忆": case "情绪":                              return GlyphShape.Eye;  // 眼瞳
                case "召唤": case "猛兽": case "神兽": case "野兽":
                case "飞禽": case "爬行": case "虫豸": case "动物":
                case "兽灵": case "巨兽": case "虫潮":     return GlyphShape.Claw;  // 爪印
                case "龙裔":                                   return GlyphShape.Dragon;  // v0.25.84 龙影（龙裔专属）
                case "时间": case "时空": case "空间": case "次元":
                case "引力": case "速度":                              return GlyphShape.Hourglass;  // 沙漏
                case "睡眠": case "梦境": case "催眠":                 return GlyphShape.Moon;  // 月牙
                case "毒": case "腐蚀":                                return GlyphShape.Toxic;  // 毒滴
                case "木": case "藤蔓": case "植物": case "生长":       return GlyphShape.Vine;  // 藤蔓
                case "命运": case "因果": case "气运": case "预知":     return GlyphShape.Sigil;  // 符环（命运符文）
                default:                                              return null;  // 未命中→回退主标签
            }
        }

        /// <summary>命中附着（v0.21.27 Kind=4）：命中后目标身上挂超能形态环 1.2s 循环——
        /// 御木缠绕/冰封冻结/诅咒噬魂/狼群吸血等"效果持续"的视觉，不再一闪而过。</summary>
    }
}
