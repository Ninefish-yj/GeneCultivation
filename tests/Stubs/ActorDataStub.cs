#if UNIT_TESTS
using System.Collections.Generic;

/// <summary>
/// 测试专用 ActorData 桩：提供存档迁移需要的容器，未写入的浮点和布尔容器保持为空。
/// 生产环境由 WorldBox 的 ActorData 提供同名字段。
/// </summary>
public class ActorData
{
    public Dictionary<string, int> custom_data_int = new Dictionary<string, int>();
    public Dictionary<string, float> custom_data_float;
    public Dictionary<string, bool> custom_data_bool;
}

public sealed partial class Actor
{
    public ActorData data = new ActorData();
}

namespace Code.Data
{
    public static class ActorDataAccessor
    {
        public static ActorData GetData(Actor actor) => actor?.data;
    }

    public static partial class CultivationData
    {
        public static void EnsureCustomDataInitialized(Actor actor)
        {
            actor.data.custom_data_float ??= new Dictionary<string, float>();
            actor.data.custom_data_bool ??= new Dictionary<string, bool>();
        }
    }
}
#endif
