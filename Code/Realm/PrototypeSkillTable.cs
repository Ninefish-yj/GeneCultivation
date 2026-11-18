// ============================================================
// 方案 B 第二层：超能大类 × 阶位 的专属技能表（v0.28.99）
// 12 大类 × 13 阶 = 156 条，程序化生成，不手写。
// 每条技能绑定：形态 / 原素 / 场域纹路 / 伤害 / 半径（全部来自 CombatBalance）。
// 战斗 AI 通过 TryCast 使用；具体超能继承所属大类的技能，只是演出签名不同。
// ============================================================

using System.Collections.Generic;
using Code.Data;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Realm
{
    public sealed class ProtoSkill
    {
        public string Id;
        public string NameZh;
        public string NameEn;
        public string DescZh;
        public string DescEn;
        public int Tier;
        public string Category;
        public Code.Combat.Fx.FxForm Form;
        public string Element;
        public string Motif;
    }

    public static class PrototypeSkillTable
    {
        public static readonly string[] Categories =
        {
            "元素系", "自然系", "精神系", "时空系", "光明系", "黑暗系",
            "生命系", "死亡系", "强化系", "星辰系", "血族系", "神话系"
        };

        private static readonly string[] CategoryEn =
        {
            "Elemental", "Nature", "Psychic", "Spacetime", "Light", "Dark",
            "Life", "Death", "Fortify", "Celestial", "Bloodline", "Myth"
        };

        private static readonly string[] TierZh =
        {
            "初启", "凝息", "成式", "显化", "驭场", "开域", "固形", "载律", "溯本", "破界", "登神", "真神", "超神"
        };

        private static readonly string[] TierEn =
        {
            "Awakening", "Breath", "Pattern", "Manifest", "Field", "Domain",
            "Solidify", "Law", "Origin", "Worldbreak", "Ascend", "Truegod", "Transcend"
        };

        private static Dictionary<string, ProtoSkill> _byKey;
        private static Dictionary<string, ProtoSkill> _codexByKey;
        internal static readonly Dictionary<Actor, float> _nextCast = new Dictionary<Actor, float>();

        private static void Build()
        {
            _byKey = new Dictionary<string, ProtoSkill>(192);
            for (int ci = 0; ci < Categories.Length; ci++)
            {
                for (int tier = 1; tier <= 13; tier++)
                {
                    var s = new ProtoSkill
                    {
                        Id = "pb_" + ci + "_" + tier,
                        Category = Categories[ci],
                        Tier = tier,
                        NameZh = Categories[ci] + "·" + TierZh[tier - 1],
                        NameEn = CategoryEn[ci] + " · " + TierEn[tier - 1],
                        DescZh = "以" + Categories[ci] + "的方式在" + TierZh[tier - 1] + "境界施展的本命招式。",
                        DescEn = "A signature art of the " + CategoryEn[ci] + " path at the " + TierEn[tier - 1] + " stage."
                    };
                    AssignForm(s, ci, tier);
                    _byKey[s.Id] = s;
                }
            }
            BuildCodex();
        }

        /// <summary>v0.49.0：把 396 条图鉴各生成一条独立技能（cx_ + 图鉴 Id）。</summary>
        private static void BuildCodex()
        {
            _codexByKey = new Dictionary<string, ProtoSkill>(AbilityCodexDb.Count);
            IReadOnlyList<AbilityCodexEntry> all = AbilityCodexDb.All;
            for (int i = 0; i < all.Count; i++)
            {
                AbilityCodexEntry e = all[i];
                if (e == null) continue;
                var s = new ProtoSkill
                {
                    Id = AbilityCodexEffect.SkillPrefix + e.Id,
                    Category = "",
                    Tier = Mathf.Clamp(e.Tier, 1, 13),
                    NameZh = e.Name,
                    NameEn = e.NameEn,
                    DescZh = e.Mechanism + "｜代价：" + e.CostText,
                    DescEn = e.Scene
                };
                switch (e.Series)
                {
                    case AbilitySeries.Beast: s.Form = Code.Combat.Fx.FxForm.Lunge; s.Element = "wood"; s.Motif = "m3"; break;
                    case AbilitySeries.Body: s.Form = Code.Combat.Fx.FxForm.Heavy; s.Element = "metal"; s.Motif = "m2"; break;
                    case AbilitySeries.Perception: s.Form = Code.Combat.Fx.FxForm.Ranged; s.Element = "spirit"; s.Motif = "m2"; break;
                    case AbilitySeries.Mind: s.Form = Code.Combat.Fx.FxForm.Ranged; s.Element = "spirit"; s.Motif = "m1"; break;
                    case AbilitySeries.Space: s.Form = Code.Combat.Fx.FxForm.Domain; s.Element = "space"; s.Motif = "m2"; break;
                    case AbilitySeries.Time: s.Form = Code.Combat.Fx.FxForm.Domain; s.Element = "space"; s.Motif = "m1"; break;
                    case AbilitySeries.Life: s.Form = Code.Combat.Fx.FxForm.Light; s.Element = "wood"; s.Motif = "m3"; break;
                    case AbilitySeries.Death: s.Form = Code.Combat.Fx.FxForm.Heavy; s.Element = "blood"; s.Motif = "m2"; break;
                    case AbilitySeries.Fate: s.Form = Code.Combat.Fx.FxForm.Light; s.Element = "light"; s.Motif = "m1"; break;
                    case AbilitySeries.Machine: s.Form = Code.Combat.Fx.FxForm.Ranged; s.Element = "machine"; s.Motif = "m2"; break;
                    case AbilitySeries.Concept: s.Form = Code.Combat.Fx.FxForm.Ultimate; s.Element = "spirit"; s.Motif = "m1"; break;
                    default: s.Form = Code.Combat.Fx.FxForm.Ranged; s.Element = "fire"; s.Motif = "m3"; break;
                }
                _codexByKey[s.Id] = s;
            }
        }

        private static void AssignForm(ProtoSkill s, int pCat, int pTier)
        {
            switch (pCat)
            {
                case 0: s.Form = Code.Combat.Fx.FxForm.Ranged; s.Element = "fire"; s.Motif = "m3"; break;
                case 1: s.Form = Code.Combat.Fx.FxForm.Domain; s.Element = "wood"; s.Motif = "m3"; break;
                case 2: s.Form = Code.Combat.Fx.FxForm.Ranged; s.Element = "spirit"; s.Motif = "m2"; break;
                case 3: s.Form = Code.Combat.Fx.FxForm.Domain; s.Element = "space"; s.Motif = "m2"; break;
                case 4: s.Form = Code.Combat.Fx.FxForm.Ultimate; s.Element = "light"; s.Motif = "m1"; break;
                case 5: s.Form = Code.Combat.Fx.FxForm.Ultimate; s.Element = "dark"; s.Motif = "m1"; break;
                case 6: s.Form = Code.Combat.Fx.FxForm.Light; s.Element = "wood"; s.Motif = "m3"; break;
                case 7: s.Form = Code.Combat.Fx.FxForm.Heavy; s.Element = "blood"; s.Motif = "m2"; break;
                case 8: s.Form = Code.Combat.Fx.FxForm.Lunge; s.Element = "metal"; s.Motif = "m3"; break;
                case 9: s.Form = Code.Combat.Fx.FxForm.Ranged; s.Element = "machine"; s.Motif = "m2"; break;
                case 10: s.Form = Code.Combat.Fx.FxForm.Heavy; s.Element = "blood"; s.Motif = "m1"; break;
                default: s.Form = Code.Combat.Fx.FxForm.Ultimate; s.Element = "spirit"; s.Motif = "m1"; break;
            }
            if (pTier <= 6 && s.Form == Code.Combat.Fx.FxForm.Ultimate) s.Form = Code.Combat.Fx.FxForm.Domain;
            if (pTier <= 3 && s.Form == Code.Combat.Fx.FxForm.Domain) s.Form = Code.Combat.Fx.FxForm.Light;
        }

        /// <summary>按单位所属超能大类 + 当前阶位取技能</summary>
        /// <summary>v0.36.0: all 156 arts, ordered by category then tier (for the skill bar UI).</summary>
        public static IReadOnlyList<ProtoSkill> All
        {
            get
            {
                if (_byKey == null) Build();
                var list = new List<ProtoSkill>();
                for (int c = 0; c < Categories.Length; c++)
                {
                    for (int t = 1; t <= 13; t++)
                    {
                        ProtoSkill one;
                        if (_byKey.TryGetValue("pb_" + c + "_" + t, out one)) list.Add(one);
                    }
                }
                return list;
            }
        }

        public static List<ProtoSkill> ByCategory(int pCategory)
        {
            if (_byKey == null) Build();
            var list = new List<ProtoSkill>();
            for (int t = 1; t <= 13; t++)
            {
                ProtoSkill one;
                if (_byKey.TryGetValue("pb_" + pCategory + "_" + t, out one)) list.Add(one);
            }
            return list;
        }

        /// <summary>
        /// v0.36.0: cast one specific art (used by the skill bar).
        /// Purely our own pipeline: FX + optional domain + terrain + area damage at the caster.
        /// Returns false with a reason when the realm is too low or the world is paused.
        /// </summary>
        public static bool CastSpecific(Actor pActor, ProtoSkill pSkill, out string pReason)
        {
            pReason = null;
            if (pActor == null || !pActor.isAlive()) { pReason = "单位无效"; return false; }
            if (pSkill == null) { pReason = "招式无效"; return false; }
            if (World.world == null || World.world.isPaused()) { pReason = "世界暂停"; return false; }
            // v0.49.0：图鉴技能走独立效果引擎（自带代价/演出/结算）
            if (AbilityCodexEffect.IsCodexSkill(pSkill.Id))
                return AbilityCodexEffect.Cast(pActor, pSkill, out pReason);
            int tier = CultivationData.GetRealmTier(pActor);
            if (pSkill.Tier > tier) { pReason = "境界不足（需 " + pSkill.Tier + " 阶）"; return false; }
            // v0.48.6：只允许施放本单位流派的大类招式，禁止跨系借用别人的技能
            int cat = CategoryIndex(pActor);
            if (!string.IsNullOrEmpty(pSkill.Category) && pSkill.Category != Categories[cat])
            {
                pReason = "不属于本单位流派（需 " + Categories[cat] + "）";
                return false;
            }

            Vector2 pos = pActor.current_position + new Vector2(0f, 0.2f);
            Color c = Color.white;
            try { c = Code.Combat.Fx.ElementTraceFx.ColorFor(pActor, Color.white); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            // v0.48.6：元素取单位自身小类；形态用技能自带 Form，不再统一按大类猜
            string el = Code.Combat.Fx.ElementTraceFx.PrimaryElement(pActor) ?? pSkill.Element;
            try { Code.Combat.Fx.CombatFx.Play(pSkill.Form, pos, c, pSkill.Tier, el); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            if (pSkill.Tier >= Code.Combat.Fx.CombatFx.DomainUnlockTier)
            {
                try { Code.Combat.Fx.CombatFx.SigilDomain(pos, el, c, pSkill.Tier, 1.3f + pSkill.Tier * 0.2f, 1.2f, pSkill.Category); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            }
            try { Code.Combat.Fx.CombatFx.ApplyTerrain(pos, pSkill.Tier, el, pActor, 0.7f); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            try
            {
                float radius = 1.6f + pSkill.Tier * 0.35f;
                float dmg = 90f + pSkill.Tier * 45f;
                if (pActor.stats != null) dmg += pActor.stats["damage"] * 1.2f;
                Code.Combat.DSAoEDamageManager.ApplyAreaDamage(pActor, pos, radius, dmg, 0, true, false);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            return true;
        }

        public static ProtoSkill ForActor(Actor pActor)
        {
            try
            {
                if (_byKey == null) Build();
                int tier = Code.Data.CultivationData.GetRealmTier(pActor);
                if (tier <= 0) return null;
                // v0.49.0：优先使用该单位显式绑定的图鉴超能
                AbilityCodexEntry codex = AbilityCodexBinding.ForActor(pActor);
                if (codex != null && _codexByKey != null)
                {
                    ProtoSkill cx;
                    if (_codexByKey.TryGetValue(AbilityCodexEffect.SkillPrefix + codex.Id, out cx)) return cx;
                }
                int cat = CategoryIndex(pActor);
                ProtoSkill s;
                if (_byKey.TryGetValue("pb_" + cat + "_" + Mathf.Clamp(tier, 1, 13), out s)) return s;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            return null;
        }

        /// <summary>v0.37.0: public accessor for the skill HUD (same mapping as the AI uses).</summary>
        public static int CategoryIndexOf(Actor pActor) { return CategoryIndex(pActor); }

        private static int CategoryIndex(Actor pActor)
        {
            try
            {
                var def = Code.Realm.Prototype.PrototypeRegistry.GetForActor(pActor);
                string c = def != null ? def.Category : null;
                if (!string.IsNullOrEmpty(c))
                {
                    // v0.48.6：数据里的大类名与技能表并不完全同名，先归一，避免静默回退到元素系（火）
                    switch (c)
                    {
                        case "血神系": c = "血族系"; break;
                        case "兽化系": c = "强化系"; break;
                        case "召唤系": c = "神话系"; break;
                        case "命运系": c = "时空系"; break;
                        case "机械系": c = "星辰系"; break;
                    }
                    for (int i = 0; i < Categories.Length; i++)
                        if (c.Contains(Categories[i].Replace("系", ""))) return i;
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            return 0;
        }

        /// <summary>战斗 AI 调用：冷却到点就放一次本命招式（演出 + 范围伤害 + 地形）</summary>
        public static void TryCast(Actor pActor, float pNow)
        {
            try
            {
                if (pActor == null || !pActor.isAlive()) return;
                // v0.30.2：必须有**真实敌对目标**才出手，且打在目标身上（此前对自身位置放范围技 → 自伤/入水被炸）
                Actor tgt2 = pActor.attack_target as Actor;
                if (tgt2 == null || !tgt2.isAlive() || tgt2 == pActor) return;
                bool hostile2 = false;
                try { hostile2 = pActor.kingdom != null && tgt2.kingdom != null && pActor.kingdom.isEnemy(tgt2.kingdom); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                if (!hostile2) return;
                float next;
                if (_nextCast.TryGetValue(pActor, out next) && pNow < next) return;

                ProtoSkill s = ForActor(pActor);
                if (s == null) return;

                // 冷却：随阶位缩短（13 阶更连贯），但保底 2.5 秒
                _nextCast[pActor] = pNow + Mathf.Max(2.5f, 7f - s.Tier * 0.3f);

                // v0.49.0：图鉴技能由独立效果引擎执行（代价守恒 + 专属演出）
                if (AbilityCodexEffect.IsCodexSkill(s.Id))
                {
                    string reason;
                    AbilityCodexEffect.Cast(pActor, s, out reason);
                    return;
                }

                Vector2 pos = tgt2.current_position + new Vector2(0f, 0.35f);   // v0.30.2：特效与伤害落在目标身上
                Color c = Code.Combat.Fx.ElementTraceFx.ColorFor(pActor, Color.white);
                // v0.48.6：元素以单位自身小类为准（冰/雷/水…），不再用大类固定成火
                string el = Code.Combat.Fx.ElementTraceFx.PrimaryElement(pActor) ?? s.Element;
                Code.Combat.Fx.CombatFx.Play(s.Form, pos, c, s.Tier, el);
                if (s.Tier >= 6) Code.Combat.Fx.CombatFx.SigilDomain(pos, el, c, s.Tier, 1.2f + s.Tier * 0.2f, 1.2f, s.Category);
                Code.Combat.Fx.CombatFx.ApplyTerrain(tgt2.current_position, s.Tier, el, pActor, 0.9f);

                var def = Code.Combat.CombatBalance.Of(s.Tier);
                Code.Combat.DSAoEDamageManager.ApplyAreaDamage(
                    pActor, tgt2.current_position, def.DamageRadius,
                    Mathf.Max(8f, (float)System.Math.Round(pActor.getMaxHealth() * 0.08f)),
                    0, true, false);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>v0.28.99：遍历存活单位，对处于战斗状态者尝试施放本命招式（带 0.5s 节流）</summary>
        private static float _nextSweep;
        public static void TryCastAll(float pNow)
        {
            try
            {
                if (pNow < _nextSweep) return;
                _nextSweep = pNow + 0.5f;
                if (World.world == null || World.world.units == null) return;
                var alive = World.world.units.units_only_alive;
                if (alive == null) return;
                // 快照：施放会击杀单位并改动存活列表，直接 foreach 会触发集合已修改
                var snapshot = new List<Actor>(alive);
                int guard = 0;
                for (int i = 0; i < snapshot.Count && guard++ < 300; i++)
                    TryCast(snapshot[i], pNow);
                Prune(pNow);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
        public static void Prune(float pNow)
        {
            try
            {
                if (_nextCast.Count == 0) return;
                var dead = new List<Actor>();
                foreach (var kv in _nextCast)
                    if (kv.Key == null || !kv.Key.isAlive()) dead.Add(kv.Key);
                foreach (var a in dead) _nextCast.Remove(a);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }
}
