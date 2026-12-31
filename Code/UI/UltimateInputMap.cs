using System.Collections.Generic;

namespace Code.UI
{
    /// <summary>
    /// 终极技专用键位纯映射（无 UnityEngine 依赖，可进无头单测）。
    ///
    /// 2026-12-28 拍板 A1：终极技用独立槽位 / 专用键，不占用现有 9 个技巧槽。
    /// 现役技巧栏占用键（见 <see cref="TechniqueBar"/>）：1~9 / 0 释放技巧、R 开技巧库、F8 演武、F9 决斗台。
    /// 桌面端专用键定为 <see cref="DedicatedKeyLabel"/>（E）；该标签在技巧栏占用集合之外，键位不冲突。
    /// </summary>
    public static class UltimateInputMap
    {
        /// <summary>桌面端终极技专用键标签（UI 层映射为 UnityEngine.KeyCode.E）。</summary>
        public const string DedicatedKeyLabel = "E";

        /// <summary>技巧栏已占用的键标签（含 1~9、0、R、F8、F9）。</summary>
        private static readonly string[] BarKeyArray =
        {
            "1", "2", "3", "4", "5", "6", "7", "8", "9", "0", "R", "F8", "F9",
        };

        /// <summary>技巧栏已占用键只读视图。</summary>
        public static IReadOnlyList<string> BarKeys { get { return BarKeyArray; } }

        /// <summary>专用键是否不在技巧栏占用集合内（即不与技巧栏键位冲突）。</summary>
        public static bool DedicatedKeyIsFree()
        {
            return !IsBarKey(DedicatedKeyLabel);
        }

        /// <summary>该标签是否为技巧栏已占用键。</summary>
        public static bool IsBarKey(string pLabel)
        {
            if (string.IsNullOrEmpty(pLabel)) return false;
            for (int i = 0; i < BarKeyArray.Length; i++)
            {
                if (string.Equals(BarKeyArray[i], pLabel, System.StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }
    }
}
