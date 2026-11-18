// ============================================================
// 文件: Code/Realm/Prototype/PrototypeComboTable.cs
// 职责: 超能标签"组合联动"——MainTag + SubTag 命中特定配对时，
//       在各自独立生效之外再额外触发一次化学反应（不再是两个标签各打各的）
// 结构: 静态字典 (PrototypeTag, PrototypeTag) → ComboEffect，查表 O(1)
// 接入: PrototypeEffectEngine.OnAttack / OnDefend 末尾各一行
// ============================================================

using System.Collections.Generic;
using UnityEngine;
using Code.Core;

namespace Code.Realm.Prototype
{
    public static partial class PrototypeEffectEngine
    {
        /// <summary>组合效果定义（数据 + 一份真实机制）</summary>
        public sealed class ComboEffect
        {
            public string Id;          // 组合 id（日志/调试用）
            public string NameZh;      // 组合名（"燃烧传染"）
            public string DescZh;      // 机制说明
            public ComboHandler OnAttack;    // 攻击侧联动（可为 null）
            public DefendComboHandler OnDefend;  // 防守侧联动（可为 null）
        }

        public delegate void ComboHandler(Actor attacker, Actor target, PrototypeDef proto, ref float damage);
        public delegate void DefendComboHandler(Actor defender, Actor attacker, PrototypeDef proto, ref float damage);

        // 组合表：键为无序对，查表时正反各试一次
        private static readonly Dictionary<(PrototypeTag, PrototypeTag), ComboEffect> _combos = BuildComboTable();

        // ---- 联动数值（集中在这里，方便调平衡）----
        private const float COMBO_SPREAD_RADIUS = CHAIN_RADIUS;   // 传染半径沿用溅射半径
        private const float COMBO_SPREAD_CHANCE = 0.5f;          // 传染是"每次命中掷一次骰"
        private const int COMBO_SPREAD_MAX_TARGETS = 6;          // 传染目标上限（防全图蔓延）
        private const float COMBO_BURN_SPREAD_DURATION = 5f;
        private const float COMBO_POISON_SPREAD_DURATION = 6f;
        private const float COMBO_CURSE_WEAK_DURATION = 8f;
        private const float COMBO_BERSERK_LIFESTEAL_BONUS = 0.15f;
        private const float COMBO_STUN_CRIT_MULT = 1.6f;
        private const float COMBO_POISON_LIFESTEAL = 0.10f;
        private const float COMBO_SUMMON_LIFESTEAL = 0.20f;
        private const float COMBO_SUMMON_CHANCE = 0.25f;
        private const float COMBO_STUN_CURSE_DURATION = 2.5f;
        private const float COMBO_STUN_CURSE_MULT = 1.25f;
        private const float COMBO_EXECUTE_HP_THRESHOLD = 0.35f;
        private const float COMBO_SHIELD_REGEN_RATE = 0.12f;
        private const float COMBO_ILLUSION_CHANCE = 0.25f;
        private const float COMBO_ILLUSION_REFLECT = 0.08f;

        // v0.39.46：镜像分身反弹递归防护——两边都带 Illusion+Clone 时会互相回敬到爆栈
        private static readonly HashSet<long> _comboReflectGuard = new HashSet<long>();

        // ============================================================
        // 表构建
        // ============================================================

        private static Dictionary<(PrototypeTag, PrototypeTag), ComboEffect> BuildComboTable()
        {
            var t = new Dictionary<(PrototypeTag, PrototypeTag), ComboEffect>();

            Add(t, PrototypeTag.Burn, PrototypeTag.Chain, new ComboEffect
            {
                Id = "burn_chain",
                NameZh = "燃烧传染",
                DescZh = "溅射半径内的敌人也会被点燃",
                OnAttack = ComboBurnChain
            });

            Add(t, PrototypeTag.Poison, PrototypeTag.Curse, new ComboEffect
            {
                Id = "poison_curse",
                NameZh = "毒咒蔓延",
                DescZh = "命中 50% 掷骰把中毒传给周围敌人，主目标额外虚弱",
                OnAttack = ComboPoisonCurse
            });

            Add(t, PrototypeTag.Lifesteal, PrototypeTag.Berserk, new ComboEffect
            {
                Id = "lifesteal_berserk",
                NameZh = "狂暴吸血",
                DescZh = "狂暴下额外吸取本次伤害的 15%",
                OnAttack = ComboLifestealBerserk
            });

            Add(t, PrototypeTag.Stun, PrototypeTag.Crit, new ComboEffect
            {
                Id = "stun_crit",
                NameZh = "眩晕暴击",
                DescZh = "对已眩晕目标伤害 ×1.6",
                OnAttack = ComboStunCrit
            });

            Add(t, PrototypeTag.Poison, PrototypeTag.Lifesteal, new ComboEffect
            {
                Id = "poison_lifesteal",
                NameZh = "毒血汲取",
                DescZh = "目标中毒时额外吸取 10% 伤害",
                OnAttack = ComboPoisonLifesteal
            });

            Add(t, PrototypeTag.Summon, PrototypeTag.Lifesteal, new ComboEffect
            {
                Id = "summon_lifesteal",
                NameZh = "血契召唤",
                DescZh = "按伤害 20% 回血，并 25% 概率唤出灵兽助战",
                OnAttack = ComboSummonLifesteal
            });

            Add(t, PrototypeTag.Execute, PrototypeTag.Weakness, new ComboEffect
            {
                Id = "execute_weakness",
                NameZh = "斩杀虚弱",
                DescZh = "虚弱目标的斩杀线从 15% 提升到 35%",
                OnAttack = ComboExecuteWeakness
            });

            Add(t, PrototypeTag.Stun, PrototypeTag.Curse, new ComboEffect
            {
                Id = "stun_curse",
                NameZh = "咒缚麻痹",
                DescZh = "对已眩晕目标延长定身 2.5s，当次伤害 ×1.25",
                OnAttack = ComboStunCurse
            });

            Add(t, PrototypeTag.Shield, PrototypeTag.Regeneration, new ComboEffect
            {
                Id = "shield_regen",
                NameZh = "护盾再生",
                DescZh = "护盾状态下把 12% 来袭伤害转成回血",
                OnDefend = ComboShieldRegen
            });

            Add(t, PrototypeTag.Illusion, PrototypeTag.Clone, new ComboEffect
            {
                Id = "illusion_clone",
                NameZh = "镜像分身",
                DescZh = "25% 概率完全免伤并把 8% 伤害回敬攻击者",
                OnDefend = ComboIllusionClone
            });

            return t;
        }

        private static void Add(Dictionary<(PrototypeTag, PrototypeTag), ComboEffect> table,
            PrototypeTag a, PrototypeTag b, ComboEffect eff)
        {
            table[(a, b)] = eff;
        }

        /// <summary>查表（正反两种写法都认）</summary>
        public static bool TryGetCombo(PrototypeTag main, PrototypeTag sub, out ComboEffect effect)
        {
            effect = null;
            if (_combos.Count == 0) return false;
            if (_combos.TryGetValue((main, sub), out effect)) return true;
            if (_combos.TryGetValue((sub, main), out effect)) return true;
            return false;
        }

        // ============================================================
        // 接入点
        // ============================================================

        /// <summary>攻击侧联动（OnAttack 末尾调用）</summary>
        private static void TryTriggerAttackCombo(Actor attacker, Actor target, PrototypeDef proto, ref float damage)
        {
            if (proto == null) return;
            ComboEffect combo;
            if (!TryGetCombo(proto.MainTag, proto.SubTag, out combo)) return;
            if (combo == null || combo.OnAttack == null) return;

            try
            {
                combo.OnAttack(attacker, target, proto, ref damage);
                DSDebug.Verbose("[组合] " + attacker.getName() + " 触发「" + combo.NameZh + "」→ " + target.getName());
            }
            catch (System.Exception e)
            {
                DSDebug.Verbose("[GeneCultivation] 组合联动异常 " + combo.Id + ": " + e.Message);
            }
        }

        /// <summary>防守侧联动（OnDefend 末尾调用）</summary>
        private static void TryTriggerDefendCombo(Actor defender, Actor attacker, PrototypeDef proto, ref float damage)
        {
            if (proto == null) return;
            ComboEffect combo;
            if (!TryGetCombo(proto.MainTag, proto.SubTag, out combo)) return;
            if (combo == null || combo.OnDefend == null) return;

            try
            {
                combo.OnDefend(defender, attacker, proto, ref damage);
                DSDebug.Verbose("[组合] " + defender.getName() + " 触发「" + combo.NameZh + "」");
            }
            catch (System.Exception e)
            {
                DSDebug.Verbose("[GeneCultivation] 组合联动异常 " + combo.Id + ": " + e.Message);
            }
        }

        // ============================================================
        // 10 组联动机制
        // ============================================================

        /// <summary>燃烧传染：溅射半径内敌人一并点燃（每击 50% 掷骰）</summary>
        private static void ComboBurnChain(Actor atk, Actor tgt, PrototypeDef proto, ref float dmg)
        {
            if (UnityEngine.Random.value >= COMBO_SPREAD_CHANCE) return;
            SpreadStatusToEnemies(atk, tgt.current_position, "burning", COMBO_BURN_SPREAD_DURATION);
        }

        /// <summary>毒咒蔓延：中毒传染给周围敌人，主目标额外虚弱</summary>
        private static void ComboPoisonCurse(Actor atk, Actor tgt, PrototypeDef proto, ref float dmg)
        {
            ForceStatus(tgt, "weakened", COMBO_CURSE_WEAK_DURATION);
            if (UnityEngine.Random.value >= COMBO_SPREAD_CHANCE) return;
            SpreadStatusToEnemies(atk, tgt.current_position, "poisoned", COMBO_POISON_SPREAD_DURATION);
        }

        /// <summary>狂暴吸血：狂暴状态下额外按伤害比例吸血（确定性，不掷骰）</summary>
        private static void ComboLifestealBerserk(Actor atk, Actor tgt, PrototypeDef proto, ref float dmg)
        {
            float heal = dmg * COMBO_BERSERK_LIFESTEAL_BONUS;
            if (heal >= 1f) TryHeal(atk, heal);
        }

        /// <summary>眩晕暴击：对已眩晕目标，本次伤害放大</summary>
        private static void ComboStunCrit(Actor atk, Actor tgt, PrototypeDef proto, ref float dmg)
        {
            if (HasStatus(tgt, "stunned")) dmg *= COMBO_STUN_CRIT_MULT;
        }

        /// <summary>毒血汲取：目标中毒时按伤害比例回血</summary>
        private static void ComboPoisonLifesteal(Actor atk, Actor tgt, PrototypeDef proto, ref float dmg)
        {
            if (!HasStatus(tgt, "poisoned")) return;
            float heal = dmg * COMBO_POISON_LIFESTEAL;
            if (heal >= 1f) TryHeal(atk, heal);
        }

        /// <summary>血契召唤：按伤害回血，并概率唤出灵兽助战</summary>
        private static void ComboSummonLifesteal(Actor atk, Actor tgt, PrototypeDef proto, ref float dmg)
        {
            float heal = dmg * COMBO_SUMMON_LIFESTEAL;
            if (heal >= 1f) TryHeal(atk, heal);
            if (UnityEngine.Random.value < COMBO_SUMMON_CHANCE)
            {
                try { SummonEngine.TrySummon(atk, tgt, proto); }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            }
        }

        /// <summary>咒缚麻痹：眩晕目标被延长定身且当次伤害提升</summary>
        private static void ComboStunCurse(Actor atk, Actor tgt, PrototypeDef proto, ref float dmg)
        {
            if (!HasStatus(tgt, "stunned")) return;
            dmg *= COMBO_STUN_CURSE_MULT;
            ForceStatus(tgt, "stunned", COMBO_STUN_CURSE_DURATION);
        }

        /// <summary>斩杀虚弱：虚弱目标斩杀线提高</summary>
        private static void ComboExecuteWeakness(Actor atk, Actor tgt, PrototypeDef proto, ref float dmg)
        {
            if (!HasStatus(tgt, "weakened")) return;
            TryExecute(atk, tgt, PrototypeTag.Execute, dmg, COMBO_EXECUTE_HP_THRESHOLD);
        }

        /// <summary>护盾再生：护盾在身时，把一部分来袭伤害转成回血</summary>
        private static void ComboShieldRegen(Actor def, Actor atk, PrototypeDef proto, ref float dmg)
        {
            if (def == null || !HasStatus(def, "shield")) return;
            float heal = dmg * COMBO_SHIELD_REGEN_RATE;
            if (heal >= 1f) TryHeal(def, heal);
        }

        /// <summary>镜像分身：概率完全免伤并把部分伤害回敬攻击者（带反弹递归防护）</summary>
        private static void ComboIllusionClone(Actor def, Actor atk, PrototypeDef proto, ref float dmg)
        {
            if (def == null || UnityEngine.Random.value >= COMBO_ILLUSION_CHANCE) return;

            float reflect = dmg * COMBO_ILLUSION_REFLECT;
            dmg = 0f;
            try { PrototypeFx.PlayDefendFx(def, PrototypeTag.Clone); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            if (atk == null || !atk.isAlive() || reflect < 1f) return;

            long defId = def.getID();
            if (_comboReflectGuard.Contains(defId)) return;   // 已在反弹链里，不再回敬
            _comboReflectGuard.Add(defId);
            try
            {
                atk.getHit(reflect, false, AttackType.Other, def, pSkipIfShake: false, pMetallicWeapon: false, pCheckDamageReduction: true);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            finally
            {
                _comboReflectGuard.Remove(defId);
            }
        }

        // ============================================================
        // 小工具
        // ============================================================

        private static bool HasStatus(Actor actor, string statusId)
        {
            try { return actor != null && actor.hasStatus(statusId); }
            catch (System.Exception) { return false; }
        }

        /// <summary>强制附加状态（组合效果不走概率，保证"组合真的不一样"）</summary>
        private static void ForceStatus(Actor target, string statusId, float duration)
        {
            if (target == null || string.IsNullOrEmpty(statusId)) return;
            try
            {
                DSStatusManager.SafeAddStatusEffect(target, statusId, duration);
                Code.Combat.Fx.CombatStatusFx.Attach(target, statusId, duration);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>把状态传染给半径内的敌方单位（同 Chain 的敌我判定口径）</summary>
        private static void SpreadStatusToEnemies(Actor attacker, Vector2 center, string statusId, float duration)
        {
            if (attacker == null || World.world == null || World.world.units == null) return;
            var units = World.world.units.getSimpleList();
            if (units == null) return;

            int affected = 0;
            for (int i = 0; i < units.Count; i++)
            {
                if (affected >= COMBO_SPREAD_MAX_TARGETS) break;
                Actor other = units[i];
                if (other == null || !other.isAlive()) continue;
                if (other == attacker) continue;
                if (!IsHostile(attacker, other)) continue;
                if (Toolbox.DistVec2Float(center, other.current_position) > COMBO_SPREAD_RADIUS) continue;
                ForceStatus(other, statusId, duration);
                affected++;
            }
        }

        private static bool IsHostile(Actor a, Actor b)
        {
            if (a == null || b == null) return false;
            if (a == b) return false;
            if (a.kingdom != null && b.kingdom != null) return a.kingdom.isEnemy(b.kingdom);
            return true;   // 野生/无王国：与溅射口径一致，视为敌对
        }
    }
}
