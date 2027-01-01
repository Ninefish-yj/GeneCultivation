namespace Code.Data
{
    public static partial class CultivationData
    {
        private const string K_DIM_SPACE_ACTIVE = "ds_dim_space_active";
        private const string K_DIM_SPACE_ENERGY = "ds_dim_space_energy";
        private const string K_DIM_SPACE_LEVEL = "ds_dim_space_level";
        private const string K_DIM_SPACE_SIZE = "ds_dim_space_size";
        private const string K_DIM_CHARGE_CREDIT = "ds_dim_charge_credit";

        // 大额超能按 float 存储，向下取整多扣的尾数归本人，下次充能抵扣。
        public static float GetDimensionChargeCredit(Actor actor) => GetCustomFloat(actor, K_DIM_CHARGE_CREDIT);
        public static void SetDimensionChargeCredit(Actor actor, float value) => SetCustomFloat(actor, K_DIM_CHARGE_CREDIT, value);

        public static bool IsInDimensionSpace(Actor actor)
        {
            if (actor == null) return false;
            var d0 = ActorDataAccessor.GetData(actor);
            if (d0 == null || d0.custom_data_bool == null) return false;
            d0.custom_data_bool.TryGetValue(K_DIM_SPACE_ACTIVE, out bool val);
            return val;
        }
        public static void SetInDimensionSpace(Actor actor, bool v)
        {
            var data = ActorDataAccessor.GetData(actor);
            if (data == null) return;
            bool current = data.custom_data_bool != null &&
                data.custom_data_bool.TryGetValue(K_DIM_SPACE_ACTIVE, out bool inside) && inside;
            if (current == v) return;
            EnsureCustomDataInitialized(actor);
            data.custom_data_bool[K_DIM_SPACE_ACTIVE] = v;
        }

        public static float GetDimensionSpaceEnergy(Actor actor) => GetCustomFloat(actor, K_DIM_SPACE_ENERGY);
        public static void SetDimensionSpaceEnergy(Actor actor, float v) => SetCustomFloat(actor, K_DIM_SPACE_ENERGY, v);

        public static int GetDimensionSpaceLevel(Actor actor) => (int)GetCustomFloat(actor, K_DIM_SPACE_LEVEL);
        public static void SetDimensionSpaceLevel(Actor actor, int v) => SetCustomFloat(actor, K_DIM_SPACE_LEVEL, v);

        public static int GetDimensionSpaceSize(Actor actor) => (int)GetCustomFloat(actor, K_DIM_SPACE_SIZE);
        public static void SetDimensionSpaceSize(Actor actor, int v) => SetCustomFloat(actor, K_DIM_SPACE_SIZE, v);
    }
}
