// ============================================================
// 文件: Code/Core/Persistence/SaveKeys.cs
// 职责: 存档键的**唯一真源**。所有 custom_data_* 键名集中在此。
// 规则: 已发布的键字符串永久冻结（改键=旧档丢数据），只允许新增。
// ============================================================

namespace Code.Core.Persistence
{
    public static class SaveKeys
    {
        /// <summary>schema 版本（int）。旧档读不到 → 视为 0</summary>
        public const string SchemaVersion = "ds_schema_version";

        // ---- 修炼状态 ----
        public const string Energy = "ds_qi";                     // 超能能量（原"灵气"）
        public const string Turbulence = "ds_turb";               // 灵潮
        public const string Tier = "ds_tier";                     // 境界阶位
        public const string AnchorMind = "ds_anchor";             // 道心锚点
        public const string Domain = "ds_domain";                 // 领域
        public const string SanctuaryActive = "ds_sanctuary";     // 圣域激活
        public const string InDivineRealm = "ds_in_divine";       // 神域中
        public const string PermanentlyFallen = "ds_fallen";      // 永久堕落
        public const string EnlightenmentExp = "ds_enlight";      // 深度觉醒经验
        public const string EnlightenmentDuration = "ds_enlight_dur";
        public const string LastYear = "ds_last_year";
        public const string CooldownPrefix = "ds_cd_";
        public const string Mastery = "ds_mastery";               // 能力掌控度
        public const string PactControl = "ds_pact_control";      // 超能控制力
        public const string Faith = "ds_faith";                   // 信仰值（登神级收集，突破真神的门槛）
        public const string Martyrs = "ds_martyrs";               // 累计殉道者数（狂信徒死亡时 +1，只增不减）
        public const string Piety = "ds_piety";                   // 个人虔诚度 0~100（信徒档位的唯一依据）
        public const string Apostates = "ds_apostates";           // 累计叛道者数（堕圣事件 +1，只增不减）
        public const string DivineFlaw = "ds_divine_flaw";        // 神性瑕疵剩余年数（堕圣后神格蒙尘）

        // ---- 缓存（每年重算，非权威数据）----
        public const string GeneEnergyCache = "ds_ge_cache";
        public const string LinkageDamage = "ds_link_dmg";
        public const string LinkageDefense = "ds_link_def";
        public const string LinkageHealth = "ds_link_hp";
        public const string LinkageSkill = "ds_link_skill";

        // ---- 基因 ----
        public const string GeneUnlocked = "ds_gene_unlocked";
        public const string Genome = "gc_genome";
    }
}
