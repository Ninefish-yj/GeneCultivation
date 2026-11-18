// ============================================================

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

        // ============================================================
        // 纪元效果（v0.47.20：数据表与缓存迁到 EraEffects，此处保留公开签名作为门面）
        // ============================================================
        public static EraEffect GetEraEffect(int elementGroup) { return EraEffects.Get(elementGroup); }

        /// <summary>获取当前纪元效果</summary>
        public static EraEffect GetCurrentEraEffect()
        {
            if (_currentDominator != null) return GetEraEffect(_currentDominator.ElementGroup);
            return GetEraEffect(-1);
        }

        private static int _currentEra = 1;
        private const int MAX_TRUEGOD_COUNT = 3; // 13阶超神级：一个世界最多3个
        private const int MAX_ASCENDED_COUNT = 7; // 12阶真神级：一个世界最多7个
        private const int MAX_APOSTLE_COUNT = 64; // 10阶使徒级：一个世界最多64个
        private const int MAX_DOMAIN_LORD_COUNT = 16; // 11阶登神级：一个世界最多16个
        
        // 境界计数缓存：key=境界，value=存活数量
        // 突破/死亡时更新，避免每次都遍历所有单位
        private const float TIER_CACHE_REBUILD_INTERVAL = 0.5f;            // v0.39.47 重建最小间隔（防 O(n²)）
        
        private static EraDominator _currentDominator = null;
        // 纪元历史：key=纪元数，value=该纪元所有主宰列表（按时间顺序）
        private static readonly Dictionary<int, List<EraDominator>> _eraHistory =
            new Dictionary<int, List<EraDominator>>();

        /// <summary>获取当前纪元数（从1开始）</summary>
        public static int GetCurrentEra() { return _currentEra; }

        /// <summary>获取当前纪元主宰（null表示无主宰）</summary>
        public static EraDominator GetCurrentDominator() { return _currentDominator; }

        /// <summary>获取当前世界的真神数量（用缓存）</summary>

                        /// <summary>获取纪元名称（动态：第N纪元·当前主宰名；无主宰则第N纪元·混沌）</summary>
        public static string GetEraName(int era)
        {
            if (era == _currentEra && _currentDominator != null)
                return string.Format(UILocalization.Get("judge_era_name_format"), era, _currentDominator.Name);
            // 历史纪元：取该纪元最后一个主宰
            if (_eraHistory.TryGetValue(era, out var list) && list.Count > 0)
                return string.Format(UILocalization.Get("judge_era_name_format"), era, list[list.Count - 1].Name);
            return string.Format(UILocalization.Get("judge_era_chaos_format"), era);
        }

        /// <summary>挑战失败进入虚弱期：全属性降低50%，能量恢复降低，持续20年，期间无法再次挑战主宰</summary>
        private static void ExileChallenger(Actor actor)
        {
            try
            {
                // 添加虚弱期状态效果（持续20年，期间无法再次挑战主宰）
                try
                {
                    DSReflectionHelper.SafeAddStatusEffect(actor, "ds_era_weakened", 1200f, true);
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 挑战主宰失败，进入虚弱期（20年）");
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ExileChallenger 异常: " + dsEx.Message); }

                // 通知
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

        /// <summary>设置当前主宰并记录到历史</summary>
        private static void SetDominator(Actor actor, float energy, int elements)
        {            // 移除旧主宰的加成状态和专属特质（如果有）
            if (_currentDominator != null)
            {
                try
                {
                    long oldActorId = long.Parse(_currentDominator.ActorId);
                    Actor oldActor = FindActorById(oldActorId);
                    if (oldActor != null && oldActor.isAlive())
                    {
                        Code.Core.DSStatusManager.RemoveEraDominatorBuff(oldActor);
                        // 移除旧主宰的专属特质
                        try
                        {
                            oldActor.removeTrait("ds_era_dominator_trait");
                        }
                        catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetDominator 异常: " + dsEx.Message); }
                    }
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SetDominator 异常: " + dsEx.Message); }
            }

            // 获取主宰的主要基因染色体（从已解锁基因中选择出现最多的染色体）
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
            // 记录到当前纪元历史
            if (!_eraHistory.ContainsKey(_currentEra))
                _eraHistory[_currentEra] = new List<EraDominator>();
            _eraHistory[_currentEra].Add(_currentDominator);
            // 给新主宰添加纪元主宰加成状态
            Code.Core.DSStatusManager.AddEraDominatorBuff(actor);

            // 给新主宰添加纪元主宰专属唯一特质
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

                /// <summary>统一处理超神诞生（所有突破到13阶的入口都调这个）</summary>
        /// <summary>v0.47.77：12阶真神加冕——神名/氏族/神眷/宗教（不含纪元切换）</summary>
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

        /// <summary>v0.47.77：13阶超神诞生——超神纪元切换 + 超神通知/纪事</summary>
        public static void HandleOvergodBirth(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;
            try
            {
                // 对接原版时代系统：突破超神级时自动切换到超神纪元
                Code.Realm.EraBridge.OnTranscendenceBreakthrough(13);

                // 突破通知（通知与纪事各自 try——一条文案出错不该吃掉纪事记录）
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

        /// <summary>主宰陨落：纪元更迭（纪元数+1，进入新纪元等待新主宰）</summary>
        public static void OnDominatorDeath(string actorId)
        {            // 移除陨落主宰的加成状态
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

        /// <summary>获取某纪元的主宰历史列表</summary>
        public static List<EraDominator> GetEraHistory(int era)
        {
            return _eraHistory.TryGetValue(era, out var list) ? list : new List<EraDominator>();
        }

        /// <summary>重置纪元（新世界/读档时调用）</summary>
        public static void ResetEras()
        {
            _currentEra = 1;
            _currentDominator = null;
            _eraHistory.Clear();
        }

        // ============================================================
        //  超神纪元注册
        //  创建WorldAgeAsset  设置属性  添加到AssetManager.era_library
        //  真神降世/主宰变更时切换到此纪元
        // ============================================================

        private static bool _trueGodEraRegistered = false;

        // 年度挑战次数限制：每年最多触发N次挑战上位，避免一年死一堆人
        private static int _yearlyChallengeCount = 0;
        private static int _lastChallengeYear = -1;
        private const int MaxChallengesPerYear = 3; // 每年最多3次挑战上位

        /// <summary>注册超神纪元到游戏原生era_library</summary>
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
                // 注意：WorldAgeAsset.rate 原版 0.51.4 无任何消费处（死字段），不设置。
                // "修炼速度提升"类效果不做承诺——超神纪元实际效果 = 登神单位协调效应（基因属性翻倍）+ 植被生长加成 + 神圣粒子特效。
                trueGodEra.overlay_darkness = false;
                trueGodEra.era_effect_overlay_alpha = 0.3f;
                trueGodEra.cloud_interval = 5f; // 云生成间隔从1.5秒改为5秒，减少乌云密度
                trueGodEra.bonus_biomes_growth = 1;
                trueGodEra.special_effect_interval = 8f; // 粒子特效间隔8秒
                trueGodEra.clouds = Toolbox.splitStringIntoList("cloud_magic#1"); // 魔法云从3个减为1个，去掉闪电云
                // 添加超神纪元粒子特效（神圣光芒+附魔闪光）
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

        /// <summary>超神纪元粒子特效：随机在地图上生成程序化神圣星光粒子
        /// v0.21.46 全程序化：替代原版 fx_enchanted_sparkle / fx_cast_top_blue / fx_building_sparkle</summary>
        private static void TrySpawnDivineParticles()
        {
            try
            {
                if (!MapBox.isRenderGameplay()) return;
                // 30%概率生成粒子特效
                if (UnityEngine.Random.value >= 0.3f) return;

                // 在地图随机位置生成
                int x = UnityEngine.Random.Range(0, Mathf.Max(1, MapBox.width - 1));
                int y = UnityEngine.Random.Range(0, Mathf.Max(1, MapBox.height - 1));
                Vector2 pos = new Vector2(x + 0.5f, y + 0.5f);

                // 随机神圣星光形态：星 / 光 / 符印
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
                    // 神圣金白 / 天蓝 / 暖金 三色随机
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

        /// <summary>切换到超神纪元（真神降世/主宰变更时调用）</summary>
        public static void SwitchToTrueGodEra()
        {            // 没有真神则锁住超神纪元，不能切换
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

        // ============================================================
        //  原版纪元系统接入
        //  原版API：era_manager.prepare() + era_manager.getCurrentAge().id
        // ============================================================

    }
}
