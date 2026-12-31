using System;
using System.Collections.Generic;
using Code.Core;
using Code.Data;
using Code.UI;
using UnityEngine;

namespace Code.Dimension
{
    /// <summary>
    /// 次级空间的阶段开辟/升档、承继/崩解与玩家操作面（部分类）。
    /// 每个 11 阶+ 开辟者各持一份空间：11 雏形（仅自用）→ 12 投影（可邀居民、有风险事件）→ 13 固化（可造物、抗打击、可承继）。
    /// 所有花费都从该空间自己的 Energy 钱包走账，空间之主是该空间的唯一主人（没有跨空间的全局主宰）。
    /// </summary>
    public static partial class DimensionRealmManager
    {
        private const string STATUS_ENERGY_LIFEFORM = "ds_energy_lifeform";

        // ===================== 阶段同步 / 开辟 / 升档 =====================

        /// <summary>突破钩子：11/12/13 阶突破到档时自动开辟/升档对应空间并播奇观 + 通知。</summary>
        public static void OnActorBreakthrough(Actor pActor, int pNewTier)
        {
            if (pActor == null || !pActor.isAlive()) return;
            if (DimensionRealmRules.StageForTier(pNewTier) == DimensionSpaceStage.None) return;
            if (!_initialized) Init();
            try
            {
                SyncStageForActor(pActor, true);
                SaveMetaToDisk();
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }
        }

        /// <summary>
        /// v3：11 阶+ 无空间则开辟维度雏形（并初始化轻量小地图）；已有空间不再自动提拔阶段，
        /// 12/13 阶只给对应晋升资格，由玩家主动准备 + 仪式升阶（旧档已达标阶段保持不变，不降级）。
        /// </summary>
        public static void SyncStageForActor(Actor pActor, bool pNotify)
        {
            if (pActor == null || !pActor.isAlive()) return;
            try
            {
                int tier = CultivationData.GetRealmTier(pActor);
                if (!DimensionRealmRules.IsOwnerTierEligible(tier)) return;

                long id = pActor.getID();
                string name = Code.Realm.TitleSuffixManager.GetBaseName(pActor);
                UnitDimensionSpace space = GetSpace(id);
                if (space == null)
                {
                    OpenSpace(pActor, DimensionSpaceStage.Embryo, pNotify);
                    return;
                }

                RemoveActorFromOtherSpaces(id, space);
                if (space.IsHeirlessRuin) space.HeirlessYears = 0;
                space.OwnerName = name;
                RefreshOwnerAbility(space, pActor);
                space.Size = Math.Max(space.Size, DimensionRealmRules.SizeForLevel(space.StageEnum, space.Level));
                if (space.BaseBonus <= 0f) space.BaseBonus = 1f;
                CultivationData.SetInDimensionSpace(pActor, true);
                EnsureSpaceRegion(space);
                RefreshRegionExpansion(space);
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }
        }

        private static void RemoveActorFromOtherSpaces(long pActorId, UnitDimensionSpace pKeep)
        {
            foreach (UnitDimensionSpace s in _spaces.Values)
            {
                if (s == pKeep || s.Residents == null) continue;
                if (s.Residents.Remove(pActorId)) RefreshPresence(pActorId);
            }
        }

        private static void OpenSpace(Actor pOwner, DimensionSpaceStage pStage, bool pNotify)
        {
            long id = pOwner.getID();
            string ownerAbilityId = EnsureOwnerAbilityId(pOwner);
            var space = new UnitDimensionSpace
            {
                OwnerId = id,
                OwnerName = Code.Realm.TitleSuffixManager.GetBaseName(pOwner),
                OwnerAbilityId = ownerAbilityId,
                StageEnum = pStage,
                Level = 1,
                Size = DimensionRealmRules.SizeForLevel(pStage, 1),
                Energy = 0f,
                Stable = true,
                BaseBonus = 1f,
                OpenedYear = GetCurrentYear()
            };
            // 开辟即源头落盘主人主超能 id；空值由读档与年度刷新层补齐，不在 UI 懒查。
            RefreshOwnerAbility(space, pOwner);
            RemoveActorFromOtherSpaces(id, null);
            _spaces[id] = space;
            EnsureSpaceRegion(space);
            CultivationData.SetInDimensionSpace(pOwner, true);

            if (pNotify)
            {
                NotifyStageOpened(space, pStage);
                DimensionSpectacle.PlayStageOpen(pOwner, pStage);
                SaveMetaToDisk();
            }
        }

        private static void NotifyStageOpened(UnitDimensionSpace pSpace, DimensionSpaceStage pStage)
        {
            string titleKey;
            string descKey;
            if (pStage >= DimensionSpaceStage.Solidified)
            {
                titleKey = "dim_evt_solidified_open_title";
                descKey = "dim_evt_solidified_open_desc";
            }
            else if (pStage == DimensionSpaceStage.Projection)
            {
                titleKey = "dim_evt_projection_open_title";
                descKey = "dim_evt_projection_open_desc";
            }
            else
            {
                titleKey = "dim_evt_embryo_open_title";
                descKey = "dim_evt_embryo_open_desc";
            }
            string ownerName = GetOwnerDisplayName(pSpace);
            NotifyRecord(DSEventType.System, titleKey, descKey, ownerName, pSpace.OwnerId, ownerName);
        }

        /// <summary>
        /// 从主人单位源头取合法主超能 id：已有则直接返回；无主超能时当场唤醒并落定主超能（源头补齐）；
        /// 仍无法取得合法图鉴 id 则抛异常暴露，不返回空串、不写占位。
        /// </summary>
        private static string EnsureOwnerAbilityId(Actor pOwner)
        {
            if (pOwner == null) throw new ArgumentNullException(nameof(pOwner), "OwnerAbilityId 需要合法主人单位");
            string id = Code.Realm.AbilityCodex.AbilityCodexIdentity.GetId(pOwner);
            if (string.IsNullOrEmpty(id))
            {
                Code.Realm.AbilityCodex.AbilityCodexEntry entry = Code.Realm.AbilityCodex.AbilityCodexAffinity.RollForActor(pOwner);
                id = entry != null ? entry.Id : null;
            }
            if (string.IsNullOrEmpty(id) || !Code.Realm.AbilityCodex.AbilityIconDb.Has(id))
            {
                DSDebug.Error("[DimensionRealm] 无法为主人单位 " + pOwner.getID() + " 解析合法主超能 id（OwnerAbilityId 源头写入失败）");
                throw new InvalidOperationException("OwnerAbilityId: 主人单位缺少合法主超能 id, actor=" + pOwner.getID());
            }
            return id;
        }

        /// <summary>把主人单位主超能 id 直接写入空间（源头落盘；无能力时当场补齐，失败即抛错）。</summary>
        private static void RefreshOwnerAbility(UnitDimensionSpace pSpace, Actor pOwner)
        {
            if (pSpace == null) throw new ArgumentNullException(nameof(pSpace));
            pSpace.OwnerAbilityId = EnsureOwnerAbilityId(pOwner);
        }

        /// <summary>
        /// 空间节点的通用图标名：只按「阶段 + 状态」从 12 张通用图里选唯一一张，与 OwnerAbilityId 无关。
        /// </summary>
        public static string GetSpaceIconName(UnitDimensionSpace pSpace)
        {
            return DimensionIconDb.ResolveIconName(pSpace);
        }

        // ===================== 主人陨落 / 承继 / 崩解 =====================

        private static void ProcessOwnership()
        {
            var list = new List<UnitDimensionSpace>(_spaces.Values);
            for (int i = 0; i < list.Count; i++)
            {
                UnitDimensionSpace s = list[i];
                if (!_spaces.ContainsKey(s.OwnerId)) continue; // 可能刚被前一处崩解波及

                Actor owner = ActorLookup.ById(s.OwnerId);
                bool ownerAlive = owner != null && owner.isAlive();
                int ownerTier = ownerAlive ? CultivationData.GetRealmTier(owner) : 0;
                if (ownerAlive && DimensionRealmRules.IsOwnerTierEligible(ownerTier))
                {
                    if (s.IsHeirlessRuin) s.HeirlessYears = 0;
                    RefreshOwnerAbility(s, owner);
                    continue;
                }

                // 主人陨落或跌出 11 阶：雏形/投影立即崩解；固化小世界可承继或苦撑
                if (ownerAlive)
                {
                    CollapseSpace(s, true, false);
                    continue;
                }

                DimensionOwnerDeathOutcome outcome;
                long heirId = -1;
                if (s.StageEnum >= DimensionSpaceStage.Solidified)
                {
                    heirId = DimensionRealmRules.PickHeir(CollectResidentInfos(s));
                    outcome = DimensionRealmRules.ResolveOwnerDeath(s.StageEnum, heirId > 0);
                }
                else
                {
                    outcome = DimensionOwnerDeathOutcome.Collapse;
                }

                if (outcome == DimensionOwnerDeathOutcome.Inherit)
                {
                    InheritSpace(s, heirId);
                }
                else if (outcome == DimensionOwnerDeathOutcome.HeirlessRuin)
                {
                    if (!s.IsHeirlessRuin)
                    {
                        s.HeirlessYears = DimensionRealmRules.HeirlessRuinYears;
                        NotifyRuin(s);
                    }
                    else
                    {
                        s.HeirlessYears--;
                        if (s.HeirlessYears <= 0) CollapseSpace(s, true, true);
                    }
                }
                else
                {
                    CollapseSpace(s, true, false);
                }
            }
        }

        private static List<DimensionActorInfo> CollectResidentInfos(UnitDimensionSpace pSpace)
        {
            var list = new List<DimensionActorInfo>();
            if (pSpace == null || pSpace.Residents == null) return list;
            for (int i = 0; i < pSpace.Residents.Count; i++)
            {
                Actor a = ActorLookup.ById(pSpace.Residents[i]);
                if (a == null || !a.isAlive()) continue;
                list.Add(new DimensionActorInfo(a.getID(), CultivationData.GetRealmTier(a), CultivationData.GetEnergy(a)));
            }
            return list;
        }

        private static void InheritSpace(UnitDimensionSpace pSpace, long pHeirId)
        {
            Actor heir = ActorLookup.ById(pHeirId);
            if (heir == null || !heir.isAlive()) { CollapseSpace(pSpace, true, false); return; }

            string oldName = GetOwnerDisplayName(pSpace);
            string oldStageName = GetStageName(pSpace);
            string newName = Code.Realm.TitleSuffixManager.GetBaseName(heir);

            pSpace.Residents.Remove(pHeirId);
            pSpace.OwnerId = pHeirId;
            pSpace.OwnerName = newName;
            // 承继：直接写入继承人的主超能 id；继承人暂无主超能时保留被继承人原 id（若原 id 也缺失则当场补唤醒）。
            string heirAbility = Code.Realm.AbilityCodex.AbilityCodexIdentity.GetId(heir);
            if (string.IsNullOrEmpty(heirAbility))
            {
                if (string.IsNullOrEmpty(pSpace.OwnerAbilityId) || !Code.Realm.AbilityCodex.AbilityIconDb.Has(pSpace.OwnerAbilityId))
                    heirAbility = EnsureOwnerAbilityId(heir);
                else
                    heirAbility = pSpace.OwnerAbilityId;
            }
            pSpace.OwnerAbilityId = heirAbility;
            pSpace.HeirlessYears = 0;
            RefreshPresence(pHeirId);
            CultivationData.SetInDimensionSpace(heir, true);

            NotifyRecord(DSEventType.Divine, "dim_evt_inherit_title", "dim_evt_inherit_desc",
                newName, pHeirId, oldName, newName, oldStageName, pSpace.Level);
            DimensionSpectacle.PlayInherit(heir, pSpace.StageEnum);
            SaveMetaToDisk();
        }

        private static void NotifyRuin(UnitDimensionSpace pSpace)
        {
            string oldName = GetOwnerDisplayName(pSpace);
            NotifyRecord(DSEventType.Warning, "dim_evt_ruin_title", "dim_evt_ruin_desc",
                oldName, pSpace.OwnerId, oldName, DimensionRealmRules.HeirlessRuinYears);
            DimensionSpectacle.PlayCollapse(null);
        }

        /// <summary>
        /// 空间崩解：从星图移除并把居民（若非空）抛回主世界。
        /// pRuinExpire=true 表示固化小世界无主苦撑期满；否则是主人陨落/跌阶/雏形-投影不延续。
        /// 注意：原主人已死时 OwnerId 保留旧值只用于文案（通知/事件记录），本方法会从 _spaces 移除。
        /// </summary>
        private static void CollapseSpace(UnitDimensionSpace pSpace, bool pNotify, bool pRuinExpire)
        {
            if (pSpace == null) return;
            string oldName = GetOwnerDisplayName(pSpace);
            string stageName = GetStageName(pSpace);
            long oldOwnerId = pSpace.OwnerId;

            ReleaseAllActorsToMainWorld(pSpace);
            _spaces.Remove(oldOwnerId);

            int expelled = 0;
            var affected = new List<long>();
            if (pSpace.Residents != null)
            {
                for (int i = 0; i < pSpace.Residents.Count; i++)
                {
                    long rid = pSpace.Residents[i];
                    Actor ra = ActorLookup.ById(rid);
                    if (ra != null && ra.isAlive())
                    {
                        CultivationData.SetInDimensionSpace(ra, false);
                        expelled++;
                    }
                    affected.Add(rid);
                }
            }
            Actor owner = ActorLookup.ById(oldOwnerId);
            if (owner != null && owner.isAlive()) CultivationData.SetInDimensionSpace(owner, false);

            if (pNotify)
            {
                if (pRuinExpire)
                {
                    NotifyRecord(DSEventType.Warning, "dim_evt_ruin_expire_title", "dim_evt_ruin_expire_desc",
                        oldName, oldOwnerId, oldName, DimensionRealmRules.HeirlessRuinYears, expelled);
                }
                else
                {
                    NotifyRecord(DSEventType.Warning, "dim_evt_collapse_title", "dim_evt_collapse_desc",
                        oldName, oldOwnerId, oldName, stageName, expelled);
                }
                Vector2? anchor = null;
                if (owner != null && owner.isAlive()) { try { anchor = owner.current_position; } catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); } }
                DimensionSpectacle.PlayCollapse(anchor);
            }
            SaveMetaToDisk();
        }

        private static void RemoveResidentInternal(UnitDimensionSpace pSpace, long pActorId, bool pNotify)
        {
            if (pSpace == null || pSpace.Residents == null) return;
            if (!pSpace.Residents.Remove(pActorId)) return;
            ReleaseActorToMainWorld(pSpace, pActorId);
            RefreshPresence(pActorId);
            if (pNotify)
            {
                Actor target = ActorLookup.ById(pActorId);
                string targetName = target != null ? Code.Realm.TitleSuffixManager.GetBaseName(target) : pActorId.ToString();
                string ownerName = GetOwnerDisplayName(pSpace);
                string stageName = GetStageName(pSpace);
                NotifyRecord(DSEventType.System, "dim_evt_resident_leave_title", "dim_evt_resident_leave_desc",
                    targetName, pActorId, targetName, ownerName, stageName);
            }
        }

        // ===================== 玩家操作（按空间） =====================

        private static void NotifyNeedOwner(Actor pOwner, UnitDimensionSpace pSpace)
        {
            string name = pOwner != null ? Code.Realm.TitleSuffixManager.GetBaseName(pOwner) : GetOwnerDisplayName(pSpace);
            NotifyMinor("dim_evt_action_need_owner_desc", name);
        }

        /// <summary>空间升级：耗 10000 空间能量 → 等级 +1、疆域 +20 格、倍率 +0.2、维持费随等级上浮。</summary>
        public static bool UpgradeSpace(long pOwnerId)
        {
            if (!_initialized) Init();
            UnitDimensionSpace space = GetSpace(pOwnerId);
            if (space == null) return false;
            Actor owner = GetOwnerActor(space);
            if (owner == null) { NotifyNeedOwner(null, space); return false; }

            float cost = DimensionRealmRules.UpgradeCostFor(space.Level);
            if (space.Energy < cost)
            {
                NotifyMinor("dim_evt_upgrade_fail_desc", cost, space.Energy);
                return false;
            }
            space.Energy -= cost;
            space.Level += 1;
            space.Size = Math.Max(space.Size, DimensionRealmRules.SizeForLevel(space.StageEnum, space.Level));
            RefreshRegionExpansion(space);

            string ownerName = GetOwnerDisplayName(space);
            string stageName = GetStageName(space);
            NotifyRecord(DSEventType.System, "dim_evt_upgrade_ok_title", "dim_evt_upgrade_ok_desc",
                ownerName, pOwnerId, ownerName, stageName, space.Level, space.Size, GetSpaceTotalMultiplier(space), GetSpaceUpkeep(space));
            DimensionSpectacle.PlayUpgrade(owner, space.Level);
            SaveMetaToDisk();
            return true;
        }

        /// <summary>充能：空间之主献出 1000×等级 点超能能量 → 换来 100 点空间能量。</summary>
        public static bool ChargeSpace(long pOwnerId)
        {
            if (!_initialized) Init();
            UnitDimensionSpace space = GetSpace(pOwnerId);
            if (space == null) return false;
            Actor owner = GetOwnerActor(space);
            if (owner == null) { NotifyNeedOwner(null, space); return false; }

            float cost = GetSpaceChargeCost(space);
            float energy = CultivationData.GetEnergy(owner);
            if (energy < cost)
            {
                NotifyMinor("dim_evt_charge_fail_desc", cost, energy);
                return false;
            }
            CultivationData.SetEnergy(owner, Math.Max(0f, energy - cost));
            space.Energy += DimensionRealmRules.ChargeYield;

            string ownerName = GetOwnerDisplayName(space);
            NotifyMinor("dim_evt_charge_ok_desc", ownerName, GetStageName(space), cost, DimensionRealmRules.ChargeYield, space.Energy);
            DimensionSpectacle.PlayCharge(owner);
            SaveMetaToDisk();
            return true;
        }

        /// <summary>基础倍率 0.5~3.0 循环（仅空间之主可调）：倍率越高维持费越贵，不稳时总倍率腰斩。</summary>
        public static bool CycleBaseBonus(long pOwnerId)
        {
            if (!_initialized) Init();
            UnitDimensionSpace space = GetSpace(pOwnerId);
            if (space == null) return false;
            float next = space.BaseBonus + 0.5f;
            if (next > DimensionRealmRules.MaxBonus + 0.001f) next = DimensionRealmRules.MinBonus;
            return SetBaseBonus(pOwnerId, next);
        }

        public static bool SetBaseBonus(long pOwnerId, float pBonus)
        {
            if (!_initialized) Init();
            UnitDimensionSpace space = GetSpace(pOwnerId);
            if (space == null) return false;
            space.BaseBonus = DimensionRealmRules.ClampBonus(pBonus);

            string ownerName = GetOwnerDisplayName(space);
            NotifyRecord(DSEventType.System, "dim_evt_bonus_title", "dim_evt_bonus_desc",
                ownerName, pOwnerId, ownerName, GetStageName(space), space.BaseBonus,
                GetSpaceTotalMultiplier(space), GetSpaceUpkeep(space));
            DimensionSpectacle.PlayBonusTuned(pOwnerId);
            SaveMetaToDisk();
            return true;
        }

        /// <summary>孕育能量生命：固化小世界（13 阶）专属，耗 50000 空间能量，同源护持 3 年。</summary>
        public static bool CreateLifeform(long pOwnerId)
        {
            if (!_initialized) Init();
            UnitDimensionSpace space = GetSpace(pOwnerId);
            if (space == null) return false;
            Actor owner = GetOwnerActor(space);
            if (owner == null) { NotifyNeedOwner(null, space); return false; }

            string ownerName = GetOwnerDisplayName(space);
            string stageName = GetStageName(space);
            if (!DimensionRealmRules.CanCreateLifeform(space.StageEnum))
            {
                NotifyMinor("dim_evt_create_fail_tier_desc", ownerName, stageName);
                return false;
            }
            float cost = DimensionRealmRules.LifeformCostFor(space.Level);
            if (space.Energy < cost)
            {
                NotifyMinor("dim_evt_create_fail_energy_desc", cost, space.Energy);
                return false;
            }
            space.Energy -= cost;
            Code.Core.Safe.Run("DimensionRealm", () =>
            {
                DSStatusManager.SafeAddStatusEffect(owner, STATUS_ENERGY_LIFEFORM, DimensionRealmRules.LifeformDuration, true);
            });
            try
            {
                float turb = CultivationData.GetTurbulence(owner);
                if (turb > 0f) CultivationData.SetTurbulence(owner, Math.Max(0f, turb - DimensionRealmRules.TideTurbulenceRelief));
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }

            NotifyRecord(DSEventType.Divine, "dim_evt_life_born_title", "dim_evt_life_born_desc",
                ownerName, pOwnerId, ownerName, cost, 3);
            DimensionSpectacle.PlayLifeform(owner);
            SaveMetaToDisk();
            return true;
        }

        // ===================== 居民 / 封禁 =====================

        public static int GetResidentCap(UnitDimensionSpace pSpace)
        {
            return pSpace == null ? 0 : DimensionRealmRules.ResidentCap(pSpace.StageEnum);
        }

        /// <summary>可邀请为居民的单位：11 阶以上、未拥有自己的空间、未寄居任何空间、不在本空间封禁名单。</summary>
        public static List<Actor> GetEligibleResidents(long pOwnerId)
        {
            var result = new List<Actor>();
            UnitDimensionSpace space = GetSpace(pOwnerId);
            if (space == null) return result;
            if (!DimensionRealmRules.CanInvite(space.StageEnum) || space.IsHeirlessRuin) return result;
            try
            {
                if (!WorldSafe.TryGetAliveUnits(out var units)) return result;
                for (int i = 0; i < units.Count; i++)
                {
                    Actor a = units[i];
                    if (a == null || !a.isAlive()) continue;
                    long id = a.getID();
                    if (id == space.OwnerId) continue;
                    if (CultivationData.GetRealmTier(a) < 11) continue;
                    if (IsOwnerOfAnySpace(id)) continue;
                    if (FindSpaceOfActor(id) != null) continue;
                    if (space.Banned != null && space.Banned.Contains(id)) continue;
                    result.Add(a);
                }
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }
            return result;
        }

        public static bool InviteResident(long pOwnerId, long pTargetId)
        {
            if (!_initialized) Init();
            UnitDimensionSpace space = GetSpace(pOwnerId);
            if (space == null || space.IsHeirlessRuin) return false;
            Actor target = ActorLookup.ById(pTargetId);
            if (target == null || !target.isAlive()) return false;
            string targetName = Code.Realm.TitleSuffixManager.GetBaseName(target);
            string ownerName = GetOwnerDisplayName(space);
            string stageName = GetStageName(space);

            if (!DimensionRealmRules.CanInvite(space.StageEnum))
            {
                NotifyMinor("dim_space_invite_embryo_hint");
                return false;
            }
            int tier = CultivationData.GetRealmTier(target);
            if (tier < 11) { NotifyMinor("dim_evt_invite_fail_tier_desc", targetName, tier); return false; }
            if (IsOwnerOfAnySpace(pTargetId)) { NotifyMinor("dim_evt_invite_fail_owner_desc", targetName); return false; }
            if (space.Banned != null && space.Banned.Contains(pTargetId)) { NotifyMinor("dim_evt_invite_fail_banned_desc", targetName); return false; }
            if (space.Residents != null && space.Residents.Contains(pTargetId)) return false;
            if (FindSpaceOfActor(pTargetId) != null) return false;

            int cap = DimensionRealmRules.ResidentCap(space.StageEnum);
            if (GetResidents(space).Count >= cap)
            {
                NotifyMinor("dim_evt_invite_fail_cap_desc", cap);
                return false;
            }

            space.Residents.Add(pTargetId);
            CultivationData.SetInDimensionSpace(target, true);
            NotifyRecord(DSEventType.System, "dim_evt_resident_join_title", "dim_evt_resident_join_desc",
                targetName, pTargetId, targetName, ownerName, stageName);
            Actor owner = GetOwnerActor(space);
            DimensionSpectacle.PlayResidentJoin(owner != null ? owner : target);
            SaveMetaToDisk();
            return true;
        }

        /// <summary>移除本空间的居民（pOwnerId 指定空间，pTargetId 指定居民）。</summary>
        public static bool RemoveResident(long pOwnerId, long pTargetId)
        {
            if (!_initialized) Init();
            UnitDimensionSpace space = GetSpace(pOwnerId);
            if (space == null || space.Residents == null || !space.Residents.Contains(pTargetId)) return false;
            RemoveResidentInternal(space, pTargetId, true);
            SaveMetaToDisk();
            return true;
        }

        public static bool BanResident(long pOwnerId, long pTargetId)
        {
            if (!_initialized) Init();
            UnitDimensionSpace space = GetSpace(pOwnerId);
            if (space == null || pTargetId <= 0) return false;
            if (pTargetId == space.OwnerId)
            {
                NotifyMinor("dim_space_ban_owner");
                return false;
            }
            Actor target = ActorLookup.ById(pTargetId);
            if (space.Banned == null) space.Banned = new List<long>();
            if (!space.Banned.Contains(pTargetId)) space.Banned.Add(pTargetId);
            if (space.Residents != null && space.Residents.Contains(pTargetId))
            {
                space.Residents.Remove(pTargetId);
                ReleaseActorToMainWorld(space, pTargetId);
                RefreshPresence(pTargetId);
            }
            string targetName = target != null ? Code.Realm.TitleSuffixManager.GetBaseName(target) : pTargetId.ToString();
            string ownerName = GetOwnerDisplayName(space);
            NotifyRecord(DSEventType.System, "dim_evt_ban_title", "dim_evt_ban_desc",
                ownerName, pOwnerId, targetName, ownerName, GetStageName(space));
            SaveMetaToDisk();
            return true;
        }

        public static bool UnbanResident(long pOwnerId, long pTargetId)
        {
            if (!_initialized) Init();
            UnitDimensionSpace space = GetSpace(pOwnerId);
            if (space == null || space.Banned == null || !space.Banned.Remove(pTargetId)) return false;
            Actor target = ActorLookup.ById(pTargetId);
            string targetName = target != null ? Code.Realm.TitleSuffixManager.GetBaseName(target) : pTargetId.ToString();
            string ownerName = GetOwnerDisplayName(space);
            NotifyRecord(DSEventType.System, "dim_evt_unban_title", "dim_evt_unban_desc",
                ownerName, pOwnerId, targetName, ownerName, GetStageName(space));
            SaveMetaToDisk();
            return true;
        }

        // ===================== 调试 / 兼容入口 =====================

        /// <summary>调试面板：无空间则立即开辟；已有空间则拆毁（不通知，除崩解通知外不再额外播报）。</summary>
        public static bool ToggleDimension(Actor pActor)
        {
            if (pActor == null) return false;
            if (!_initialized) Init();
            try
            {
                if (!pActor.isAlive()) return false;
                UnitDimensionSpace own = GetSpace(pActor.getID());
                if (own != null)
                {
                    CollapseSpace(own, true, false);
                    SaveMetaToDisk();
                    return true;
                }
                SyncStageForActor(pActor, true);
                SaveMetaToDisk();
                return GetSpace(pActor.getID()) != null;
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); return false; }
        }

        /// <summary>调试面板兼容：升级该单位自己的次级空间。</summary>
        public static bool UpgradeRealm(Actor pActor)
        {
            if (pActor == null) return false;
            return UpgradeSpace(pActor.getID());
        }
    }
}