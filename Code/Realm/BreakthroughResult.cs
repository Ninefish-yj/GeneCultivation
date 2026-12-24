namespace Code.Realm
{
    /// <summary>
    /// 突破判定结果（纯枚举，无 Unity 依赖，可与 RealmTalentLimit / 单测共用）。
    /// Fail_TalentCap = 品质×综合天赋决定的境界上限拦截；
    /// Fail_Faith / Fail_Godhood / Fail_TierSlot = 原 Fail_AscensionLocked 细分的个人门槛原因（旧值保留兼容）。
    /// </summary>
    public enum BreakthroughResult
    {
        Success,
        Fail_Mastery,
        Fail_GeneGraph,
        Fail_Qi,
        Fail_Turbulence,
        Fail_Enlightenment,
        Fail_Risk,
        Fail_AscensionLocked,
        Fail_GeneCollapse,
        Fail_LifetimeBanned,
        Fail_TierCap,
        Fail_TalentCap,
        Fail_Faith,
        Fail_Godhood,
        Fail_TierSlot,
        AlreadyMax,
        Invalid
    }
}
