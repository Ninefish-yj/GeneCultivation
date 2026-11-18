// ============================================================
// 文件: Effects/FormEffect.cs
// 归属: CombatFx（元素/形态演出门面，partial）
// 职责: 招式形态、角色职能与原型演出入口。
// ============================================================
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFx
    {
        public static void Play(FxForm pForm, Vector2 pPos, Color pColor, int pTier, string pElement = null)
        {
            FxChoreography.Play(pForm, pPos, pColor, pTier, pElement);
            VanillaBase(pPos, pColor, pTier, pElement);   // v0.28.91：原版特效兜底，确保一定看得见
        }

        public static void PlayForRole(Role pRole, Vector2 pPos, Color pColor, int pTier, string pElement)
        {
            try
            {
                switch (pRole)
                {
                    case Role.Heal:
                    case Role.Buff:
                        {
                            // 柔光上升 + 低频环，无碎裂无白闪
                            var ring = CombatFxCore.Spawn(ElementFxArt.Ring(pElement), pPos, 1f / 96f, 0.7f, FxLayer.Ground, 30);
                            if (ring != null)
                            {
                                ring.Sized(0.6f, 1.4f);
                                ring.Color(new Color(pColor.r, pColor.g, pColor.b, 0.55f), new Color(pColor.r, pColor.g, pColor.b, 0f));
                            }
                            int n = 3 + pTier / 2;
                            for (int i = 0; i < n; i++)
                            {
                                float ox = UnityEngine.Random.Range(-0.8f, 0.8f);
                                var m = CombatFxCore.Spawn(ElementFxArt.Sparks(pElement)[i % 3],
                                    pPos + new Vector2(ox, -0.2f), 1f / 32f, 0.9f, FxLayer.Top, 18);
                                if (m == null) continue;
                                m.Sized(0.16f, 0.05f);
                                m.Color(new Color(pColor.r, pColor.g, pColor.b, 0.85f), new Color(pColor.r, pColor.g, pColor.b, 0f));
                                m.Moving(new Vector2(0f, 1.1f), 0f, 1.2f, 0f);
                            }
                            break;
                        }
                    case Role.Shield:
                        {
                            // 波纹护壳：只允许环，不允许爆点
                            for (int i = 0; i < 2; i++)
                            {
                                var r = CombatFxCore.Spawn(ElementFxArt.Ring(pElement), pPos, 1f / 96f, 0.5f + i * 0.15f, FxLayer.Behind, 24 - i);
                                if (r == null) continue;
                                r.Sized(0.8f + i * 0.3f, 1.2f + i * 0.4f);
                                r.Color(new Color(pColor.r, pColor.g, pColor.b, 0.5f), new Color(pColor.r, pColor.g, pColor.b, 0f));
                            }
                            break;
                        }
                    case Role.Summon:
                    case Role.Domain:
                        {
                            // 地面纹路 + 缓升粒子；禁止集中线/碎裂
                            SigilDomain(pPos, pElement, pColor, pTier, 1.2f + pTier * 0.25f, 1.4f);   // v0.28.69：场域法阵按半径铺开
                            int n = 4 + pTier;
                            for (int i = 0; i < n; i++)
                            {
                                float ang = Mathf.PI * 2f / n * i;
                                Vector2 sp = pPos + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * (1.2f + pTier * 0.05f);
                                var m = CombatFxCore.Spawn(ElementFxArt.Sparks(pElement)[i % 3], sp, 1f / 32f, 0.85f, FxLayer.Over, 16);
                                if (m == null) continue;
                                m.Sized(0.14f, 0.04f);
                                m.Color(new Color(pColor.r, pColor.g, pColor.b, 0.8f), new Color(pColor.r, pColor.g, pColor.b, 0f));
                                m.Moving(new Vector2(0f, 0.8f), 0f, 1f, 0f);
                            }
                            break;
                        }
                    case Role.Mobility:
                        {
                            Focus(pPos, pColor, pTier, pElement, 1.2f);
                            try { CombatFxManga.Poof(pPos, pColor); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }   // v0.28.96：接上原本没被调用的 Poof
                            var dashRing = CombatFxCore.Spawn(ElementFxArt.Ring(pElement), pPos, 1f / 96f, 0.3f, FxLayer.Ground, 22);
                            if (dashRing != null)
                            {
                                dashRing.Sized(0.5f, 0.9f);
                                dashRing.Color(new Color(pColor.r, pColor.g, pColor.b, 0.4f), new Color(pColor.r, pColor.g, pColor.b, 0f));
                            }
                            break;
                        }
                    default:
                        Play(FxForm.Heavy, pPos, pColor, pTier, pElement);
                        break;
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        public static void VanillaBase(Vector2 pPos, Color pColor, int pTier, string pElement)
        {
            try
            {
                if (World.world == null) return;
                if (pTier < 6) return;   // v0.29.1：低阶不再叠原版爆炸，降低光污染
                // v0.33.2：彻底移除原版 cast_top_*（竖向红色/蓝色光柱，丑且不合语境）→ 只用爆炸型
                string fx = pTier >= 12 ? "fx_plasma_ball_explosion" : "fx_fireball_explosion";
                EffectsLibrary.spawnAt(fx, new Vector3(pPos.x, pPos.y, 0f), Mathf.Lerp(0.35f, 0.85f, Mathf.Clamp01(pTier / 13f)));
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>v0.28.91：用**原版特效系统**播一层（保证可见，不依赖我们自定义排序层/精灵）。
        /// 自家图元负责形状，原版负责"一定看得见"。</summary>
        /// <summary>
        /// v0.35.0：**受击专用**演出（与"施法/被动/突破"完全分开）。
        /// 特征：短、碎、向外炸的小火花 + 一圈急促冲击环 + 地面裂纹，没有光束/纹章/白闪。
        /// </summary>
        public static void PlayHit(Vector2 pPos, Color pColor, int pTier, float pDamage)
        {
            try
            {
                int tier = Mathf.Clamp(pTier, 1, 13);
                float s = 0.55f + tier * 0.055f;
                int sparks = pDamage >= 800f ? 7 : 4;
                for (int i = 0; i < sparks; i++)
                {
                    float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    var p = FxEase.SpawnEased(CombatFxArt.Sparks[i % CombatFxArt.Sparks.Length],
                        pPos, 0.05f, 0.22f, FxLayer.Top, 30, pColor, 0.03f, 0.01f, 0.1f);
                    if (p == null) continue;
                    p.Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * (1.6f + s), 0f, 0.2f, 0f);
                }
                FxEase.Ring(CombatFxArt.Shocks[0], pPos, 0.06f, 0.20f, FxLayer.Top, 16, pColor, 0.35f, 0.9f * s);
                // 地面小裂纹（受击落地感），与施法的纹章不同
                FxEase.SpawnEased(CombatFxArt.Crack, pPos, 0.05f, 0.35f, FxLayer.Ground, 4,
                    new Color(0.30f, 0.26f, 0.24f, 0.65f), 0.35f, 0.8f * s, 0f);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }
}
