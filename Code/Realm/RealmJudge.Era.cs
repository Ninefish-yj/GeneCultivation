
using System;
using System.Collections.Generic;
using System.Linq;
using Code.Core;
using Code.Data;
using Code.Traits;
using Code.UI;
using UnityEngine;

namespace Code.Realm
{
    public static partial class RealmJudge
    {

        public static EraEffect GetEraEffect(int elementGroup) { return EraEffects.Get(elementGroup); }

        public static EraEffect GetCurrentEraEffect()
        {
            if (_currentDominator != null) return GetEraEffect(_currentDominator.ElementGroup);
            return GetEraEffect(-1);
        }

        private static int _currentEra = 1;
        private const int MAX_TRUEGOD_COUNT = 3;
        private const int MAX_ASCENDED_COUNT = 7;
        private const int MAX_APOSTLE_COUNT = 64;
        private const int MAX_DOMAIN_LORD_COUNT = 16;

        private const float TIER_CACHE_REBUILD_INTERVAL = 0.5f;

        private static EraDominator _currentDominator = null;
        private static readonly Dictionary<int, List<EraDominator>> _eraHistory =
            new Dictionary<int, List<EraDominator>>();

        // 境界名额挑战额度（EnsureTierSlot 使用）。
        private static int _yearlyChallengeCount = 0;
        private static int _lastChallengeYear = -1;

        // 纪元主宰挑战额度：与境界名额挑战相互独立，各自按自然年重置。
        private static int _eraChallengeCount = 0;
        private static int _eraChallengeYear = -1;

        public static int GetCurrentEra() { return _currentEra; }

        public static EraDominator GetCurrentDominator() { return _currentDominator; }

        public static string GetEraName(int era)
        {
            if (era == _currentEra && _currentDominator != null)
                return string.Format(UILocalization.Get("judge_era_name_format"), era, _currentDominator.Name);
            if (_eraHistory.TryGetValue(era, out var list) && list.Count > 0)
                return string.Format(UILocalization.Get("judge_era_name_format"), era, list[list.Count - 1].Name);
            return string.Format(UILocalization.Get("judge_era_chaos_format"), era);
        }

        /// <summary>该单位是否为现任纪元主宰（特质或主宰状态任一在身即视为在任）。</summary>
        public static bool IsDominator(Actor actor)
        {
            if (actor == null) return false;
            try
            {
                if (actor.hasTrait(TraitManager.ERA_DOMINATOR_TRAIT)) return true;
                return DSStatusManager.HasStatus(actor, DSStatusManager.STATUS_ERA_DOMINATOR);
            }
            catch (Exception dsEx) { Code.Core.Safe.Report("RealmJudge", dsEx); return false; }
        }

        private static void ExileChallenger(Actor actor)
        {
            try
            {
                try
                {
                    DSReflectionHelper.SafeAddStatusEffect(actor, "ds_era_weakened", 1200f, true);
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 挑战主宰失败，进入虚弱期（20年）");
                }
                catch (System.Exception dsEx) { Code.Core.Safe.Report("RealmJudge", dsEx); }

                // 个人级提示：不走全局 NotifyMajor；由单位面板状态行与「境界」悬浮提示展示（ds_era_weakened 状态）。
                DSDebug.Verbose($"[GeneCultivation] {UILocalization.Get("judge_challenge_failed_title")}：{string.Format(UILocalization.Get("judge_challenge_failed_desc"), Code.Realm.TitleSuffixManager.GetBaseName(actor), _currentDominator != null ? _currentDominator.Name : "")}");
            }
            catch (Exception e)
            { Code.Core.Safe.Report("RealmJudge", e); }
        }

        private static void SetDominator(Actor actor, float energy, int elements)
        {
            if (_currentDominator != null)
            {
                try
                {
                    long oldActorId = long.Parse(_currentDominator.ActorId);
                    Actor oldActor = FindActorById(oldActorId);
                    if (oldActor != null && oldActor.isAlive())
                    {
                        Code.Core.DSStatusManager.RemoveEraDominatorBuff(oldActor);
                        try
                        {
                            oldActor.removeTrait(TraitManager.ERA_DOMINATOR_TRAIT);
                        }
                        catch (System.Exception dsEx) { Code.Core.Safe.Report("RealmJudge", dsEx); }
                    }
                }
                catch (System.Exception dsEx) { Code.Core.Safe.Report("RealmJudge", dsEx); }
            }

            int dominatorGroup = 0;
            try {
                var unlocked = CultivationData.GetUnlockedElements(actor);
                if (unlocked != null && unlocked.Count > 0) {
                    int[] groupCount = new int[8];
                    foreach (string eid in unlocked) {
                        var elem = ElementDef.GetById(eid);
                        if (elem != null) groupCount[elem.Group]++;
                    }
                    int maxCount = 0;
                    for (int i = 0; i < 8; i++) {
                        if (groupCount[i] > maxCount) { maxCount = groupCount[i]; dominatorGroup = i; }
                    }
                }
            } catch (System.Exception dsEx) { Code.Core.Safe.Report("RealmJudge", dsEx); }

            _currentDominator = new EraDominator
            {
                Name = actor.getName(),
                ActorId = ActorDataAccessor.GetData(actor).id.ToString(),
                Energy = energy,
                ElementCount = elements,
                AscendTime = (long)Code.Core.DSReflectionHelper.GetWorldTime(),
                ElementGroup = dominatorGroup
            };
            if (!_eraHistory.ContainsKey(_currentEra))
                _eraHistory[_currentEra] = new List<EraDominator>();
            _eraHistory[_currentEra].Add(_currentDominator);
            Code.Core.DSStatusManager.AddEraDominatorBuff(actor);

            try
            {
                actor.addTrait(TraitManager.ERA_DOMINATOR_TRAIT);
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 获得纪元主宰专属特质");
            }
            catch (Exception e)
            { Code.Core.Safe.Report("RealmJudge", e); }
        }

        public static void HandleTrueGodCoronation(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;
            try
            {
                RealmMechanics.OnTrueGodAscended(actor);
            }
            catch (Exception e)
            { Code.Core.Safe.Report("RealmJudge", e); }
        }

        public static void HandleOvergodBirth(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;
            try
            {
                Code.Realm.EraBridge.OnTranscendenceBreakthrough(13);

                try
                {
                    DSNotificationManager.NotifyMajor(UILocalization.Get("judge_true_god_ultimate"),
                        UILocalization.Format("judge_true_god_ultimate_desc", Code.Realm.TitleSuffixManager.GetBaseName(actor)));
                }
                catch (Exception noticeEx) { Code.Core.Safe.Report("RealmJudge", noticeEx); }

                try
                {
                    DSEventManager.RecordEvent(
                        DSEventType.Divine,
                        UILocalization.Get("judge_true_god_birth_title"),
                        UILocalization.Format("judge_true_god_birth_desc", Code.Realm.TitleSuffixManager.GetBaseName(actor)),
                        Code.Realm.TitleSuffixManager.GetBaseName(actor),
                        ActorDataAccessor.GetData(actor).id, 13, actor);
                }
                catch (Exception recEx) { Code.Core.Safe.Report("RealmJudge", recEx); }

                EvaluateDominatorSeat(actor);
            }
            catch (Exception e)
            { Code.Core.Safe.Report("RealmJudge", e); }
        }

        /// <summary>
        /// 年度兜底：当前无主宰时，在在世 13 阶中选出最强者就任（首任/陨落补位）。
        /// 由年度结算在主宰存活检查之后调用。
        /// </summary>
        internal static void EnsureInauguralDominator()
        {
            if (_currentDominator != null) return;
            try
            {
                var candidates = CollectAliveOvergods();
                var winner = EraDominatorCore.PickInaugural(candidates);
                if (winner == null) return;
                InstallDominator(winner, firstSeat: true);
            }
            catch (Exception e)
            { Code.Core.Safe.Report("RealmJudge", e); }
        }

        /// <summary>
        /// 新 13 阶降世后的主宰裁决：无主宰则最强者就任；有现任则比战力，
        /// 更强者夺权，较弱者进入虚弱期；年度额度用完则挡下挑战者（不虚弱）。
        /// </summary>
        private static void EvaluateDominatorSeat(Actor challenger)
        {
            if (challenger == null || !challenger.isAlive()) return;
            try
            {
                var candidates = CollectAliveOvergods();
                if (candidates.Count == 0) return;

                var incumbent = BuildSnapshot(_currentDominator);
                if (incumbent != null && incumbent.ActorId == ActorDataAccessor.GetData(challenger).id.ToString())
                {
                    // 现任主宰本人的重生/重算事件，不触发自我挑战。
                    return;
                }

                if (incumbent == null)
                {
                    var winner = EraDominatorCore.PickInaugural(candidates);
                    if (winner == null) return;
                    InstallDominator(winner, firstSeat: true);
                    return;
                }

                ResetEraChallengeQuotaIfNewYear();
                var challengerSnapshot = BuildSnapshot(challenger);
                var action = EraDominatorCore.DecideContest(
                    incumbent, challengerSnapshot, _eraChallengeCount, EraDominatorCore.MaxChallengesPerYear);

                switch (action)
                {
                    case EraDominatorAction.Usurp:
                        _eraChallengeCount++;
                        UsurpDominator(incumbent, challengerSnapshot, challenger);
                        break;
                    case EraDominatorAction.Repel:
                        _eraChallengeCount++;
                        ExileChallenger(challenger);
                        break;
                    case EraDominatorAction.BlockedQuota:
                        DSDebug.Verbose($"[GeneCultivation] {challenger.getName()} 本年度主宰挑战次数已用完，未能挑战现任主宰");
                        break;
                    default:
                        break;
                }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("RealmJudge", e); }
        }

        private static void UsurpDominator(EraDominatorSnapshot incumbent, EraDominatorSnapshot challenger, Actor challengerActor)
        {
            string oldName = incumbent.Name;
            SetDominator(challengerActor, challenger.Power, CultivationData.GetRealmTier(challengerActor));

            try
            {
                string challengerName = Code.Realm.TitleSuffixManager.GetBaseName(challengerActor);
                string desc = string.Format(UILocalization.Get("judge_challenge_defeated_old"), oldName)
                    + UILocalization.Format("event_era_start_desc", challengerName, _currentEra);
                DSNotificationManager.NotifyMajor(UILocalization.Get("era_change_title"), desc);
                DSEventManager.RecordEvent(
                    DSEventType.Divine,
                    UILocalization.Get("era_change_title"),
                    desc,
                    challengerName,
                    ActorDataAccessor.GetData(challengerActor).id, 13, challengerActor);
            }
            catch (Exception e)
            { Code.Core.Safe.Report("RealmJudge", e); }
        }

        private static void InstallDominator(EraDominatorSnapshot winner, bool firstSeat)
        {
            Actor actor = FindActorById(long.Parse(winner.ActorId));
            if (actor == null || !actor.isAlive()) return;

            SetDominator(actor, winner.Power, CultivationData.GetRealmTier(actor));

            try
            {
                string actorName = Code.Realm.TitleSuffixManager.GetBaseName(actor);
                string desc = string.Format(UILocalization.Get("event_era_start_desc"), actorName, _currentEra);
                DSNotificationManager.NotifyMajor(UILocalization.Get("event_era_start_title"), desc);
                DSEventManager.RecordEvent(
                    DSEventType.Divine,
                    UILocalization.Get("event_era_start_title"),
                    desc,
                    actorName,
                    ActorDataAccessor.GetData(actor).id, 13, actor);
                DSDebug.Verbose($"[GeneCultivation] {actorName} 成为第{_currentEra}纪元主宰" + (firstSeat ? "（首任）" : ""));
            }
            catch (Exception e)
            { Code.Core.Safe.Report("RealmJudge", e); }
        }

        private static List<EraDominatorSnapshot> CollectAliveOvergods()
        {
            var list = new List<EraDominatorSnapshot>();
            if (World.world == null || World.world.units == null) return list;
            foreach (Actor actor in World.world.units)
            {
                if (actor == null || !actor.isAlive()) continue;
                if (CultivationData.GetRealmTier(actor) < 13) continue;
                list.Add(new EraDominatorSnapshot
                {
                    ActorId = ActorDataAccessor.GetData(actor).id.ToString(),
                    Name = actor.getName(),
                    Power = CalculateCombatPower(actor)
                });
            }
            return list;
        }

        private static EraDominatorSnapshot BuildSnapshot(EraDominator record)
        {
            if (record == null) return null;
            if (!long.TryParse(record.ActorId, out var actorId)) return null;
            Actor actor = FindActorById(actorId);
            if (actor == null || !actor.isAlive()) return null;
            return new EraDominatorSnapshot
            {
                ActorId = record.ActorId,
                Name = record.Name,
                Power = CalculateCombatPower(actor)
            };
        }

        private static EraDominatorSnapshot BuildSnapshot(Actor actor)
        {
            if (actor == null) return null;
            return new EraDominatorSnapshot
            {
                ActorId = ActorDataAccessor.GetData(actor).id.ToString(),
                Name = actor.getName(),
                Power = CalculateCombatPower(actor)
            };
        }

        private static void ResetEraChallengeQuotaIfNewYear()
        {
            int year = (int)(World.world.getCurWorldTime() / 365.0);
            if (year != _eraChallengeYear)
            {
                _eraChallengeYear = year;
                _eraChallengeCount = 0;
            }
        }

        public static void OnDominatorDeath(string actorId)
        {
            try
            {
                long deadActorId = long.Parse(actorId);
                Actor deadActor = FindActorById(deadActorId);
                if (deadActor != null)
                {
                    Code.Core.DSStatusManager.RemoveEraDominatorBuff(deadActor);
                    try
                    {
                        deadActor.removeTrait(TraitManager.ERA_DOMINATOR_TRAIT);
                    }
                    catch (System.Exception dsEx) { Code.Core.Safe.Report("RealmJudge", dsEx); }
                }
            }
            catch (System.Exception dsEx) { Code.Core.Safe.Report("RealmJudge", dsEx); }

            if (_currentDominator == null || _currentDominator.ActorId != actorId) return;

            string deadName = _currentDominator.Name;
            _currentDominator = null;
            _currentEra++;
            DSDebug.Verbose($"[GeneCultivation] {deadName} 陨落，第{_currentEra - 1}纪元终结，第{_currentEra}纪元开启（混沌无主）");
        }

        public static List<EraDominator> GetEraHistory(int era)
        {
            return _eraHistory.TryGetValue(era, out var list) ? list : new List<EraDominator>();
        }

        public static void ResetEras()
        {
            try
            {
                if (_currentDominator != null && long.TryParse(_currentDominator.ActorId, out var actorId))
                {
                    Actor actor = FindActorById(actorId);
                    if (actor != null)
                    {
                        Code.Core.DSStatusManager.RemoveEraDominatorBuff(actor);
                        try
                        {
                            actor.removeTrait(TraitManager.ERA_DOMINATOR_TRAIT);
                        }
                        catch (System.Exception dsEx) { Code.Core.Safe.Report("RealmJudge", dsEx); }
                    }
                }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("RealmJudge", e); }

            _currentEra = 1;
            _currentDominator = null;
            _eraHistory.Clear();
            _yearlyChallengeCount = 0;
            _lastChallengeYear = -1;
            _eraChallengeCount = 0;
            _eraChallengeYear = -1;
        }


        private static bool _trueGodEraRegistered = false;

        public static void RegisterTranscendentEra()
        {
            if (_trueGodEraRegistered) return;
            try
            {
                WorldAgeAsset trueGodEra = new WorldAgeAsset();
                trueGodEra.id = "age_ds_transcendent";
                trueGodEra.path_icon = "otherAssets/iconAgeTrueGod";
                trueGodEra.path_background = "otherAssets/ageTrueGodBackground";
                trueGodEra.title_color = Toolbox.makeColor("#6B8EFF");
                trueGodEra.overlay_darkness = false;
                trueGodEra.era_effect_overlay_alpha = 0.3f;
                trueGodEra.cloud_interval = 5f;
                trueGodEra.bonus_biomes_growth = 1;
                trueGodEra.special_effect_interval = 8f;
                trueGodEra.clouds = Toolbox.splitStringIntoList("cloud_magic#1");
                AssetManager.era_library.add(trueGodEra);
                _trueGodEraRegistered = true;
                DSDebug.Verbose("[GeneCultivation] 超神纪元已注册到era_library（id=age_ds_transcendent，紫蓝冷色调）");
            }
            catch (Exception e)
            { Code.Core.Safe.Report("RealmJudge", e); }
        }

        public static void SwitchToTrueGodEra()
        {
            if (!RealmFeatures.HasTrueGodInWorld())
            {
                DSDebug.Verbose("[GeneCultivation] 世界上没有真神，超神纪元已锁定，无法切换");
                return;
            }

            try
            {
                var eraManager = Code.Core.DSReflectionHelper.GetEraManager();
                if (eraManager == null) return;
                var setAgeMethod = eraManager.GetType().GetMethod("setCurrentAge",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (setAgeMethod != null)
                {
                    var trueGodAge = AssetManager.era_library.get("age_ds_transcendent");
                    if (trueGodAge != null)
                    {
                        setAgeMethod.Invoke(eraManager, new object[] { trueGodAge, true });
                        DSDebug.Verbose("[GeneCultivation] 已切换到超神纪元");
                    }
                }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("RealmJudge", e); }
        }


    }
}
