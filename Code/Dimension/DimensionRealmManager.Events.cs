using System;
using System.Collections.Generic;
using Code.Core;
using Code.Data;
using Code.UI;
using UnityEngine;

namespace Code.Dimension
{
    /// <summary>
    /// 维度空间的主宰更迭与年度事件（部分类）：
    /// 低频 + 前兆：奇观事件（空间裂缝 / 虚空入侵）先在前一年落下前兆，次年才在主世界发生；
    /// 主宰更迭在旧主阵亡/离场时即时继位并触发主世界奇观；能量潮汐为独立的小概率正向事件。
    /// </summary>
    public static partial class DimensionRealmManager
    {
        // ===================== 主宰更迭 =====================

        /// <summary>检查主宰有效性；失位时按 13 阶最高战力继位，无继任者则空悬。</summary>
        private static void ResolveSovereignty(Actor pTrigger)
        {
            Actor current = _ownerId != -1 ? FindActorById(_ownerId) : null;
            bool valid = current != null && current.isAlive()
                && CultivationData.IsInDimensionSpace(current)
                && CultivationData.GetRealmTier(current) >= 13;
            if (valid) return;

            string oldName = _ownerName;
            Vector2? oldPos = null;
            Actor posAnchor = current ?? pTrigger;
            if (posAnchor != null)
            {
                try { oldPos = posAnchor.current_position; }
                catch (System.Exception __safeEx) { Code.Core.Safe.Report("DimensionRealm", __safeEx); }
            }

            _ownerId = -1;
            _ownerName = "";
            for (int i = 0; i < _inhabitants.Count; i++) _inhabitants[i].IsOwner = false;

            Actor best = null;
            int bestTier = 0;
            float bestEnergy = -1f;
            for (int i = 0; i < _inhabitants.Count; i++)
            {
                Actor a = FindActorById(_inhabitants[i].ActorId);
                if (a == null || !a.isAlive()) continue;
                if (!CultivationData.IsInDimensionSpace(a)) continue;
                if (_bannedIds.Contains(a.getID())) continue;
                int tier = CultivationData.GetRealmTier(a);
                if (tier < 13) continue;
                float energy = CultivationData.GetEnergy(a);
                if (tier > bestTier || (tier == bestTier && energy > bestEnergy))
                {
                    best = a;
                    bestTier = tier;
                    bestEnergy = energy;
                }
            }

            if (best != null)
            {
                bool succession = !string.IsNullOrEmpty(oldName);
                SetOwner(best, succession, oldName);
            }
            else if (!string.IsNullOrEmpty(oldName))
            {
                string title = UILocalization.Get("dim_evt_sovereign_vacant_title");
                string desc = UILocalization.Format("dim_evt_sovereign_vacant_desc", oldName, _realmLevel);
                DSNotificationManager.NotifyMajor(title, desc);
                DSEventManager.RecordEvent(DSEventType.Divine, title, desc, oldName, 0, 0, null, true);
                DimensionSpectacle.PlaySovereignVacant(oldPos);
            }
        }

        private static void SetOwner(Actor pNewOwner, bool pSuccession, string pOldName)
        {
            _ownerId = pNewOwner.getID();
            _ownerName = Code.Realm.TitleSuffixManager.GetBaseName(pNewOwner);
            for (int i = 0; i < _inhabitants.Count; i++) _inhabitants[i].IsOwner = _inhabitants[i].ActorId == _ownerId;

            float total = GetTotalCultivationMultiplier();
            string title;
            string desc;
            if (pSuccession)
            {
                title = UILocalization.Get("dim_evt_sovereign_title");
                desc = UILocalization.Format("dim_evt_sovereign_desc", pOldName ?? "—", _ownerName, _realmLevel, total);
            }
            else
            {
                title = UILocalization.Get("dim_evt_sovereign_rise_title");
                desc = UILocalization.Format("dim_evt_sovereign_rise_desc", _ownerName, _realmLevel, total);
            }
            DSNotificationManager.NotifyMajor(title, desc);
            DSEventManager.RecordEvent(DSEventType.Divine, title, desc, _ownerName, _ownerId, 0, pNewOwner, true);

            DimensionSpectacle.PlaySovereignChange(pNewOwner, _ownerName);
            SaveMetaToDisk();
        }

        // ===================== 年度事件 =====================

        private static void ProcessAnnualEvents()
        {
            int year = GetCurrentYear();

            // 1) 前一年的前兆今年落地
            if (_pendingEvent != DimensionPendingEvent.None && year >= _pendingEventYear)
            {
                DimensionPendingEvent evt = _pendingEvent;
                float x = _pendingEventX;
                float y = _pendingEventY;
                _pendingEvent = DimensionPendingEvent.None;
                _pendingEventYear = 0;
                _lastEventYear = year;
                if (evt == DimensionPendingEvent.SpaceRift) ExecuteSpaceRift(x, y);
                else ExecuteVoidInvasion(x, y);
                return;
            }

            // 2) 低频排期：无待发事件 + 冷却已过 → 15%/年 排下一年的前兆
            if (_pendingEvent == DimensionPendingEvent.None
                && _inhabitants.Count > 0
                && year - _lastEventYear >= DimensionRealmRules.SpectacleMinGapYears)
            {
                if (UnityEngine.Random.value < DimensionRealmRules.SpectacleChancePerYear)
                {
                    Vector2 pos = PickSpectaclePoint();
                    DimensionPendingEvent evt = UnityEngine.Random.value < 0.5f
                        ? DimensionPendingEvent.SpaceRift : DimensionPendingEvent.VoidInvasion;
                    _pendingEvent = evt;
                    _pendingEventYear = year + 1;
                    _pendingEventX = pos.x;
                    _pendingEventY = pos.y;
                    TriggerOmen(evt, pos);
                    return;
                }
            }

            // 3) 能量潮汐：独立小概率正向事件
            if (_inhabitants.Count > 0
                && year - _lastTideYear >= DimensionRealmRules.TideMinGapYears
                && UnityEngine.Random.value < DimensionRealmRules.TideChancePerYear)
            {
                TriggerEnergySurge();
            }
        }

        private static Vector2 PickSpectaclePoint()
        {
            Actor anchor = _ownerId != -1 ? FindActorById(_ownerId) : null;
            if (anchor == null || !anchor.isAlive())
            {
                if (_inhabitants.Count > 0)
                    anchor = FindActorById(_inhabitants[UnityEngine.Random.Range(0, _inhabitants.Count)].ActorId);
            }

            Vector2 basePos = Vector2.zero;
            if (anchor != null)
            {
                try { basePos = anchor.current_position; }
                catch (System.Exception __safeEx) { Code.Core.Safe.Report("DimensionRealm", __safeEx); }
            }
            float w = Mathf.Max(6f, MapBox.width);
            float h = Mathf.Max(6f, MapBox.height);
            float x = Mathf.Clamp(basePos.x + UnityEngine.Random.Range(-8f, 8f), 2f, w - 3f);
            float y = Mathf.Clamp(basePos.y + UnityEngine.Random.Range(-8f, 8f), 2f, h - 3f);
            return new Vector2(x, y);
        }

        private static string OwnerLabel()
        {
            return string.IsNullOrEmpty(_ownerName) ? "—" : _ownerName;
        }

        private static void TriggerOmen(DimensionPendingEvent pEvent, Vector2 pPos)
        {
            if (pEvent == DimensionPendingEvent.SpaceRift)
            {
                DimensionSpectacle.PlayRiftOmen(pPos);
                NotifyMajorEvent("dim_evt_rift_omen_title", "dim_evt_rift_omen_desc", OwnerLabel());
            }
            else
            {
                DimensionSpectacle.PlayInvasionOmen(pPos);
                NotifyMajorEvent("dim_evt_invasion_omen_title", "dim_evt_invasion_omen_desc", OwnerLabel());
            }
        }

        private static void ExecuteSpaceRift(float pX, float pY)
        {
            Vector2 pos = new Vector2(pX, pY);
            bool opened = DimensionSpectacle.OpenRiftAt(pos, _realmLevel);

            float lost = _realmEnergy * 0.20f;
            _realmEnergy = Mathf.Max(0f, _realmEnergy - lost);

            var snapshot = new List<DimensionInhabitant>(_inhabitants);
            for (int i = 0; i < snapshot.Count; i++)
            {
                Actor a = FindActorById(snapshot[i].ActorId);
                if (a == null || !a.isAlive()) continue;
                try
                {
                    float turb = CultivationData.GetTurbulence(a);
                    CultivationData.SetTurbulence(a, Mathf.Min(100f, turb + 2f));
                }
                catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }
            }

            string title = UILocalization.Get("dim_evt_rift_title");
            string desc = UILocalization.Format("dim_evt_rift_desc",
                OwnerLabel(), Mathf.Round(pX), Mathf.Round(pY), lost);
            if (!opened) desc = UILocalization.Format("dim_evt_rift_fail_desc", OwnerLabel(), lost);
            DSNotificationManager.NotifyMajor(title, desc);
            DSEventManager.RecordEvent(DSEventType.Disaster, title, desc, OwnerLabel(), _ownerId, 0, null, true);
        }

        private static void ExecuteVoidInvasion(float pX, float pY)
        {
            Vector2 pos = new Vector2(pX, pY);
            int level = _realmLevel;
            int invaderCount = DimensionRealmRules.InvaderCountForLevel(level);

            var tiers = new List<int>(_inhabitants.Count);
            for (int i = 0; i < _inhabitants.Count; i++)
            {
                Actor a = FindActorById(_inhabitants[i].ActorId);
                if (a != null && a.isAlive()) tiers.Add(CultivationData.GetRealmTier(a));
            }

            int defense = DimensionRealmRules.DefensePower(tiers);
            int attack = DimensionRealmRules.InvasionStrength(level);
            DimensionInvasionOutcome outcome = DimensionRealmRules.ResolveInvasion(defense, attack);

            Actor owner = _ownerId != -1 ? FindActorById(_ownerId) : null;
            bool repelled = outcome == DimensionInvasionOutcome.Repelled;
            int spawned = DimensionSpectacle.SpawnInvaders(pos, invaderCount, owner, repelled);
            if (spawned <= 0) spawned = invaderCount;

            if (repelled)
            {
                int spoils = DimensionRealmRules.InvasionSpoils(level);
                _realmEnergy += spoils;

                var snapshot = new List<DimensionInhabitant>(_inhabitants);
                for (int i = 0; i < snapshot.Count; i++)
                {
                    Actor a = FindActorById(snapshot[i].ActorId);
                    if (a == null || !a.isAlive()) continue;
                    try
                    {
                        float energy = CultivationData.GetEnergy(a);
                        CultivationData.SetEnergy(a, energy * (1f + DimensionRealmRules.RepelledEnergyGainRate));
                        float turb = CultivationData.GetTurbulence(a);
                        CultivationData.SetTurbulence(a, Mathf.Max(0f, turb - DimensionRealmRules.RepelledTurbulenceRelief));
                    }
                    catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }
                }

                string title = UILocalization.Get("dim_evt_invasion_repelled_title");
                string desc = UILocalization.Format("dim_evt_invasion_repelled_desc",
                    OwnerLabel(), spawned, defense, attack, spoils);
                DSNotificationManager.NotifyMajor(title, desc);
                DSEventManager.RecordEvent(DSEventType.Disaster, title, desc, OwnerLabel(), _ownerId, 0, null, true);
            }
            else
            {
                int plundered = DimensionRealmRules.InvasionPlunder(_realmEnergy);
                _realmEnergy = Mathf.Max(0f, _realmEnergy - plundered);

                Actor victim = PickWeakestNonOwner();
                string victimName = victim != null ? Code.Realm.TitleSuffixManager.GetBaseName(victim) : "";

                var snapshot = new List<DimensionInhabitant>(_inhabitants);
                for (int i = 0; i < snapshot.Count; i++)
                {
                    Actor a = FindActorById(snapshot[i].ActorId);
                    if (a == null || !a.isAlive()) continue;
                    if (victim != null && a.getID() == victim.getID()) continue;
                    try
                    {
                        float energy = CultivationData.GetEnergy(a);
                        CultivationData.SetEnergy(a, Mathf.Max(0f, energy * (1f - DimensionRealmRules.InvasionBreachEnergyLossRate)));
                        float rate = IsOwner(a)
                            ? DimensionRealmRules.InvasionBreachOwnerHpLossRate
                            : DimensionRealmRules.InvasionBreachHpLossRate;
                        DealDamage(a, a.getHealth() * rate);
                    }
                    catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }
                }

                // 失守改人口：最弱的非主宰居民被拖入虚空
                if (victim != null && victim.isAlive())
                {
                    UnregisterInhabitant(victim, false);
                    DealDamage(victim, victim.getHealth() + 999f);
                }

                string title = UILocalization.Get("dim_evt_invasion_breached_title");
                int pct = Mathf.RoundToInt(DimensionRealmRules.InvasionBreachEnergyLossRate * 100f);
                string desc = string.IsNullOrEmpty(victimName)
                    ? UILocalization.Format("dim_evt_invasion_breached_solo_desc", OwnerLabel(), spawned, plundered, pct)
                    : UILocalization.Format("dim_evt_invasion_breached_desc", OwnerLabel(), spawned, plundered, victimName, pct);
                DSNotificationManager.NotifyMajor(title, desc);
                DSEventManager.RecordEvent(DSEventType.Disaster, title, desc, OwnerLabel(), _ownerId, 0, null, true);
            }
        }

        private static Actor PickWeakestNonOwner()
        {
            Actor weakest = null;
            int weakestTier = int.MaxValue;
            float weakestEnergy = float.MaxValue;
            for (int i = 0; i < _inhabitants.Count; i++)
            {
                DimensionInhabitant inh = _inhabitants[i];
                if (inh.ActorId == _ownerId) continue;
                Actor a = FindActorById(inh.ActorId);
                if (a == null || !a.isAlive()) continue;
                if (!CultivationData.IsInDimensionSpace(a)) continue;
                int tier = CultivationData.GetRealmTier(a);
                float energy = CultivationData.GetEnergy(a);
                if (tier < weakestTier || (tier == weakestTier && energy < weakestEnergy))
                {
                    weakest = a;
                    weakestTier = tier;
                    weakestEnergy = energy;
                }
            }
            return weakest;
        }

        private static void TriggerEnergySurge()
        {
            int year = GetCurrentYear();
            int gain = DimensionRealmRules.TideEnergyGain(_realmLevel);
            _realmEnergy += gain;
            _lastTideYear = year;

            var snapshot = new List<DimensionInhabitant>(_inhabitants);
            for (int i = 0; i < snapshot.Count; i++)
            {
                Actor a = FindActorById(snapshot[i].ActorId);
                if (a == null || !a.isAlive()) continue;
                try
                {
                    float turb = CultivationData.GetTurbulence(a);
                    CultivationData.SetTurbulence(a, Mathf.Max(0f, turb - DimensionRealmRules.TideTurbulenceRelief));
                }
                catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }
            }

            if (_realmEnergy >= GetAnnualUpkeep())
            {
                _energyStable = true;
                _unstableYears = 0;
            }

            Vector2 pos = PickSpectaclePoint();
            Actor owner = _ownerId != -1 ? FindActorById(_ownerId) : null;
            if (owner != null)
            {
                try { pos = owner.current_position; }
                catch (System.Exception __safeEx) { Code.Core.Safe.Report("DimensionRealm", __safeEx); }
            }
            DimensionSpectacle.PlayTide(pos);

            string title = UILocalization.Get("dim_evt_tide_title");
            string desc = UILocalization.Format("dim_evt_tide_desc", OwnerLabel(), gain, _realmLevel);
            DSNotificationManager.NotifyMajor(title, desc);
            DSEventManager.RecordEvent(DSEventType.Divine, title, desc, OwnerLabel(), _ownerId, 0, null, true);
        }

        // ===================== 不稳 / 稳定 / 充能等通知 =====================

        private static void NotifyUnstable(float pUpkeep)
        {
            string title = UILocalization.Get("dim_evt_unstable_title");
            string desc = UILocalization.Format("dim_evt_unstable_desc",
                _realmLevel, pUpkeep, _realmEnergy,
                Mathf.RoundToInt(DimensionRealmRules.UnstableEnergyLossRate * 100f),
                _inhabitants.Count);
            DSNotificationManager.NotifyMajor(title, desc);
            DSEventManager.RecordEvent(DSEventType.Warning, title, desc, OwnerLabel(), _ownerId, 0, null, true);
        }

        private static void NotifyUnstableGrave(int pExpelled, float pUpkeep)
        {
            string title = UILocalization.Get("dim_evt_unstable_grave_title");
            string desc = UILocalization.Format("dim_evt_unstable_grave_desc",
                pExpelled, Mathf.RoundToInt(DimensionRealmRules.UnstableOwnerHpLossRate * 100f), pUpkeep);
            DSNotificationManager.NotifyMajor(title, desc);
            DSEventManager.RecordEvent(DSEventType.Warning, title, desc, OwnerLabel(), _ownerId, 0, null, true);
        }

        private static void NotifyStabilized()
        {
            string title = UILocalization.Get("dim_evt_stabilized_title");
            string desc = UILocalization.Format("dim_evt_stabilized_desc", _realmLevel, _realmEnergy, GetAnnualUpkeep());
            DSNotificationManager.NotifyMajor(title, desc);
            DSEventManager.RecordEvent(DSEventType.System, title, desc, OwnerLabel(), _ownerId, 0, null, true);
        }
    }
}