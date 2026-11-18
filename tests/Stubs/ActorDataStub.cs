#if UNIT_TESTS
using System.Collections.Generic;

/// <summary>
/// 测试专用 ActorData 桩：只提供 SaveSchema 迁移需要的 int 容器。
/// 生产环境由 WorldBox 的 ActorData 提供同名字段。
/// </summary>
public class ActorData
{
    public Dictionary<string, int> custom_data_int = new Dictionary<string, int>();
}
#endif
