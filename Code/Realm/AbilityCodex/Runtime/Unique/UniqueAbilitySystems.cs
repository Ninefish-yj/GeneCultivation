// ============================================================
// 文件: UniqueAbilitySystems.cs
// 职责: 超能子系统注册门面；实际 Override 清单见 ByEntry/UniqueAbilitySystems.Generated.cs
// ============================================================

namespace Code.Realm.AbilityCodex
{
    internal static class UniqueAbilitySystems
    {
        internal static void Register()
        {
            UniqueAbilitySystemsGenerated.Register();
        }
    }
}
