using System;
using Code.Core;
using Code.Data;
using Code.UI;

namespace Code.Dimension
{
    /// <summary>
    /// 维度空间的玩家操作面（部分类）：升级、充能、造能量生命、调倍率、封禁/解封。
    /// 所有花费都从全局空间能量钱包 _realmEnergy 走账；准入与操作都由玩家点名，不再靠自动进出。
    /// </summary>
    public static partial class DimensionRealmManager
    {
        private const string STATUS_ENERGY_LIFEFORM = "ds_energy_lifeform";

        /// <summary>升级维度空间：消耗 10000 空间能量 → 等级 +1、尺寸 +20、等级倍率 +0.2、维持费按等级上浮。</summary>
        public static bool UpgradeRealm(Actor actor)
        {
            if (!_initialized) Init();
            if (actor == null) return false;

            int tier = CultivationData.GetRealmTier(actor);
            if (tier < 11)
            {
                NotifyMinorEvent("dim_evt_operator_fail_desc", Code.Realm.TitleSuffixManager.GetBaseName(actor), 11);
                return false;
            }

            float cost = DimensionRealmRules.UpgradeCost;
            if (_realmEnergy < cost)
            {
                NotifyMinorEvent("dim_evt_upgrade_fail_desc", cost, _realmEnergy);
                return false;
            }

            _realmEnergy -= cost;
            _realmLevel += 1;
            _realmSize = Math.Max(_realmSize, DimensionRealmRules.SizeForLevel(_realmLevel));
            _cultivationBonus = DimensionRealmRules.ClampBonus(_cultivationBonus);

            string actorName = Code.Realm.TitleSuffixManager.GetBaseName(actor);
            string title = UILocalization.Get("dim_evt_upgrade_ok_title");
            string desc = UILocalization.Format("dim_evt_upgrade_ok_desc",
                actorName, _realmLevel, _realmSize, GetTotalCultivationMultiplier(), GetAnnualUpkeep());
            DSNotificationManager.NotifyMajor(title, desc);
            DSEventManager.RecordEvent(DSEventType.System, title, desc, actorName, actor.getID(), 0, null, true);

            DimensionSpectacle.PlayUpgrade(actor, _realmLevel);
            SaveMetaToDisk();
            return true;
        }

        /// <summary>充能：消耗修者 1000×等级 点超能能量 → 换来 100 点空间能量（等级越高越贵）。</summary>
        public static bool ChargeEnergy(Actor actor)
        {
            if (!_initialized) Init();
            if (actor == null) return false;

            int tier = CultivationData.GetRealmTier(actor);
            if (tier < 11)
            {
                NotifyMinorEvent("dim_evt_operator_fail_desc", Code.Realm.TitleSuffixManager.GetBaseName(actor), 11);
                return false;
            }

            float cost = DimensionRealmRules.ChargeCost(_realmLevel);
            float energy = CultivationData.GetEnergy(actor);
            if (energy < cost)
            {
                NotifyMinorEvent("dim_evt_charge_fail_desc", cost, energy);
                return false;
            }

            CultivationData.SetEnergy(actor, Math.Max(0f, energy - cost));
            _realmEnergy += DimensionRealmRules.ChargeYield;

            string actorName = Code.Realm.TitleSuffixManager.GetBaseName(actor);
            NotifyMinorEvent("dim_evt_charge_ok_desc", actorName, cost, DimensionRealmRules.ChargeYield, _realmEnergy);
            DimensionSpectacle.PlayCharge(actor);
            SaveMetaToDisk();
            return true;
        }

        /// <summary>造能量生命：13 阶主宰消耗 50000 空间能量，与能量生命体同源 3 年（全属性强化）。</summary>
        public static bool CreateEnergyLifeform(Actor actor)
        {
            if (!_initialized) Init();
            if (actor == null) return false;

            int tier = CultivationData.GetRealmTier(actor);
            if (!DimensionRealmRules.CanCreateLifeform(tier))
            {
                NotifyMinorEvent("dim_evt_create_fail_tier_desc", 13);
                return false;
            }

            float cost = DimensionRealmRules.LifeformCost;
            if (_realmEnergy < cost)
            {
                NotifyMinorEvent("dim_evt_create_fail_energy_desc", cost, _realmEnergy);
                return false;
            }

            _realmEnergy -= cost;
            Code.Core.Safe.Run("DimensionRealm", () =>
            {
                DSStatusManager.SafeAddStatusEffect(actor, STATUS_ENERGY_LIFEFORM, DimensionRealmRules.LifeformDuration, true);
            });
            try
            {
                float turb = CultivationData.GetTurbulence(actor);
                if (turb > 0f) CultivationData.SetTurbulence(actor, Math.Max(0f, turb - DimensionRealmRules.TideTurbulenceRelief));
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }

            string actorName = Code.Realm.TitleSuffixManager.GetBaseName(actor);
            string title = UILocalization.Get("dim_evt_life_born_title");
            string desc = UILocalization.Format("dim_evt_life_born_desc", actorName, cost, 3);
            DSNotificationManager.NotifyMajor(title, desc);
            DSEventManager.RecordEvent(DSEventType.Divine, title, desc, actorName, actor.getID(), 0, null, true);

            DimensionSpectacle.PlayLifeform(actor);
            SaveMetaToDisk();
            return true;
        }

        /// <summary>规则调整（主宰）：基础倍率 0.5~3.0 循环，倍率越高维持费越贵，能量不稳时总倍率腰斩。</summary>
        public static void CycleCultivationBonus()
        {
            if (!_initialized) Init();
            float next = _cultivationBonus + 0.5f;
            if (next > DimensionRealmRules.MaxBonus + 0.001f) next = DimensionRealmRules.MinBonus;
            SetCultivationBonus(next);
        }

        public static bool SetCultivationBonus(float pBonus)
        {
            if (!_initialized) Init();
            _cultivationBonus = DimensionRealmRules.ClampBonus(pBonus);

            string ownerLabel = string.IsNullOrEmpty(_ownerName) ? "—" : _ownerName;
            string title = UILocalization.Get("dim_evt_bonus_title");
            string desc = UILocalization.Format("dim_evt_bonus_desc",
                ownerLabel, _cultivationBonus, GetTotalCultivationMultiplier(), GetAnnualUpkeep());
            DSNotificationManager.NotifyMajor(title, desc);
            DSEventManager.RecordEvent(DSEventType.System, title, desc, ownerLabel, _ownerId, 0, null, true);

            DimensionSpectacle.PlayBonusTuned(_ownerId);
            SaveMetaToDisk();
            return true;
        }

        public static bool BanInhabitant(long pActorId)
        {
            if (!_initialized) Init();
            if (pActorId <= 0) return false;
            Actor actor = FindActorById(pActorId);
            if (actor == null) return false;

            if (pActorId == _ownerId)
            {
                NotifyMinorEvent("dim_evt_ban_fail_owner_desc");
                return false;
            }

            _bannedIds.Add(pActorId);
            string name = Code.Realm.TitleSuffixManager.GetBaseName(actor);
            if (CultivationData.IsInDimensionSpace(actor)) UnregisterInhabitant(actor, false);

            NotifyMajorEvent("dim_evt_ban_title", "dim_evt_ban_desc", name, string.IsNullOrEmpty(_ownerName) ? "—" : _ownerName);
            SaveMetaToDisk();
            return true;
        }

        public static bool BanSelectedInhabitant(long pActorId) => BanInhabitant(pActorId);

        public static bool UnbanInhabitant(long pActorId)
        {
            if (!_initialized) Init();
            if (pActorId <= 0) return false;
            if (!_bannedIds.Remove(pActorId)) return false;
            Actor actor = FindActorById(pActorId);
            string name = actor != null ? Code.Realm.TitleSuffixManager.GetBaseName(actor) : pActorId.ToString();
            NotifyMinorEvent("dim_evt_unban_desc", name);
            SaveMetaToDisk();
            return true;
        }
    }
}