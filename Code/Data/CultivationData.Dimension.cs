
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
        private const string K_DIVINE_PROJ = "ds_divine_proj";
        private const string K_DIVINE_X = "ds_divine_x";
        private const string K_DIVINE_Y = "ds_divine_y";
        private const string K_DIVINE_POWER = "ds_divine_power";

        public static bool IsDimensionProjectionActive(Actor actor)
        {
            if (actor == null) return false;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return false;
            d0.custom_data_bool.TryGetValue(K_DIVINE_PROJ, out bool val);
            return val;
        }
        private const string K_DIM_SPACE_ACTIVE = "ds_dim_space_active";
        private const string K_DIM_SPACE_ENERGY = "ds_dim_space_energy";
        private const string K_DIM_SPACE_LEVEL = "ds_dim_space_level";
        private const string K_DIM_SPACE_SIZE = "ds_dim_space_size";

        public static bool IsInDimensionSpace(Actor actor)
        {
            if (actor == null) return false;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return false;
            d0.custom_data_bool.TryGetValue(K_DIM_SPACE_ACTIVE, out bool val);
            return val;
        }
        public static void SetInDimensionSpace(Actor actor, bool v)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            EnsureCustomDataInitialized(actor);
            d0.custom_data_bool[K_DIM_SPACE_ACTIVE] = v;
        }

        public static float GetDimensionSpaceEnergy(Actor actor)
        {
            if (actor == null) return 0f;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return 0f;
            d0.custom_data_float.TryGetValue(K_DIM_SPACE_ENERGY, out float val);
            return val;
        }
        public static void SetDimensionSpaceEnergy(Actor actor, float v)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            EnsureCustomDataInitialized(actor);
            d0.custom_data_float[K_DIM_SPACE_ENERGY] = v;
        }

        public static int GetDimensionSpaceLevel(Actor actor)
        {
            if (actor == null) return 0;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return 0;
            d0.custom_data_float.TryGetValue(K_DIM_SPACE_LEVEL, out float val);
            return (int)val;
        }
        public static void SetDimensionSpaceLevel(Actor actor, int v)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            EnsureCustomDataInitialized(actor);
            d0.custom_data_float[K_DIM_SPACE_LEVEL] = (float)v;
        }

        public static int GetDimensionSpaceSize(Actor actor)
        {
            if (actor == null) return 0;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return 0;
            d0.custom_data_float.TryGetValue(K_DIM_SPACE_SIZE, out float val);
            return (int)val;
        }
        public static void SetDimensionSpaceSize(Actor actor, int v)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null) return;
            EnsureCustomDataInitialized(actor);
            d0.custom_data_float[K_DIM_SPACE_SIZE] = (float)v;
        }
    }
}
