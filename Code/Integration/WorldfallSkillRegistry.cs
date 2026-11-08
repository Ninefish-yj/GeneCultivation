// ============================================================
// 文件: Code/Integration/WorldfallSkillRegistry.cs
// 职责: 把本模组的 8 个主动技能接进 Worldfall 的魔法面板
// 核实要点（对照 _refs/Worldfall/FirstPerson 反编译源码）:
//   1) Abilities.Known(Actor) 只认两条来源：
//        For(a)（物种自带）+ GameSpellsOf(a)（a._spells + LearnedOf 的 id
//        经 AssetManager.spells.get(id) 解析，Abilities.cs:1602-1616）
//      自定义 id 查不到 SpellAsset → 被丢弃，所以「只写 SpellAbilities 字典」
//      在面板里永远不会出现（SpellAbilities 只是 SpellAsset→Ability 的缓存）。
//   2) 面板真正取列表的地方是 Hud.MagicLists(Actor)，缓存字段 _magicSpells
//      (Hud.cs:8497/8526/26214)，DrawMagicPage 直接遍历它。
//      → 唯一可靠注入点：Hud.MagicLists 的 Harmony Postfix，把它追加进列表。
//   3) Ability(Ability.cs) 字段: Name/Blurb/Motion/Icon/Cooldown/Cost/
//      Magic(bool?)/Aimed/Range/Radius/Delay/Prop/Glow/Sound/Effect/SpellId
//      Effect 类型 = Func<AbilityUse,bool>；AbilityUse(AbilityUse.cs) 是
//      internal struct，本程序集无法直接写该签名 → 用 DynamicMethod 装箱转发。
//   4) IsMagic = Magic ?? (Motion == Cast)，故只需把 Motion 设成 Cast，
//      Magic 留 null 即视为法术，不必碰 Nullable。
// ============================================================

using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using Code.Realm.ActiveSkills;
using HarmonyLib;
using UnityEngine;

namespace Code.Integration
{
    /// <summary>把基因修炼的主动技能接进 Worldfall 魔法面板</summary>
    public static class WorldfallSkillRegistry
    {
        private const string ABILITIES_TYPE = "FirstPerson.Abilities";
        private const string ABILITY_TYPE = "FirstPerson.Ability";
        private const string ABILITY_USE_TYPE = "FirstPerson.AbilityUse";
        private const string HARMONY_ID = "GeneCultivation.WorldfallSkillRegistry";
        private const float RETRY_INTERVAL = 2f;

        // 面板上的统一消耗；冷却取 ActiveSkillRegistry 里的真实值
        private const int PANEL_COST = 10;
        private const float PANEL_RANGE = 10f;

        private static bool _initialized;
        private static bool _failed;
        private static float _nextTry;

        private static Type _abilityType;
        private static Type _abilityUseType;
        private static Type _abilitiesType;
        private static FieldInfo _selfField;
        private static FieldInfo _atField;
        private static FieldInfo _targetField;
        private static MethodInfo _nearestFoe;

        private static readonly Dictionary<ActiveSkillType, object> _abilities =
            new Dictionary<ActiveSkillType, object>();

        /// <summary>初始化：建 8 个 Ability + 挂 Hud.MagicLists Postfix（幂等）</summary>
        public static void Init()
        {
            if (_initialized || _failed) return;
            if (!WorldfallBridge.IsLoaded) return;
            if (Time.unscaledTime < _nextTry) return;
            _nextTry = Time.unscaledTime + RETRY_INTERVAL;

            try
            {
                if (!FindTypes()) { _failed = true; return; }

                BuildAbilities();
                InstallPatch();

                _initialized = true;
                Debug.Log("[GeneCultivation] Worldfall skill registry ready (" + _abilities.Count + " skills)");
            }
            catch (Exception e)
            {
                _failed = true;
                Debug.LogError("[GeneCultivation] Worldfall skill registry failed: " + e.Message);
            }
        }

        // ============================================================
        // 类型/成员定位
        // ============================================================

        private static bool FindTypes()
        {
            var asm = FindAssembly();
            if (asm == null)
            {
                Debug.LogError("[GeneCultivation] Worldfall assembly not found");
                return false;
            }

            _abilityType = asm.GetType(ABILITY_TYPE);
            _abilityUseType = asm.GetType(ABILITY_USE_TYPE);
            _abilitiesType = asm.GetType(ABILITIES_TYPE);

            if (_abilityType == null || _abilityUseType == null || _abilitiesType == null)
            {
                Debug.LogError("[GeneCultivation] Worldfall types missing (Ability/AbilityUse/Abilities)");
                return false;
            }

            _selfField = _abilityUseType.GetField("Self", BindingFlags.Public | BindingFlags.Instance);
            _atField = _abilityUseType.GetField("At", BindingFlags.Public | BindingFlags.Instance);
            _targetField = _abilityUseType.GetField("Target", BindingFlags.Public | BindingFlags.Instance);
            _nearestFoe = _abilitiesType.GetMethod("NearestFoe", BindingFlags.NonPublic | BindingFlags.Static);

            if (_selfField == null || _atField == null || _targetField == null)
            {
                Debug.LogError("[GeneCultivation] Worldfall member mismatch (AbilityUse fields)");
                return false;
            }

            return true;
        }

        private static Assembly FindAssembly()
        {
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            for (int i = 0; i < assemblies.Length; i++)
            {
                if (assemblies[i].GetType(ABILITY_TYPE) != null) return assemblies[i];
            }
            return null;
        }

        // ============================================================
        // Ability 构建
        // ============================================================

        private static void BuildAbilities()
        {
            var motionType = _abilityType.Assembly.GetType("FirstPerson.AbilityMotion");
            var iconType = _abilityType.Assembly.GetType("FirstPerson.AbilityIcon");
            if (motionType == null || iconType == null)
            {
                throw new Exception("AbilityMotion/AbilityIcon not found");
            }

            var motionCast = Enum.Parse(motionType, "Cast");

            foreach (ActiveSkillType skill in Enum.GetValues(typeof(ActiveSkillType)))
            {
                var def = ActiveSkillRegistry.Get(skill);
                if (def == null) continue;

                var ability = Activator.CreateInstance(_abilityType);

                SetField("Name", def.NameZh);
                SetField("Blurb", def.DescZh);
                SetField("SpellId", SkillId(skill));
                SetField("Cooldown", def.Cooldown);
                SetField("Cost", PANEL_COST);
                SetField("Motion", motionCast);
                SetField("Icon", Enum.Parse(iconType, IconName(skill)));
                SetField("Prop", "plasma");
                SetField("Glow", IconGlow(skill));

                bool aimed = !IsSelfBuff(skill);
                SetField("Aimed", aimed);
                SetField("Range", aimed ? PANEL_RANGE : 0f);
                SetField("Radius", 2f);

                var effect = BuildEffect(skill);
                if (effect != null) SetField("Effect", effect);

                _abilities[skill] = ability;

                void SetField(string name, object value)
                {
                    var f = _abilityType.GetField(name, BindingFlags.Public | BindingFlags.Instance);
                    if (f != null) f.SetValue(ability, value);
                }
            }
        }

        /// <summary>
        /// 生成 Func&lt;AbilityUse,bool&gt;：AbilityUse 是 internal struct，
        /// 本程序集签不了名，用 DynamicMethod 装箱后转调 HandleCast。
        /// </summary>
        private static Delegate BuildEffect(ActiveSkillType skill)
        {
            try
            {
                var dm = new DynamicMethod(
                    "GC_Cast_" + skill,
                    typeof(bool),
                    new[] { _abilityUseType },
                    typeof(WorldfallSkillRegistry).Module,
                    true);

                var il = dm.GetILGenerator();
                il.Emit(OpCodes.Ldarg_0);
                il.Emit(OpCodes.Box, _abilityUseType);
                il.Emit(OpCodes.Ldc_I4, (int)skill);
                il.Emit(OpCodes.Call, typeof(WorldfallSkillRegistry).GetMethod(
                    nameof(HandleCast), BindingFlags.Static | BindingFlags.NonPublic));
                il.Emit(OpCodes.Ret);

                var funcType = typeof(Func<,>).MakeGenericType(_abilityUseType, typeof(bool));
                return dm.CreateDelegate(funcType);
            }
            catch (Exception e)
            {
                Debug.LogError("[GeneCultivation] BuildEffect(" + skill + ") failed: " + e.Message);
                return null;
            }
        }

        /// <summary>Worldfall 施法回调（经 DynamicMethod 装箱后进来）</summary>
        private static bool HandleCast(object boxedUse, int skillId)
        {
            try
            {
                var self = _selfField.GetValue(boxedUse) as Actor;
                if (self == null || !self.isAlive()) return false;

                var target = _targetField.GetValue(boxedUse) as Actor;
                if (target == null || !target.isAlive())
                {
                    target = FindNearestFoe(self, (Vector2)_atField.GetValue(boxedUse));
                }

                return ActiveSkillManager.Cast(self, (ActiveSkillType)skillId, target);
            }
            catch (Exception e)
            {
                Debug.LogError("[GeneCultivation] Worldfall cast failed: " + e.Message);
                return false;
            }
        }

        /// <summary>借 Worldfall 自己的 NearestFoe 找目标（私有静态，反射调用）</summary>
        private static Actor FindNearestFoe(Actor self, Vector2 at)
        {
            if (_nearestFoe == null) return null;
            try
            {
                return _nearestFoe.Invoke(null, new object[] { self, at, 3f }) as Actor;
            }
            catch
            {
                return null;
            }
        }

        // ============================================================
        // 注入：Hud.MagicLists Postfix
        // ============================================================

        private static void InstallPatch()
        {
            var known = _abilitiesType.GetMethod("Known",
                BindingFlags.Public | BindingFlags.Static);
            if (known == null)
            {
                throw new Exception("Abilities.Known not found");
            }

            var postfix = typeof(WorldfallSkillRegistry).GetMethod(
                nameof(KnownPostfix), BindingFlags.Static | BindingFlags.NonPublic);

            var harmony = new Harmony(HARMONY_ID);
            harmony.Patch(known, postfix: new HarmonyMethod(postfix));
        }

        /// <summary>
        /// 往 Known() 返回的列表里追加本模组技能。
        /// 必须挂 Known 而不是 Hud.MagicLists：Abilities.Chosen()/ByKey() 也走 Known()，
        /// 只改 HUD 列表会出现「面板看得到、按 X 却释放成原版技能」。
        /// </summary>
        private static void KnownPostfix(Actor __0, object __result)
        {
            try
            {
                if (_abilities.Count == 0) return;
                if (__0 == null || !__0.isAlive()) return;

                // v0.40.1：只给"被操控的玩家单位"追加技能。
                // Known() 在 Worldfall 的 AI/怪物侧也会被调用，无条件追加会让每次调用都多分配 8 个对象。
                Actor host = WorldfallBridge.GetControlledActor();
                if (host == null || !ReferenceEquals(host, __0)) return;

                var list = __result as IList;
                if (list == null) return;

                foreach (var ab in _abilities.Values)
                {
                    if (!list.Contains(ab)) list.Add(ab);
                }
            }
            catch (Exception e)
            {
                Debug.LogError("[GeneCultivation] Known postfix failed: " + e.Message);
            }
        }

        // ============================================================
        // 技能 -> 面板显示 映射
        // ============================================================

        private static string SkillId(ActiveSkillType skill)
        {
            return "gc_" + skill.ToString().ToLowerInvariant();
        }

        private static bool IsSelfBuff(ActiveSkillType skill)
        {
            return skill == ActiveSkillType.BloodBerserk || skill == ActiveSkillType.ShadowClone;
        }

        private static string IconName(ActiveSkillType skill)
        {
            switch (skill)
            {
                case ActiveSkillType.FireStorm: return "Fire";
                case ActiveSkillType.IceDomain: return "Frost";
                case ActiveSkillType.ThunderWrath: return "Plasma";
                case ActiveSkillType.DeathSentence: return "Skull";
                case ActiveSkillType.HolyLight: return "Heal";
                case ActiveSkillType.TimeStop: return "Snow";
                case ActiveSkillType.BloodBerserk: return "Rage";
                case ActiveSkillType.ShadowClone: return "Blink";
                default: return "Plasma";
            }
        }

        private static Color IconGlow(ActiveSkillType skill)
        {
            switch (skill)
            {
                case ActiveSkillType.FireStorm: return new Color(1f, 0.45f, 0.15f);
                case ActiveSkillType.IceDomain: return new Color(0.55f, 0.9f, 1f);
                case ActiveSkillType.ThunderWrath: return new Color(0.7f, 0.85f, 1f);
                case ActiveSkillType.DeathSentence: return new Color(0.65f, 0.2f, 0.75f);
                case ActiveSkillType.HolyLight: return new Color(1f, 0.95f, 0.6f);
                case ActiveSkillType.TimeStop: return new Color(0.8f, 0.95f, 1f);
                case ActiveSkillType.BloodBerserk: return new Color(0.9f, 0.2f, 0.2f);
                case ActiveSkillType.ShadowClone: return new Color(0.4f, 0.4f, 0.6f);
                default: return Color.white;
            }
        }
    }
}
