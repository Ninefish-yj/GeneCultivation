// ============================================================

using UnityEngine;

namespace Code.Core
{
    /// <summary>
    /// NML原生配置回调类
    /// 配置项在default_config.json中定义，NML自动在游戏设置界面生成UI
    /// 回调方法格式：类名:方法名
    /// </summary>
    public static class GeneCultivationConfig
    {
        // === 称号和境界后缀 ===
        public static bool EnableTitleSuffix = true;
        public static bool EnableUnitAura = true;   // v0.26.101：常驻浮光（11阶+超能单位视野内派生色光晕）
        public static bool EnableStageFx = true;   // v0.50.4：二/三段演出升级（关闭后全段位按一段播放）

        // === 自动收藏（按具体境界分开，删除笼统的"高境界/突破"和组织收藏）===
        public static bool AutoFavoriteTier8 = false;   // 8阶干涉者以上
        public static bool AutoFavoriteTier9 = false;   // 9阶解析者以上
        public static bool AutoFavoriteTier10 = true;   // 10阶使徒级以上
        public static bool AutoFavoriteTier11 = true;   // 11阶登神级以上
        public static bool AutoFavoriteTier12 = true;   // 12阶真神级以上
        public static bool AutoFavoriteTier13 = true;   // 13阶超神级

        // === 修炼系统 ===
        public static bool EnableAutoCultivation = true;
        public static bool EnableAutoAwakening = true;
        public static bool EnableAutoBreakthrough = true;
        public static bool EnableAnimalAwakening = true;

        // === 世界交互 ===
        public static bool EnableDisasterSystem = true;
        public static bool EnableVoidRifts = true;
        public static bool EnableRealmEvents = true;

        // === 生命恢复全局总闸（开关：是否在战斗中拦截一切外部治疗）===
        public static bool EnableGlobalHealthSuppression = true;

        // === 境界压制（v0.18.3：getHit 当场结算跨境界真伤/减免）===
        public static bool EnableRealmSuppression = true;

        // === 能量抵伤（v0.18.3：受伤扣血时消耗超能能量抵伤）===
        public static bool EnableEnergyAbsorb = true;

        // === 全局播报总闸（开关：是否弹出屏幕中央大通知）===
        public static bool EnableGlobalNotifications = true;

        // === 黑色方碑效果（开关：4阶突破时调用原版方碑进化）===
        public static bool EnableMonolithEffect = true;

        // === UI 字体倍率（v0.26.29：模组设置滑块，作用于模组自绘 IMGUI 界面）===
        //
        // v0.59.26：上限由 5.0× 收到 2.0×。
        //   5× 从来不是可用区间——字号放大 5 倍意味着同样的内容要 5 倍面积，
        //   而窗口最多到屏幕大小；三栏绝对布局（登神录阶位图鉴）在 2.2× 以上
        //   根本立不住，再往上只会得到一屏互相重叠的文字。与其给一个"能拖到但没用"
        //   的区间，不如把上限设在所有窗口都实测过的范围。
        public const float MaxFontScale = 2f;

        public static float UiFontScale = 1f;

        // === 异能组织（宗门）系统总闸（v0.26.28：模组设置里可整块关闭）===
        public static bool EnableSectSystem = true;

        // === 性能优化开关（v0.46.0）===
        // 每个优化独立开关，出错可单独关闭
        public static bool EnableDeathImmediateCleanup = true;  // 死亡即时清理（单位死亡时立即清字典）
        public static bool EnableFxTiering = true;              // 特效分级降级（S/A/B/C四级，按档位自动降频）
        public static bool EnablePerfProbe = false;             // 性能探针（默认关，调试用，输出到perf_log.txt）

        // === UI开关（v0.56.0）===
        /// <summary>单位窗超能能量条（本模组 unit_qi 数值的可视化；所有宿主由 AbilityEnergyBarRegistry 统一管理，关闭后不注入任何条）</summary>
        public static bool EnableAbilityEnergyBar = true;

        /// <summary>超能能量条开关变更通知（UI 层订阅后自行收条，Core 不反向依赖 UI）</summary>
        public static System.Action OnAbilityEnergyBarSettingChanged;

        // === UI设置 ===

        // === 修炼参数（滑块）===
        public static float CultivationRateMultiplier = 3.0f;
        /// <summary>v0.33.0：难度倍率（0.5 简单 ~ 3.0 极难；影响深度觉醒速度、突破门槛、成神基因数）</summary>
        public static float DifficultyScale = 1.0f;
        public static float MortalAwakenChance = 0.01f;

        /// <summary>突破阶位上限（0 = 不限制；1–13 限制单位最高突破到该阶）。配置滑块 0–13。</summary>
        public static int MaxBreakthroughTier = 0;

        /// <summary>v0.26.31：超能者占「可修炼人口」的软上限（0.10 = 10%）；达到即停止自动觉醒，人口增长后再按比例补。0 = 不限制</summary>
        public static float MaxAwakenedRatio = 0.10f;

        // === 信仰系统（v0.56.4：六档信徒，按虔诚度判定 + 殉道事件）===
        // 信仰阶梯：伪信徒 < 泛信徒 < 真信徒 < 虔信徒 < 狂信徒 < 圣徒 →（死亡）殉道
        // 档位只由个人虔诚度（ds_piety 0~100）决定，与境界无关：
        // 20/40/60/80/95 分别对应泛/真/虔/狂/圣，低于 20 即伪信徒。
        /// <summary>伪信徒：虔诚度 &lt; 20（挂名、逐年流失），每年产出信仰</summary>
        public static float FaithPerFalseBeliever = 0.1f;
        /// <summary>泛信徒：虔诚度 20~39，每年产出信仰</summary>
        public static float FaithPerLayBeliever = 0.3f;
        /// <summary>真信徒：虔诚度 40~59，每年产出信仰</summary>
        public static float FaithPerTrueBeliever = 1.0f;
        /// <summary>虔信徒：虔诚度 60~79，每年产出信仰</summary>
        public static float FaithPerDevoutBeliever = 3.0f;
        /// <summary>狂信徒：虔诚度 80~94，每年产出信仰</summary>
        public static float FaithPerZealotBeliever = 8.0f;
        /// <summary>圣徒：虔诚度 ≥ 95（神国支柱），每年产出信仰</summary>
        public static float FaithPerSaintBeliever = 20.0f;
        /// <summary>虔诚度年增长倍率（0.1~5）。只改积累快慢，不改判定口径</summary>
        public static float PietyGrowthMultiplier = 1.0f;
        /// <summary>殉道倍率：圣徒死亡时一次性给出「圣徒年产 × 该倍率」的信仰；0 = 不结算殉道</summary>
        public static float MartyrFaithMultiplier = 10f;
        /// <summary>突破真神（12 阶）所需信仰值；0 = 不设门槛</summary>
        public static float GodhoodFaithThreshold = 200f;

        // === 堕圣（v0.56.5：路西法式背叛）===
        // 圣徒死亡时若神已失格（神死，或神亲手杀了自己信徒），不再是殉道而是堕圣：
        // 期望越高、摔得越重——最虔诚者才最有资格失望。
        /// <summary>是否启用堕圣事件（关掉则圣徒死亡一律按殉道结算）</summary>
        public static bool EnableApostasy = true;
        /// <summary>堕圣倒扣比例：信仰 -= 殉道全额 × 该比例（默认 0.5 = 倒扣半个殉道份额）</summary>
        public static float ApostasyFaithPenaltyRatio = 0.5f;
        /// <summary>堕圣连带：同教区信徒虔诚度集体下降的点数（0 = 不扩散）</summary>
        public static float ApostasyPietySpread = 15f;
        /// <summary>神性瑕疵持续年数：期间全教虔诚度年增长 -1（0 = 不施加）</summary>
        public static float DivineFlawYears = 10f;

        /// <summary>v0.26.82：我们打出的岩浆多少年后自然冷却回陆地（0 = 不冷却）</summary>
        public static float LavaCoolYears = 2f;

        /// <summary>v0.28.2：法阵强度 0=关闭 1=弱（默认）2=标准</summary>
        public static float MagicCircleStrength = 1f;

        /// <summary>v0.28.86：丰富特效模式（多层叠加 + 更大尺寸上限），关掉更省性能</summary>
        public static bool EnableRichFx = true;

        /// <summary>v0.59.27：屏幕震动总闸。关闭后所有相机震屏（命中/地形崩裂/突破仪式/灾难屏障/领域大场面）均不触发；单位/建筑自身受击抖动不受影响。</summary>
        public static bool EnableScreenShake = true;

        /// <summary>v0.59.40：全屏闪烁总闸（白闪 + 集中线冲击帧）。默认关：命中/大招不再整屏闪白或出漫画速度线；其余粒子/光柱特效不受影响。</summary>
        public static bool EnableScreenFlash = false;

        /// <summary>v1.0.5：高阶星辰绕身（12 阶真神两条轨道 / 13 阶超神三条轨道 + 带环行星）。关闭后 13 阶回到三层法阵环。</summary>
        public static bool EnableCelestialAura = true;

        /// <summary>v1.0.6：领域全屏星云（12 阶真神战斗中铺开 22~30 格深空盘 + 星云带 + 恒星/流星，不画行星）。关闭后只保留脚下法阵与贴身星轨。</summary>
        public static bool EnableCosmicDomain = true;

        /// <summary>v1.0.7：13 阶超神法相（成道瞬间立起一尊 11 格高的长袍人影，约 5.4 秒后化散）。关闭后只保留星爆与常驻星轨。</summary>
        public static bool EnableDharmaFigure = true;

        /// <summary>v1.0.4：高境界突破镜头推近（10 阶+）。开启后突破瞬间镜头单程推向突破者并停住，不回拉；关闭后机位完全不动。</summary>
        public static bool EnableBreakthroughCamera = true;

        /// <summary>v0.59.41：高阶境界强制入伍总闸。开启后登神级(11阶+)无王国强者自动归属王国（优先编入最近文明王国，无文明王国时立国）；仅做归属，不主动宣战，高阶交火走个体仇恨链与原版自然战争演化。</summary>
        public static bool EnableConscription = true;

        /// <summary>v0.59.41：强制入伍触发境界门槛（11阶=登神级）</summary>
        public const int ConscriptionTier = 11;

        /// <summary>v0.59.44：高阶强制仇恨总闸。开启后年度扫描把附近高阶超能者互相加入原版仇恨列表(addAggro)，使野生/未入伍强者之间也能被行为树选中追击普攻，不再互不可敌。</summary>
        public static bool EnableHighTierAggro = true;

        /// <summary>v0.59.44：强制仇恨触发境界门槛（11阶=登神级）</summary>
        public const int HighTierAggroTier = 11;

        /// <summary>v0.59.44：强制仇恨配对半径（格）。仅把该距离内的高阶强者互相加入仇恨，避免全图乱战。</summary>
        public const float HighTierAggroRange = 12f;

        /// <summary>v0.28.62：范围/单体伤害是否误伤同阵营（默认关）</summary>
        public static bool EnableFriendlyFire = false;

        /// <summary>v0.28.86：丰富特效开关回调</summary>
        public static void EnableRichFxCallBack(bool newValue) { EnableRichFx = newValue; }

        /// <summary>v0.59.27：屏幕震动总闸回调</summary>
        public static void EnableScreenShakeCallBack(bool newValue)
        {
            EnableScreenShake = newValue;
            try { DSDebug.Verbose("[GeneCultivation] 屏幕震动: " + (newValue ? "开" : "关")); } catch { }
        }

        /// <summary>v0.59.40：全屏闪烁总闸回调</summary>
        public static void EnableScreenFlashCallBack(bool newValue)
        {
            EnableScreenFlash = newValue;
            try { DSDebug.Verbose("[GeneCultivation] 全屏闪烁: " + (newValue ? "开" : "关")); } catch { }
        }

        /// <summary>v1.0.5：星辰绕身回调。关闭后表现层下一帧自行回收，不保留半截轨道。</summary>
        public static void EnableCelestialAuraCallBack(bool newValue)
        {
            EnableCelestialAura = newValue;
            try { DSDebug.Verbose("[GeneCultivation] 星辰绕身: " + (newValue ? "开" : "关")); } catch { }
        }

        /// <summary>v1.0.6：领域星云回调。关闭后表现层下一帧整层回收（含已烘焙贴图）。</summary>
        public static void EnableCosmicDomainCallBack(bool newValue)
        {
            EnableCosmicDomain = newValue;
            try { DSDebug.Verbose("[GeneCultivation] 领域星云: " + (newValue ? "开" : "关")); } catch { }
        }

        /// <summary>v1.0.7：法相回调。关闭后正在演出的法相会自然播完，不再触发新的。</summary>
        public static void EnableDharmaFigureCallBack(bool newValue)
        {
            EnableDharmaFigure = newValue;
            try { DSDebug.Verbose("[GeneCultivation] 超神法相: " + (newValue ? "开" : "关")); } catch { }
        }

        /// <summary>v1.0.4：突破镜头推近回调。关闭后由表现层自己在下一帧发现并交还机位（Core 不反向引用表现层）。</summary>
        public static void EnableBreakthroughCameraCallBack(bool newValue)
        {
            EnableBreakthroughCamera = newValue;
            try { DSDebug.Verbose("[GeneCultivation] 突破镜头推近: " + (newValue ? "开" : "关")); } catch { }
        }

        /// <summary>v0.59.41：强制入伍总闸回调</summary>
        public static void EnableConscriptionCallBack(bool newValue)
        {
            EnableConscription = newValue;
            try { DSDebug.Verbose("[GeneCultivation] 强制入伍: " + (newValue ? "开" : "关")); } catch { }
        }

        /// <summary>v0.59.44：高阶强制仇恨总闸回调</summary>
        public static void EnableHighTierAggroCallBack(bool newValue)
        {
            EnableHighTierAggro = newValue;
            try { DSDebug.Verbose("[GeneCultivation] 高阶强制仇恨: " + (newValue ? "开" : "关")); } catch { }
        }

        /// <summary>v0.28.44：虫族（Zerg 模组单位）是否允许觉醒修炼</summary>
        public static bool EnableZergAwakening = true;

        /// <summary>v0.26.106：超神（13 阶）诞生时自动移入圣所（关闭则需手动移入）</summary>
        public static bool AutoSanctuaryOnOvergod = true;

        public static float TurbulenceDecayRate = 5.0f;

        // === 调试设置 ===
        public static bool EnableVerboseLog = false;

        /// <summary>
        /// v0.59.39：显示性能诊断面板。PC 端 F3 可以切换，但手机没有键盘——
        /// 这是移动端唯一的面板入口。打开后常驻显示，用来现场看
        /// 「性能档位 / FPS / 帧书占用 / 各段耗时」，是定位卡顿与闪退的第一手证据。
        /// </summary>
        public static bool ShowPerfPanel = false;

        // === 基因编辑器调试模式（P3 v0.24.0：手机无 F8，改由设置开关驱动；
        //    开启时亚种编辑器基因页签渲染示例基因组（只读预览渲染管线），默认关闭保持零污染）===
        public static bool EnableGeneEditorDebug = false;

        // ============================================================
        //  回调方法（NML配置改变时调用）
        // ============================================================

        // === 称号和境界后缀回调 ===
        public static void EnableTitleSuffixCallBack(bool newValue)
        {
            EnableTitleSuffix = newValue;
        }

        /// <summary>常驻浮光开关回调（v0.26.101）：关掉后不再给视野内 11 阶+ 超能单位挂光晕</summary>
        public static void EnableUnitAuraCallBack(bool newValue)
        {
            EnableUnitAura = newValue;
        }

        /// <summary>异能组织系统开关回调（v0.26.28）：关掉时清空运行时组织，不再自动创立/招募/结算</summary>
        public static void EnableSectSystemCallBack(bool newValue)
        {
            EnableSectSystem = newValue;
            if (!newValue)
            {
                try { Code.Sect.SectManager.ClearRuntime(); } catch { }
            }
            try { DSDebug.Verbose("[GeneCultivation] 异能组织系统: " + (newValue ? "开" : "关")); } catch { }
        }

        /// <summary>死亡即时清理开关回调（v0.46.0）</summary>
        public static void EnableDeathImmediateCleanupCallBack(bool newValue)
        {
            EnableDeathImmediateCleanup = newValue;
            try { DSDebug.Verbose("[GeneCultivation] 死亡即时清理: " + (newValue ? "开" : "关")); } catch { }
        }

        /// <summary>超能能量条开关回调（v0.56.0）：通知 UI 层统一收条，Core 不直接引用 UI</summary>
        public static void EnableAbilityEnergyBarCallBack(bool newValue)
        {
            EnableAbilityEnergyBar = newValue;
            try { OnAbilityEnergyBarSettingChanged?.Invoke(); } catch { }
            try { DSDebug.Verbose("[GeneCultivation] 超能能量条: " + (newValue ? "开" : "关")); } catch { }
        }

        /// <summary>特效分级降级开关回调（v0.46.1）</summary>
        public static void EnableFxTieringCallBack(bool newValue)
        {
            EnableFxTiering = newValue;
            try { DSDebug.Verbose("[GeneCultivation] 特效分级降级: " + (newValue ? "开" : "关")); } catch { }
        }

        /// <summary>性能探针开关回调（v0.46.2）</summary>
        public static void EnablePerfProbeCallBack(bool newValue)
        {
            EnablePerfProbe = newValue;
            // PerfProbe.Enabled 是只读属性，直接读取 GeneCultivationConfig.EnablePerfProbe，不需要赋值
            try { DSDebug.Verbose("[GeneCultivation] 性能探针: " + (newValue ? "开" : "关")); } catch { }
        }

        /// <summary>字体倍率回调（v0.26.29）</summary>
        public static void UiFontScaleCallBack(float newValue)
        {
            UiFontScale = Mathf.Clamp(newValue, 1f, MaxFontScale);
        }

        /// <summary>把逻辑字号按倍率放大（钳 1~5 倍；结果至少 6，避免缩成不可读）</summary>
        public static int ScaleFont(int fontSize)
        {
            if (fontSize <= 0) return fontSize;
            float scale = Mathf.Clamp(UiFontScale, 1f, MaxFontScale);
            if (scale <= 1.001f) return fontSize;
            return Mathf.Max(6, Mathf.RoundToInt(fontSize * scale));
        }

        // === 自动收藏回调（按境界分开）===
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

        // === 修炼系统回调 ===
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

        // === 世界交互回调 ===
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


        // ============================================================
        //  文本输入解析（v0.59.26）
        //  NML 的配置控件只有三种：SWITCH / SLIDER / TEXT。
        //  滑块的问题不在"能不能调"，而在"调不准"：0~5000 的滑块里找一个 200，
        //  或者 0~0.1 的滑块里落一个 0.01，手是拖不出来的；还有很多项本质是
        //  "年数 / 点数 / 阈值 / 次数"，天然该直接输入。
        //  这些项改成 TEXT，回调收到 string，在这里统一解析：
        //    - 空串 → 回落默认值
        //    - 容忍全角句号/中文逗号、前后空格、百分号
        //    - 解析失败 → 回落默认值（不抛异常，不让配置界面卡死）
        // ============================================================

        /// <summary>解析文本数值；失败或空串用 fallback，最后按 [min,max] 钳制。</summary>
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

        /// <summary>解析百分比文本（"2" 或 "2%" 都按 2% 处理），返回比例值。</summary>
        private static float ParsePercent(string pText, float pFallbackPercent, float pMinPercent, float pMaxPercent)
        {
            string t = pText == null ? null : pText.Trim();
            if (!string.IsNullOrEmpty(t) && t.EndsWith("%")) t = t.Substring(0, t.Length - 1);
            return ParseNum(t, pFallbackPercent, pMinPercent, pMaxPercent) / 100f;
        }

        // === UI设置回调 ===

        // === 修炼参数回调 ===
        public static void DifficultyScaleCallBack(float newValue)
        {
            DifficultyScale = Mathf.Clamp(newValue, 0.5f, 3.0f);
        }

        public static void CultivationRateMultiplierCallBack(float newValue)
        {
            CultivationRateMultiplier = newValue;
        }

        /// <summary>
        /// TEXT 输入：支持两种写法——"2%"（百分比）或 "0.02"（比例）。
        /// 不带 % 一律按比例解析，这样老存档里存的 0.01 迁移过来不会被误读成 0.01%。
        /// </summary>
        public static void MortalAwakenChanceCallBack(string newValue)
        {
            string t = newValue == null ? null : newValue.Trim();
            MortalAwakenChance = (!string.IsNullOrEmpty(t) && t.EndsWith("%"))
                ? ParsePercent(t, 1f, 0f, 50f)          // 0 ~ 50%
                : ParseNum(t, 0.01f, 0f, 0.5f);         // 0 ~ 0.5（比例）
        }

        /// <summary>觉醒人口占比上限回调（v0.26.31）</summary>
        public static void MaxAwakenedRatioCallBack(float newValue)
        {
            MaxAwakenedRatio = Mathf.Clamp(newValue, 0f, 1f);
        }

        // === 信仰系统回调（v0.56.3：六档信徒 + 殉道）===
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

        /// <summary>突破阶位上限回调：滑块值取整并夹到 0–13，0 = 不限制。</summary>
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

        /// <summary>岩浆冷却年限回调（v0.26.82）</summary>
        /// <summary>v0.27.10：境界压制开关</summary>
        public static void EnableRealmSuppressionCallBack(bool newValue)
        {
            EnableRealmSuppression = newValue;
        }

        /// <summary>v0.27.10：能量吸收开关</summary>
        public static void EnableEnergyAbsorbCallBack(bool newValue)
        {
            EnableEnergyAbsorb = newValue;
        }

        /// <summary>v0.28.44：虫族觉醒开关回调</summary>
        public static void EnableZergAwakeningCallBack(bool newValue)
        {
            EnableZergAwakening = newValue;
        }

        /// <summary>法阵强度回调（v0.28.2）</summary>
        public static void MagicCircleStrengthCallBack(float newValue)
        {
            MagicCircleStrength = Mathf.Clamp(newValue, 0f, 2f);
        }

        public static void LavaCoolYearsCallBack(string newValue)
        {
            LavaCoolYears = ParseNum(newValue, 2f, 0f, 10000f);
        }

        /// <summary>自动移入圣所开关回调（v0.26.106）</summary>
        public static void AutoSanctuaryOnOvergodCallBack(bool newValue)
{
            AutoSanctuaryOnOvergod = newValue;
}


        public static void TurbulenceDecayRateCallBack(string newValue)
        {
            TurbulenceDecayRate = ParseNum(newValue, 5f, 0f, 1000f);
        }

        // === 调试设置回调 ===
        public static void EnableVerboseLogCallBack(bool newValue)
        {
            EnableVerboseLog = newValue;
            DSDebug.EnableVerboseLog = newValue;
        }

        // === 基因编辑器调试模式回调 ===
        public static void EnableGeneEditorDebugCallBack(bool newValue)
        {
            EnableGeneEditorDebug = newValue;
        }

        /// <summary>v0.59.39：性能诊断面板开关回调（手机端唯一入口）</summary>
        public static void ShowPerfPanelCallBack(bool newValue)
        {
            ShowPerfPanel = newValue;
            try { DSDebug.Verbose("[GeneCultivation] 性能诊断面板: " + (newValue ? "开" : "关")); } catch { }
        }

    }

    /// <summary>
    /// 配置管理器（兼容层）
    /// 所有配置值实际存储在GeneCultivationConfig中，NML自动管理持久化
    /// 此类保留是为了兼容现有代码，所有静态属性都转发到GeneCultivationConfig
    /// </summary>
    public static class DSConfigManager
    {
        // ============================================================
        //  兼容属性（转发到GeneCultivationConfig）
        // ============================================================

        // === 称号和境界后缀 ===
        public static bool EnableTitleSuffix
        {
            get => GeneCultivationConfig.EnableTitleSuffix;
            set => GeneCultivationConfig.EnableTitleSuffix = value;
        }

        // === 自动收藏（按境界分开）===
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

        // === 修炼系统 ===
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

        // === 世界交互 ===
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

        // === v0.18.7 补齐门面桥接（GeneCultivationConfig 字段 → DSConfigManager 属性）===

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

        // === UI设置 ===

        public static string CurrentLanguage = "cz";

        // ============================================================
        //  兼容方法（空操作，NML自动管理持久化）
        // ============================================================

        /// <summary>加载配置（空操作，NML自动管理）</summary>
        public static void LoadConfig()
        {
            // NML原生配置系统自动加载和持久化，不需要手动操作
            DSDebug.Verbose("[GeneCultivation] 配置系统已初始化（NML原生配置）");
        }

    }
}

