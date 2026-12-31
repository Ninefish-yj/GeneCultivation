
using UnityEngine;

namespace Code.Core
{
    public static class GeneCultivationConfig
    {
        public static bool EnableTitleSuffix = true;
        // 旧舞台演出门控：读取方已随演出清理下线，无面板条目/回调，字段仅存档兼容保留。
        public static bool EnableStageFx = true;

        public static bool AutoFavoriteTier8 = false;
        public static bool AutoFavoriteTier9 = false;
        public static bool AutoFavoriteTier10 = true;
        public static bool AutoFavoriteTier11 = true;
        public static bool AutoFavoriteTier12 = true;
        public static bool AutoFavoriteTier13 = true;

        public static bool EnableAutoCultivation = true;
        public static bool EnableAutoAwakening = true;
        public static bool EnableAutoBreakthrough = true;
        public static bool EnableAnimalAwakening = true;

        public static bool EnableDisasterSystem = true;
        public static bool EnableVoidRifts = true;
        public static bool EnableRealmEvents = true;

        public static bool EnableGlobalHealthSuppression = true;

        public static bool EnableRealmSuppression = true;

        public static bool EnableEnergyAbsorb = true;

        public static bool EnableGlobalNotifications = true;

        public static bool EnableMonolithEffect = true;

        /// <summary>界面字体倍率上限：配置滑块、各钳制点（回调 / UIScale.Factor / 读档 / 皮肤池等）统一引用。
        /// 超过可用性上限的档位布局体系撑不住，配置层直接不给，而不是让玩家拖到必然重叠的倍率。</summary>
        public const float MaxFontScale = 3f;

        public static float UiFontScale = 1f;

        public static bool EnableSectSystem = true;

        public static bool EnableDeathImmediateCleanup = true;
        // 旧特效分级降级门控：读取方已下线，面板条目/文案与回调已移除，字段仅存档兼容保留。
        public static bool EnableFxTiering = true;
        public static bool EnablePerfProbe = false;

        public static bool EnableAbilityEnergyBar = true;

        public static System.Action OnAbilityEnergyBarSettingChanged;

        /// <summary>技巧栏：选中已入修行的单位时底部出现招式槽（1~9 释放，R 开技能库）。</summary>
        public static bool EnableTechniqueBar = true;

        /// <summary>演武：左上角的演示按钮与 F8；关掉后按钮不显示、F8 不响应，正常施放不受影响。</summary>
        public static bool EnableTechniqueDemo = true;


        public static float CultivationRateMultiplier = 3.0f;
        public static float DifficultyScale = 1.0f;
        public static float MortalAwakenChance = 0.01f;

        public static int MaxBreakthroughTier = 0;

        public static float MaxAwakenedRatio = 0.10f;

        public static float FaithPerFalseBeliever = 0.1f;
        public static float FaithPerLayBeliever = 0.3f;
        public static float FaithPerTrueBeliever = 1.0f;
        public static float FaithPerDevoutBeliever = 3.0f;
        public static float FaithPerZealotBeliever = 8.0f;
        public static float FaithPerSaintBeliever = 20.0f;
        public static float PietyGrowthMultiplier = 1.0f;
        public static float MartyrFaithMultiplier = 10f;
        public static float GodhoodFaithThreshold = 200f;

        public static bool EnableApostasy = true;
        public static float ApostasyFaithPenaltyRatio = 0.5f;
        public static float ApostasyPietySpread = 15f;
        public static float DivineFlawYears = 10f;

        public static float LavaCoolYears = 2f;

        public static float MagicCircleStrength = 1f;

        public static bool EnableRichFx = true;

        // 以下为已下线普通/突破演出的旧门控：演出读取方已整链删除，全仓无读取方与回调；
        // 面板条目与九语言文案已下线，字段仅为存档/配置兼容保留，读写不再影响任何行为。
        public static bool EnableScreenShake = true;
        public static bool EnableScreenFlash = false;
        public static bool EnableCelestialAura = true;
        public static bool EnableCosmicDomain = true;
        public static bool EnableDharmaFigure = true;

        /// <summary>旧突破镜头开关：镜头推近实现（BreakthroughCameraFx）已随突破演出整链下线，
        /// 本字段与回调仅为存档/配置兼容保留，读写不再影响任何行为。</summary>
        public static bool EnableBreakthroughCamera = true;

        /// <summary>高光聚焦演出总开关：主体聚光、背景压暗暗角、慢放/定格、镜头推近统一门控。
        /// 旧 EnableBreakthroughCamera 仅作存档兼容保留，镜头推近已并入本开关。</summary>
        public static bool EnableFocusCinema = true;

        public static bool EnableConscription = true;

        public const int ConscriptionTier = 11;

        public static bool EnableHighTierAggro = true;

        public const int HighTierAggroTier = 11;

        public const float HighTierAggroRange = 12f;

        public static bool EnableFriendlyFire = false;

        public static void EnableRichFxCallBack(bool newValue) { EnableRichFx = newValue; }

        public static void EnableFocusCinemaCallBack(bool newValue)
        {
            EnableFocusCinema = newValue;
            Code.Core.Safe.Run("DSConfig", () => { DSDebug.Verbose("[GeneCultivation] 高光聚焦演出: " + (newValue ? "开" : "关")); });}

        public static void EnableConscriptionCallBack(bool newValue)
        {
            EnableConscription = newValue;
            Code.Core.Safe.Run("DSConfig", () => { DSDebug.Verbose("[GeneCultivation] 强制入伍: " + (newValue ? "开" : "关")); });}

        public static void EnableHighTierAggroCallBack(bool newValue)
        {
            EnableHighTierAggro = newValue;
            Code.Core.Safe.Run("DSConfig", () => { DSDebug.Verbose("[GeneCultivation] 高阶强制仇恨: " + (newValue ? "开" : "关")); });}

        public static bool EnableZergAwakening = true;

        public static bool AutoSanctuaryOnOvergod = true;

        public static float TurbulenceDecayRate = 5.0f;

        public static bool EnableVerboseLog = false;

        public static bool ShowPerfPanel = false;

        public static bool EnableGeneEditorDebug = false;

        /// <summary>严格异常日志：开启后 Safe.Report 会把 tag+消息+首帧堆栈写入 GeneCultivation/breadcrumb.txt（即时落盘）。默认关。</summary>
        public static bool StrictExceptionLog = false;

        // ===== v1.5.14 配置项精简：组合档位 / 阈值 / 调试总开关 =====

        /// <summary>世界节奏/玩法档位：0=关闭 1=悠闲 2=标准 3=浩劫 4=自定义（沿用旧细项组合）。</summary>
        public static int GameplayPreset = 2;

        /// <summary>自动收藏最低境界阈值：0=关闭，8..13=达到该境界及以上自动收藏（替代原 AutoFavoriteTier8..13 六个开关）。</summary>
        public static int AutoFavoriteMinTier = 10;

        /// <summary>调试模式总开关：关闭时探针/性能面板/详细日志/严格异常日志/基因编辑器调试一律不生效；子项在调试面板页签内切换。</summary>
        public static bool EnableDebugTools = false;

        private static bool _dbgVerboseIntent;
        private static bool _dbgPerfProbeIntent;
        private static bool _dbgPerfPanelIntent;
        private static bool _dbgStrictIntent;
        private static bool _dbgGeneEditorIntent;

        public static bool DebugVerboseIntent
        {
            get => _dbgVerboseIntent;
            set { _dbgVerboseIntent = value; ApplyDebugToolsMaster(); }
        }
        public static bool DebugPerfProbeIntent
        {
            get => _dbgPerfProbeIntent;
            set { _dbgPerfProbeIntent = value; ApplyDebugToolsMaster(); }
        }
        public static bool DebugPerfPanelIntent
        {
            get => _dbgPerfPanelIntent;
            set { _dbgPerfPanelIntent = value; ApplyDebugToolsMaster(); }
        }
        public static bool DebugStrictIntent
        {
            get => _dbgStrictIntent;
            set { _dbgStrictIntent = value; ApplyDebugToolsMaster(); }
        }
        public static bool DebugGeneEditorIntent
        {
            get => _dbgGeneEditorIntent;
            set { _dbgGeneEditorIntent = value; ApplyDebugToolsMaster(); }
        }

        /// <summary>总开关关闭时把所有调试子项强制为不生效（保留用户的子项意向，重新打开总开关即恢复）。</summary>
        public static void ApplyDebugToolsMaster()
        {
            EnableVerboseLog = EnableDebugTools && _dbgVerboseIntent;
            DSDebug.EnableVerboseLog = EnableVerboseLog;
            EnablePerfProbe = EnableDebugTools && _dbgPerfProbeIntent;
            ShowPerfPanel = EnableDebugTools && _dbgPerfPanelIntent;
            StrictExceptionLog = EnableDebugTools && _dbgStrictIntent;
            EnableGeneEditorDebug = EnableDebugTools && _dbgGeneEditorIntent;
        }

        public static void EnableDebugToolsCallBack(bool newValue)
        {
            EnableDebugTools = newValue;
            ApplyDebugToolsMaster();
        }

        // 各档位组合表（索引 0..3 = 关闭/悠闲/标准/浩劫；第 4 档自定义不查表）
        private static readonly bool[,] PresetFlags =
        {
            // AutoCult, AutoAwaken, AutoBreak, AnimalAwaken, Disaster, VoidRifts, RealmEvents
            { false, false, false, false, false, false, false }, // 0 关闭
            { true,  true,  false, true,  false, false, true  }, // 1 悠闲
            { true,  true,  true,  true,  true,  true,  true  }, // 2 标准
            { true,  true,  true,  true,  true,  true,  true  }, // 3 浩劫
        };
        private static readonly float[] PresetDifficulty = { 0.5f, 0.75f, 1.0f, 1.5f };
        private static readonly float[] PresetMaxAwakenedRatio = { 0.01f, 0.06f, 0.10f, 0.25f };

        public static void ApplyGameplayPreset(int pPreset)
        {
            if (pPreset < 0) pPreset = 0;
            if (pPreset > 4) pPreset = 4;
            GameplayPreset = pPreset;
            if (pPreset == 4) return; // 自定义：保持当前细项组合不变
            EnableAutoCultivation = PresetFlags[pPreset, 0];
            EnableAutoAwakening = PresetFlags[pPreset, 1];
            EnableAutoBreakthrough = PresetFlags[pPreset, 2];
            EnableAnimalAwakening = PresetFlags[pPreset, 3];
            EnableDisasterSystem = PresetFlags[pPreset, 4];
            EnableVoidRifts = PresetFlags[pPreset, 5];
            EnableRealmEvents = PresetFlags[pPreset, 6];
            DifficultyScale = PresetDifficulty[pPreset];
            MaxAwakenedRatio = PresetMaxAwakenedRatio[pPreset];
        }

        public static void GameplayPresetCallBack(string newValue)
        {
            int preset;
            if (!int.TryParse(newValue == null ? null : newValue.Trim(), out preset)) return;
            ApplyGameplayPreset(preset);
        }

        public static void AutoFavoriteMinTierCallBack(string newValue)
        {
            int minTier;
            AutoFavoriteMinTier = NormalizeAutoFavoriteMinTier(newValue, out minTier) ? minTier : 10;
            SyncAutoFavoriteLegacyMirrors(AutoFavoriteMinTier);
        }

        /// <summary>把输入归一化为 0（关）或 8..13；1..7 向上取 8，非法返回 false。</summary>
        public static bool NormalizeAutoFavoriteMinTier(string pText, out int pOut)
        {
            pOut = 0;
            int v;
            if (!int.TryParse(pText == null ? null : pText.Trim(), out v)) return false;
            if (v <= 0) { pOut = 0; return true; }
            if (v < 8) v = 8;
            if (v > 13) v = 13;
            pOut = v;
            return true;
        }

        public static void SyncAutoFavoriteLegacyMirrors(int pMinTier)
        {
            AutoFavoriteTier8 = pMinTier > 0 && 8 >= pMinTier;
            AutoFavoriteTier9 = pMinTier > 0 && 9 >= pMinTier;
            AutoFavoriteTier10 = pMinTier > 0 && 10 >= pMinTier;
            AutoFavoriteTier11 = pMinTier > 0 && 11 >= pMinTier;
            AutoFavoriteTier12 = pMinTier > 0 && 12 >= pMinTier;
            AutoFavoriteTier13 = pMinTier > 0 && 13 >= pMinTier;
        }

        /// <summary>按最接近的档位给旧细项组合打分（0..3），用于旧配置迁移。</summary>
        public static int NearestGameplayPreset(bool pAutoCult, bool pAutoAwaken, bool pAutoBreak, bool pAnimal,
            bool pDisaster, bool pRifts, bool pEvents, float pDifficulty, float pMaxRatio)
        {
            bool[] cur = { pAutoCult, pAutoAwaken, pAutoBreak, pAnimal, pDisaster, pRifts, pEvents };
            int best = 2;
            double bestScore = double.MaxValue;
            for (int p = 0; p <= 3; p++)
            {
                int mismatches = 0;
                for (int k = 0; k < 7; k++) if (PresetFlags[p, k] != cur[k]) mismatches++;
                double score = mismatches * 10.0 + System.Math.Abs(pDifficulty - PresetDifficulty[p]) + System.Math.Abs(pMaxRatio - PresetMaxAwakenedRatio[p]) * 5.0;
                if (score < bestScore) { bestScore = score; best = p; }
            }
            return best;
        }

        public static bool IsExactGameplayPreset(int pPreset, bool pAutoCult, bool pAutoAwaken, bool pAutoBreak, bool pAnimal,
            bool pDisaster, bool pRifts, bool pEvents, float pDifficulty, float pMaxRatio)
        {
            if (pPreset < 0 || pPreset > 3) return false;
            bool[] cur = { pAutoCult, pAutoAwaken, pAutoBreak, pAnimal, pDisaster, pRifts, pEvents };
            for (int k = 0; k < 7; k++) if (PresetFlags[pPreset, k] != cur[k]) return false;
            return System.Math.Abs(pDifficulty - PresetDifficulty[pPreset]) < 0.011f
                && System.Math.Abs(pMaxRatio - PresetMaxAwakenedRatio[pPreset]) < 0.006f;
        }


        public static void EnableTitleSuffixCallBack(bool newValue)
        {
            EnableTitleSuffix = newValue;
        }

        public static void EnableSectSystemCallBack(bool newValue)
        {
            EnableSectSystem = newValue;
            if (!newValue)
            {
                Code.Core.Safe.Run("DSConfig", () => { Code.Sect.SectManager.ClearRuntime(); });}
            Code.Core.Safe.Run("DSConfig", () => { DSDebug.Verbose("[GeneCultivation] 异能组织系统: " + (newValue ? "开" : "关")); });}

        public static void EnableDeathImmediateCleanupCallBack(bool newValue)
        {
            EnableDeathImmediateCleanup = newValue;
            Code.Core.Safe.Run("DSConfig", () => { DSDebug.Verbose("[GeneCultivation] 死亡即时清理: " + (newValue ? "开" : "关")); });}

        public static void EnableAbilityEnergyBarCallBack(bool newValue)
        {
            EnableAbilityEnergyBar = newValue;
            Code.Core.Safe.Run("DSConfig", () => { OnAbilityEnergyBarSettingChanged?.Invoke(); });Code.Core.Safe.Run("DSConfig", () => { DSDebug.Verbose("[GeneCultivation] 超能能量条: " + (newValue ? "开" : "关")); });}

        public static void EnableTechniqueBarCallBack(bool newValue)
        {
            EnableTechniqueBar = newValue;
            Code.Core.Safe.Run("DSConfig", () => { Code.UI.TechniqueBarHost.Apply(); });Code.Core.Safe.Run("DSConfig", () => { DSDebug.Verbose("[GeneCultivation] 技巧栏: " + (newValue ? "开" : "关")); });}

        public static void EnableTechniqueDemoCallBack(bool newValue)
        {
            EnableTechniqueDemo = newValue;
            if (!newValue)
            {
                Code.Core.Safe.Run("DSConfig", () => { if (Code.Combat.Moves.TechniqueDemo.IsActive) Code.Combat.Moves.TechniqueDemo.Toggle(null); });}
            Code.Core.Safe.Run("DSConfig", () => { Code.UI.TechniqueBarHost.Apply(); });Code.Core.Safe.Run("DSConfig", () => { DSDebug.Verbose("[GeneCultivation] 演武按钮: " + (newValue ? "开" : "关")); });}

        public static void EnablePerfProbeCallBack(bool newValue)
        {
            DebugPerfProbeIntent = newValue;
            Code.Core.Safe.Run("DSConfig", () => { DSDebug.Verbose("[GeneCultivation] 性能探针: " + (newValue ? "开" : "关")); });
        }

        public const string UI_FONT_MANUAL_KEY = "gc_ui_font_manual";

        public static void UiFontScaleCallBack(float newValue)
        {
            UiFontScale = Mathf.Clamp(newValue, 1f, MaxFontScale);
            try { PlayerPrefs.SetInt(UI_FONT_MANUAL_KEY, 1); PlayerPrefs.Save(); } catch { }
        }

        /// <summary>按设备推导字号默认值（PC=1.0；高 DPI 手机 1.25~1.35），用户手动调过则不覆盖。</summary>
        public static void ApplyAutoFontScaleDefaults()
        {
            try
            {
                bool manual = PlayerPrefs.GetInt(UI_FONT_MANUAL_KEY, 0) == 1;
                bool mobile = Application.isMobilePlatform || (Input.touchSupported && Screen.dpi > 100f);
                UiFontScale = Code.UI.UiFontAutoScale.ResolveStartup(Screen.width, Screen.height, Screen.dpi, mobile, UiFontScale, manual);
            }
            catch (System.Exception e) { Safe.Report("DSConfig", e); }
        }

        /// <summary>唯一字号真源：基准字号先抬到至少 12，再乘 UiFontScale（Clamp 1..MaxFontScale）取整。</summary>
        public static int ScaleFont(int fontSize)
        {
            if (fontSize <= 0) return fontSize;
            return Code.UI.UiFontAutoScale.ScaleFont(fontSize, Mathf.Clamp(UiFontScale, 1f, MaxFontScale));
        }

        public static void AutoFavoriteTier8CallBack(bool newValue)
        {
            AutoFavoriteTier8 = newValue;
        }

        public static void AutoFavoriteTier9CallBack(bool newValue)
        {
            AutoFavoriteTier9 = newValue;
        }

        public static void AutoFavoriteTier10CallBack(bool newValue)
        {
            AutoFavoriteTier10 = newValue;
        }

        public static void AutoFavoriteTier11CallBack(bool newValue)
        {
            AutoFavoriteTier11 = newValue;
        }

        public static void AutoFavoriteTier12CallBack(bool newValue)
        {
            AutoFavoriteTier12 = newValue;
        }

        public static void AutoFavoriteTier13CallBack(bool newValue)
        {
            AutoFavoriteTier13 = newValue;
        }

        public static void EnableAutoCultivationCallBack(bool newValue)
        {
            EnableAutoCultivation = newValue;
        }

        public static void EnableAutoAwakeningCallBack(bool newValue)
        {
            EnableAutoAwakening = newValue;
        }

        public static void EnableAutoBreakthroughCallBack(bool newValue)
        {
            EnableAutoBreakthrough = newValue;
        }

        public static void EnableAnimalAwakeningCallBack(bool newValue)
        {
            EnableAnimalAwakening = newValue;
        }

        public static void EnableDisasterSystemCallBack(bool newValue)
        {
            EnableDisasterSystem = newValue;
        }

        public static void EnableVoidRiftsCallBack(bool newValue)
        {
            EnableVoidRifts = newValue;
        }

        public static void EnableRealmEventsCallBack(bool newValue)
        {
            EnableRealmEvents = newValue;
        }


        public static void EnableGlobalHealthSuppressionCallBack(bool newValue)
        {
            EnableGlobalHealthSuppression = newValue;
        }

        public static void EnableGlobalNotificationsCallBack(bool newValue)
        {
            EnableGlobalNotifications = newValue;
        }

        public static void EnableMonolithEffectCallBack(bool newValue)
        {
            EnableMonolithEffect = newValue;
        }



        private static float ParseNum(string pText, float pFallback, float pMin, float pMax)
        {
            float v = pFallback;
            if (!string.IsNullOrEmpty(pText))
            {
                string t = pText.Trim().Replace("。", ".").Replace("，", ".").Replace(",", ".");
                float parsed;
                if (float.TryParse(t, System.Globalization.NumberStyles.Float,
                        System.Globalization.CultureInfo.InvariantCulture, out parsed))
                    v = parsed;
            }
            return Mathf.Clamp(v, pMin, pMax);
        }

        private static float ParsePercent(string pText, float pFallbackPercent, float pMinPercent, float pMaxPercent)
        {
            string t = pText == null ? null : pText.Trim();
            if (!string.IsNullOrEmpty(t) && t.EndsWith("%")) t = t.Substring(0, t.Length - 1);
            return ParseNum(t, pFallbackPercent, pMinPercent, pMaxPercent) / 100f;
        }


        public static void DifficultyScaleCallBack(float newValue)
        {
            DifficultyScale = Mathf.Clamp(newValue, 0.5f, 3.0f);
        }

        public static void CultivationRateMultiplierCallBack(float newValue)
        {
            CultivationRateMultiplier = newValue;
        }

        public static void MortalAwakenChanceCallBack(string newValue)
        {
            string t = newValue == null ? null : newValue.Trim();
            MortalAwakenChance = (!string.IsNullOrEmpty(t) && t.EndsWith("%"))
                ? ParsePercent(t, 1f, 0f, 50f)
                : ParseNum(t, 0.01f, 0f, 0.5f);
        }

        public static void MaxAwakenedRatioCallBack(float newValue)
        {
            MaxAwakenedRatio = Mathf.Clamp(newValue, 0f, 1f);
        }

        public static void FaithPerFalseBelieverCallBack(string newValue)
        {
            FaithPerFalseBeliever = ParseNum(newValue, 0.1f, 0f, 1000f);
        }

        public static void FaithPerLayBelieverCallBack(string newValue)
        {
            FaithPerLayBeliever = ParseNum(newValue, 0.3f, 0f, 1000f);
        }

        public static void FaithPerTrueBelieverCallBack(string newValue)
        {
            FaithPerTrueBeliever = ParseNum(newValue, 1f, 0f, 1000f);
        }

        public static void FaithPerDevoutBelieverCallBack(string newValue)
        {
            FaithPerDevoutBeliever = ParseNum(newValue, 3f, 0f, 5000f);
        }

        public static void FaithPerZealotBelieverCallBack(string newValue)
        {
            FaithPerZealotBeliever = ParseNum(newValue, 8f, 0f, 5000f);
        }

        public static void FaithPerSaintBelieverCallBack(string newValue)
        {
            FaithPerSaintBeliever = ParseNum(newValue, 20f, 0f, 100000f);
        }

        public static void PietyGrowthMultiplierCallBack(float newValue)
        {
            PietyGrowthMultiplier = Mathf.Clamp(newValue, 0.1f, 5f);
        }

        public static void MaxBreakthroughTierCallBack(float newValue)
        {
            MaxBreakthroughTier = Mathf.Clamp(Mathf.RoundToInt(newValue), 0, 13);
        }

        public static void MartyrFaithMultiplierCallBack(string newValue)
        {
            MartyrFaithMultiplier = ParseNum(newValue, 10f, 0f, 1000f);
        }

        public static void GodhoodFaithThresholdCallBack(string newValue)
        {
            GodhoodFaithThreshold = ParseNum(newValue, 200f, 0f, 1000000f);
        }

        public static void EnableApostasyCallBack(bool newValue)
        {
            EnableApostasy = newValue;
        }

        public static void ApostasyFaithPenaltyRatioCallBack(float newValue)
        {
            ApostasyFaithPenaltyRatio = Mathf.Clamp(newValue, 0f, 3f);
        }

        public static void ApostasyPietySpreadCallBack(string newValue)
        {
            ApostasyPietySpread = ParseNum(newValue, 15f, 0f, 100f);
        }

        public static void DivineFlawYearsCallBack(string newValue)
        {
            DivineFlawYears = ParseNum(newValue, 10f, 0f, 10000f);
        }

        public static void EnableRealmSuppressionCallBack(bool newValue)
        {
            EnableRealmSuppression = newValue;
        }

        public static void EnableEnergyAbsorbCallBack(bool newValue)
        {
            EnableEnergyAbsorb = newValue;
        }

        public static void EnableZergAwakeningCallBack(bool newValue)
        {
            EnableZergAwakening = newValue;
        }

        public static void MagicCircleStrengthCallBack(float newValue)
        {
            MagicCircleStrength = Mathf.Clamp(newValue, 0f, 2f);
        }

        public static void LavaCoolYearsCallBack(string newValue)
        {
            LavaCoolYears = ParseNum(newValue, 2f, 0f, 10000f);
        }

        public static void AutoSanctuaryOnOvergodCallBack(bool newValue)
{
            AutoSanctuaryOnOvergod = newValue;
}


        public static void TurbulenceDecayRateCallBack(string newValue)
        {
            TurbulenceDecayRate = ParseNum(newValue, 5f, 0f, 1000f);
        }

        public static void EnableVerboseLogCallBack(bool newValue)
        {
            DebugVerboseIntent = newValue;
        }

        public static void EnableGeneEditorDebugCallBack(bool newValue)
        {
            DebugGeneEditorIntent = newValue;
        }

        public static void StrictExceptionLogCallBack(bool newValue)
        {
            DebugStrictIntent = newValue;
        }

        public static void ShowPerfPanelCallBack(bool newValue)
        {
            DebugPerfPanelIntent = newValue;
            Code.Core.Safe.Run("DSConfig", () => { DSDebug.Verbose("[GeneCultivation] 性能诊断面板: " + (newValue ? "开" : "关")); });
        }
    }

    public static class DSConfigManager
    {

        public static bool EnableTitleSuffix
        {
            get => GeneCultivationConfig.EnableTitleSuffix;
            set => GeneCultivationConfig.EnableTitleSuffix = value;
        }

        public static bool AutoFavoriteTier8
        {
            get => GeneCultivationConfig.AutoFavoriteTier8;
            set => GeneCultivationConfig.AutoFavoriteTier8 = value;
        }

        public static bool AutoFavoriteTier9
        {
            get => GeneCultivationConfig.AutoFavoriteTier9;
            set => GeneCultivationConfig.AutoFavoriteTier9 = value;
        }

        public static bool AutoFavoriteTier10
        {
            get => GeneCultivationConfig.AutoFavoriteTier10;
            set => GeneCultivationConfig.AutoFavoriteTier10 = value;
        }

        public static bool AutoFavoriteTier11
        {
            get => GeneCultivationConfig.AutoFavoriteTier11;
            set => GeneCultivationConfig.AutoFavoriteTier11 = value;
        }

        public static bool AutoFavoriteTier12
        {
            get => GeneCultivationConfig.AutoFavoriteTier12;
            set => GeneCultivationConfig.AutoFavoriteTier12 = value;
        }

        public static bool AutoFavoriteTier13
        {
            get => GeneCultivationConfig.AutoFavoriteTier13;
            set => GeneCultivationConfig.AutoFavoriteTier13 = value;
        }

        public static bool EnableAutoCultivation
        {
            get => GeneCultivationConfig.EnableAutoCultivation;
            set => GeneCultivationConfig.EnableAutoCultivation = value;
        }

        public static bool EnableAutoAwakening
        {
            get => GeneCultivationConfig.EnableAutoAwakening;
            set => GeneCultivationConfig.EnableAutoAwakening = value;
        }

        public static bool EnableAutoBreakthrough
        {
            get => GeneCultivationConfig.EnableAutoBreakthrough;
            set => GeneCultivationConfig.EnableAutoBreakthrough = value;
        }

        public static bool EnableAnimalAwakening
        {
            get => GeneCultivationConfig.EnableAnimalAwakening;
            set => GeneCultivationConfig.EnableAnimalAwakening = value;
        }

        public static bool EnableDisasterSystem
        {
            get => GeneCultivationConfig.EnableDisasterSystem;
            set => GeneCultivationConfig.EnableDisasterSystem = value;
        }

        public static bool EnableVoidRifts
        {
            get => GeneCultivationConfig.EnableVoidRifts;
            set => GeneCultivationConfig.EnableVoidRifts = value;
        }

        public static bool EnableRealmEvents
        {
            get => GeneCultivationConfig.EnableRealmEvents;
            set => GeneCultivationConfig.EnableRealmEvents = value;
        }


        public static bool EnableGlobalHealthSuppression
        {
            get => GeneCultivationConfig.EnableGlobalHealthSuppression;
            set => GeneCultivationConfig.EnableGlobalHealthSuppression = value;
        }

        public static bool EnableGlobalNotifications
        {
            get => GeneCultivationConfig.EnableGlobalNotifications;
            set => GeneCultivationConfig.EnableGlobalNotifications = value;
        }


        public static bool EnableMonolithEffect
        {
            get => GeneCultivationConfig.EnableMonolithEffect;
            set => GeneCultivationConfig.EnableMonolithEffect = value;
        }


        public static bool EnableRealmSuppression
        {
            get => GeneCultivationConfig.EnableRealmSuppression;
            set => GeneCultivationConfig.EnableRealmSuppression = value;
        }

        public static bool EnableEnergyAbsorb
        {
            get => GeneCultivationConfig.EnableEnergyAbsorb;
            set => GeneCultivationConfig.EnableEnergyAbsorb = value;
        }

        public static bool EnableVerboseLog
        {
            get => GeneCultivationConfig.EnableVerboseLog;
            set => GeneCultivationConfig.EnableVerboseLog = value;
        }

        public static bool EnableGeneEditorDebug
        {
            get => GeneCultivationConfig.EnableGeneEditorDebug;
            set => GeneCultivationConfig.EnableGeneEditorDebug = value;
        }

        public static bool StrictExceptionLog
        {
            get => GeneCultivationConfig.StrictExceptionLog;
            set => GeneCultivationConfig.StrictExceptionLog = value;
        }

        public static float CultivationRateMultiplier
        {
            get => GeneCultivationConfig.CultivationRateMultiplier;
            set => GeneCultivationConfig.CultivationRateMultiplier = value;
        }

        public static float MortalAwakenChance
        {
            get => GeneCultivationConfig.MortalAwakenChance;
            set => GeneCultivationConfig.MortalAwakenChance = value;
        }

        public static float TurbulenceDecayRate
        {
            get => GeneCultivationConfig.TurbulenceDecayRate;
            set => GeneCultivationConfig.TurbulenceDecayRate = value;
        }


        /// <summary>语言状态转发到 UILocalization，全局只保留一个数据源。</summary>
        public static string CurrentLanguage
        {
            get => Code.UI.UILocalization.CurrentLanguage;
            set => Code.UI.UILocalization.CurrentLanguage = value;
        }


        public static int GameplayPreset
        {
            get => GeneCultivationConfig.GameplayPreset;
            set => GeneCultivationConfig.ApplyGameplayPreset(value);
        }

        public static int AutoFavoriteMinTier
        {
            get => GeneCultivationConfig.AutoFavoriteMinTier;
            set { GeneCultivationConfig.AutoFavoriteMinTier = value; GeneCultivationConfig.SyncAutoFavoriteLegacyMirrors(value); }
        }

        public static bool EnableDebugTools
        {
            get => GeneCultivationConfig.EnableDebugTools;
            set { GeneCultivationConfig.EnableDebugTools = value; GeneCultivationConfig.ApplyDebugToolsMaster(); }
        }

        public static void LoadConfig()
        {
            DSDebug.Verbose("[GeneCultivation] 配置系统已初始化（NML原生配置）");
            ApplyStartupConfig();
        }

        // ===== 旧配置兼容迁移（v1.5.14） =====
        private const string ConfigGroupName = "ConfigGeneCultivation";

        private static System.Collections.IDictionary LiveConfigSection(NeoModLoader.api.ModConfig pCfg)
        {
            if (pCfg == null) return null;
            try
            {
                var f = pCfg.GetType().GetField("_config", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
                var groups = f != null ? f.GetValue(pCfg) as System.Collections.IDictionary : null;
                if (groups == null || !groups.Contains(ConfigGroupName)) return null;
                return groups[ConfigGroupName] as System.Collections.IDictionary;
            }
            catch (System.Exception e) { Safe.Report("DSConfig", e); return null; }
        }

        private static object LiveItem(System.Collections.IDictionary pItems, string pId)
        {
            if (pItems == null || !pItems.Contains(pId)) return null;
            return pItems[pId];
        }

        private static bool LiveHas(System.Collections.IDictionary pItems, string pId)
        {
            return LiveItem(pItems, pId) != null;
        }

        private static string LiveText(System.Collections.IDictionary pItems, string pId)
        {
            var it = LiveItem(pItems, pId);
            if (it == null) return null;
            try
            {
                var m = it.GetType().GetMethod("GetValue", System.Type.EmptyTypes);
                object v = m != null ? m.Invoke(it, null) : null;
                return v == null ? null : v.ToString();
            }
            catch { return null; }
        }

        private static bool LiveBool(System.Collections.IDictionary pItems, string pId, bool pFallback)
        {
            var it = LiveItem(pItems, pId);
            if (it == null) return pFallback;
            try
            {
                var prop = it.GetType().GetProperty("BoolVal");
                if (prop != null) return (bool)prop.GetValue(it, null);
                var txt = LiveText(pItems, pId);
                bool b;
                if (bool.TryParse(txt, out b)) return b;
            }
            catch { }
            return pFallback;
        }

        private static float LiveFloat(System.Collections.IDictionary pItems, string pId, float pFallback)
        {
            var txt = LiveText(pItems, pId);
            float v;
            if (!string.IsNullOrEmpty(txt) && float.TryParse(txt.Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out v)) return v;
            return pFallback;
        }

        private static void LiveWrite(System.Collections.IDictionary pItems, string pId, object pValue)
        {
            var it = LiveItem(pItems, pId);
            if (it == null) return;
            try
            {
                var m = it.GetType().GetMethod("SetValue", new[] { typeof(object), typeof(bool) });
                if (m != null) m.Invoke(it, new[] { pValue, (object)false });
            }
            catch (System.Exception e) { Safe.Report("DSConfig", e); }
        }

        private static void LiveWriteFloat(System.Collections.IDictionary pItems, string pId, float pValue)
        {
            var it = LiveItem(pItems, pId);
            if (it == null) return;
            try
            {
                var prop = it.GetType().GetProperty("FloatVal");
                if (prop != null && prop.CanWrite) { prop.SetValue(it, pValue, null); return; }
                var m = it.GetType().GetMethod("SetValue", new[] { typeof(object), typeof(bool) });
                if (m != null) m.Invoke(it, new[] { (object)pValue, (object)false });
            }
            catch (System.Exception e) { Safe.Report("DSConfig", e); }
        }

        public static void ApplyStartupConfig()
        {
            try
            {
                var mod = ModClass.Instance;
                var cfg = mod != null ? mod.GetConfig() : null;
                if (cfg == null) return;
                ApplyStartupConfig(cfg);
            }
            catch (System.Exception e) { Safe.Report("DSConfig", e); }
        }

        public static void ApplyStartupConfig(NeoModLoader.api.ModConfig pCfg)
        {
            if (pCfg == null) return;
            try
            {
                var items = LiveConfigSection(pCfg);
                if (items == null) return;
                bool dirty = false;

                // ---- A. 世界节奏/玩法档位 ----
                bool hasPreset = LiveHas(items, "GameplayPreset");
                int preset = -1;
                if (hasPreset)
                {
                    int tmp;
                    if (int.TryParse((LiveText(items, "GameplayPreset") ?? "").Trim(), out tmp)) preset = tmp < 0 ? 0 : (tmp > 4 ? 4 : tmp);
                }
                bool hasLegacyGameplay = LiveHas(items, "EnableAutoCultivation") || LiveHas(items, "EnableAutoAwakening")
                    || LiveHas(items, "EnableAutoBreakthrough") || LiveHas(items, "EnableAnimalAwakening")
                    || LiveHas(items, "EnableDisasterSystem") || LiveHas(items, "EnableVoidRifts")
                    || LiveHas(items, "EnableRealmEvents") || LiveHas(items, "DifficultyScale") || LiveHas(items, "MaxAwakenedRatio");
                if (preset < 0)
                {
                    if (hasLegacyGameplay)
                    {
                        bool ac = LiveBool(items, "EnableAutoCultivation", true);
                        bool aa = LiveBool(items, "EnableAutoAwakening", true);
                        bool ab = LiveBool(items, "EnableAutoBreakthrough", true);
                        bool an = LiveBool(items, "EnableAnimalAwakening", true);
                        bool di = LiveBool(items, "EnableDisasterSystem", true);
                        bool vr = LiveBool(items, "EnableVoidRifts", true);
                        bool re = LiveBool(items, "EnableRealmEvents", true);
                        float df = LiveFloat(items, "DifficultyScale", 1.0f);
                        float mr = LiveFloat(items, "MaxAwakenedRatio", 0.10f);
                        int near = GeneCultivationConfig.NearestGameplayPreset(ac, aa, ab, an, di, vr, re, df, mr);
                        bool exact = GeneCultivationConfig.IsExactGameplayPreset(near, ac, aa, ab, an, di, vr, re, df, mr);
                        preset = exact ? near : 4; // 非标准组合 → 自定义，原样保留
                        if (preset == 4)
                        {
                            GeneCultivationConfig.EnableAutoCultivation = ac;
                            GeneCultivationConfig.EnableAutoAwakening = aa;
                            GeneCultivationConfig.EnableAutoBreakthrough = ab;
                            GeneCultivationConfig.EnableAnimalAwakening = an;
                            GeneCultivationConfig.EnableDisasterSystem = di;
                            GeneCultivationConfig.EnableVoidRifts = vr;
                            GeneCultivationConfig.EnableRealmEvents = re;
                            GeneCultivationConfig.DifficultyScale = Mathf.Clamp(df, 0.5f, 3.0f);
                            GeneCultivationConfig.MaxAwakenedRatio = Mathf.Clamp(mr, 0f, 1f);
                        }
                    }
                    else preset = 2;
                    LiveWrite(items, "GameplayPreset", preset.ToString());
                    dirty = true;
                }
                if (preset == 4)
                {
                    // 自定义：旧细项存在则沿用旧细项值；否则保持当前（标准默认）值不动
                    if (hasLegacyGameplay)
                    {
                        GeneCultivationConfig.EnableAutoCultivation = LiveBool(items, "EnableAutoCultivation", true);
                        GeneCultivationConfig.EnableAutoAwakening = LiveBool(items, "EnableAutoAwakening", true);
                        GeneCultivationConfig.EnableAutoBreakthrough = LiveBool(items, "EnableAutoBreakthrough", true);
                        GeneCultivationConfig.EnableAnimalAwakening = LiveBool(items, "EnableAnimalAwakening", true);
                        GeneCultivationConfig.EnableDisasterSystem = LiveBool(items, "EnableDisasterSystem", true);
                        GeneCultivationConfig.EnableVoidRifts = LiveBool(items, "EnableVoidRifts", true);
                        GeneCultivationConfig.EnableRealmEvents = LiveBool(items, "EnableRealmEvents", true);
                        GeneCultivationConfig.DifficultyScale = Mathf.Clamp(LiveFloat(items, "DifficultyScale", 1.0f), 0.5f, 3.0f);
                        GeneCultivationConfig.MaxAwakenedRatio = Mathf.Clamp(LiveFloat(items, "MaxAwakenedRatio", 0.10f), 0f, 1f);
                    }
                    GeneCultivationConfig.GameplayPreset = 4;
                }
                else if (preset >= 0)
                {
                    GeneCultivationConfig.ApplyGameplayPreset(preset);
                }

                // ---- B. 自动收藏最低境界阈值 ----
                int minTier = -1;
                if (LiveHas(items, "AutoFavoriteMinTier"))
                {
                    int tmp;
                    if (GeneCultivationConfig.NormalizeAutoFavoriteMinTier(LiveText(items, "AutoFavoriteMinTier"), out tmp)) minTier = tmp;
                }
                if (minTier < 0)
                {
                    minTier = 0;
                    for (int t = 8; t <= 13; t++)
                    {
                        if (LiveBool(items, "AutoFavoriteTier" + t, t >= 10)) { minTier = t; break; }
                    }
                    LiveWrite(items, "AutoFavoriteMinTier", minTier.ToString());
                    dirty = true;
                }
                GeneCultivationConfig.AutoFavoriteMinTier = minTier;
                GeneCultivationConfig.SyncAutoFavoriteLegacyMirrors(minTier);

                // ---- C. 调试模式总开关 + 子项 ----
                bool hasDebugMaster = LiveHas(items, "EnableDebugTools");
                bool oldVerbose = LiveBool(items, "EnableVerboseLog", false);
                bool oldPerfProbe = LiveBool(items, "EnablePerfProbe", false);
                bool oldPerfPanel = LiveBool(items, "ShowPerfPanel", false);
                bool oldStrict = LiveBool(items, "StrictExceptionLog", false);
                bool oldGeneEditor = LiveBool(items, "EnableGeneEditorDebug", false);
                if (!hasDebugMaster)
                {
                    bool master = oldVerbose || oldPerfProbe || oldPerfPanel || oldStrict || oldGeneEditor;
                    GeneCultivationConfig.DebugVerboseIntent = oldVerbose;
                    GeneCultivationConfig.DebugPerfProbeIntent = oldPerfProbe;
                    GeneCultivationConfig.DebugPerfPanelIntent = oldPerfPanel;
                    GeneCultivationConfig.DebugStrictIntent = oldStrict;
                    GeneCultivationConfig.DebugGeneEditorIntent = oldGeneEditor;
                    GeneCultivationConfig.EnableDebugTools = master;
                    LiveWrite(items, "EnableDebugTools", master);
                    dirty = true;
                }
                else
                {
                    bool master = LiveBool(items, "EnableDebugTools", false);
                    GeneCultivationConfig.DebugVerboseIntent = LiveBool(items, "EnableVerboseLog", oldVerbose);
                    GeneCultivationConfig.DebugPerfProbeIntent = LiveBool(items, "EnablePerfProbe", oldPerfProbe);
                    GeneCultivationConfig.DebugPerfPanelIntent = LiveBool(items, "ShowPerfPanel", oldPerfPanel);
                    GeneCultivationConfig.DebugStrictIntent = LiveBool(items, "StrictExceptionLog", oldStrict);
                    GeneCultivationConfig.DebugGeneEditorIntent = LiveBool(items, "EnableGeneEditorDebug", oldGeneEditor);
                    GeneCultivationConfig.EnableDebugTools = master;
                }
                GeneCultivationConfig.ApplyDebugToolsMaster();

                // ---- D. 已删除死项 MagicCircleStrength：旧文件里若有也不再生效（字段保留仅为反序列化兼容） ----

                // ---- E. 字号默认值：PC 1.0 / 手机按短边与 DPI 自动 1.15~1.35；用户手动调过则不覆盖 ----
                try
                {
                    bool manual = PlayerPrefs.GetInt(GeneCultivationConfig.UI_FONT_MANUAL_KEY, 0) == 1;
                    bool mobile = Application.isMobilePlatform || (Input.touchSupported && Screen.dpi > 100f);
                    float saved = Mathf.Clamp(LiveFloat(items, "UiFontScale", GeneCultivationConfig.UiFontScale), 1f, GeneCultivationConfig.MaxFontScale);
                    float target = Code.UI.UiFontAutoScale.ResolveStartup(Screen.width, Screen.height, Screen.dpi, mobile, saved, manual);
                    GeneCultivationConfig.UiFontScale = Mathf.Clamp(target, 1f, GeneCultivationConfig.MaxFontScale);
                    if (!manual && System.Math.Abs(saved - target) > 0.001f)
                    {
                        LiveWriteFloat(items, "UiFontScale", target);
                        dirty = true;
                    }
                }
                catch (System.Exception e) { Safe.Report("DSConfig", e); }

                if (dirty)
                {
                    try
                    {
                        var save = pCfg.GetType().GetMethod("Save", System.Type.EmptyTypes);
                        if (save != null) save.Invoke(pCfg, null);
                    }
                    catch (System.Exception e) { Safe.Report("DSConfig", e); }
                }
            }
            catch (System.Exception e) { Safe.Report("DSConfig", e); }
        }

    }
}

