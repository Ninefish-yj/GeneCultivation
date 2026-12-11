
using System.Collections.Generic;
using Code.Data;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 领域展开持续场域（#420 方案 §3/§4 的实机落地，替代 #453 招式内挂铭文环的做法）。
    ///
    /// 只服务 <see cref="AbilityField.DomainVisual"/> == true 的场域（真正的领域展开）；
    /// 普通 Field 招式（DomainVisual=false）不再铺场域、不出法阵。
    /// 规格按境界区间选段（<see cref="AbilityDomainRules.VisualSpecStage"/>，不再随技能进化段走）：
    /// 盘片 + 逐环扩散 + 核心 + 环绕光点，节奏按脉冲周期重复，
    /// 锚点跟随 <see cref="AbilityField.CurrentAnchor"/>，半径取 <see cref="AbilityField.Radius"/>。
    /// </summary>
    internal static class DomainFieldVisual
    {
        private sealed class Handle
        {
            internal float Cooldown;
            /// <summary>字环剩余驻留时间；归零后重写一次，兼顾"长时间领域"与"跟随施法者移动"。</summary>
            internal float InscriptionLeft;
        }

        private static readonly Dictionary<AbilityField, Handle> _handles =
            new Dictionary<AbilityField, Handle>(24);
        private static readonly List<AbilityField> _stale = new List<AbilityField>(8);

        private const int MaxFields = 12;
        private const float PulseEvery = 1.15f;
        private const float FadeTail = 0.7f;
        private const float InscriptionEvery = 5.5f;

        internal static void Tick(float pDt)
        {
            if (pDt <= 0f) return;
            try
            {
                if (!Code.Core.PerfGovernor.FxAllowed) return;
                if (Code.Core.AnnualTickManager.IsHighSpeed) return;

                IReadOnlyList<AbilityField> fields = AbilitySystemManager.FieldsView;
                if (fields == null || fields.Count == 0)
                {
                    if (_handles.Count > 0) _handles.Clear();
                    return;
                }

                for (int i = 0; i < fields.Count; i++)
                {
                    AbilityField field = fields[i];
                    if (field == null || field.Ctx == null || !field.DomainVisual) continue;
                    Actor caster = field.Ctx.Caster;
                    if (caster == null || !caster.isAlive()) continue;
                    if (_handles.Count >= MaxFields && !_handles.ContainsKey(field)) continue;

                    Vector2 anchor = field.CurrentAnchor();
                    if (!CombatFxCore.OnScreen(anchor, field.Radius)) continue;

                    Handle h;
                    if (!_handles.TryGetValue(field, out h))
                    {
                        // 首个脉冲立刻起字环：领域展开的"落笔"要在开域瞬间看到。
                        h = new Handle { Cooldown = 0f, InscriptionLeft = 0f };
                        _handles[field] = h;
                    }

                    h.Cooldown -= pDt;
                    h.InscriptionLeft -= pDt;
                    // 收起段：不再发射新脉冲，让已有粒子自然淡出，避免关域瞬间整片消失。
                    if (field.Remaining <= FadeTail) continue;
                    if (h.Cooldown > 0f) continue;
                    h.Cooldown = PulseEvery;
                    Pulse(field, h, anchor);
                }

                Prune(fields);
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[DomainVisual] " + e.Message);
            }
        }

        internal static void Clear()
        {
            _handles.Clear();
            _stale.Clear();
        }

        private static void Prune(IReadOnlyList<AbilityField> pFields)
        {
            if (_handles.Count == 0) return;
            _stale.Clear();
            foreach (var kv in _handles)
            {
                AbilityField f = kv.Key;
                if (f == null || f.Remaining <= 0f || !Contains(pFields, f)) _stale.Add(f);
            }
            for (int i = 0; i < _stale.Count; i++) _handles.Remove(_stale[i]);
            _stale.Clear();
        }

        private static bool Contains(IReadOnlyList<AbilityField> pFields, AbilityField pField)
        {
            for (int i = 0; i < pFields.Count; i++)
                if (ReferenceEquals(pFields[i], pField)) return true;
            return false;
        }

        private static void Pulse(AbilityField pField, Handle pHandle, Vector2 pAnchor)
        {
            AbilityCodexEntry entry = pField.Ctx.Entry;
            if (entry == null) return;

            Actor caster = pField.Ctx.Caster;
            // 规格按境界区间选段（初成/进阶/登神·真神/超神封顶），不再随技能进化段 Stage 走。
            int stage = AbilityDomainRules.VisualSpecStage(AbilityDomainRules.TierOf(caster));
            CodexStageFx spec = AbilityCodexFxSpecs.Of(entry.Id, stage);
            Color tint = spec != null ? spec.Tint : RgbColor(entry.Rgb);
            float time = spec != null && spec.TimeMult > 0f ? spec.TimeMult : 1f;
            float radius = Mathf.Max(0.8f, pField.Radius);
            float spin = spec != null ? spec.Spin : 0f;
            int count = spec != null ? Mathf.Clamp(spec.Count, 2, 8) : 4;
            bool follow = pField.AnchorMode == AbilityAnchorMode.FollowCaster;

            // 盘片：领域主图元，常驻感的底；每轮重发一次，靠寿命自然淡入淡出。
            Sprite disc = spec != null ? AbilityCodexArt.TryResolve(spec.Art) : null;
            if (disc != null)
            {
                var p = CombatFxCore.Spawn(disc, pAnchor, 0.1f, 1.45f * time, FxLayer.Ground, 13);
                if (p != null)
                {
                    p.Sized(radius * 1.7f, radius * 1.9f);
                    Fade(p, tint, 0.55f);
                    p.Spin = spin * 0.35f;
                    BindFollow(p, follow, caster);
                }
            }

            // 外环：逐环扩散（近宽远窄交给贴地椭圆），读成"领域正往外铺"。
            Sprite ring = CombatFxArt.Shocks != null && CombatFxArt.Shocks.Length > 0
                ? CombatFxArt.Shocks[0]
                : (CombatFxArt.Rings != null && CombatFxArt.Rings.Length > 0 ? CombatFxArt.Rings[0] : null);
            if (ring != null)
            {
                var p = CombatFxCore.Spawn(ring, pAnchor, 0.1f, 1.15f * time, FxLayer.Ground, 15);
                if (p != null)
                {
                    p.Sized(radius * 0.55f, radius * 2.05f);
                    p.YRatio = 0.62f;
                    Fade(p, tint, 0.45f);
                    p.Spin = 0f;
                    BindFollow(p, follow, caster);
                }
            }

            // 核心：副图元或通用光核，暗色领域也不能是空的。
            Sprite core = spec != null ? AbilityCodexArt.TryResolve(spec.SubArt) : null;
            if (core == null) core = CombatFxArt.AtomOrb;
            if (core != null)
            {
                var p = CombatFxCore.Spawn(core, pAnchor + new Vector2(0f, 0.08f), 0.1f, 1.05f * time, FxLayer.Over, 26);
                if (p != null)
                {
                    p.Sized(radius * 0.30f, radius * 0.42f);
                    Fade(p, tint, 0.62f);
                    p.Spin = -spin * 0.6f;
                    BindFollow(p, follow, caster);
                }
            }

            // 环绕光点：按 1188 Count 铺在环带上，制造场域"有内容"的密度。
            Sprite moteArt = CombatFxArt.AtomSpark ?? (CombatFxArt.Sparks != null && CombatFxArt.Sparks.Length > 0
                ? CombatFxArt.Sparks[0] : null);
            if (moteArt != null)
            {
                for (int i = 0; i < count; i++)
                {
                    float ang = (Mathf.PI * 2f * i / count) + Random.Range(-0.12f, 0.12f);
                    float rr = radius * (0.62f + 0.22f * Random.value);
                    Vector2 at = pAnchor + new Vector2(Mathf.Cos(ang) * rr, Mathf.Sin(ang) * rr * 0.62f + 0.12f);
                    var p = CombatFxCore.Spawn(moteArt, at, 0.1f, Random.Range(0.75f, 1.15f) * time, FxLayer.Over, 24);
                    if (p == null) continue;
                    p.Sized(0.12f * (1f + 0.06f * stage), 0.04f);
                    Fade(p, tint, 0.70f);
                    p.Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * 0.35f, 0.22f, 0.9f, 0f);
                }
            }

            // 铭文环：领域专属（外环小篆 + 内环卢恩）。每 5.5s 重写一次——
            // 长时间领域不会半途丢环，跟随型领域也能让字环跟上新锚点（InscriptionRingFx 自带 0.55s 淡入淡出）。
            if (pHandle.InscriptionLeft <= 0f)
            {
                pHandle.InscriptionLeft = Mathf.Min(InscriptionEvery, pField.Remaining);
                if (InscriptionRegistry.TryResolve(entry.Name, entry.Id, out InscriptionEntry ins))
                {
                    Code.Combat.Fx.Inscription.InscriptionRingFx.Spawn(
                        pAnchor, ins, tint, radius * 0.85f, pHandle.InscriptionLeft + 0.35f);
                }
            }
        }

        private static void BindFollow(CombatFxParticle p, bool pFollow, Actor pCaster)
        {
            if (!pFollow || pCaster == null) return;
            p.FollowActor = pCaster;
            p.FollowOffset = Vector2.zero;
            p.Stepped(0.55f);
        }

        private static void Fade(CombatFxParticle p, Color pTint, float pAlpha)
        {
            if (p == null) return;
            p.Color(new Color(pTint.r, pTint.g, pTint.b, 0f),
                    new Color(pTint.r, pTint.g, pTint.b, pAlpha),
                    new Color(pTint.r, pTint.g, pTint.b, 0f));
        }

        private static Color RgbColor(uint pRgb)
        {
            if (pRgb == 0u) pRgb = 0xFFFFFFu;
            return new Color(((pRgb >> 16) & 255) / 255f, ((pRgb >> 8) & 255) / 255f, (pRgb & 255) / 255f, 1f);
        }
    }
}
