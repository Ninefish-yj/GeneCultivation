using UnityEngine;

namespace Code.UI
{
    /// <summary>
    /// 技能栏与状态条的共用布局：宽高、居中位置、缩放。
    /// 两处必须用同一套数字，否则状态条与技能栏会错位，所以集中在这里。
    /// </summary>
    internal static class TechniqueBarLayout
    {
        internal const int Slots = 9;
        internal const float Slot = 52f;
        internal const float Gap = 6f;
        internal const float Pad = 8f;
        internal const float Bottom = 34f;

        internal static float Scale
        {
            get { return Mathf.Clamp(Screen.height / 1080f, 0.8f, 1.9f); }
        }

        /// <summary>1 倍缩放下的整条宽高：用于按窗口宽度反算适配比例。</summary>
        internal static float BaseWidth { get { return Slots * Slot + (Slots - 1) * Gap + Pad * 2f; } }

        internal static float BaseHeight { get { return Slot + Pad * 2f; } }

        internal static float Width(float pScale)
        {
            return Slots * Slot * pScale + (Slots - 1) * Gap * pScale + Pad * 2f * pScale;
        }

        internal static float Height(float pScale)
        {
            return Slot * pScale + Pad * 2f * pScale;
        }

        internal static float X0(float pScale)
        {
            return (Screen.width - Width(pScale)) * 0.5f;
        }

        internal static float Y0(float pScale)
        {
            return Screen.height - Height(pScale) - Bottom * pScale;
        }
    }
}
