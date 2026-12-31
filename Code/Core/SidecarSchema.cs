namespace Code.Core
{
    /// <summary>
    /// sidecar 存档 DTO 的 schema 版本约定：
    /// 旧档缺字段（反序列化为 0）按 v1 兼容；低于当前版本按当前读取逻辑宽容降级；
    /// 高于当前版本说明存档来自更新版本，调用方应打日志警告但不抛异常。
    /// </summary>
    public static class SidecarSchema
    {
        public const int Baseline = 1;

        public static int Normalize(int rawVersion)
        {
            return rawVersion <= 0 ? Baseline : rawVersion;
        }

        public static bool IsFuture(int rawVersion, int currentVersion)
        {
            return Normalize(rawVersion) > currentVersion;
        }
    }
}