using System;
using System.Collections.Generic;
using Code.Core;
using Code.Data;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 平A接触演出：命中瞬间只在接触点留一簇极短火花，不改结算。
    /// 平A 频率远高于超能，故按施法者节流，且只对已绑定图鉴身份的修炼者生效，
    /// 避免原版凡人混战满屏闪。
    /// </summary>
    internal static class StrikeSpark
    {
        private const float ActorGap = 0.25f;
        private static readonly Dictionary<Actor, float> _last = new Dictionary<Actor, float>();

        internal static void OnAttack(AttackData pData)
        {
            try
            {
                Actor by = SimObjectAccess.GetActor(pData.initiator);
                Actor target = SimObjectAccess.GetActor(pData.target);
                if (by == null || target == null || !by.isAlive() || !target.isAlive()) return;
                if (!AbilityCodexIdentity.Has(by)) return;
                if (!Gate(by)) return;

                Vector2 hit = target.current_position;
                if (!CombatFxCore.OnScreen(hit, 0.4f)) return;

                int tier = CultivationData.GetRealmTier(by);
                Color tint = TierTint.Of(tier);

                Vector2 dir = hit - by.current_position;
                if (dir.sqrMagnitude < 0.0001f) dir = new Vector2(1f, 0f);
                dir.Normalize();

                // 接触白点：一闪即收，撑住"打到了"的第一眼。
                Sprite glint = CombatFxArt.Glint;
                var flash = CombatFxCore.Spawn(glint, hit, FxScale.Px(glint, 0.52f), 0.20f, FxLayer.Top, 8);
                if (flash != null)
                {
                    flash.Snap = true;
                    flash.Size0 = 0.55f;
                    flash.Size1 = 1.15f;
                    flash.Grad = FadeTo(tint, 0.95f);
                    flash.BlendMode = FxBlend.Additive;
                }

                // 星芒：单帧随机角度的爆点，补"顿挫"。
                Sprite[] stars = CombatFxArt.HitStars;
                if (stars != null && stars.Length > 0)
                {
                    var star = CombatFxCore.Spawn(stars, hit, FxScale.Px(stars[0], 0.7f), 0.24f, FxLayer.Top, 8);
                    if (star != null)
                    {
                        star.Snap = true;
                        star.Size0 = 0.70f;
                        star.Size1 = 1.35f;
                        star.Rot = UnityEngine.Random.Range(0f, 360f);
                        star.Grad = FadeTo(tint, 0.85f);
                        star.BlendMode = FxBlend.Additive;
                    }
                }

                // 两点溅射：沿击穿方向散开，速度小、寿命极短，只做"余劲"。
                Sprite[] sparks = CombatFxArt.Sparks;
                if (sparks != null && sparks.Length > 0)
                {
                    for (int i = 0; i < 2; i++)
                    {
                        var p = CombatFxCore.Spawn(sparks, hit + UnityEngine.Random.insideUnitCircle * 0.12f,
                            FxScale.Px(sparks[0], 0.34f), 0.22f, FxLayer.Top, 9);
                        if (p == null) continue;
                        float side = UnityEngine.Random.Range(-0.35f, 0.35f);
                        Vector2 v = new Vector2(dir.y, -dir.x) * side + dir * 0.55f;
                        p.Vel = v * 2.2f;
                        p.Drag = 1.6f;
                        p.Size0 = 0.50f;
                        p.Size1 = 0.10f;
                        p.Grad = FadeTo(tint, 0.90f);
                        p.BlendMode = FxBlend.Additive;
                    }
                }
            }
            catch (Exception ex)
            {
                DSDebug.Verbose("[StrikeSpark] " + ex.Message);
            }
        }

        private static bool Gate(Actor by)
        {
            float now = Time.realtimeSinceStartup;
            float last;
            if (_last.TryGetValue(by, out last) && now - last < ActorGap) return false;
            _last[by] = now;
            if (_last.Count > 4096) _last.Clear();
            return true;
        }

        private static Color[] FadeTo(Color c, float peak)
        {
            return new[]
            {
                new Color(c.r, c.g, c.b, peak),
                new Color(c.r, c.g, c.b, peak * 0.5f),
                new Color(c.r, c.g, c.b, 0f)
            };
        }
    }
}
