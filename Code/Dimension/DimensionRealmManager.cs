using System;
using System.IO;
using System.Collections.Generic;
using Code.UI;
using Code.Core;
using Code.Data;
using UnityEngine;

namespace Code.Dimension
{
    /// <summary>
    /// 维度空间 v5 核心状态与年度结算（部分类）。
    /// 结构：世界主维度空间（世界级、无主、只是容器 + 天幕壁障 <see cref="_world"/>）
    /// 承载多份次级空间 <see cref="_spaces"/>：每个 11 阶+ 开辟者各持一份（OwnerId 为键）。
    /// 数值口径见 <see cref="DimensionRealmRules"/>：倍率接入年度修炼结算（SettleAnnualQi/SettleAnnualMastery），
    /// 维持费/收入/充能/升级/造物都从各空间自己的 Energy 钱包走账，不再有全局钱包与全局主宰。
    /// 主地图自定义数据保存 v5 世界与空间总表。旧版独立附档在读档时迁入。
    /// </summary>
    public static partial class DimensionRealmManager
    {
        private static readonly Dictionary<long, UnitDimensionSpace> _spaces = new Dictionary<long, UnitDimensionSpace>();
        private static readonly DimensionResidentIndex _residents = new DimensionResidentIndex();
        private static WorldDimensionMeta _world = new WorldDimensionMeta();
        private static bool _initialized = false;

        // ===================== 初始化 / 换档 =====================

        public static void Init()
        {
            if (_initialized) return;
            WorldSaveHooks.Init();
            DimensionSceneCamera.Install();
            InstallSceneInput();
            InstallPassages();
            _initialized = true;
        }

        /// <summary>读档/新世界加载完成后重建归属。内部切换保留主世界索引，不在子世界清算离线居民。</summary>
        public static void ReloadForWorld(string folder)
        {
            if (IsTravelLoad(folder))
            {
                CompleteTravel();
                if (IsVisiting) return;
            }
            else
            {
                ResetStateToDefaults();
                _lastSceneTime = World.world.getCurWorldTime();
                LoadMetaFromDisk(folder);
            }
            _residents.Invalidate();
            CleanupInvalidResidents();
            EnsureStagesForEligible(false);
            MigrateLegacySpaceEnergy();
            EnsureWorldRegions();
            RebuildInhabitants();
        }

        private static void ResetStateToDefaults()
        {
            ResetLiveWorlds();
            ResetTravel();
            _spaces.Clear();
            _residents.Invalidate();
            _world = new WorldDimensionMeta();
        }

        /// <summary>按存活单位重建运行态：刷新主人名、同步"是否在维度空间"标记，清理已死居民。</summary>
        public static void RebuildInhabitants()
        {
            if (IsVisiting) return;
            foreach (UnitDimensionSpace s in _spaces.Values)
            {
                if (s.Residents == null) s.Residents = new List<long>();
                if (s.Banned == null) s.Banned = new List<long>();
                if (s.Residents.RemoveAll(id => id <= 0 || id == s.OwnerId) != 0) _residents.Invalidate();
                Actor owner = ActorLookup.ById(s.OwnerId);
                if (owner != null && owner.isAlive())
                {
                    s.OwnerName = Code.Realm.TitleSuffixManager.GetBaseName(owner);
                }
            }
            if (!WorldSafe.TryGetAliveUnits(out var units)) return;
            for (int i = 0; i < units.Count; i++)
            {
                Actor actor = units[i];
                if (actor == null || !actor.isAlive()) continue;
                bool inSpace = FindSpaceOfActor(actor.getID()) != null;
                CultivationData.SetInDimensionSpace(actor, inSpace);
            }
        }

        // ===================== 查询 API =====================

        public static int GetSpaceCount() { return _spaces.Count; }

        /// <summary>原始主世界的边界（tile 坐标；未初始化时返回 null）。</summary>
        public static DimensionMapRect GetMainWorldRegion()
        {
            return _world != null ? _world.MainRegion : null;
        }

        public static float GetVeilIntegrity() { return _world.VeilIntegrity; }

        public static bool IsVeilThin() { return DimensionRealmRules.IsVeilThin(_world.VeilIntegrity); }

        public static int GetUnstableSpaceCount()
        {
            int n = 0;
            foreach (UnitDimensionSpace s in _spaces.Values) { if (!s.Stable) n++; }
            return n;
        }

        public static List<UnitDimensionSpace> GetAllSpaces()
        {
            var list = new List<UnitDimensionSpace>(_spaces.Values);
            list.Sort((a, b) =>
            {
                int c = b.Stage.CompareTo(a.Stage);
                if (c != 0) return c;
                c = b.Level.CompareTo(a.Level);
                if (c != 0) return c;
                return a.OwnerId.CompareTo(b.OwnerId);
            });
            return list;
        }

        public static UnitDimensionSpace GetSpace(long pOwnerId)
        {
            if (pOwnerId <= 0) return null;
            return _spaces.TryGetValue(pOwnerId, out UnitDimensionSpace s) ? s : null;
        }

        public static bool IsOwnerOfAnySpace(long pActorId)
        {
            if (IsVisiting) return pActorId == _visit.LocalId && _visit.ActorId == VisitingSpace.OwnerId;
            return pActorId > 0 && _spaces.ContainsKey(pActorId);
        }

        /// <summary>单位当前所属空间：自身为空间之主优先，其次作为居民寄居的空间；无则 null。</summary>
        public static UnitDimensionSpace FindSpaceOfActor(long pActorId)
        {
            if (pActorId <= 0) return null;
            if (IsVisiting) return pActorId == _visit.LocalId ? VisitingSpace : null;
            if (_spaces.TryGetValue(pActorId, out UnitDimensionSpace own)) return own;
            return _residents.Host(_spaces, pActorId);
        }

        public static UnitDimensionSpace FindSpaceOfActor(Actor pActor)
        {
            if (pActor == null) return null;
            try { return FindSpaceOfActor(pActor.getID()); }
            catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); return null; }
        }

        public static bool IsOwner(Actor pActor)
        {
            try { return pActor != null && IsOwnerOfAnySpace(pActor.getID()); }
            catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); return false; }
        }

        public static bool IsInDimension(Actor pActor)
        {
            if (pActor == null) return false;
            try { return CultivationData.IsInDimensionSpace(pActor); }
            catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); return false; }
        }

        public static bool IsBanned(long pOwnerId, long pActorId)
        {
            UnitDimensionSpace s = GetSpace(pOwnerId);
            return s != null && s.Banned != null && s.Banned.Contains(pActorId);
        }

        public static string GetOwnerDisplayName(UnitDimensionSpace pSpace)
        {
            if (pSpace == null) return "—";
            if (!string.IsNullOrEmpty(pSpace.OwnerName)) return pSpace.OwnerName;
            Actor owner = GetOwnerActor(pSpace);
            if (owner != null)
            {
                try { pSpace.OwnerName = Code.Realm.TitleSuffixManager.GetBaseName(owner); } catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }
            }
            return string.IsNullOrEmpty(pSpace.OwnerName) ? "—" : pSpace.OwnerName;
        }

        public static string GetStageName(DimensionSpaceStage pStage)
        {
            return UILocalization.Get(DimensionRealmRules.StageLocaleKey(pStage));
        }

        public static string GetStageName(UnitDimensionSpace pSpace)
        {
            return pSpace == null ? GetStageName(DimensionSpaceStage.Embryo) : GetStageName(pSpace.StageEnum);
        }

        /// <summary>空间之主（存活才算）</summary>
        public static Actor GetOwnerActor(UnitDimensionSpace pSpace)
        {
            if (pSpace == null) return null;
            if (IsVisiting) return pSpace == VisitingSpace && _visit.ActorId == pSpace.OwnerId ? Traveler : null;
            Actor a = ActorLookup.ById(pSpace.OwnerId);
            return a != null && a.isAlive() ? a : null;
        }

        public static List<Actor> GetResidents(UnitDimensionSpace pSpace)
        {
            var result = new List<Actor>();
            if (pSpace == null || pSpace.Residents == null) return result;
            if (IsVisiting)
            {
                Actor visitor = Traveler;
                if (visitor != null && pSpace == VisitingSpace && pSpace.Residents.Contains(_visit.ActorId)) result.Add(visitor);
                return result;
            }
            for (int i = 0; i < pSpace.Residents.Count; i++)
            {
                Actor a = ActorLookup.ById(pSpace.Residents[i]);
                if (a != null && a.isAlive()) result.Add(a);
            }
            return result;
        }

        /// <summary>域内全部修者（空间之主在前，其次居民）。</summary>
        public static List<Actor> GetDwellers(UnitDimensionSpace pSpace)
        {
            var result = new List<Actor>();
            if (pSpace == null) return result;
            Actor owner = GetOwnerActor(pSpace);
            if (owner != null) result.Add(owner);
            result.AddRange(GetResidents(pSpace));
            return result;
        }

        public static List<DimensionInhabitant> GetInhabitants(UnitDimensionSpace pSpace)
        {
            var list = new List<DimensionInhabitant>();
            if (pSpace == null) return list;
            Actor owner = GetOwnerActor(pSpace);
            if (owner != null)
            {
                list.Add(new DimensionInhabitant
                {
                    ActorId = owner.getID(),
                    ActorName = GetOwnerDisplayName(pSpace),
                    RealmTier = CultivationData.GetRealmTier(owner),
                    Energy = CultivationData.GetEnergy(owner),
                    IsOwner = true
                });
            }
            List<Actor> residents = GetResidents(pSpace);
            for (int i = 0; i < residents.Count; i++)
            {
                Actor a = residents[i];
                list.Add(new DimensionInhabitant
                {
                    ActorId = a.getID(),
                    ActorName = Code.Realm.TitleSuffixManager.GetBaseName(a),
                    RealmTier = CultivationData.GetRealmTier(a),
                    Energy = CultivationData.GetEnergy(a),
                    IsOwner = false
                });
            }
            return list;
        }

        public static List<DimensionInhabitant> GetAllInhabitants()
        {
            var list = new List<DimensionInhabitant>();
            foreach (UnitDimensionSpace s in _spaces.Values) list.AddRange(GetInhabitants(s));
            return list;
        }

        public static int GetInhabitantCount()
        {
            return GetAllInhabitants().Count;
        }

        // ---- 空间数值查询 ----

        public static float GetSpaceTotalMultiplier(UnitDimensionSpace pSpace)
        {
            if (pSpace == null) return 1f;
            return DimensionRealmRules.TotalMultiplier(pSpace.BaseBonus, pSpace.Level);
        }

        public static float GetSpaceEffectiveMultiplier(UnitDimensionSpace pSpace)
        {
            if (pSpace == null) return 1f;
            return DimensionRealmRules.EffectiveMultiplier(pSpace.BaseBonus, pSpace.Level, pSpace.Stable);
        }

        public static float GetSpaceUpkeep(UnitDimensionSpace pSpace)
        {
            if (pSpace == null) return 0f;
            return DimensionRealmRules.AnnualUpkeep(pSpace.Level, pSpace.BaseBonus, pSpace.StageEnum, _world.VeilIntegrity);
        }

        public static int GetSpaceIncome(UnitDimensionSpace pSpace)
        {
            if (pSpace == null) return 0;
            var tiers = new List<int>();
            List<Actor> residents = GetResidents(pSpace);
            for (int i = 0; i < residents.Count; i++) tiers.Add(CultivationData.GetRealmTier(residents[i]));
            return DimensionRealmRules.AnnualIncome(tiers, pSpace.StageEnum, GetOwnerActor(pSpace) != null);
        }

        public static int GetSpaceChargeCost(UnitDimensionSpace pSpace)
        {
            return pSpace == null ? DimensionRealmRules.ChargeCost(1) : DimensionRealmRules.ChargeCost(pSpace.Level);
        }

        /// <summary>年度修炼结算真正相乘的倍率：按单位当前所属空间结算，能量不稳时腰斩。</summary>
        public static float GetEffectiveCultivationMultiplier(Actor pActor)
        {
            UnitDimensionSpace space = FindSpaceOfActor(pActor);
            if (space == null) return 1f;
            return GetSpaceEffectiveMultiplier(space);
        }

        // ===================== 年度结算 =====================

        public static void OnAnnualTick()
        {
            if (!_initialized) Init();
            if (IsVisiting)
            {
                // 主世界的收支、继承和清理暂停。仅在当前地图执行具有实际落点的事件。
                if (Traveler != null && DimensionRealmRules.CanHostEvents(VisitingSpace.StageEnum))
                    ProcessSpaceEvents(VisitingSpace);
                return;
            }
            int year = GetCurrentYear();
            if (!DimensionAutonomy.BeginYear(_world, year)) return;
            // 年度事件必须读到当前时刻的居民与地形。
            AdvanceScenes(World.world.getCurWorldTime(), true);
            EnsureStagesForEligible(true);
            MigrateLegacySpaceEnergy();
            CleanupInvalidResidents();

            // 1) 主人陨落 / 降阶 / 无主遗迹倒计时 → 承继、崩解或苦撑
            ProcessOwnership();

            // 2) 每份空间独立收支与反噬
            var snapshot = new List<UnitDimensionSpace>(_spaces.Values);
            bool resized = false;
            for (int i = 0; i < snapshot.Count; i++)
            {
                if (!_spaces.ContainsKey(snapshot[i].OwnerId)) continue; // 本轮可能已崩解
                var space = snapshot[i];
                int previousSize = space.Size;
                SettleSpace(space, year);
                resized |= previousSize != space.Size;
            }
            // 本年晋升或升级后，入侵和事件必须使用扩建后的地图。
            if (resized) ReconcileWorlds(0, true);
            ProcessRaids(snapshot, year);
            foreach (var space in snapshot)
            {
                if (!space.IsHeirlessRuin && DimensionRealmRules.CanHostEvents(space.StageEnum) &&
                    GetSpace(space.OwnerId) == space && _liveWorlds.ContainsKey(space))
                    ProcessSpaceEvents(space);
            }

            // 3) 世界天幕：不稳空间拖累天幕，全域平稳则修复
            SettleWorldVeil();
        }

        /// <summary>
        /// 为无归属的达标单位补齐雏形，已有空间由主人年度管理或玩家操作晋升。
        /// 突破时由 <see cref="OnActorBreakthrough"/> 即时触发（会通知与播奇观）；这里是兜底与旧档补齐。
        /// </summary>
        private static void EnsureStagesForEligible(bool pNotify)
        {
            if (!WorldSafe.TryGetAliveUnits(out var units)) return;
            for (int i = 0; i < units.Count; i++)
            {
                Actor a = units[i];
                if (a == null || !a.isAlive()) continue;
                SyncStageForActor(a, pNotify);
            }
        }

        private static void CleanupInvalidResidents()
        {
            foreach (UnitDimensionSpace s in _spaces.Values)
            {
                if (s.Residents == null) continue;
                for (int i = s.Residents.Count - 1; i >= 0; i--)
                {
                    Actor a = ActorLookup.ById(s.Residents[i]);
                    if (a == null || !a.isAlive())
                    {
                        s.Residents.RemoveAt(i);
                        _residents.Invalidate();
                    }
                }
            }
        }

        /// <summary>旧档 per-actor 空间能量（ds_dim_space_energy）：归入该单位自己的空间或寄居空间，然后清零。</summary>
        private static void MigrateLegacySpaceEnergy()
        {
            if (!WorldSafe.TryGetAliveUnits(out var units)) return;
            for (int i = 0; i < units.Count; i++)
            {
                Actor a = units[i];
                if (a == null || !a.isAlive()) continue;
                float legacy = CultivationData.GetDimensionSpaceEnergy(a);
                if (legacy <= 0.5f) continue;
                UnitDimensionSpace space = FindSpaceOfActor(a);
                if (space == null) continue;
                space.Energy += legacy;
                DSDebug.Verbose($"[维度空间] 旧档空间能量并入 {GetOwnerDisplayName(space)} 的空间: +{legacy:F0}");
                CultivationData.SetDimensionSpaceEnergy(a, 0f);
                CultivationData.SetDimensionSpaceLevel(a, 0);
                CultivationData.SetDimensionSpaceSize(a, 0);
            }
        }

        private static void SettleSpace(UnitDimensionSpace pSpace, int year)
        {
            pSpace.LastAutoChargeCount = 0;
            Actor owner = GetOwnerActor(pSpace);
            bool ownerAlive = owner != null;
            List<Actor> residents = GetResidents(pSpace);
            var tiers = new List<int>(residents.Count);
            for (int i = 0; i < residents.Count; i++) tiers.Add(CultivationData.GetRealmTier(residents[i]));
            int dwellers = (ownerAlive ? 1 : 0) + residents.Count;
            if (dwellers <= 0) return; // 无人遗迹仍由 ProcessOwnership 按年倒计时。

            int income = DimensionRealmRules.AnnualIncome(tiers, pSpace.StageEnum, ownerAlive);
            float upkeep = GetSpaceUpkeep(pSpace);
            int tier = ownerAlive ? CultivationData.GetRealmTier(owner) : 0;
            if (ownerAlive)
            {
                float energy = CultivationData.GetEnergy(owner);
                int count = DimensionAutonomy.ChargeCount(pSpace, tier, energy, Code.Realm.RealmJudge.GetQiThreshold(tier + 1),
                    income, upkeep, _world.VeilIntegrity);
                if (count > 0)
                {
                    TransferCharge(pSpace, owner, energy, count);
                    pSpace.LastAutoChargeCount = count;
                }
            }
            float before = pSpace.Energy;
            bool stableNow = DimensionRealmRules.IsStableAfterSettle(before, income, upkeep, dwellers);
            pSpace.Energy = DimensionRealmRules.SettleEnergy(before, income, upkeep);

            if (stableNow)
            {
                bool recovered = pSpace.UnstableYears > 0;
                pSpace.UnstableYears = 0;
                pSpace.Stable = true;
                if (recovered) NotifyStabilized(pSpace);
            }
            else
            {
                pSpace.UnstableYears++;
                pSpace.Stable = false;
            }

            int expelled = ApplyAnnualEffects(pSpace, ownerAlive, residents, stableNow);

            if (!stableNow)
            {
                if (pSpace.UnstableYears >= 2) NotifyUnstableGrave(pSpace, expelled, upkeep);
                else NotifyUnstable(pSpace, upkeep, dwellers);
            }
            else if (ownerAlive)
            {
                // 仪式放在年度效果之后，失败时只执行仪式本身的代价。
                var action = DimensionAutonomy.Develop(pSpace, tier, year, income, _world.VeilIntegrity);
                if (action == DimensionAutonomy.Development.Ritual)
                    PerformPromotionRitual(pSpace.OwnerId);
                else if (action == DimensionAutonomy.Development.Upgrade)
                    UpgradeSpace(pSpace.OwnerId);
            }
        }

        private static int ApplyAnnualEffects(UnitDimensionSpace pSpace, bool pOwnerAlive, List<Actor> pResidents, bool pStable)
        {
            int expelled = 0;
            var dwellers = new List<Actor>();
            if (pOwnerAlive)
            {
                Actor owner = GetOwnerActor(pSpace);
                if (owner != null) dwellers.Add(owner);
            }
            dwellers.AddRange(pResidents);

            for (int i = 0; i < dwellers.Count; i++)
            {
                Actor a = dwellers[i];
                if (a == null || !a.isAlive()) continue;
                try
                {
                    bool isOwner = a.getID() == pSpace.OwnerId;
                    if (pStable)
                    {
                        float turb = CultivationData.GetTurbulence(a);
                        if (turb > 0f)
                            CultivationData.SetTurbulence(a, Mathf.Max(0f, turb - DimensionRealmRules.StableTurbulenceDecay));
                    }
                    else
                    {
                        float energy = CultivationData.GetEnergy(a);
                        int loss = DimensionRealmRules.InhabitantUnstableEnergyLoss(energy);
                        if (loss > 0) CultivationData.SetEnergy(a, Mathf.Max(0f, energy - loss));

                        float turb = CultivationData.GetTurbulence(a);
                        CultivationData.SetTurbulence(a, Mathf.Min(100f, turb + DimensionRealmRules.UnstableTurbulenceGain));

                        if (pSpace.UnstableYears >= 2)
                        {
                            float hp = a.getHealth();
                            float rate = isOwner ? DimensionRealmRules.UnstableOwnerHpLossRate : DimensionRealmRules.UnstableExpelHpLossRate;
                            DealDamage(a, hp * rate);
                            if (!isOwner && a.isAlive() && UnityEngine.Random.value < DimensionRealmRules.UnstableExpelChance)
                            {
                                RemoveResidentInternal(pSpace, a.getID(), false);
                                expelled++;
                            }
                        }
                    }
                }
                catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }
            }
            return expelled;
        }

        private static void SettleWorldVeil()
        {
            float before = _world.VeilIntegrity;
            _world.VeilIntegrity = DimensionRealmRules.VeilIntegrityStep(before, _spaces.Count, GetUnstableSpaceCount());
            bool thinNow = DimensionRealmRules.IsVeilThin(_world.VeilIntegrity);
            if (thinNow && !_world.VeilThinNotified)
            {
                _world.VeilThinNotified = true;
                NotifyVeilThin(_world.VeilIntegrity);
            }
            else if (!thinNow && _world.VeilThinNotified)
            {
                _world.VeilThinNotified = false;
                NotifyVeilRestored(_world.VeilIntegrity);
            }
        }

        /// <summary>
        /// 低于 11 阶者承受不住维度夹层：从所在空间逐出（若自己是空间之主则该空间崩解），
        /// 并扣 10% 当前生命。由年度结算调用，通知会写清「被哪个空间排斥」。
        /// </summary>
        public static void HandleTierSuppression(Actor actor)
        {
            if (IsVisiting)
            {
                if (actor == Traveler && !IsTravelPending) ReturnToMainWorld();
                return;
            }
            if (actor == null || !actor.isAlive()) return;
            try
            {
                if (!CultivationData.IsInDimensionSpace(actor)) return;
                if (CultivationData.GetRealmTier(actor) >= 11) return;

                string actorName = Code.Realm.TitleSuffixManager.GetBaseName(actor);
                UnitDimensionSpace own = GetSpace(actor.getID());
                if (own != null)
                {
                    CollapseSpace(own, true, false);
                }
                else
                {
                    UnitDimensionSpace host = FindSpaceOfActor(actor.getID());
                    if (host != null)
                    {
                        string ownerName = GetOwnerDisplayName(host);
                        string stageName = GetStageName(host);
                        RemoveResidentInternal(host, actor.getID(), false);
                        NotifyMinor("dim_evt_expel_desc", actorName, ownerName, stageName, 10);
                    }
                }

                float hp = actor.getHealth();
                DealDamage(actor, hp * 0.10f);
                DSDebug.Verbose($"[维度空间] 非11阶单位 {actorName} 被维度空间排斥，扣10%生命");
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }
        }

        private static void DealDamage(Actor actor, float damage)
        {
            if (actor == null || !actor.isAlive() || damage <= 0f) return;
            try
            {
                int hpLoss = (int)Math.Floor(damage);
                if (hpLoss <= 0) return;
                actor.changeHealth(-hpLoss);
                if (!actor.hasHealth())
                {
                    if (actor.batch != null && actor.batch.c_check_deaths != null)
                    {
                        if (!actor.batch.c_check_deaths.Contains(actor)) actor.batch.c_check_deaths.Add(actor);
                    }
                    actor.checkCallbacksOnDeath();
                }
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }
        }

        // ===================== 内部工具 =====================

        private static bool IsLivingOwner(UnitDimensionSpace pSpace)
        {
            return GetOwnerActor(pSpace) != null;
        }

        private static int GetCurrentYear()
        {
            return global::Date.getYear0(World.world.getCurWorldTime());
        }

        private static void RefreshPresence(long pActorId)
        {
            if (pActorId <= 0) return;
            Actor a = ActorLookup.ById(pActorId);
            if (a == null || !a.isAlive()) return;
            bool inside = IsOwnerOfAnySpace(pActorId) || FindSpaceOfActor(pActorId) != null;
            CultivationData.SetInDimensionSpace(a, inside);
        }

        private static void NotifyMajor(string pTitleKey, string pDescKey, params object[] pArgs)
        {
            string title = UILocalization.Get(pTitleKey);
            string desc = pArgs != null && pArgs.Length > 0 ? UILocalization.Format(pDescKey, pArgs) : UILocalization.Get(pDescKey);
            DSNotificationManager.NotifyMajor(title, desc);
        }

        private static void NotifyMinor(string pDescKey, params object[] pArgs)
        {
            string desc = pArgs != null && pArgs.Length > 0 ? UILocalization.Format(pDescKey, pArgs) : UILocalization.Get(pDescKey);
            DSNotificationManager.NotifyInfo(desc);
        }

        private static void NotifyRecord(DSEventType pType, string pTitleKey, string pDescKey, string pActorName, long pActorId, params object[] pArgs)
        {
            string title = UILocalization.Get(pTitleKey);
            string desc = pArgs != null && pArgs.Length > 0 ? UILocalization.Format(pDescKey, pArgs) : UILocalization.Get(pDescKey);
            DSNotificationManager.NotifyMajor(title, desc);
            DSEventManager.RecordEvent(pType, title, desc, pActorName, pActorId, 0, null, true);
        }
    }
}
