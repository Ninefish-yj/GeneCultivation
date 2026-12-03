using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class AbilityCodexFx
    {
        /// <summary>
        /// 命中段二次表现：先铺一层跨形态共享的贴地落地底盘（落地环扩散 + 落地烟尘），
        /// 再按形态各补一层只有它才有的痕迹。
        ///
        /// 改前九种形态走完各自的 Spawn 之后，全都汇入同一段 SpawnImpact：
        /// 一个环 + 一次震屏 + 一张残留贴花。结果是 396 条超能被打中时的
        /// 反馈完全一致，玩家分辨不出"被箭射中"和"被刀劈中"。
        /// 共享底盘负责"砸在地上"的贴地冲击感；形态痕迹负责分辨命中方式。
        /// </summary>
        private static void PatternImpact(Actor pCaster, Vector2 pPos, Color pTint,
            CodexStageFx pFx, float pScale, float pTime, AbilityFxPattern pPattern)
        {
            if (pFx == null) return;
            SpawnGroundLanding(pPos, pTint, pFx, pScale, pTime);
            switch (pPattern)
            {
                case AbilityFxPattern.Projectile: SpawnSpall(pCaster, pPos, pTint, pFx, pScale, pTime); break;
                case AbilityFxPattern.Slash: SpawnSecondCut(pCaster, pPos, pTint, pFx, pScale, pTime); break;
                case AbilityFxPattern.Beam: SpawnScorchLine(pCaster, pPos, pTint, pFx, pScale, pTime); break;
                case AbilityFxPattern.Chain: SpawnChainTail(pPos, pTint, pFx, pScale, pTime); break;
                case AbilityFxPattern.Wave: SpawnWaveEcho(pPos, pTint, pFx, pScale, pTime); break;
                case AbilityFxPattern.Field: SpawnFieldRing(pPos, pTint, pFx, pScale, pTime); break;
                case AbilityFxPattern.Buff: SpawnBuffAura(pPos, pTint, pFx, pScale, pTime); break;
            }
        }

        /// <summary>投射物：沿来向反溅三片碎屑，证明"是被东西打中的"。</summary>
        private static void SpawnSpall(Actor pCaster, Vector2 pPos, Color pTint,
            CodexStageFx pFx, float pScale, float pTime)
        {
            Sprite frag = CombatFxArt.AtomShard ?? CombatFxArt.HandCrack;
            if (frag == null) return;
            Vector2 dir = pCaster != null ? pPos - FxAnchors.Of(pCaster, pPos) : Vector2.up;
            if (dir.sqrMagnitude < 0.0001f) dir = Vector2.up;
            dir.Normalize();
            float baseAng = Mathf.Atan2(dir.y, dir.x) + Mathf.PI;
            for (int i = 0; i < 3; i++)
            {
                float ang = baseAng + (i - 1) * 0.42f;
                Vector2 off = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang) * 0.6f)
                    * (0.30f + i * 0.10f) * Mathf.Max(0.6f, pScale);
                CombatFxParticle p = CombatFxCore.Spawn(frag, pPos + off, Px,
                    0.30f * Mathf.Max(0.6f, pTime), FxLayer.Over, 36 + i);
                if (p == null) continue;
                p.Delay = pFx.ImpactDelay + 0.02f * i;
                p.Sized(0.11f * pScale, 0.015f);
                ApplyFade(p, pTint, 0.85f, 0f);
                p.Spin = (i - 1) * 110f;
            }
        }

        /// <summary>斩击：补一刀反向残弧，让"一刀"读成"两刀交错"。</summary>
        private static void SpawnSecondCut(Actor pCaster, Vector2 pPos, Color pTint,
            CodexStageFx pFx, float pScale, float pTime)
        {
            Sprite arc = CombatFxArt.AtomCrescent;
            if (arc == null) return;
            Vector2 from = pCaster != null ? FxAnchors.Of(pCaster, pPos) : pPos;
            Vector2 d = pPos - from;
            float ang = d.sqrMagnitude > 0.0001f ? Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg : 0f;
            CombatFxParticle p = SpawnArt(pPos + d.normalized * 0.1f, arc, null, 15f, false,
                0.26f * Mathf.Max(0.6f, pTime), FxLayer.Top, 37, Px);
            if (p == null) return;
            p.Delay = pFx.ImpactDelay + 0.055f;
            p.Rot = ang + 22f;
            p.Sized(pScale * 0.55f, pScale * 0.92f);
            ApplyEnvelope(p, pTint, 0.90f, 0f);
            p.Spin = -260f;
        }

        /// <summary>光束：在射线路径上留一条焦痕，否则"贯穿"没有落地证据。</summary>
        private static void SpawnScorchLine(Actor pCaster, Vector2 pPos, Color pTint,
            CodexStageFx pFx, float pScale, float pTime)
        {
            Sprite mark = CombatFxArt.HandScorch ?? CombatFxArt.HandCrack;
            if (mark == null || pCaster == null) return;
            Vector2 from = FxAnchors.Of(pCaster, pPos);
            Vector2 d = pPos - from;
            if (d.magnitude < 0.4f) return;
            CombatFxParticle p = CombatFxCore.Spawn(mark, (from + pPos) * 0.5f, Px,
                1.4f * Mathf.Max(0.6f, pTime), FxLayer.Ground, 8);
            if (p == null) return;
            p.Delay = pFx.ImpactDelay;
            p.Sized(d.magnitude * 0.9f, Mathf.Max(0.18f, 0.42f * pScale));
            p.YRatio = 0.45f;
            p.Rot = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg + 90f;
            ApplyFade(p, pTint, 0.55f, 0f);
        }

        /// <summary>连锁：末端补两圈错开的环，读成"电流还在往外窜"。</summary>
        private static void SpawnChainTail(Vector2 pPos, Color pTint,
            CodexStageFx pFx, float pScale, float pTime)
        {
            Sprite ring = CombatFxArt.Shocks != null && CombatFxArt.Shocks.Length > 1
                ? CombatFxArt.Shocks[1] : null;
            if (ring == null) return;
            for (int i = 0; i < 2; i++)
            {
                CombatFxParticle p = CombatFxCore.Spawn(ring, pPos, Px,
                    0.30f * Mathf.Max(0.6f, pTime), FxLayer.Ground, 21 + i);
                if (p == null) continue;
                p.Delay = pFx.ImpactDelay + i * 0.10f;
                p.Sized(pScale * (0.35f + i * 0.26f), pScale * (0.95f + i * 0.34f));
                ApplyFade(p, pTint, 0.70f - i * 0.22f, 0f);
                p.Spin = 0f;
            }
        }

        /// <summary>冲击波：中心补一圈余震，强调"波从这里发出来"。</summary>
        private static void SpawnWaveEcho(Vector2 pPos, Color pTint,
            CodexStageFx pFx, float pScale, float pTime)
        {
            Sprite ring = CombatFxArt.Shocks != null && CombatFxArt.Shocks.Length > 0
                ? CombatFxArt.Shocks[0] : null;
            if (ring == null) return;
            CombatFxParticle p = CombatFxCore.Spawn(ring, pPos, Px,
                0.45f * Mathf.Max(0.6f, pTime), FxLayer.Ground, 23);
            if (p == null) return;
            p.Delay = pFx.ImpactDelay + 0.12f;
            p.Sized(pScale * 0.25f, pScale * 1.30f);
            ApplyFade(p, pTint, 0.50f, 0f);
            p.Spin = 0f;
        }

        /// <summary>领域：落地补一圈边界轮廓环，证明"领域铺到这个范围"；中心已有光晕，此处只补外轮廓。</summary>
        private static void SpawnFieldRing(Vector2 pPos, Color pTint,
            CodexStageFx pFx, float pScale, float pTime)
        {
            Sprite ring = CombatFxArt.Shocks != null && CombatFxArt.Shocks.Length > 0
                ? CombatFxArt.Shocks[0]
                : (CombatFxArt.Rings != null && CombatFxArt.Rings.Length > 0
                    ? CombatFxArt.Rings[0] : null);
            if (ring == null) return;
            float ringLife = Mathf.Max(0.25f, (pFx.Impact + pFx.Settle * 0.6f) * pTime);
            CombatFxParticle p = CombatFxCore.Spawn(ring, pPos, Px,
                ringLife, FxLayer.Ground, 19);
            if (p == null) return;
            p.Delay = pFx.ImpactDelay;
            p.Sized(pScale * 0.30f, pScale * 1.10f);
            ApplyFade(p, pTint, 0.50f, 0f);
            p.Spin = 0f;
        }

        /// <summary>增益：上身补一道铺开光环，柔和不炸裂；中心光点与浮尘已在主形态，此处补轮廓光环。</summary>
        private static void SpawnBuffAura(Vector2 pPos, Color pTint,
            CodexStageFx pFx, float pScale, float pTime)
        {
            Sprite arc = CombatFxArt.AtomCrescent;
            if (arc == null) return;
            CombatFxParticle p = SpawnArt(pPos, arc, null, 15f, false,
                0.40f * Mathf.Max(0.6f, pTime), FxLayer.Over, 35, Px);
            if (p == null) return;
            p.Delay = pFx.ImpactDelay;
            p.Sized(pScale * 0.50f, pScale * 0.85f);
            ApplyEnvelope(p, pTint, 0.75f, 0f);
            p.Spin = 0f;
        }

        /// <summary>
        /// 落地段共享底盘：贴地扩散环 + 落地烟尘。
        /// 基础命中环（OnImpactPhase 的 Rings 闪光环）负责"打中了"，本层负责
        /// "砸在地上"的贴地冲击感；图元全部复用既有程序化图集（Shocks 细环 /
        /// Dust 柔点门面 DustPuff），不新造贴图与外部资源。
        /// 寿命/延迟/档位口径对齐既有落地段：环寿命取规格 Impact+Settle 信封，
        /// 尺寸系数对齐 SpawnWaveEcho/SpawnChainTail；烟尘复用 Detail 层 DustPuff。
        /// </summary>
        private static void SpawnGroundLanding(Vector2 pPos, Color pTint,
            CodexStageFx pFx, float pScale, float pTime)
        {
            // 贴地扩散环：细环 Shocks[0]（Chain/Wave 落地段同款），缺图回退 Rings[0]。
            Sprite ring = CombatFxArt.Shocks != null && CombatFxArt.Shocks.Length > 0
                ? CombatFxArt.Shocks[0]
                : (CombatFxArt.Rings != null && CombatFxArt.Rings.Length > 0
                    ? CombatFxArt.Rings[0] : null);
            if (ring != null)
            {
                float ringLife = Mathf.Max(0.22f, (pFx.Impact + pFx.Settle * 0.6f) * pTime);
                CombatFxParticle p = CombatFxCore.Spawn(ring, pPos, Px,
                    ringLife, FxLayer.Ground, 17);
                if (p != null)
                {
                    p.Delay = pFx.ImpactDelay;
                    p.Sized(pScale * 0.22f, pScale * 1.05f);
                    ApplyFade(p, pTint, 0.55f, 0f);
                    p.Spin = 0f;
                }
            }

            // 落地烟尘：复用既有 DustPuff 门面（Dust 柔点贴地上浮缓散）；
            // 计数/寿命对齐 Detail.Projectile/Summon 落地尘口径，高配 3 / 低配 2。
            DustPuff(pPos, pTint, pScale, Rich(3, 2), 0.7f * pTime);
        }
    }
}
