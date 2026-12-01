#if UNIT_TESTS
namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 测试桩：纯逻辑测试只链接 <see cref="CodexSkill"/> 定义所在的 CodexSchools.cs，
    /// 不链 A 套 12 份 SchoolData 静态表；此处提供空数组占位以通过编译。生产构建不编译本文件。
    /// </summary>
    internal static partial class AbilityCodexSchoolData
    {
        internal static readonly CodexSchoolSet[] Element = System.Array.Empty<CodexSchoolSet>();
        internal static readonly CodexSchoolSet[] Beast = System.Array.Empty<CodexSchoolSet>();
        internal static readonly CodexSchoolSet[] Body = System.Array.Empty<CodexSchoolSet>();
        internal static readonly CodexSchoolSet[] Perception = System.Array.Empty<CodexSchoolSet>();
        internal static readonly CodexSchoolSet[] Mind = System.Array.Empty<CodexSchoolSet>();
        internal static readonly CodexSchoolSet[] Space = System.Array.Empty<CodexSchoolSet>();
        internal static readonly CodexSchoolSet[] Time = System.Array.Empty<CodexSchoolSet>();
        internal static readonly CodexSchoolSet[] Life = System.Array.Empty<CodexSchoolSet>();
        internal static readonly CodexSchoolSet[] Death = System.Array.Empty<CodexSchoolSet>();
        internal static readonly CodexSchoolSet[] Fate = System.Array.Empty<CodexSchoolSet>();
        internal static readonly CodexSchoolSet[] Machine = System.Array.Empty<CodexSchoolSet>();
        internal static readonly CodexSchoolSet[] Concept = System.Array.Empty<CodexSchoolSet>();
    }
}
#endif
