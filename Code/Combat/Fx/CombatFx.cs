// ============================================================
// 特效统一入口（v0.28.67）
// 目的：终结"特效调用散落在 10+ 文件、改一处漏三处"的结构问题。
// 新代码只允许调用本门面；旧代码逐步改为转发（本文件已接管
// FxChoreography 的编排入口与原素化图元）。
// ============================================================

using UnityEngine;

namespace Code.Combat.Fx
{
    public static class CombatFx
    {
        /// <summary>唯一编排入口：招式形态 + 原素 + 阶位 + 位置</summary>
        public static void Play(FxForm pForm, Vector2 pPos, Color pColor, int pTier, string pElement = null)
        {
            FxChoreography.Play(pForm, pPos, pColor, pTier, pElement);
        }

        /// <summary>原素碎裂（替代共用 MangaShatter）</summary>
        public static void Shatter(Vector2 pPos, Color pColor, int pTier, string pElement, float pRadius)
        {
            try
            {
                var p = CombatFxCore.Spawn(ElementFxArt.Shatter(pElement), pPos, 1f / 128f,
                    0.3f + Mathf.Min(0.25f, pTier * 0.015f), FxLayer.Ground, 60);
                if (p == null) return;
                p.Sized(pRadius * 0.8f, pRadius * 1.1f);
                p.Color(pColor, new Color(pColor.r, pColor.g, pColor.b, 0f));
                p.Rot = UnityEngine.Random.Range(0f, 360f);
            }
            catch (System.Exception) { }
        }

        /// <summary>原素集中线（替代共用 SpeedLine）</summary>
        public static void Focus(Vector2 pPos, Color pColor, int pTier, string pElement, float pScale = 1.6f)
        {
            try
            {
                var p = CombatFxCore.Spawn(ElementFxArt.Focus(pElement), pPos, 1f / 256f, 0.18f, FxLayer.Behind, 40);
                if (p == null) return;
                p.Sized(pScale, pScale);
                p.Color(new Color(pColor.r, pColor.g, pColor.b, 0.85f), new Color(pColor.r, pColor.g, pColor.b, 0f));
            }
            catch (System.Exception) { }
        }

        /// <summary>网点底纹（保留原版网点，但由门面统一发）</summary>
        public static void Halftone(Vector2 pPos, Color pColor, float pRadius)
        {
            try { CombatFxManga.HalftoneFloor(pPos, pColor, pRadius); } catch (System.Exception) { }
        }

        /// <summary>地面纹路</summary>
        public static void Sigil(Vector2 pPos, string pElement, Color pColor, int pTier, float pLife = 0.9f)
        {
            try { ElementSigilFx.Show(pPos, pElement, pColor, pTier, pLife); } catch (System.Exception) { }
        }
    }
}