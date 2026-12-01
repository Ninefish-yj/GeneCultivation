using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class AbilityCodexFx
    {
        // ============================================================
        // 次级细节层分发
        //
        // 改前 396 条超能只 spawn 主美术 + 少量环，CombatFxArt 里现成的
        // 火花 / 碎屑 / 尘埃 / 命中星形 / 闪光 完全没用上，画面单薄。
        // 这里在既有主表现之外，为每种形态补一层只有它才有的细节。
        // ============================================================
        internal static void SpawnDetail(Actor pCaster, Vector2 pPos, Color pTint,
            CodexStageFx pFx, float pScale, float pTime, AbilityFxPattern pPattern)
        {
            if (pFx == null) return;
            // 细节层与命中反馈（SpawnImpact）同刻迸发，统一延迟到 ImpactDelay。
            CombatFxDirector.Schedule(pFx.ImpactDelay, delegate
            {
                try
                {
                    switch (pPattern)
                    {
                        case AbilityFxPattern.Burst: DetailBurst(pPos, pTint, pFx, pScale, pTime); break;
                        case AbilityFxPattern.Projectile: DetailProjectile(pCaster, pPos, pTint, pFx, pScale, pTime); break;
                        case AbilityFxPattern.Field: DetailField(pPos, pTint, pFx, pScale, pTime); break;
                        case AbilityFxPattern.Beam: DetailBeam(pCaster, pPos, pTint, pFx, pScale, pTime); break;
                        case AbilityFxPattern.Chain: DetailChain(pCaster, pPos, pTint, pFx, pScale, pTime); break;
                        case AbilityFxPattern.Slash: DetailSlash(pCaster, pPos, pTint, pFx, pScale, pTime); break;
                        case AbilityFxPattern.Wave: DetailWave(pPos, pTint, pFx, pScale, pTime); break;
                        case AbilityFxPattern.Summon: DetailSummon(pPos, pTint, pFx, pScale, pTime); break;
                        case AbilityFxPattern.Attach: DetailAttach(pCaster, pPos, pTint, pFx, pScale, pTime); break;
                        case AbilityFxPattern.Buff: DetailBuff(pCaster, pPos, pTint, pFx, pScale, pTime); break;
                    }
                }
                catch (System.Exception e)
                {
                    Code.Core.DSDebug.Verbose("[CodexFx] detail " + e.Message);
                }
            });
        }

        // ============================================================
        // 通用细节层工具（各 Pattern 共用，保证画风一致）
        // ============================================================

        /// <summary>高配满量 / 低配减半，控制粒子预算。</summary>
        internal static int Rich(int pRich, int pLow)
        {
            return Code.Core.GeneCultivationConfig.EnableRichFx ? pRich : pLow;
        }

        /// <summary>火花飞溅：径向散射的菱形/条形小火花，带重力与拖尾感。</summary>
        internal static void SparkBurst(Vector2 pPos, Color pTint, float pScale, int pCount,
            float pSpeed, float pLife, int pBaseOrder = 40)
        {
            Sprite[] sp = CombatFxArt.Sparks;
            if (sp == null || sp.Length == 0 || pCount <= 0) return;
            for (int i = 0; i < pCount; i++)
            {
                float ang = (i / (float)pCount) * Mathf.PI * 2f + Random.value * 0.55f;
                Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                Sprite s = sp[Random.Range(0, sp.Length)];
                CombatFxParticle p = CombatFxCore.Spawn(s, pPos, Px,
                    pLife * Random.Range(0.7f, 1.2f), FxLayer.Top, pBaseOrder + i);
                if (p == null) continue;
                p.Delay = Random.value * 0.03f;
                p.Sized(pScale * 0.06f, pScale * 0.014f);
                p.Moving(dir * pSpeed * Random.Range(0.7f, 1.3f), 0f, 2.6f, 6.5f);
                p.Color(new Color(1f, 1f, 1f, 0.95f), pTint, new Color(pTint.r, pTint.g, pTint.b, 0f));
                p.Spin = Random.Range(-300f, 300f);
                p.Blend(FxBlend.Additive);
                p.FaceVel = true;
            }
        }

        /// <summary>碎屑飞溅：噪声碎屑沿抛物线弹出、旋转、受重力下坠。</summary>
        internal static void DebrisBurst(Vector2 pPos, Color pTint, float pScale, int pCount,
            float pLife, int pBaseOrder = 42)
        {
            Sprite[] db = CombatFxArt.Debris;
            if (db == null || db.Length == 0 || pCount <= 0) return;
            for (int i = 0; i < pCount; i++)
            {
                float ang = Random.value * Mathf.PI * 2f;
                Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                Sprite s = db[Random.Range(0, db.Length)];
                CombatFxParticle p = CombatFxCore.Spawn(s, pPos, Px,
                    pLife * Random.Range(0.8f, 1.3f), FxLayer.Over, pBaseOrder + i);
                if (p == null) continue;
                p.Delay = Random.value * 0.04f;
                p.Sized(pScale * 0.10f, pScale * 0.03f);
                p.Moving(dir * Random.Range(1.5f, 3.4f) * Mathf.Max(0.5f, pScale), 0f, 1.8f, 9f);
                ApplyFade(p, pTint, 0.8f, 0f);
                p.Spin = Random.Range(-200f, 200f);
            }
        }

        /// <summary>尘埃：柔点缓慢上浮扩散，给爆发/落点铺一层"气浪"。</summary>
        internal static void DustPuff(Vector2 pPos, Color pTint, float pScale, int pCount,
            float pLife, int pBaseOrder = 15)
        {
            Sprite[] d = CombatFxArt.Dust;
            if (d == null || d.Length == 0 || pCount <= 0) return;
            for (int i = 0; i < pCount; i++)
            {
                float ang = Random.value * Mathf.PI * 2f;
                Vector2 off = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang))
                    * Random.Range(0.08f, 0.38f) * pScale;
                Sprite s = d[Random.Range(0, d.Length)];
                CombatFxParticle p = CombatFxCore.Spawn(s, pPos + off, Px,
                    pLife * Random.Range(0.9f, 1.45f), FxLayer.Ground, pBaseOrder + i);
                if (p == null) continue;
                p.Delay = Random.value * 0.06f;
                p.Sized(pScale * 0.12f, pScale * 0.34f);
                p.Moving(new Vector2(Random.Range(-0.2f, 0.2f), Random.Range(0.15f, 0.42f)),
                    0f, 1.4f, 0f);
                ApplyFade(p, pTint, 0.26f, 0f);
            }
        }

        /// <summary>白热核心：纯白贴图 + Additive，从内到外一记闪光，给爆发一个"亮心"。</summary>
        internal static void CoreFlash(Vector2 pPos, Color pTint, float pSize, float pLife)
        {
            Sprite w = CombatFxArt.White;
            if (w == null) return;
            CombatFxParticle p = CombatFxCore.Spawn(w, pPos, Px, pLife, FxLayer.Top, 39);
            if (p == null) return;
            p.Sized(pSize * 0.28f, pSize * 0.82f);
            Color white = new Color(1f, 1f, 1f, 0.92f);
            Color fade = new Color(pTint.r, pTint.g, pTint.b, 0f);
            p.Color(white, white, fade);
            p.Blend(FxBlend.Additive);
        }

        /// <summary>光晕闪光：漫画式大闪光（Glint/Burst），一瞬铺开再消散。</summary>
        internal static void GlowHalo(Vector2 pPos, Color pTint, float pSize, float pLife)
        {
            Sprite g = CombatFxArt.Glint != null ? CombatFxArt.Glint
                : (CombatFxArt.Burst != null ? CombatFxArt.Burst : null);
            if (g == null) return;
            CombatFxParticle p = CombatFxCore.Spawn(g, pPos, Px, pLife, FxLayer.Top, 38);
            if (p == null) return;
            p.Sized(pSize * 0.42f, pSize * 1.12f);
            ApplyFade(p, pTint, 0.72f, 0f);
            p.Spin = Random.Range(-40f, 40f);
            p.Blend(FxBlend.Additive);
        }

        /// <summary>命中星形：五角星向外崩散，白→主色→透明，强调"打实了"。</summary>
        internal static void HitStarBurst(Vector2 pPos, Color pTint, float pScale, int pCount,
            float pLife, int pBaseOrder = 41)
        {
            Sprite[] hs = CombatFxArt.HitStars;
            if (hs == null || hs.Length == 0 || pCount <= 0) return;
            for (int i = 0; i < pCount; i++)
            {
                float ang = Random.value * Mathf.PI * 2f;
                Vector2 off = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang))
                    * Random.Range(0.14f, 0.5f) * pScale;
                Sprite s = hs[Random.Range(0, hs.Length)];
                CombatFxParticle p = CombatFxCore.Spawn(s, pPos + off, Px,
                    pLife * Random.Range(0.6f, 0.95f), FxLayer.Top, pBaseOrder + i);
                if (p == null) continue;
                p.Delay = Random.value * 0.05f;
                p.Sized(pScale * 0.085f, pScale * 0.02f);
                p.Color(new Color(1f, 1f, 1f, 0.95f), pTint,
                    new Color(pTint.r, pTint.g, pTint.b, 0f));
                p.Spin = Random.Range(-360f, 360f);
                p.Blend(FxBlend.Additive);
            }
        }
    }
}
