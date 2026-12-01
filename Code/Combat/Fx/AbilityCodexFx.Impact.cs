using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class AbilityCodexFx
    {
        /// <summary>
        /// 形态专属的二次表现。
        ///
        /// 改前九种形态走完各自的 Spawn 之后，全都汇入同一段 SpawnImpact：
        /// 一个环 + 一次震屏 + 一张残留贴花。结果是 396 条超能被打中时的
        /// 反馈完全一致，玩家分辨不出"被箭射中"和"被刀劈中"。
        /// 这里按形态各补一层只有它才有的痕迹。
        /// </summary>
        private static void PatternImpact(Actor pCaster, Vector2 pPos, Color pTint,
            CodexStageFx pFx, float pScale, float pTime, AbilityFxPattern pPattern)
        {
            if (pFx == null) return;
            switch (pPattern)
            {
                case AbilityFxPattern.Projectile: SpawnSpall(pCaster, pPos, pTint, pFx, pScale, pTime); break;
                case AbilityFxPattern.Slash: SpawnSecondCut(pCaster, pPos, pTint, pFx, pScale, pTime); break;
                case AbilityFxPattern.Beam: SpawnScorchLine(pCaster, pPos, pTint, pFx, pScale, pTime); break;
                case AbilityFxPattern.Chain: SpawnChainTail(pPos, pTint, pFx, pScale, pTime); break;
                case AbilityFxPattern.Wave: SpawnWaveEcho(pPos, pTint, pFx, pScale, pTime); break;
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
    }
}
