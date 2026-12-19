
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

        public const float MaxFontScale = 2f;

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
            EnablePerfProbe = newValue;
            Code.Core.Safe.Run("DSConfig", () => { DSDebug.Verbose("[GeneCultivation] 性能探针: " + (newValue ? "开" : "关")); });}

        public static void UiFontScaleCallBack(float newValue)
        {
            UiFontScale = Mathf.Clamp(newValue, 1f, MaxFontScale);
        }

        public static int ScaleFont(int fontSize)
        {
            if (fontSize <= 0) return fontSize;
            float scale = Mathf.Clamp(UiFontScale, 1f, MaxFontScale);
            if (scale <= 1.001f) return fontSize;
            return Mathf.Max(6, Mathf.RoundToInt(fontSize * scale));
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
            EnableVerboseLog = newValue;
            DSDebug.EnableVerboseLog = newValue;
        }

        public static void EnableGeneEditorDebugCallBack(bool newValue)
        {
            EnableGeneEditorDebug = newValue;
        }

        public static void StrictExceptionLogCallBack(bool newValue)
        {
            StrictExceptionLog = newValue;
        }

        public static void ShowPerfPanelCallBack(bool newValue)
        {
            ShowPerfPanel = newValue;
            Code.Core.Safe.Run("DSConfig", () => { DSDebug.Verbose("[GeneCultivation] 性能诊断面板: " + (newValue ? "开" : "关")); });}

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


        public static void LoadConfig()
        {
            DSDebug.Verbose("[GeneCultivation] 配置系统已初始化（NML原生配置）");
        }

    }
}

