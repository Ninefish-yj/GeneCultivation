
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 技巧层招式信封（#496）：招式主形态只由技巧（CodexSkill：Pattern/Art/SecondaryArt/Rgb/Power/Radius）
    /// × 段位 × 境界推导，不再读旧 1188 条目规格表 <see cref="AbilityCodexFxSpecs"/>。
    /// 旧 1188 图元与规格归领域持续场域（<see cref="DomainFieldVisual"/>）与随身小粒子轨迹（<see cref="CodexMoteTrail"/>）。
    ///
    /// 输出仍是 <see cref="CodexStageFx"/>，目的是复用既有形态分派与细节层，语义上它是「技巧层基准」，
    /// 不是「条目 × 段位」的 1188 数据：Residue/Ambient/Terrain 一律为 0，
    /// 招式落地不再留符文贴花（受击点出现法阵的旧成因之一）。
    /// </summary>
    internal static class TechniqueFxProfile
    {
        /// <summary>按技巧形态给出可见量级；Play 内再乘境界/威力/半径系数。</summary>
        internal static CodexStageFx Of(string pEntryId, int pStage, CodexSkill pSkill, AbilityCodexEntry pEntry)
        {
            int stage = Mathf.Clamp(pStage, 1, 3);
            AbilityFxPattern pattern = pSkill != null
                ? pSkill.Pattern
                : (pEntry != null ? pEntry.Pattern : AbilityFxPattern.Burst);

            float stageK = 1f + (stage - 1) * 0.24f;
            float power = pSkill != null && pSkill.Power > 0f ? Mathf.Clamp(pSkill.Power, 0.45f, 2f) : 1f;
            float k = power * stageK;

            float size0, size1, life, spin, alpha0, alpha1;
            float windup, charge, release, impact, settle;
            int count, shake;

            switch (pattern)
            {
                case AbilityFxPattern.Projectile:
                    windup = .05f; charge = .10f; release = .34f; impact = .18f; settle = .30f;
                    size0 = .18f; size1 = .58f; life = .62f; spin = 0f; count = 1; alpha0 = .95f; alpha1 = 0f; shake = 1;
                    break;
                case AbilityFxPattern.Slash:
                    windup = .04f; charge = .08f; release = .26f; impact = .14f; settle = .26f;
                    size0 = .30f; size1 = .92f; life = .44f; spin = 240f; count = 2; alpha0 = .95f; alpha1 = 0f; shake = 1;
                    break;
                case AbilityFxPattern.Beam:
                    windup = .05f; charge = .10f; release = .30f; impact = .16f; settle = .30f;
                    size0 = .16f; size1 = .48f; life = .52f; spin = 0f; count = 1; alpha0 = .92f; alpha1 = 0f; shake = 1;
                    break;
                case AbilityFxPattern.Chain:
                    windup = .05f; charge = .10f; release = .30f; impact = .16f; settle = .28f;
                    size0 = .18f; size1 = .58f; life = .52f; spin = 0f; count = 2; alpha0 = .92f; alpha1 = 0f; shake = 1;
                    break;
                case AbilityFxPattern.Wave:
                    windup = .06f; charge = .12f; release = .34f; impact = .20f; settle = .40f;
                    size0 = .26f; size1 = 1.02f; life = .82f; spin = 0f; count = 2; alpha0 = .92f; alpha1 = 0f; shake = 1;
                    break;
                case AbilityFxPattern.Field:
                    // 领域形态的招式落点只做克制的一层贴地铺展；真正的持续场域由 DomainFieldVisual 按 1188 规格展开。
                    windup = .07f; charge = .14f; release = .36f; impact = .22f; settle = .50f;
                    size0 = .22f; size1 = .82f; life = 1.0f; spin = 26f; count = 1; alpha0 = .80f; alpha1 = 0f; shake = 1;
                    break;
                case AbilityFxPattern.Summon:
                    windup = .08f; charge = .16f; release = .40f; impact = .24f; settle = .55f;
                    size0 = .24f; size1 = .88f; life = 1.05f; spin = 18f; count = 1; alpha0 = .90f; alpha1 = 0f; shake = 2;
                    break;
                case AbilityFxPattern.Attach:
                    windup = .04f; charge = .08f; release = .24f; impact = .12f; settle = .45f;
                    size0 = .16f; size1 = .52f; life = .85f; spin = 90f; count = 1; alpha0 = .85f; alpha1 = .05f; shake = 0;
                    break;
                case AbilityFxPattern.Buff:
                    windup = .05f; charge = .10f; release = .30f; impact = .16f; settle = .50f;
                    size0 = .22f; size1 = .86f; life = .90f; spin = 40f; count = 1; alpha0 = .85f; alpha1 = 0f; shake = 0;
                    break;
                default:
                    windup = .05f; charge = .10f; release = .28f; impact = .16f; settle = .30f;
                    size0 = .20f; size1 = .86f; life = .58f; spin = 70f; count = 3; alpha0 = .95f; alpha1 = 0f; shake = 2;
                    break;
            }

            // Ring0/Ring1 只被细节层当铺展半径基准；统一按 size1 派生，避免技巧层再背 1188 环径。
            float ring0 = size1 * (0.55f + 0.10f * (stage - 1));
            float ring1 = size1 * (1.05f + 0.22f * (stage - 1));

            float[] p =
            {
                windup, charge, release, impact, settle,
                size0 * k, size1 * k, alpha0, alpha1, life * (1f + (stage - 1) * 0.10f),
                spin, count, ring0 * k, ring1 * k,
                0f,                       // HitStop：技巧层不顿帧
                1f, 1f,                   // Brightness / Intensity
                0f, 0f,                   // PulseFreq / WaveAmp
                1f, 1f,                   // LengthScale / WidthScale
                0f, 0f,                   // Curve / Twist
                0f, 0f, 0f, 0f,           // Ballistic / Homing / Arc / CurveBend
                1f,                       // Blend = Auto
                0f                        // Anchor = Center
            };

            uint rgb = pSkill != null && pSkill.Rgb != 0u
                ? pSkill.Rgb
                : (pEntry != null ? pEntry.Rgb : 0xFFFFFFu);

            // Residue/Terrain/Ambient 归零：招式落地不留符文贴花、不改地形、不起环境杂件。
            return new CodexStageFx(pEntryId, stage, string.Empty, string.Empty,
                1f, 1f, rgb, false, p, string.Empty, shake, 0, 0, 0);
        }
    }
}
