using System;
using System.Collections.Generic;
using Code.Core;
using Code.Data;
using Code.UI;
using UnityEngine;

namespace Code.Dimension
{
    /// <summary>
    /// 每份次级空间的年度事件：不稳/恢复通知、能量潮汐、空间裂缝与虚空入侵（前兆 → 次年发生 → 后果），
    /// 以及世界级天幕异象。只有投影（12 阶）及以上且非无主遗迹的空间才会排期事件；
    /// 裂缝和入侵使用同一真实区域落点，潮汐奇观跟随主人或首位居民，雏形只有小范围微光（见 DimensionSpectacle.PlayStageOpen）。
    /// </summary>
    public static partial class DimensionRealmManager
    {
        // ===================== 空间事件排期 =====================

        private static void ProcessSpaceEvents(UnitDimensionSpace pSpace)
        {
            if (IsVisiting ? VisitingSpace != pSpace : !_liveWorlds.ContainsKey(pSpace))
                throw new InvalidOperationException("事件所属维度尚未载入");
            int year = GetCurrentYear();
            if (pSpace.PendingEventType != (int)DimensionPendingEvent.None && year >= pSpace.PendingEventYear)
            {
                DimensionPendingEvent evt = (DimensionPendingEvent)pSpace.PendingEventType;
                float x = pSpace.PendingEventX;
                float y = pSpace.PendingEventY;
                pSpace.PendingEventType = (int)DimensionPendingEvent.None;
                pSpace.PendingEventYear = 0;
                pSpace.LastEventYear = year;
                if (evt == DimensionPendingEvent.SpaceRift) ExecuteSpaceRift(pSpace, x, y);
                else if (evt == DimensionPendingEvent.VoidInvasion) ExecuteVoidInvasion(pSpace, x, y);
                return;
            }

            int dwellerCount = GetDwellers(pSpace).Count;
            if (dwellerCount <= 0) return;

            if (pSpace.PendingEventType == (int)DimensionPendingEvent.None
                && year - pSpace.LastEventYear >= DimensionRealmRules.SpectacleMinGapYears
                && UnityEngine.Random.value < DimensionRealmRules.SpectacleChancePerYear)
            {
                Vector2 pos = PickSpectaclePoint(pSpace);
                DimensionPendingEvent evt = UnityEngine.Random.value < 0.5f ? DimensionPendingEvent.SpaceRift : DimensionPendingEvent.VoidInvasion;
                pSpace.PendingEventType = (int)evt;
                pSpace.PendingEventYear = year + 1;
                pSpace.PendingEventX = pos.x;
                pSpace.PendingEventY = pos.y;
                TriggerOmen(pSpace, evt, pos);
                return;
            }

            if (year - pSpace.LastTideYear >= DimensionRealmRules.TideMinGapYears
                && UnityEngine.Random.value < DimensionRealmRules.TideChancePerYear)
            {
                TriggerTide(pSpace);
            }
        }

        /// <summary>事件落点取独立世界的本地 tile 坐标（域内事件只在域内真实地形执行）。</summary>
        private static Vector2 PickSpectaclePoint(UnitDimensionSpace pSpace)
        {
            if (pSpace == null || pSpace.Region == null || !pSpace.Region.IsValid)
                throw new InvalidOperationException("PickSpectaclePoint: 空间无真实区域 owner=" + (pSpace != null ? pSpace.OwnerId : -1));
            DimensionSpaceRegion r = pSpace.Region;
            int x = UnityEngine.Random.Range(r.X + 2, r.X + r.Width - 2);
            int y = UnityEngine.Random.Range(r.Y + 2, r.Y + r.Height - 2);
            if (DimensionRealMapRules.IsPassableAt(r, x, y)) return new Vector2(x, y);
            return new Vector2(r.AnchorX, r.AnchorY);
        }

        private static Vector2 GetOwnerWorldVisualPoint(UnitDimensionSpace pSpace)
        {
            try
            {
                Actor owner = GetOwnerActor(pSpace);
                if (owner != null && owner.current_position.x > -10000f && owner.current_position.y > -10000f)
                    return owner.current_position;
                List<Actor> residents = GetResidents(pSpace);
                if (residents.Count > 0 && residents[0].current_position.x > -10000f)
                    return residents[0].current_position;
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }
            return new Vector2(Math.Max(1, MapBox.width) * 0.5f, Math.Max(1, MapBox.height) * 0.5f);
        }

        private static void TriggerOmen(UnitDimensionSpace pSpace, DimensionPendingEvent pEvt, Vector2 pPos)
        {
            string ownerName = GetOwnerDisplayName(pSpace);
            string stageName = GetStageName(pSpace);
            bool rift = pEvt == DimensionPendingEvent.SpaceRift;
            Vector2 visual = pPos;
            if (IsVisiting)
            {
                if (rift) DimensionSpectacle.PlayRiftOmen(visual, pSpace.StageEnum);
                else DimensionSpectacle.PlayInvasionOmen(visual, pSpace.StageEnum);
            }

            NotifyRecord(DSEventType.Warning,
                rift ? "dim_evt_rift_omen_title" : "dim_evt_invasion_omen_title",
                rift ? "dim_evt_rift_omen_desc" : "dim_evt_invasion_omen_desc",
                ownerName, pSpace.OwnerId, ownerName, stageName);
        }

        // ===================== 空间裂缝 =====================

        private static void ExecuteSpaceRift(UnitDimensionSpace pSpace, float pX, float pY)
        {
            string ownerName = GetOwnerDisplayName(pSpace);
            string stageName = GetStageName(pSpace);
            var pos = new Vector2(pX, pY);
            int mapX = Mathf.RoundToInt(pX);
            int mapY = Mathf.RoundToInt(pY);
            bool opened;
            if (IsVisiting)
            {
                ApplyMapEventAndProcessDeaths(pSpace, DimensionPendingEvent.SpaceRift, mapX, mapY);
                opened = DimensionSpectacle.OpenRiftAt(pos, pSpace.Level);
            }
            else opened = _liveWorlds[pSpace].OpenLocalRift(mapX, mapY);

            int lost = DimensionRealmRules.RiftEnergyLoss(pSpace.Energy, pSpace.StageEnum);
            pSpace.Energy = Math.Max(0f, pSpace.Energy - lost);

            List<Actor> dwellers = GetDwellers(pSpace);
            for (int i = 0; i < dwellers.Count; i++)
            {
                try
                {
                    float turb = CultivationData.GetTurbulence(dwellers[i]);
                    CultivationData.SetTurbulence(dwellers[i], Math.Min(100f, turb + 2f));
                }
                catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }
            }

            if (opened)
            {
                NotifyRecord(DSEventType.Disaster, "dim_evt_rift_title", "dim_evt_rift_desc",
                    ownerName, pSpace.OwnerId, ownerName, stageName, Math.Round(pos.x), Math.Round(pos.y), lost);
            }
            else
            {
                NotifyRecord(DSEventType.Disaster, "dim_evt_rift_title", "dim_evt_rift_fail_desc",
                    ownerName, pSpace.OwnerId, ownerName, stageName, lost);
            }
        }

        // ===================== 虚空入侵 =====================

        private static void ExecuteVoidInvasion(UnitDimensionSpace pSpace, float pX, float pY)
        {
            string ownerName = GetOwnerDisplayName(pSpace);
            string stageName = GetStageName(pSpace);
            var pos = new Vector2(pX, pY);
            if (IsVisiting)
                ApplyMapEventAndProcessDeaths(pSpace, DimensionPendingEvent.VoidInvasion,
                    Mathf.RoundToInt(pX), Mathf.RoundToInt(pY));
            else _liveWorlds[pSpace].HitVisitors(Mathf.RoundToInt(pX), Mathf.RoundToInt(pY));

            List<Actor> dwellers = GetDwellers(pSpace);
            var tiers = new List<int>(dwellers.Count);
            for (int i = 0; i < dwellers.Count; i++) tiers.Add(CultivationData.GetRealmTier(dwellers[i]));

            int defense = DimensionRealmRules.DefensePower(tiers, pSpace.StageEnum);
            int attack = DimensionRealmRules.InvasionStrength(pSpace.Level);
            int invaderCount = DimensionRealmRules.InvaderCountForLevel(pSpace.Level);
            DimensionInvasionOutcome outcome = DimensionRealmRules.ResolveInvasion(defense, attack);
            bool repelled = outcome == DimensionInvasionOutcome.Repelled;

            Actor anchor = GetOwnerActor(pSpace);
            if (anchor == null && dwellers.Count > 0) anchor = dwellers[0];
            int spawned = IsVisiting ? DimensionSpectacle.SpawnInvaders(pos, invaderCount, anchor, repelled)
                : _liveWorlds[pSpace].Invade(Mathf.RoundToInt(pX), Mathf.RoundToInt(pY), invaderCount, repelled);

            if (repelled)
            {
                int spoils = DimensionRealmRules.InvasionSpoils(pSpace.Level);
                pSpace.Energy += spoils;
                for (int i = 0; i < dwellers.Count; i++)
                {
                    Actor a = dwellers[i];
                    if (a == null || !a.isAlive()) continue;
                    try
                    {
                        float e = CultivationData.GetEnergy(a);
                        CultivationData.SetEnergy(a, e * (1f + DimensionRealmRules.RepelledEnergyGainRate));
                        float turb = CultivationData.GetTurbulence(a);
                        CultivationData.SetTurbulence(a, Math.Max(0f, turb - DimensionRealmRules.RepelledTurbulenceRelief));
                    }
                    catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }
                }
                NotifyRecord(DSEventType.Disaster, "dim_evt_invasion_repelled_title", "dim_evt_invasion_repelled_desc",
                    ownerName, pSpace.OwnerId, ownerName, stageName, spawned, defense, attack, spoils);
            }
            else
            {
                int plundered = DimensionRealmRules.InvasionPlunder(pSpace.Energy, pSpace.StageEnum);
                pSpace.Energy = Math.Max(0f, pSpace.Energy - plundered);
                int energyLossPct = (int)Math.Round(DimensionRealmRules.InvasionBreachEnergyLossRate * 100f);

                Actor victim = PickWeakestNonOwner(pSpace);
                string victimName = victim != null ? Code.Realm.TitleSuffixManager.GetBaseName(victim) : "";
                long victimId = victim != null ? victim.getID() : -1;

                for (int i = 0; i < dwellers.Count; i++)
                {
                    Actor a = dwellers[i];
                    if (a == null || !a.isAlive()) continue;
                    if (a.getID() == victimId) continue;
                    if (!IsVisiting && !IsAwayIn(pSpace, a.getID())) continue;
                    try
                    {
                        float e = CultivationData.GetEnergy(a);
                        CultivationData.SetEnergy(a, e * (1f - DimensionRealmRules.InvasionBreachEnergyLossRate));
                        float rate = IsOwner(a)
                            ? DimensionRealmRules.InvasionBreachOwnerHpLossRate
                            : DimensionRealmRules.InvasionBreachHpLossRate;
                        DealDamage(a, a.getHealth() * rate);
                    }
                    catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }
                }

                if (victim != null && victim.isAlive())
                {
                    int lost = DimensionRealmRules.BreachCasualtyCount(CountNonOwnerResidents(pSpace));
                    if (lost > 0)
                    {
                        // 主世界居民名单在返回时按原编号清理，不能用旅行者的本地编号。
                        CultivationData.SetInDimensionSpace(victim, false);
                        DealDamage(victim, victim.getHealth() * 2f + 1f);
                    }
                }

                if (!string.IsNullOrEmpty(victimName))
                {
                    NotifyRecord(DSEventType.Disaster, "dim_evt_invasion_breached_title", "dim_evt_invasion_breached_desc",
                        ownerName, pSpace.OwnerId, ownerName, stageName, spawned, plundered, energyLossPct, victimName);
                }
                else
                {
                    NotifyRecord(DSEventType.Disaster, "dim_evt_invasion_breached_title", "dim_evt_invasion_breached_solo_desc",
                        ownerName, pSpace.OwnerId, ownerName, stageName, spawned, plundered, energyLossPct);
                }
            }
        }

        private static int CountNonOwnerResidents(UnitDimensionSpace pSpace)
        {
            return GetResidents(pSpace).Count;
        }

        private static Actor PickWeakestNonOwner(UnitDimensionSpace pSpace)
        {
            List<Actor> residents = GetResidents(pSpace);
            Actor best = null;
            int bestTier = int.MaxValue;
            float bestEnergy = float.MaxValue;
            long bestId = long.MaxValue;
            for (int i = 0; i < residents.Count; i++)
            {
                Actor a = residents[i];
                if (!IsVisiting && !IsAwayIn(pSpace, a.getID())) continue;
                int tier = CultivationData.GetRealmTier(a);
                float energy = CultivationData.GetEnergy(a);
                if (tier < bestTier
                    || (tier == bestTier && energy < bestEnergy)
                    || (tier == bestTier && Math.Abs(energy - bestEnergy) < 0.001f && a.getID() < bestId))
                {
                    best = a;
                    bestTier = tier;
                    bestEnergy = energy;
                    bestId = a.getID();
                }
            }
            return best;
        }

        // ===================== 能量潮汐 =====================

        private static void TriggerTide(UnitDimensionSpace pSpace)
        {
            int year = GetCurrentYear();
            int gain = DimensionRealmRules.TideEnergyGain(pSpace.Level);
            pSpace.Energy += gain;
            pSpace.LastTideYear = year;

            List<Actor> dwellers = GetDwellers(pSpace);
            for (int i = 0; i < dwellers.Count; i++)
            {
                try
                {
                    float turb = CultivationData.GetTurbulence(dwellers[i]);
                    if (turb > 0f)
                        CultivationData.SetTurbulence(dwellers[i], Math.Max(0f, turb - DimensionRealmRules.TideTurbulenceRelief));
                }
                catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }
            }
            if (pSpace.Energy >= GetSpaceUpkeep(pSpace))
            {
                pSpace.Stable = true;
                pSpace.UnstableYears = 0;
            }

            Vector2 pos = PickSpectaclePoint(pSpace);
            if (IsVisiting) DimensionSpectacle.PlayTide(GetOwnerWorldVisualPoint(pSpace));
            else _liveWorlds[pSpace].Bloom(Mathf.RoundToInt(pos.x), Mathf.RoundToInt(pos.y));

            string ownerName = GetOwnerDisplayName(pSpace);
            NotifyRecord(DSEventType.Divine, "dim_evt_tide_title", "dim_evt_tide_desc",
                ownerName, pSpace.OwnerId, ownerName, GetStageName(pSpace), gain, pSpace.Level);
        }

        // ===================== 不稳 / 恢复 / 天幕通知 =====================

        private static void NotifyUnstable(UnitDimensionSpace pSpace, float pUpkeep, int pDwellerCount)
        {
            string ownerName = GetOwnerDisplayName(pSpace);
            NotifyRecord(DSEventType.Warning, "dim_evt_unstable_title", "dim_evt_unstable_desc",
                ownerName, pSpace.OwnerId, ownerName, GetStageName(pSpace), pSpace.Level,
                pUpkeep, pSpace.Energy, (int)Math.Round(DimensionRealmRules.UnstableEnergyLossRate * 100f), pDwellerCount);
        }

        private static void NotifyUnstableGrave(UnitDimensionSpace pSpace, int pExpelled, float pUpkeep)
        {
            string ownerName = GetOwnerDisplayName(pSpace);
            NotifyRecord(DSEventType.Warning, "dim_evt_unstable_grave_title", "dim_evt_unstable_grave_desc",
                ownerName, pSpace.OwnerId, ownerName, GetStageName(pSpace), pExpelled,
                (int)Math.Round(DimensionRealmRules.UnstableOwnerHpLossRate * 100f), pUpkeep);
        }

        private static void NotifyStabilized(UnitDimensionSpace pSpace)
        {
            string ownerName = GetOwnerDisplayName(pSpace);
            NotifyRecord(DSEventType.System, "dim_evt_stabilized_title", "dim_evt_stabilized_desc",
                ownerName, pSpace.OwnerId, ownerName, GetStageName(pSpace), pSpace.Level, pSpace.Energy, GetSpaceUpkeep(pSpace));
        }

        private static void NotifyVeilThin(float pIntegrity)
        {
            NotifyRecord(DSEventType.Warning, "dim_evt_veil_thin_title", "dim_evt_veil_thin_desc",
                "天幕", 0, pIntegrity);
            try
            {
                var center = new Vector2(MapBox.width * 0.5f, MapBox.height * 0.5f);
                DimensionSpectacle.PlayVeilThin(center);
            }
            catch (Exception e) { Code.Core.Safe.Report("DimensionRealm", e); }
        }

        private static void NotifyVeilRestored(float pIntegrity)
        {
            NotifyRecord(DSEventType.System, "dim_evt_veil_restored_title", "dim_evt_veil_restored_desc",
                "天幕", 0, pIntegrity);
        }
    }
}
