// ============================================================
// 文件: Effects/ParticleEffect.cs
// 归属: CombatFx（元素/形态演出门面，partial）
// 职责: 碎裂、聚焦、冲击波与网点。
// ============================================================
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFx
    {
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
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        public static void Focus(Vector2 pPos, Color pColor, int pTier, string pElement, float pScale = 1.6f)
        {
            // v0.37.2: "集中线"改成真正的冲击波——两圈由内向外扩散的环，不再画放射白线
            Shockwave(pPos, pColor, pTier, pScale);
            Shockwave(pPos, pColor, pTier, pScale * 0.62f);
        }

        /// <summary>
        /// v0.37.2: 冲击波（扩散环）。半径从 0.2 格扩到 pScale，0.45 秒内淡出，两层厚度不同。
        /// 这才是"爆炸/重击"该有的形状：环向外推，而不是从中心射出一堆直线。
        /// </summary>
        public static void Shockwave(Vector2 pPos, Color pColor, int pTier, float pScale = 1.6f)
        {
            try
            {
                float s0 = Mathf.Clamp(pScale, 0.4f, 3.2f);
                FxEase.Ring(CombatFxArt.Shocks[1], pPos, 0.06f, 0.45f, FxLayer.Top, 18,
                    new Color(pColor.r, pColor.g, pColor.b, 0.55f), s0 * 0.22f, s0);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        public static void Halftone(Vector2 pPos, Color pColor, float pRadius)
        {
            // v0.30.7：网点底纹已停用——大面积圆点非常抢眼、把画面糊成灰底，用户明确不要
            return;
        }
    }
}
