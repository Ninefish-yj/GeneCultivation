// ============================================================
// 文件: Code/Integration/WorldfallBridge.cs
// 职责: Worldfall(S3COND2) 兼容层——检测其是否加载，
//       加载后隐藏本模组原生技能栏，技能交给 Worldfall 魔法面板显示
// 核实: 所有反射成员已对照 _refs/Worldfall/FirstPerson 反编译源码
//   FirstPerson.WorldBoxMod.Instance      WorldBoxMod.cs:3706  public static
//   FirstPerson.WorldBoxMod.IsFirstPerson WorldBoxMod.cs:3710  public instance
//   FirstPerson.WorldBoxMod.Host          WorldBoxMod.cs:3745  public instance (Actor)
//   FirstPerson.WorldBoxMod.Craft         WorldBoxMod.cs:23935 internal readonly
//   FirstPerson.Crafting.Open             Crafting.cs:522      public bool
//   FirstPerson.Crafting.Tab              Crafting.cs:525      public int
// 注意: NML 按 dll 名排序加载（GENECULTIVATION 在 S3COND2_WORLDFALL 之前），
//       若只在 OnModLoad 检测一次会永远查不到，故未命中时按 2 秒间隔重试。
// ============================================================

using System;
using System.Reflection;
using UnityEngine;

namespace Code.Integration
{
    /// <summary>Worldfall (S3COND2) 兼容层</summary>
    public static class WorldfallBridge
    {
        private const string WORLDFALL_MOD_TYPE = "FirstPerson.WorldBoxMod";
        private const float RETRY_INTERVAL = 2f;

        private static bool _loaded;
        private static bool _fatal;          // 找到了模组但 API 不符 → 不再重试
        private static float _nextScanTime;  // 未找到时的下次重试时间

        private static PropertyInfo _instanceProp;
        private static PropertyInfo _hostProp;
        private static PropertyInfo _isFPProp;
        private static FieldInfo _craftField;
        private static FieldInfo _openField;
        private static FieldInfo _tabField;

        // v0.40.1：把兼容检测从"模组加载期"延后到"世界跑起来之后"
        // 原因：NML 按 dll 名排序加载，我们在 Worldfall 之前；加载期反射它不但找不到，
        //       还可能提前触发它的静态初始化，拖慢加载。改为进场后延迟 6 秒、每 2 秒重试。
        private const float DEFER_SECONDS = 6f;
        private static float _deferAt = -1f;
        private static Actor _ctrlCache;
        private static float _ctrlCacheUntil;

        /// <summary>Worldfall 是否加载（纯读，不再驱动检测）</summary>
        public static bool IsLoaded
        {
            get { return _loaded; }
        }

        /// <summary>延迟检测驱动（由 CombatFxDirector.Tick 每帧调用；内部自带节流）</summary>
        public static void DeferredTick()
        {
            if (_loaded || _fatal) return;
            float now = Time.unscaledTime;
            if (_deferAt < 0f) { _deferAt = now + DEFER_SECONDS; return; }
            if (now < _deferAt) return;
            Check();
        }

        /// <summary>是否改用 Worldfall 面板显示技能（= 是否加载了 Worldfall）</summary>
        public static bool UseWorldfallPanel
        {
            get { return IsLoaded; }
        }

        /// <summary>Worldfall 当前操控的单位；不在第一人称时返回 null（结果缓存 0.5 秒）</summary>
        public static Actor GetControlledActor()
        {
            if (!IsLoaded) return null;
            float now = Time.unscaledTime;
            if (now < _ctrlCacheUntil) return _ctrlCache;

            Actor result = null;
            try
            {
                var inst = _instanceProp.GetValue(null);
                if (inst != null && (bool)_isFPProp.GetValue(inst))
                {
                    result = _hostProp.GetValue(inst) as Actor;
                }
            }
            catch { result = null; }

            _ctrlCache = result;
            _ctrlCacheUntil = now + 0.5f;
            return result;
        }

        /// <summary>打开 Worldfall 魔法面板（第 3 个标签页）</summary>
        public static void OpenMagicPanel()
        {
            if (!IsLoaded) return;
            try
            {
                var craft = GetCrafting();
                if (craft == null) return;
                _openField.SetValue(craft, true);
                _tabField.SetValue(craft, 3);
            }
            catch (Exception e)
            {
                Debug.LogError("[GeneCultivation] OpenMagicPanel failed: " + e.Message);
            }
        }

        /// <summary>关闭 Worldfall 面板</summary>
        public static void ClosePanel()
        {
            if (!IsLoaded) return;
            try
            {
                var craft = GetCrafting();
                if (craft == null) return;
                _openField.SetValue(craft, false);
            }
            catch { }
        }

        /// <summary>检测 Worldfall（未加载则安排重试；API 不符则不再重试）</summary>
        public static void Check()
        {
            if (_loaded || _fatal) return;
            _nextScanTime = Time.unscaledTime + RETRY_INTERVAL;

            try
            {
                var modType = FindModType();
                if (modType == null) return;   // Worldfall 还没加载，2 秒后重试

                _instanceProp = modType.GetProperty("Instance",
                    BindingFlags.Public | BindingFlags.Static);
                _hostProp = modType.GetProperty("Host",
                    BindingFlags.Public | BindingFlags.Instance);
                _isFPProp = modType.GetProperty("IsFirstPerson",
                    BindingFlags.Public | BindingFlags.Instance);
                _craftField = modType.GetField("Craft",
                    BindingFlags.NonPublic | BindingFlags.Instance); // internal readonly

                if (_instanceProp == null || _hostProp == null || _isFPProp == null || _craftField == null)
                {
                    _fatal = true;
                    Debug.LogError("[GeneCultivation] Worldfall detected but API mismatch");
                    return;
                }

                // Crafting 是 internal sealed，用字段类型拿 Open/Tab，省掉每次调用 GetField
                var craftType = _craftField.FieldType;
                _openField = craftType.GetField("Open", BindingFlags.Public | BindingFlags.Instance);
                _tabField = craftType.GetField("Tab", BindingFlags.Public | BindingFlags.Instance);
                if (_openField == null || _tabField == null)
                {
                    _fatal = true;
                    Debug.LogError("[GeneCultivation] Worldfall Crafting API mismatch (Open/Tab)");
                    return;
                }

                _loaded = true;
                Debug.Log("[GeneCultivation] Worldfall detected, skills will use its magic panel");

                // 检测成功即接入技能面板（内部幂等，失败只记日志不抛）
                try { WorldfallSkillRegistry.Init(); } catch { }
            }
            catch (Exception e)
            {
                _fatal = true;
                Debug.LogError("[GeneCultivation] Worldfall check failed: " + e.Message);
            }
        }

        /// <summary>在已加载程序集里找 FirstPerson.WorldBoxMod，找不到返回 null</summary>
        private static Type FindModType()
        {
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            for (int i = 0; i < assemblies.Length; i++)
            {
                var t = assemblies[i].GetType(WORLDFALL_MOD_TYPE);
                if (t != null) return t;
            }
            return null;
        }

        /// <summary>取 Worldfall 实例上的 Crafting 对象，取不到返回 null</summary>
        private static object GetCrafting()
        {
            var inst = _instanceProp.GetValue(null);
            if (inst == null) return null;
            return _craftField.GetValue(inst);
        }
    }
}
