// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Core;
using Code.Realm;
using Code.Sect;

namespace Code.Data
{
    /// <summary>
    /// 超能数据静态访问层
    /// 所有数据存储于ActorData的custom_data容器，随存档自动持久化
    /// 注意：custom_data key字符串保持不变以兼容存档迁移
    /// </summary>
    public static partial class CultivationData
    {
        // ===== 数据键常量（v0.47.17：字符串集中到 Code.Core.Persistence.SaveKeys，此处仅作别名）=====
        private const string K_ENERGY = Code.Core.Persistence.SaveKeys.Energy;
        private const string K_TURB = Code.Core.Persistence.SaveKeys.Turbulence;
        private const string K_TIER = Code.Core.Persistence.SaveKeys.Tier;
        private const string K_ANCHOR_MIND = Code.Core.Persistence.SaveKeys.AnchorMind;
        private const string K_DOMAIN = Code.Core.Persistence.SaveKeys.Domain;
        private const string K_SANCTUARY_ACTIVE = Code.Core.Persistence.SaveKeys.SanctuaryActive;
        private const string K_IN_DIVINE_REALM = Code.Core.Persistence.SaveKeys.InDivineRealm;
        private const string K_PERMANENTLY_FALLEN = Code.Core.Persistence.SaveKeys.PermanentlyFallen;
        private const string K_ENLIGHTENMENT_EXP = Code.Core.Persistence.SaveKeys.EnlightenmentExp;
        private const string K_ENLIGHT_DURATION = Code.Core.Persistence.SaveKeys.EnlightenmentDuration;
        private const string K_LAST_YEAR = Code.Core.Persistence.SaveKeys.LastYear;
        private const string K_COOLDOWN_PREFIX = Code.Core.Persistence.SaveKeys.CooldownPrefix;
        private const string K_MASTERY = Code.Core.Persistence.SaveKeys.Mastery;
        private const string K_PACT_CONTROL = Code.Core.Persistence.SaveKeys.PactControl;
        private const string K_GENE_ENERGY_CACHE = Code.Core.Persistence.SaveKeys.GeneEnergyCache;
        private const string K_LINKAGE_DAMAGE = Code.Core.Persistence.SaveKeys.LinkageDamage;
        private const string K_LINKAGE_DEFENSE = Code.Core.Persistence.SaveKeys.LinkageDefense;
        private const string K_LINKAGE_HEALTH = Code.Core.Persistence.SaveKeys.LinkageHealth;
        private const string K_LINKAGE_SKILL = Code.Core.Persistence.SaveKeys.LinkageSkill;
        private const string K_FAITH = Code.Core.Persistence.SaveKeys.Faith;
        private const string K_MARTYRS = Code.Core.Persistence.SaveKeys.Martyrs;
        private const string K_PIETY = Code.Core.Persistence.SaveKeys.Piety;
        private const string K_APOSTATES = Code.Core.Persistence.SaveKeys.Apostates;
        private const string K_DIVINE_FLAW = Code.Core.Persistence.SaveKeys.DivineFlaw;

        // ============================================================
        //  基础数值读写
        // ============================================================

        /// <summary>安全获取单位名字（getName可能因数据损坏抛异常，避免日志行拖垮主逻辑）</summary>
        private static string SafeGetActorName(Actor actor)
        {
            if (actor == null) return "null";
            try { return actor.getName(); }
            catch (System.Exception) { return "Actor#" + actor.getID(); }
        }

        /// <summary>
        /// 写入前确保custom_data容器存在（null 才 new，对齐原版 BaseSystemData.setInt 语义）。
        /// 读取路径禁止调用：容器 null 即"无数据"（原版契约），提前 new 空容器会
        /// ①打破 removeInt 判空保护 ②被原版 checkInt 判定为空后 Dispose（dict 置 null），
        /// 读档后容器残留而 dict=null → AI 每帧 removeInt NRE（地图保存崩溃）。
        /// </summary>
        public static void EnsureCustomDataInitialized(Actor actor)
        {
            if (actor == null) return;
            var data = ActorDataAccessor.GetData(actor);
            if (data == null) return;

            string actorName = SafeGetActorName(actor);

            try
            {
                if (data.custom_data_float == null)
                {
                    data.custom_data_float = new CustomDataContainer<float>();
                }
            }
            catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[CultivationData] 已忽略异常: " + __dsEx.Message); }

            try
            {
                if (data.custom_data_int == null)
                {
                    data.custom_data_int = new CustomDataContainer<int>();
                }
            }
            catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[CultivationData] 已忽略异常: " + __dsEx.Message); }

            try
            {
                if (data.custom_data_string == null)
                {
                    data.custom_data_string = new CustomDataContainer<string>();
                }
            }
            catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[CultivationData] 已忽略异常: " + __dsEx.Message); }

            try
            {
                if (data.custom_data_bool == null)
                {
                    data.custom_data_bool = new CustomDataContainer<bool>();
                }
            }
            catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[CultivationData] 已忽略异常: " + __dsEx.Message); }

            // v0.47.17：存档 schema 版本戳（0→1 为纯标记，不改变任何既有数据）
            try { Code.Core.Persistence.SaveSchema.Migrate(data); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[CultivationData] 已忽略异常: " + __dsEx.Message); }
        }

        /// <summary>性能优化：一次反射获取ActorData（基础读写统一入口，替代重复GetData）</summary>
        private static ActorData GetDataOnce(Actor actor)
        {
            if (actor == null) return null;
            return ActorDataAccessor.GetData(actor);
        }

        public static float GetEnergy(Actor actor)
        {
            var data = GetDataOnce(actor);
            if (data == null) return 0f;
            if (data.custom_data_float == null) return 0f;
            data.custom_data_float.TryGetValue(K_ENERGY, out float val);
            return val;
        }
        private static void SetCustomFloat(Actor actor, string key, float value)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            EnsureCustomDataInitialized(actor);
            if (ActorDataAccessor.GetData(actor).custom_data_float == null) return;
            ActorDataAccessor.GetData(actor).custom_data_float[key] = value;
        }

        public static void SetEnergy(Actor actor, float value)
        {
            var data = GetDataOnce(actor);
            if (data == null) return;
            EnsureCustomDataInitialized(actor);
            if (data.custom_data_float == null) return;
            data.custom_data_float[K_ENERGY] = Mathf.Max(0f, value);
        }

        // === 信仰值（v0.56.1）===
        // 独立于超能能量：登神者从信徒身上每年收集，只用于突破真神的门槛。
        // 与能量分开存，避免"信徒产出被修炼进度稀释"和"能量抵伤把信仰打没"。

        /// <summary>当前信仰值（0 起步，只增不减）。</summary>
        public static float GetFaith(Actor actor)
        {
            var data = GetDataOnce(actor);
            if (data == null || data.custom_data_float == null) return 0f;
            data.custom_data_float.TryGetValue(K_FAITH, out float val);
            return val;
        }

        /// <summary>写入信仰值（负值归零）。</summary>
        public static void SetFaith(Actor actor, float value)
        {
            SetCustomFloat(actor, K_FAITH, Mathf.Max(0f, value));
        }

        /// <summary>累加信仰值（年度结算用）。</summary>
        public static void AddFaith(Actor actor, float amount)
        {
            if (amount == 0f) return;
            SetFaith(actor, GetFaith(actor) + amount);
        }

        /// <summary>累计殉道者数（信仰阶梯的第五档，一次性事件计数；只增不减）。</summary>
        public static int GetMartyrs(Actor actor)
        {
            var data = GetDataOnce(actor);
            if (data == null || data.custom_data_float == null) return 0;
            data.custom_data_float.TryGetValue(K_MARTYRS, out float val);
            return Mathf.Max(0, Mathf.RoundToInt(val));
        }

        /// <summary>累加殉道者数。</summary>
        public static void AddMartyrs(Actor actor, int amount)
        {
            if (amount <= 0) return;
            SetCustomFloat(actor, K_MARTYRS, GetMartyrs(actor) + amount);
        }

        // === 个人虔诚度（v0.56.4）===
        // 0~100，信徒档位的唯一依据。不读境界、不读战力：
        // 虔诚是"信得有多深"，由在教时间、血脉、定居、能否感知神性共同沉淀。

        /// <summary>当前虔诚度；0 表示尚未登记（会被判定为伪信徒）。</summary>
        public static float GetPiety(Actor actor)
        {
            var data = GetDataOnce(actor);
            if (data == null || data.custom_data_float == null) return 0f;
            data.custom_data_float.TryGetValue(K_PIETY, out float val);
            return val;
        }

        /// <summary>写入虔诚度（自动夹到 0~100）。</summary>
        public static void SetPiety(Actor actor, float value)
        {
            if (value < 0f) value = 0f;
            if (value > 100f) value = 100f;
            SetCustomFloat(actor, K_PIETY, value);
        }

        // === 叛道与神性瑕疵（v0.56.5）===
        // 最虔诚的人最有资格失望：圣徒在神失格（神死/神亲手杀信徒）时不是殉道，而是堕圣。
        // 堕圣是殉道的镜像事件：信仰倒扣、教区虔诚度连带下滑、神格蒙尘若干年。

        /// <summary>累计叛道者数（只增不减，纯记录）。</summary>
        public static int GetApostates(Actor actor)
        {
            var data = GetDataOnce(actor);
            if (data == null || data.custom_data_float == null) return 0;
            data.custom_data_float.TryGetValue(K_APOSTATES, out float val);
            return Mathf.Max(0, Mathf.RoundToInt(val));
        }

        /// <summary>累加叛道者数。</summary>
        public static void AddApostates(Actor actor, int amount)
        {
            if (amount <= 0) return;
            SetCustomFloat(actor, K_APOSTATES, GetApostates(actor) + amount);
        }

        /// <summary>神性瑕疵剩余年数；&gt;0 期间全教虔诚度增长受限。</summary>
        public static int GetDivineFlaw(Actor actor)
        {
            var data = GetDataOnce(actor);
            if (data == null || data.custom_data_float == null) return 0;
            data.custom_data_float.TryGetValue(K_DIVINE_FLAW, out float val);
            return Mathf.Max(0, Mathf.RoundToInt(val));
        }

        /// <summary>写入神性瑕疵剩余年数（负值归零）。</summary>
        public static void SetDivineFlaw(Actor actor, int years)
        {
            SetCustomFloat(actor, K_DIVINE_FLAW, Mathf.Max(0, years));
        }

        /// <summary>获取基因能量缓存（年度Tick时计算，战斗时直接读取，减轻性能负担）</summary>
        public static float GetGeneEnergyCache(Actor actor)
        {
            var data = GetDataOnce(actor);
            if (data == null) return 0f;
            if (data.custom_data_float == null) return 0f;
            data.custom_data_float.TryGetValue(K_GENE_ENERGY_CACHE, out float val);
            return val;
        }

        /// <summary>设置基因能量缓存（年度Tick时调用）</summary>
        public static void SetGeneEnergyCache(Actor actor, float value)
        {
            var data = GetDataOnce(actor);
            if (data == null) return;
            EnsureCustomDataInitialized(actor);
            if (data.custom_data_float == null) return;
            data.custom_data_float[K_GENE_ENERGY_CACHE] = Mathf.Max(0f, value);
        }

        /// <summary>读取基因连锁伤害缓存（-1=未缓存）</summary>
        public static float GetLinkageDamageCache(Actor actor)
        {
            var data = GetDataOnce(actor);
            if (data == null) return -1f;
            if (data.custom_data_float == null) return -1f;
            if (data.custom_data_float.TryGetValue(K_LINKAGE_DAMAGE, out float val)) return val;
            return -1f;
        }
        public static void SetLinkageDamageCache(Actor actor, float value)
        {
            var data = GetDataOnce(actor);
            if (data == null) return;
            EnsureCustomDataInitialized(actor);
            if (data.custom_data_float == null) return;
            data.custom_data_float[K_LINKAGE_DAMAGE] = value;
        }

        /// <summary>读取基因连锁防御缓存（-1=未缓存）</summary>
        public static float GetLinkageDefenseCache(Actor actor)
        {
            var data = GetDataOnce(actor);
            if (data == null) return -1f;
            if (data.custom_data_float == null) return -1f;
            if (data.custom_data_float.TryGetValue(K_LINKAGE_DEFENSE, out float val)) return val;
            return -1f;
        }
        public static void SetLinkageDefenseCache(Actor actor, float value)
        {
            var data = GetDataOnce(actor);
            if (data == null) return;
            EnsureCustomDataInitialized(actor);
            if (data.custom_data_float == null) return;
            data.custom_data_float[K_LINKAGE_DEFENSE] = value;
        }

                public static void SetLinkageHealthCache(Actor actor, float value)
        {
            var data = GetDataOnce(actor);
            if (data == null) return;
            EnsureCustomDataInitialized(actor);
            if (data.custom_data_float == null) return;
            data.custom_data_float[K_LINKAGE_HEALTH] = value;
        }

        /// <summary>v0.47.0：读取/写入基因连锁技能伤害缓存（-1=未缓存）</summary>
        public static float GetLinkageSkillCache(Actor actor)
        {
            var data = GetDataOnce(actor);
            if (data == null || data.custom_data_float == null) return -1f;
            return data.custom_data_float.TryGetValue(K_LINKAGE_SKILL, out float val) ? val : -1f;
        }
        public static void SetLinkageSkillCache(Actor actor, float value)
        {
            var data = GetDataOnce(actor);
            if (data == null) return;
            EnsureCustomDataInitialized(actor);
            if (data.custom_data_float == null) return;
            data.custom_data_float[K_LINKAGE_SKILL] = value;
        }

        /// <summary>v0.47.0：已解锁基因的原始存储串（引用稳定：集合不变时返回同一对象，供"没变就跳过重算"判断）</summary>
        public static string GetUnlockedGenesRaw(Actor actor)
        {
            var data = ActorDataAccessor.GetData(actor);
            if (data == null || data.custom_data_string == null) return null;
            string val;
            return data.custom_data_string.TryGetValue(K_GENE_UNLOCKED, out val) ? val : null;
        }

        public static float GetTurbulence(Actor actor)
        {
            var data = GetDataOnce(actor);
            if (data == null) return 0f;
            if (data.custom_data_float == null) return 0f;
            data.custom_data_float.TryGetValue(K_TURB, out float val);
            return val;
        }
        public static void SetTurbulence(Actor actor, float value)
        {
            var data = GetDataOnce(actor);
            if (data == null) return;
            EnsureCustomDataInitialized(actor);
            if (data.custom_data_float == null) return;
            data.custom_data_float[K_TURB] = Mathf.Clamp(value, 0f, 100f);
        }

    }
}
