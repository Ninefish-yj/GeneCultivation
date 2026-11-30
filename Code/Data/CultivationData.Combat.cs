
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
        private const string K_LAST_HP = "ds_last_hp";
        private const string K_DAMAGE_REDUCE = "ds_damage_reduce";

        public static float GetLastHp(Actor actor)
        {
            if (actor == null) return -1f;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return -1f;
            d0.custom_data_float.TryGetValue(K_LAST_HP, out float val);
            return val;
        }
        public static void SetLastHp(Actor actor, float v)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            EnsureCustomDataInitialized(actor);
            d0.custom_data_float[K_LAST_HP] = v;
        }
        public static float GetDamageReduction(Actor actor)
        {
            if (actor == null) return 0f;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return 0f;
            d0.custom_data_float.TryGetValue(K_DAMAGE_REDUCE, out float val);
            return val;
        }
        public static void SetDamageReduction(Actor actor, float v)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            EnsureCustomDataInitialized(actor);
            d0.custom_data_float[K_DAMAGE_REDUCE] = v;
        }

        private const string K_RAGE = "ds_rage";
        private const string K_RAGE_TIME = "ds_rage_t";

        public static float GetRage(Actor actor)
        {
            if (actor == null) return 0f;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null || d0.custom_data_float == null) return 0f;
            d0.custom_data_float.TryGetValue(K_RAGE, out float val);
            return val;
        }
        public static float GetRageTime(Actor actor)
        {
            if (actor == null) return 0f;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null || d0.custom_data_float == null) return 0f;
            d0.custom_data_float.TryGetValue(K_RAGE_TIME, out float val);
            return val;
        }
        public static void SetRage(Actor actor, float value, float time)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            EnsureCustomDataInitialized(actor);
            if (d0.custom_data_float == null) return;
            d0.custom_data_float[K_RAGE] = Mathf.Max(0f, value);
            d0.custom_data_float[K_RAGE_TIME] = time;
        }

    }
}
