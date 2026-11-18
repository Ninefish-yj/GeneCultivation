// ============================================================
// 文件: Code/Integration/WorldfallSkillRegistry.cs
// 职责: 把当前单位显式绑定的 cx_ 图鉴超能接进 Worldfall 魔法面板。
// 核实要点（对照 _refs/Worldfall/FirstPerson 反编译源码）:
//   1) 自定义 SpellId 没有对应 SpellAsset，不能仅靠原版法术列表注入。
//   2) Abilities.Known 同时服务面板与技能选择，必须在这里追加能力。
//   3) Ability.Effect = Func<AbilityUse,bool>；AbilityUse 是 internal struct，
//      因此用 DynamicMethod 装箱后转发到本类的 HandleCast。
//   4) Motion 设为 Cast 即视为法术；真实消耗完全由图鉴代价引擎执行。
// ============================================================

using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using Code.Realm;
using Code.Realm.AbilityCodex;
using HarmonyLib;
using UnityEngine;

namespace Code.Integration
{
    public static class WorldfallSkillRegistry
    {
        private const string ABILITIES_TYPE = "FirstPerson.Abilities";
        private const string ABILITY_TYPE = "FirstPerson.Ability";
        private const string ABILITY_USE_TYPE = "FirstPerson.AbilityUse";
        private const string HARMONY_ID = "GeneCultivation.WorldfallSkillRegistry";
        private const float RETRY_INTERVAL = 2f;
        private const int PANEL_COST = 0;
        private const float PANEL_RANGE = 10f;

        private static bool _initialized;
        private static bool _failed;
        private static float _nextTry;

        private static Type _abilityType;
        private static Type _abilityUseType;
        private static Type _abilitiesType;
        private static Type _iconType;
        private static object _motionCast;
        private static FieldInfo _selfField;
        private static FieldInfo _atField;
        private static FieldInfo _targetField;
        private static MethodInfo _nearestFoe;

        private static readonly Dictionary<string, object> _abilities =
            new Dictionary<string, object>();

        /// <summary>准备反射元数据并安装 Known Postfix；具体能力按当前单位懒加载。</summary>
        public static void Init()
        {
            if (_initialized || _failed) return;
            if (!WorldfallBridge.IsLoaded) return;
            if (Time.unscaledTime < _nextTry) return;
            _nextTry = Time.unscaledTime + RETRY_INTERVAL;

            try
            {
                if (!FindTypes()) { _failed = true; return; }
                PrepareAbilityMetadata();
                InstallPatch();
                _initialized = true;
                Debug.Log("[GeneCultivation] Worldfall codex registry ready");
            }
            catch (Exception e)
            {
                _failed = true;
                Debug.LogError("[GeneCultivation] Worldfall codex registry failed: " + e.Message);
            }
        }

        private static bool FindTypes()
        {
            var assembly = FindAssembly();
            if (assembly == null)
            {
                Debug.LogError("[GeneCultivation] Worldfall assembly not found");
                return false;
            }

            _abilityType = assembly.GetType(ABILITY_TYPE);
            _abilityUseType = assembly.GetType(ABILITY_USE_TYPE);
            _abilitiesType = assembly.GetType(ABILITIES_TYPE);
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
                if (assemblies[i].GetType(ABILITY_TYPE) != null) return assemblies[i];
            return null;
        }

        private static void PrepareAbilityMetadata()
        {
            var motionType = _abilityType.Assembly.GetType("FirstPerson.AbilityMotion");
            _iconType = _abilityType.Assembly.GetType("FirstPerson.AbilityIcon");
            if (motionType == null || _iconType == null)
                throw new Exception("AbilityMotion/AbilityIcon not found");
            _motionCast = Enum.Parse(motionType, "Cast");
        }

        private static object GetOrBuildAbility(ProtoSkill skill)
        {
            if (skill == null) return null;
            object cached;
            if (_abilities.TryGetValue(skill.Id, out cached)) return cached;

            AbilityCodexEntry entry = AbilityCodexEffect.EntryOf(skill);
            if (entry == null) return null;
            Delegate effect = BuildEffect(skill.Id);
            if (effect == null) return null;

            object ability = Activator.CreateInstance(_abilityType);
            SetField(ability, "Name", entry.Name);
            SetField(ability, "Blurb", entry.Mechanism + "\n代价：" + entry.CostText);
            SetField(ability, "SpellId", skill.Id);
            SetField(ability, "Cooldown", Mathf.Max(2.5f, 7f - Mathf.Clamp(entry.Tier, 1, 13) * 0.3f));
            SetField(ability, "Cost", PANEL_COST);
            SetField(ability, "Motion", _motionCast);
            SetField(ability, "Icon", Enum.Parse(_iconType, IconName(entry.Series)));
            SetField(ability, "Prop", "plasma");
            SetField(ability, "Glow", EntryColor(entry));

            bool aimed = !IsSelfCentered(entry.EffectKind);
            SetField(ability, "Aimed", aimed);
            SetField(ability, "Range", aimed ? PANEL_RANGE : 0f);
            SetField(ability, "Radius", Mathf.Clamp(entry.Radius, 1.2f, 7f));
            SetField(ability, "Effect", effect);

            _abilities[skill.Id] = ability;
            return ability;
        }

        private static void SetField(object ability, string name, object value)
        {
            var field = _abilityType.GetField(name, BindingFlags.Public | BindingFlags.Instance);
            if (field != null) field.SetValue(ability, value);
        }

        /// <summary>生成 Func&lt;AbilityUse,bool&gt;，同时携带当前图鉴技能 Id。</summary>
        private static Delegate BuildEffect(string skillId)
        {
            try
            {
                var method = new DynamicMethod(
                    "GC_Cast_" + skillId,
                    typeof(bool),
                    new[] { _abilityUseType },
                    typeof(WorldfallSkillRegistry).Module,
                    true);

                var il = method.GetILGenerator();
                il.Emit(OpCodes.Ldarg_0);
                il.Emit(OpCodes.Box, _abilityUseType);
                il.Emit(OpCodes.Ldstr, skillId);
                il.Emit(OpCodes.Call, typeof(WorldfallSkillRegistry).GetMethod(
                    nameof(HandleCast), BindingFlags.Static | BindingFlags.NonPublic));
                il.Emit(OpCodes.Ret);

                var funcType = typeof(Func<,>).MakeGenericType(_abilityUseType, typeof(bool));
                return method.CreateDelegate(funcType);
            }
            catch (Exception e)
            {
                Debug.LogError("[GeneCultivation] BuildEffect(" + skillId + ") failed: " + e.Message);
                return null;
            }
        }

        private static bool HandleCast(object boxedUse, string skillId)
        {
            try
            {
                var self = _selfField.GetValue(boxedUse) as Actor;
                if (self == null || !self.isAlive()) return false;

                ProtoSkill bound = PrototypeSkillTable.ForActor(self);
                if (bound == null || !string.Equals(bound.Id, skillId, StringComparison.Ordinal)) return false;

                var target = _targetField.GetValue(boxedUse) as Actor;
                if (target == null || !target.isAlive())
                    target = FindNearestFoe(self, (Vector2)_atField.GetValue(boxedUse));

                string reason;
                return PrototypeSkillTable.CastSpecific(self, bound, target, out reason);
            }
            catch (Exception e)
            {
                Debug.LogError("[GeneCultivation] Worldfall codex cast failed: " + e.Message);
                return false;
            }
        }

        private static Actor FindNearestFoe(Actor self, Vector2 at)
        {
            if (_nearestFoe == null) return null;
            try { return _nearestFoe.Invoke(null, new object[] { self, at, 3f }) as Actor; }
            catch { return null; }
        }

        private static void InstallPatch()
        {
            var known = _abilitiesType.GetMethod("Known", BindingFlags.Public | BindingFlags.Static);
            if (known == null) throw new Exception("Abilities.Known not found");

            var postfix = typeof(WorldfallSkillRegistry).GetMethod(
                nameof(KnownPostfix), BindingFlags.Static | BindingFlags.NonPublic);
            var harmony = new Harmony(HARMONY_ID);
            harmony.Patch(known, postfix: new HarmonyMethod(postfix));
        }

        /// <summary>只向 Worldfall 当前操控单位追加其当前绑定的图鉴能力。</summary>
        private static void KnownPostfix(Actor __0, object __result)
        {
            try
            {
                if (__0 == null || !__0.isAlive()) return;
                Actor host = WorldfallBridge.GetControlledActor();
                if (host == null || !ReferenceEquals(host, __0)) return;

                ProtoSkill skill = PrototypeSkillTable.ForActor(host);
                object ability = GetOrBuildAbility(skill);
                if (ability == null) return;
                var list = __result as IList;
                if (list != null && !list.Contains(ability)) list.Add(ability);
            }
            catch (Exception e)
            {
                Debug.LogError("[GeneCultivation] Known postfix failed: " + e.Message);
            }
        }

        private static Color EntryColor(AbilityCodexEntry entry)
        {
            uint rgb = entry.Rgb;
            return new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, 1f);
        }

        private static bool IsSelfCentered(AbilityEffectKind kind)
        {
            return kind == AbilityEffectKind.Heal
                || kind == AbilityEffectKind.Shield
                || kind == AbilityEffectKind.Buff
                || kind == AbilityEffectKind.Utility;
        }

        private static string IconName(AbilitySeries series)
        {
            switch (series)
            {
                case AbilitySeries.Element: return "Fire";
                case AbilitySeries.Beast:
                case AbilitySeries.Body: return "Rage";
                case AbilitySeries.Space: return "Blink";
                case AbilitySeries.Time: return "Snow";
                case AbilitySeries.Life:
                case AbilitySeries.Fate: return "Heal";
                case AbilitySeries.Death: return "Skull";
                default: return "Plasma";
            }
        }
    }
}
