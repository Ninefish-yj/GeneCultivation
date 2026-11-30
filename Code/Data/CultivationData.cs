
using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Core;
using Code.Realm;
using Code.Sect;

namespace Code.Data
{
    public static partial class CultivationData
    {
        private const string K_ENERGY = Code.Core.Persistence.SaveKeys.Energy;
        private const string K_TURB = Code.Core.Persistence.SaveKeys.Turbulence;
        private const string K_TIER = Code.Core.Persistence.SaveKeys.Tier;
        private const string K_ANCHOR_MIND = Code.Core.Persistence.SaveKeys.AnchorMind;
        private const string K_DOMAIN = Code.Core.Persistence.SaveKeys.Domain;
        private const string K_SANCTUARY_ACTIVE = Code.Core.Persistence.SaveKeys.SanctuaryActive;
        private const string K_IN_DIVINE_REALM = Code.Core.Persistence.SaveKeys.InDivineRealm;
        private const string K_PERMANENTLY_FALLEN = Code.Core.Persistence.SaveKeys.PermanentlyFallen;
        private const string K_ENLIGHTENMENT_EXP = Code.Core.Persistence.SaveKeys.EnlightenmentExp;
        private const string K_ENLIGHT_DURATION = Code.Core.Persistence.SaveKeys.EnlightenmentDuration;
        private const string K_LAST_YEAR = Code.Core.Persistence.SaveKeys.LastYear;
        private const string K_COOLDOWN_PREFIX = Code.Core.Persistence.SaveKeys.CooldownPrefix;
        private const string K_MASTERY = Code.Core.Persistence.SaveKeys.Mastery;
        private const string K_PACT_CONTROL = Code.Core.Persistence.SaveKeys.PactControl;
        private const string K_GENE_ENERGY_CACHE = Code.Core.Persistence.SaveKeys.GeneEnergyCache;
        private const string K_LINKAGE_DAMAGE = Code.Core.Persistence.SaveKeys.LinkageDamage;
        private const string K_LINKAGE_DEFENSE = Code.Core.Persistence.SaveKeys.LinkageDefense;
        private const string K_LINKAGE_HEALTH = Code.Core.Persistence.SaveKeys.LinkageHealth;
        private const string K_LINKAGE_SKILL = Code.Core.Persistence.SaveKeys.LinkageSkill;
        private const string K_FAITH = Code.Core.Persistence.SaveKeys.Faith;
        private const string K_MARTYRS = Code.Core.Persistence.SaveKeys.Martyrs;
        private const string K_PIETY = Code.Core.Persistence.SaveKeys.Piety;
        private const string K_APOSTATES = Code.Core.Persistence.SaveKeys.Apostates;
        private const string K_DIVINE_FLAW = Code.Core.Persistence.SaveKeys.DivineFlaw;


        private static string SafeGetActorName(Actor actor)
        {
            if (actor == null) return "null";
            try { return actor.getName(); }
            catch (System.Exception) { return "Actor#" + actor.getID(); }
        }

        public static void EnsureCustomDataInitialized(Actor actor)
        {
            if (actor == null) return;
            var data = ActorDataAccessor.GetData(actor);
            if (data == null) return;

            string actorName = SafeGetActorName(actor);

            try
            {
                if (data.custom_data_float == null)
                {
                    data.custom_data_float = new CustomDataContainer<float>();
                }
            }
            catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[CultivationData] 已忽略异常: " + __dsEx.Message); }

            try
            {
                if (data.custom_data_int == null)
                {
                    data.custom_data_int = new CustomDataContainer<int>();
                }
            }
            catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[CultivationData] 已忽略异常: " + __dsEx.Message); }

            try
            {
                if (data.custom_data_string == null)
                {
                    data.custom_data_string = new CustomDataContainer<string>();
                }
            }
            catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[CultivationData] 已忽略异常: " + __dsEx.Message); }

            try
            {
                if (data.custom_data_bool == null)
                {
                    data.custom_data_bool = new CustomDataContainer<bool>();
                }
            }
            catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[CultivationData] 已忽略异常: " + __dsEx.Message); }

            try { Code.Core.Persistence.SaveSchema.Migrate(data); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[CultivationData] 已忽略异常: " + __dsEx.Message); }
        }

        private static ActorData GetDataOnce(Actor actor)
        {
            if (actor == null) return null;
            return ActorDataAccessor.GetData(actor);
        }

        public static float GetEnergy(Actor actor)
        {
            var data = GetDataOnce(actor);
            if (data == null) return 0f;
            if (data.custom_data_float == null) return 0f;
            data.custom_data_float.TryGetValue(K_ENERGY, out float val);
            return val;
        }
        private static void SetCustomFloat(Actor actor, string key, float value)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            EnsureCustomDataInitialized(actor);
            if (ActorDataAccessor.GetData(actor).custom_data_float == null) return;
            ActorDataAccessor.GetData(actor).custom_data_float[key] = value;
        }

        public static void SetEnergy(Actor actor, float value)
        {
            var data = GetDataOnce(actor);
            if (data == null) return;
            EnsureCustomDataInitialized(actor);
            if (data.custom_data_float == null) return;
            data.custom_data_float[K_ENERGY] = Mathf.Max(0f, value);
        }


        public static float GetFaith(Actor actor)
        {
            var data = GetDataOnce(actor);
            if (data == null || data.custom_data_float == null) return 0f;
            data.custom_data_float.TryGetValue(K_FAITH, out float val);
            return val;
        }

        public static void SetFaith(Actor actor, float value)
        {
            SetCustomFloat(actor, K_FAITH, Mathf.Max(0f, value));
        }

        public static void AddFaith(Actor actor, float amount)
        {
            if (amount == 0f) return;
            SetFaith(actor, GetFaith(actor) + amount);
        }

        public static int GetMartyrs(Actor actor)
        {
            var data = GetDataOnce(actor);
            if (data == null || data.custom_data_float == null) return 0;
            data.custom_data_float.TryGetValue(K_MARTYRS, out float val);
            return Mathf.Max(0, Mathf.RoundToInt(val));
        }

        public static void AddMartyrs(Actor actor, int amount)
        {
            if (amount <= 0) return;
            SetCustomFloat(actor, K_MARTYRS, GetMartyrs(actor) + amount);
        }


        public static float GetPiety(Actor actor)
        {
            var data = GetDataOnce(actor);
            if (data == null || data.custom_data_float == null) return 0f;
            data.custom_data_float.TryGetValue(K_PIETY, out float val);
            return val;
        }

        public static void SetPiety(Actor actor, float value)
        {
            if (value < 0f) value = 0f;
            if (value > 100f) value = 100f;
            SetCustomFloat(actor, K_PIETY, value);
        }


        public static int GetApostates(Actor actor)
        {
            var data = GetDataOnce(actor);
            if (data == null || data.custom_data_float == null) return 0;
            data.custom_data_float.TryGetValue(K_APOSTATES, out float val);
            return Mathf.Max(0, Mathf.RoundToInt(val));
        }

        public static void AddApostates(Actor actor, int amount)
        {
            if (amount <= 0) return;
            SetCustomFloat(actor, K_APOSTATES, GetApostates(actor) + amount);
        }

        public static int GetDivineFlaw(Actor actor)
        {
            var data = GetDataOnce(actor);
            if (data == null || data.custom_data_float == null) return 0;
            data.custom_data_float.TryGetValue(K_DIVINE_FLAW, out float val);
            return Mathf.Max(0, Mathf.RoundToInt(val));
        }

        public static void SetDivineFlaw(Actor actor, int years)
        {
            SetCustomFloat(actor, K_DIVINE_FLAW, Mathf.Max(0, years));
        }

        public static float GetGeneEnergyCache(Actor actor)
        {
            var data = GetDataOnce(actor);
            if (data == null) return 0f;
            if (data.custom_data_float == null) return 0f;
            data.custom_data_float.TryGetValue(K_GENE_ENERGY_CACHE, out float val);
            return val;
        }

        public static void SetGeneEnergyCache(Actor actor, float value)
        {
            var data = GetDataOnce(actor);
            if (data == null) return;
            EnsureCustomDataInitialized(actor);
            if (data.custom_data_float == null) return;
            data.custom_data_float[K_GENE_ENERGY_CACHE] = Mathf.Max(0f, value);
        }

        public static float GetLinkageDamageCache(Actor actor)
        {
            var data = GetDataOnce(actor);
            if (data == null) return -1f;
            if (data.custom_data_float == null) return -1f;
            if (data.custom_data_float.TryGetValue(K_LINKAGE_DAMAGE, out float val)) return val;
            return -1f;
        }
        public static void SetLinkageDamageCache(Actor actor, float value)
        {
            var data = GetDataOnce(actor);
            if (data == null) return;
            EnsureCustomDataInitialized(actor);
            if (data.custom_data_float == null) return;
            data.custom_data_float[K_LINKAGE_DAMAGE] = value;
        }

        public static float GetLinkageDefenseCache(Actor actor)
        {
            var data = GetDataOnce(actor);
            if (data == null) return -1f;
            if (data.custom_data_float == null) return -1f;
            if (data.custom_data_float.TryGetValue(K_LINKAGE_DEFENSE, out float val)) return val;
            return -1f;
        }
        public static void SetLinkageDefenseCache(Actor actor, float value)
        {
            var data = GetDataOnce(actor);
            if (data == null) return;
            EnsureCustomDataInitialized(actor);
            if (data.custom_data_float == null) return;
            data.custom_data_float[K_LINKAGE_DEFENSE] = value;
        }

                public static void SetLinkageHealthCache(Actor actor, float value)
        {
            var data = GetDataOnce(actor);
            if (data == null) return;
            EnsureCustomDataInitialized(actor);
            if (data.custom_data_float == null) return;
            data.custom_data_float[K_LINKAGE_HEALTH] = value;
        }

        public static float GetLinkageSkillCache(Actor actor)
        {
            var data = GetDataOnce(actor);
            if (data == null || data.custom_data_float == null) return -1f;
            return data.custom_data_float.TryGetValue(K_LINKAGE_SKILL, out float val) ? val : -1f;
        }
        public static void SetLinkageSkillCache(Actor actor, float value)
        {
            var data = GetDataOnce(actor);
            if (data == null) return;
            EnsureCustomDataInitialized(actor);
            if (data.custom_data_float == null) return;
            data.custom_data_float[K_LINKAGE_SKILL] = value;
        }

        public static string GetUnlockedGenesRaw(Actor actor)
        {
            var data = ActorDataAccessor.GetData(actor);
            if (data == null || data.custom_data_string == null) return null;
            string val;
            return data.custom_data_string.TryGetValue(K_GENE_UNLOCKED, out val) ? val : null;
        }

        public static float GetTurbulence(Actor actor)
        {
            var data = GetDataOnce(actor);
            if (data == null) return 0f;
            if (data.custom_data_float == null) return 0f;
            data.custom_data_float.TryGetValue(K_TURB, out float val);
            return val;
        }
        public static void SetTurbulence(Actor actor, float value)
        {
            var data = GetDataOnce(actor);
            if (data == null) return;
            EnsureCustomDataInitialized(actor);
            if (data.custom_data_float == null) return;
            data.custom_data_float[K_TURB] = Mathf.Clamp(value, 0f, 100f);
        }

    }
}
