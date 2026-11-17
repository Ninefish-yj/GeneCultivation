// ============================================================
// 地图融合表现层（v0.21.1）
// 解决"所有特效都只是砸过去、没有和地图玩法融合"：
// 超能攻击命中后，按超能标签给目标地面"融合形态"——
//   L0 贴地持续域（视觉，零地形改动）：火=地面起火、冰=地面结霜、雷=劈焦弧光、
//      毒=毒雾蔓延、暗=暗影领域、引力=旋涡、领域=三环、木=藤蔓铺地、光=圣光地面…
//   L1 微地形响应（境界≥6）：命中烧焦（add_burned）/ 炸坑（force 1~2）
//   L2 真·地形破坏（境界≥11 登神）：岩浆化；13 阶超神命中二次降格"陆地打没"
//     ——复用 DSTerrainDestruction.Blast 的分级破坏（境界×轻重→0~4 力）
// 克制：每单位 1.2s 冷却一次、世界运行+暂停检查、屏幕内才触发、施法者脚下保护。
// 复用：AbilityFx.Load/Style/UnitScale（素材帧+尺寸+体型）、DSTerrainDestruction.Blast
// ============================================================
using System.Collections.Generic;
using UnityEngine;
using Code.Data;
using Code.Realm.Prototype;

namespace Code.Combat.Fx
{
    public static class CombatMapFx
    {
        internal static readonly Dictionary<Actor, float> _cooldown = new Dictionary<Actor, float>();
        private const float CD = 1.2f;   // 每单位地图融合冷却（防每次命中都改地形/铺地面）

        /// <summary>攻击命中入口（AbilityFx 攻击分支调用）：标签 → 地图融合形态</summary>
        public static void OnHit(Actor by, Vector2 pos, PrototypeTag mainTag, PrototypeTag subTag, PrototypeDef def = null)
        {
            if (by == null || !by.isAlive()) return;
            if (World.world == null || World.world.isPaused()) return;
            // 冷却克制
            float now = Time.unscaledTime;
            if (_cooldown.TryGetValue(by, out float last) && now - last < CD) return;
            _cooldown[by] = now;
            // 清理已死单位的冷却记录（防字典膨胀）
            if (_cooldown.Count > 128)
            {
                foreach (var k in new List<Actor>(_cooldown.Keys))
                    if (k == null || !k.isAlive()) _cooldown.Remove(k);
            }

            int tier = CultivationData.GetRealmTier(by);

            // L0：贴地持续域（视觉层，不改地形；任何境界都铺，意象按标签；
            // v0.21.9 超能级：色=超能派生色、帧节奏=超能 id 哈希——同标签不同超能地面域各异）
            var groundFx = GroundFxFor(mainTag, subTag, def);
            SpawnGround(groundFx, pos, by, tier, def);

            // v0.21.2 冰系命中水面：冰霜域（v0.21.45 起纯程序化视觉，不再调 tile.freeze 原版冰块贴图）
            if (IsFrost(mainTag) || IsFrost(subTag)) FreezeWater(pos, by);

            // L1/L2：地形响应（境界分级；凡/玄/灵以下不动大地）
            int force = DSTerrainDestruction.ForceForTier(tier);
            if (force <= 0) return;
            if (!CombatFxDirector.CanFull(pos)) return;   // 屏幕内才破坏（离屏不挖地）

            // v0.21.7 大规模地形破坏升级：登神(11+) 普攻即 Heavy（焚山煮海→真实裂地），
            // 真神(13+) 普攻即 Ultimate（"陆地打没"大范围重绘）。
            // 凡/玄/灵/圣维持 Light 克制尺度（超能普攻不按重击破坏）+ extra +1：
            //   6~8阶烧焦(force1) · 9~10阶炸坑(force2) · 11~12阶岩浆(force3) · 13阶二次降格(force4)
            var dScale = tier >= 13 ? DSTerrainDestruction.DestructionScale.Ultimate
                      : tier >= 11 ? DSTerrainDestruction.DestructionScale.Heavy
                      : DSTerrainDestruction.DestructionScale.Light;
            // v0.21.15 破坏半径随最终力度分级（不再固定 1.2/1.4/1.7）：
            //   焦痕1.0 → 炸坑1.4 → 地裂2.0 → 天地崩裂2.6（伤害范围与坑面观感匹配）
            int finalForce = DSTerrainDestruction.FinalForce(tier, dScale, 1);
            float blastRadius = finalForce <= 1 ? 1.0f : finalForce == 2 ? 1.4f : finalForce == 3 ? 2.0f : 2.6f;
            DSTerrainDestruction.Blast(by, pos, blastRadius,
                dScale, keep: by.current_position, fire: IsFire(mainTag), extra: 1);
        }

        /// <summary>该标签是否冰系（命中水面时触发封冻域）</summary>
        private static bool IsFrost(PrototypeTag tag)
        {
            return tag == PrototypeTag.Frost || tag == PrototypeTag.Frostbite || tag == PrototypeTag.Slow;
        }

        /// <summary>冰系命中水面 → 纯程序化冰霜视觉（零特效图）。
        /// v0.21.45 移除 tile.freeze(5)：原版冻结瓦片会替换为冰块贴图，且对 fast_freeze 水面
        /// 以 35% 概率递归扩散到相邻瓦片——一次命中产生大面积原版冰块特效图，违反零特效图约束。
        /// 现仅在水面铺程序化冰霜图元（CombatFxArt 生成，零素材），不改地形、不调原版贴图。</summary>
        private static void FreezeWater(Vector2 pos, Actor by)
        {
            if (World.world == null) return;
            try
            {
                var tile = World.world.GetTileSimple((int)pos.x, (int)pos.y);
                if (tile == null || tile.Type == null || !tile.Type.liquid) return;
                // v0.48.6：水面封冻改用冰莲精细图元（冰系专属，替代旧冲击双环）
                Sprite art = CombatFxArt.DetailedIceLotus;
                if (art != null)
                {
                    var p = CombatFxCore.Spawn(art, pos + new Vector2(0f, 0.02f),
                        1f / Mathf.Max(1f, art.rect.width), 3.0f, FxLayer.Behind, 8);
                    if (p != null)
                    {
                        p.Loop = true;   // 常驻到寿命结束 = 冻结面持续发光
                        float s = 1.7f * AbilityFx.UnitScale(by);
                        p.Sized(s, s * 0.62f);
                        p.Spin = 6f;
                        p.Color(new Color(0.62f, 0.85f, 1f, 0.6f), new Color(0.62f, 0.85f, 1f, 0f));
                    }
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[CombatMapFx] FreezeWater: " + dsEx.Message); }
        }

        /// <summary>该标签是否"火系"（决定地形破坏出不出岩浆：火系砸穿=岩浆，冰/雷/暗=纯炸坑）</summary>
        private static bool IsFire(PrototypeTag tag)
        {
            return tag == PrototypeTag.Burn || tag == PrototypeTag.Plasma || tag == PrototypeTag.Berserk;
        }

        /// <summary>贴地域映射（v0.48.6 全精细图元）：返回 (主标签, 副标签, 超能色, 是否自转)。
        /// 元素图元由 FxGlyphMap 显式给出，与命中爆/光环同源；副标签不同则叠加一层。</summary>
        private static (PrototypeTag, PrototypeTag, Color, bool) GroundFxFor(PrototypeTag main, PrototypeTag sub, PrototypeDef def = null)
        {
            // 旋涡/领域类贴地自转（引力/念力/磁/声/振动/幻象 + 召唤/分身）
            bool spin = main == PrototypeTag.Gravity || main == PrototypeTag.Telekinesis
                || main == PrototypeTag.Magnetism || main == PrototypeTag.Sound
                || main == PrototypeTag.Vibration || main == PrototypeTag.Illusion
                || main == PrototypeTag.Summon || main == PrototypeTag.Clone;
            // 超能级：def 存在时用超能专属派生色（标签基准±哈希偏色），否则回落标签基准色
            Color tint = def != null ? AbilityFx.DeriveTint(def) : AbilityFx.TagBaseColor(main);
            return (main, sub, tint, spin);
        }

        private static void SpawnGround((PrototypeTag, PrototypeTag, Color, bool) fx, Vector2 pos, Actor by, int tier, PrototypeDef def = null)
        {
            Color tint = fx.Item3;
            bool spin = fx.Item4;
            // 超能级帧节奏：seed=超能 id 哈希（同标签不同超能贴地域生长/爆散方向各异）
            int seed = (def != null && !string.IsNullOrEmpty(def.Id)) ? AbilityFx.StableSeed(def.Id) : (by != null ? (int)(by.getID() * 31 + 17) : 0);

            // 贴地（地面类特效贴地铺展；领域级平铺不悬空）
            float scale = AbilityFx.UnitScale(by);
            Vector2 center = pos + new Vector2(0f, 0.02f * scale);
            const float lifeSec = 1.5f;

            // v0.48.6：贴地域以单位自身元素为准（与命中/光环同源），无元素才回退主标签
            string mainEl = ElementTraceFx.PrimaryElement(by);
            Sprite art = mainEl != null ? ElementFxArt.Glyph(mainEl) : FxGlyphMap.Detailed(fx.Item1);
            if (art != null)
            {
                var p = CombatFxCore.Spawn(art, center,
                    1f / Mathf.Max(1f, art.rect.width), lifeSec, FxLayer.Behind, 8);
                if (p == null) return;
                p.Loop = true;   // 常驻到寿命结束 = 持续灼烧/蔓延的贴地域
                float s = 0.95f * scale;
                p.Sized(s, s * 0.62f);
                bool domain = s > 1.2f;
                p.Color(new Color(tint.r, tint.g, tint.b, domain ? 0.5f : 0.68f),
                        new Color(tint.r, tint.g, tint.b, 0f));
                if (spin) p.Spin = 30f;
                // 副标签元素叠加（更小更淡、反向旋转，主/副形态同屏）
                string subEl = FxGlyphMap.Element(fx.Item2);
                if (!string.IsNullOrEmpty(subEl) && subEl != mainEl)
                {
                    Sprite subArt = ElementFxArt.Glyph(subEl);
                    if (subArt != null)
                    {
                        var q = CombatFxCore.Spawn(subArt, center,
                            1f / Mathf.Max(1f, subArt.rect.width), lifeSec, FxLayer.Behind, 9);
                        if (q != null)
                        {
                            q.Loop = true;
                            float ss = s * 0.58f;
                            q.Sized(ss, ss * 0.62f);
                            q.Color(new Color(tint.r, tint.g, tint.b, 0.38f),
                                    new Color(tint.r, tint.g, tint.b, 0f));
                            q.Spin = spin ? -24f : 14f;
                        }
                    }
                }
                return;
            }

            // 无精细图元的标签：回退组合帧（显式形态表）
            var frames = CombatFxArt.MakePrototypeFrames(seed, FxGlyphMap.Shape(fx.Item1), null, Mathf.Max(0, tier));
            if (frames == null || frames.Length == 0) return;
            float px = 1f / Mathf.Max(1f, frames[0].rect.width);
            var legacy = CombatFxCore.Spawn(frames, center, px, lifeSec, FxLayer.Behind, 8);
            if (legacy == null) return;
            legacy.Loop = true;
            float ls = 0.56f * 1.6f * scale;
            legacy.Sized(ls, ls * 0.45f);
            legacy.Color(new Color(tint.r, tint.g, tint.b, ls > 1.2f ? 0.5f : 0.68f),
                         new Color(tint.r, tint.g, tint.b, 0f));
            if (spin) legacy.Spin = 30f;
        }
    }
}
