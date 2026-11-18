// ============================================================
// 文件: Effects/SigilEffect.cs
// 归属: CombatFx（元素/形态演出门面，partial）
// 职责: 元素符印与领域法阵。
// ============================================================
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFx
    {
        public static void SigilDomain(Vector2 pPos, string pElement, Color pColor, int pTier, float pRadius, float pLife = 1.4f, string pCategory = null)
        {
            try { ElementSigilFx.ShowDomain(pPos, pElement, pColor, pTier, pRadius, pLife, pCategory); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        public static void Sigil(Vector2 pPos, string pElement, Color pColor, int pTier, float pLife = 0.9f, string pCategory = null)
        {
            try { ElementSigilFx.Show(pPos, pElement, pColor, pTier, pLife, pCategory); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }
}
