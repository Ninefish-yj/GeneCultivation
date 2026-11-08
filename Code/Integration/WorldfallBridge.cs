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

        /// <summary>Worldfall 是否加载（未命中时按间隔重试，命中后只认一次）</summary>
        public static bool IsLoaded
        {
            get
            {
                if (_loaded) return true;
                if (!_fatal && Time.unscaledTime >= _nextScanTime) Check();
                return _loaded;
            }
        }

        /// <summary>是否改用 Worldfall 面板显示技能（= 是否加载了 Worldfall）</summary>
        public static bool UseWorldfallPanel
        {
            get { return IsLoaded; }
        }

        /// <summary>Worldfall 当前操控的单位；不在第一人称时返回 null</summary>
        public static Actor GetControlledActor()
        {
            if (!IsLoaded) return null;
            try
            {
                var inst = _instanceProp.GetValue(null);
                if (inst == null) return null;
                if (!(bool)_isFPProp.GetValue(inst)) return null;
                return _hostProp.GetValue(inst) as Actor;
            }
            catch
            {
                return null;
            }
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
