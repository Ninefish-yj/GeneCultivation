// ============================================================
// 文件: Effects/AscensionEffect.cs
// 归属: CombatFxDirector（战斗演出门面，partial）
// 职责: 登神升华仪式。
// ============================================================
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {
        public static void AscensionCeremony(Actor actor)
        {
            try
            {
                EnsureArt();
                if (actor == null) return;
                Vector2 pos = AnchorOf(actor, actor.current_position);
                if (!CanFull(pos)) return;
                // v0.18.91：登神演出从身体中心展开（脚底+0.17），神形从身体上方 0.3 浮现而非头顶 0.8
                pos.y += FxAnchors.BodyCenterOffset;
                Color gold = new Color(1f, 0.85f, 0.3f);
                // 时间：慢动作 0.25×1.2s + 冻结 0.35s（冲击帧）
                CombatFxCinema.SlowMo(0.25f, 1.2f);
                CombatFxCinema.Freeze(0.35f);
                CombatFxCinema.Dim(0.5f, new Color(0.02f, 0.02f, 0.06f), 0.5f);
                _ascendVeilTimer = 1.1f;
                // v0.25.99 登神法阵（程序化十二芒星+符文环+火焰纹，脚底金色展开）
                var arr = CombatFxCore.Spawn(CombatFxGlyphs.Get("art_glyph_wararray"), pos, 1f / 128f, 1.15f, FxLayer.Cine, 12);
                if (arr != null)
                {
                    arr.Sized(1.4f, 1.4f);
                    arr.Spin = 0.6f;
                    arr.Color(gold, new Color(1f, 0.9f, 0.55f, 0f));
                }
                // 金色冲击环 ×2（Cine 层：冻结中仍扩张发光）
                CombatFxCore.Spawn(CombatFxArt.Shocks[2], pos, 0.12f, 0.9f, FxLayer.Cine, 10)
                    .Color(gold, new Color(gold.r, gold.g, gold.b, 0f))
                    .Sized(0.2f, 0.5f);
                CombatFxCore.Spawn(CombatFxArt.Rings[2], pos, 0.12f, 1.1f, FxLayer.Cine, 5)
                    .Color(new Color(1f, 0.95f, 0.7f), new Color(1f, 0.8f, 0.3f, 0f))
                    .Sized(0.25f, 0.62f);
                // 金色星雨（px=0.1×帧宽17→1.7×size，目标 0.6→0.2）
                for (int i = 0; i < 10; i++)
                {
                    float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    float spd = UnityEngine.Random.Range(3f, 8f);
                    CombatFxCore.Spawn(CombatFxArt.HitStars[UnityEngine.Random.Range(0, CombatFxArt.HitStars.Length)],
                        pos, 0.1f, UnityEngine.Random.Range(0.5f, 0.9f), FxLayer.Cine, 20)
                        .Color(gold, new Color(gold.r, gold.g, gold.b, 0f)).Sized(0.035f, 0.012f)
                        .Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * spd, UnityEngine.Random.Range(2f, 5f), 0.5f, 0f);
                }
                CombatFxSound.Play(CombatFxSound.Inspiration, pos);
                CombatFxSound.Play(CombatFxSound.ExplosionMeteorite, pos);
                // 神形显现（v0.19.19 程序化自生成）：登神单位上方浮现金色半透明神祇虚影动画
                // （替代 v0.18.66-0.19.18 的原版 unit_anim boss 待机动画素材，零素材依赖）
                var deity = AbilityFx.PickDivineVision();
                if (deity != null)
                {
                    // v0.18.91：神形按帧宽归一化到 1.5 世界单位宽（原 3.4 宽×6.5 高遮屏），
                    // 从身体上方 0.3 浮起缓慢上升，金色半透明
                    float fw = deity[0] != null ? deity[0].rect.width : 128f;
                    if (fw <= 0f) fw = 128f;
                    float size = 1.5f / (0.012f * fw);
                    CombatFxCore.Spawn(deity, pos + new Vector2(0f, 0.3f), 0.012f, 1.6f, FxLayer.Cine, 15)
                        .Color(new Color(1f, 0.9f, 0.5f, 0.85f), new Color(1f, 0.8f, 0.35f, 0f))
                        .Sized(size, size * 0.4f)
                        .Moving(new Vector2(0f, 1.1f), 0f, 0f, 0f);
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] AscensionCeremony: " + e.Message);
            }
        }
    }
}
