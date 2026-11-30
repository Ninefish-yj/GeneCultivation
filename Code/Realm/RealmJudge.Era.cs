
using System;
using System.Collections.Generic;
using System.Linq;
using Code.Core;
using Code.Data;
using Code.Traits;
using Code.UI;
using Code.Combat.Fx;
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

        private static void ExileChallenger(Actor actor)
        {
            try
            {
                try
                {
                    DSReflectionHelper.SafeAddStatusEffect(actor, "ds_era_weakened", 1200f, true);
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 挑战主宰失败，进入虚弱期（20年）");
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ExileChallenger 异常: " + dsEx.Message); }

                try
                {
                    Code.Core.DSNotificationManager.NotifyMajor(UILocalization.Get("judge_challenge_failed_title"),
                        string.Format(UILocalization.Get("judge_challenge_failed_desc"), Code.Realm.TitleSuffixManager.GetBaseName(actor), _currentDominator.Name));
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ExileChallenger 异常: " + dsEx.Message); }
            }
            catch (Exception e)
            {
                DSDebug.Warning($"虚弱期处理失败: {e.Message}");
            }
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
                            oldActor.removeTrait("ds_era_dominator_trait");
                        }
                        catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetDominator 异常: " + dsEx.Message); }
                    }
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetDominator 异常: " + dsEx.Message); }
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
            } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetDominator 异常: " + dsEx.Message); }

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
                actor.addTrait("ds_era_dominator_trait");
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 获得纪元主宰专属特质");
            }
            catch (Exception e)
            {
                DSDebug.Warning($"添加纪元主宰特质失败: {e.Message}");
            }
        }

        public static void HandleTrueGodCoronation(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;
            try
            {
                RealmMechanics.OnTrueGodAscended(actor);
            }
            catch (Exception e)
            {
                DSDebug.Warning($"真神加冕处理失败: {e.Message}");
            }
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
                catch (Exception noticeEx) { DSDebug.Warning("[超神诞生] 通知失败: " + noticeEx.Message); }

                try
                {
                    DSEventManager.RecordEvent(
                        DSEventType.Divine,
                        UILocalization.Get("judge_true_god_birth_title"),
                        UILocalization.Format("judge_true_god_birth_desc", Code.Realm.TitleSuffixManager.GetBaseName(actor)),
                        Code.Realm.TitleSuffixManager.GetBaseName(actor),
                        ActorDataAccessor.GetData(actor).id, 13, actor);
                }
                catch (Exception recEx) { DSDebug.Warning("[超神诞生] 纪事记录失败: " + recEx.Message); }
            }
            catch (Exception e)
            {
                DSDebug.Warning($"超神诞生处理失败: {e.Message}");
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
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] OnDominatorDeath 异常: " + dsEx.Message); }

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
            _currentEra = 1;
            _currentDominator = null;
            _eraHistory.Clear();
        }


        private static bool _trueGodEraRegistered = false;

        private static int _yearlyChallengeCount = 0;
        private static int _lastChallengeYear = -1;
        private const int MaxChallengesPerYear = 3;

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
                trueGodEra.special_effect_action = (WorldAgeAction)Delegate.Combine(
                    trueGodEra.special_effect_action,
                    new WorldAgeAction(TrySpawnDivineParticles));
                AssetManager.era_library.add(trueGodEra);
                _trueGodEraRegistered = true;
                DSDebug.Verbose("[GeneCultivation] 超神纪元已注册到era_library（id=age_ds_transcendent，紫蓝冷色调，神圣粒子特效）");
            }
            catch (Exception e)
            {
                DSDebug.Warning("[GeneCultivation] 超神纪元注册失败: " + e.Message);
            }
        }

        private static void TrySpawnDivineParticles()
        {
            try
            {
                if (!MapBox.isRenderGameplay()) return;
                if (UnityEngine.Random.value >= 0.3f) return;

                int x = UnityEngine.Random.Range(0, Mathf.Max(1, MapBox.width - 1));
                int y = UnityEngine.Random.Range(0, Mathf.Max(1, MapBox.height - 1));
                Vector2 pos = new Vector2(x + 0.5f, y + 0.5f);

                GlyphShape[] glyphs = { GlyphShape.Star, GlyphShape.HolyRay, GlyphShape.Sigil };
                GlyphShape glyph = glyphs[UnityEngine.Random.Range(0, glyphs.Length)];
                int seed = x * 131 + y * 17 + (int)glyph * 7;
                var frames = Code.Combat.Fx.CombatFxArt.MakePrototypeFrames(seed, glyph, null, 3);
                if (frames == null || frames.Length == 0) return;

                float fw = frames[0].rect.width; if (fw <= 0f) fw = 64f;
                float life = UnityEngine.Random.Range(0.8f, 1.8f);
                var p = Code.Combat.Fx.CombatFxCore.Spawn(frames, pos, 1f / fw, life,
                    Code.Combat.Fx.FxLayer.Over, 4);
                if (p != null)
                {
                    float sz = UnityEngine.Random.Range(0.15f, 0.35f);
                    p.Sized(sz, sz);
                    p.Spin = UnityEngine.Random.Range(-60f, 60f);
                    Color c = UnityEngine.Random.value < 0.5f
                        ? new Color(1f, 0.9f, 0.5f, 0.85f)
                        : new Color(0.6f, 0.8f, 1f, 0.8f);
                    p.Color(c, new Color(c.r, c.g, c.b, 0f));
                    p.Fps = 8f;
                }
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[GeneCultivation] 超神纪元粒子特效生成失败: " + e.Message);
            }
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
            {
                DSDebug.Verbose("[GeneCultivation] 切换超神纪元失败（不影响动态纪元显示）: " + e.Message);
            }
        }


    }
}
