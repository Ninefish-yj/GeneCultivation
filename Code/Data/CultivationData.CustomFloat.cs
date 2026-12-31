namespace Code.Data
{
    public static partial class CultivationData
    {
        // 原版按需创建浮点容器。读档和扩图扫描全体角色时，读取缺失字段不应初始化存档。
        private static float GetCustomFloat(Actor actor, string key, float def = 0f)
        {
            var values = ActorDataAccessor.GetData(actor)?.custom_data_float;
            return values != null && values.TryGetValue(key, out float value) ? value : def;
        }

        private static void SetCustomFloat(Actor actor, string key, float value)
        {
            var data = ActorDataAccessor.GetData(actor);
            if (data == null) return;
            EnsureCustomDataInitialized(actor);
            data.custom_data_float[key] = value;
        }
    }
}
