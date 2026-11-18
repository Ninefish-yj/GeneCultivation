// ============================================================
// 共享超能演出工具：单位体型缩放与神形显现。
// 旧标签驱动的整段超能演出已移除，图鉴演出统一由 AbilityCodexFx 负责。
// ============================================================
using System;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class AbilityFx
    {
        /// <summary>特效总开关（默认开；卡顿时可关）</summary>
        public static bool Enabled = true;

        /// <summary>单位体型缩放系数（ActorSize 0-17 / 13，Human=1.0，下限 0.3 防虫级过小）</summary>
        internal static float UnitScale(Actor a)
        {
            if (a == null || a.asset == null) return 1f;
            return Mathf.Max(0.3f, (float)a.asset.actor_size / 13f);
        }

        /// <summary>神形显现：金色半透明神祇虚影图元（程序化生成，零素材依赖）。</summary>
        public static Sprite[] PickDivineVision()
        {
            try
            {
                CombatFxArt.EnsureInit();
                if (CombatFxArt.DivineVision == null) return null;
                return new[] { CombatFxArt.DivineVision };
            }
            catch (Exception) { return null; }
        }
    }
}
