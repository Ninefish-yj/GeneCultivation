using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 环境/地面残留导演（#398）：落点处的粒子场 + 地面贴片 + 环，按条目 tier（夹取 1–13）
    /// 分四档缩放寿命 / 半径 / 尺寸。图元只取 CombatFxArt 既有池内美术，不新增贴图。
    /// 寿命到期由 ParticleFieldDirector 按 FieldLife 回收，贴片走 CombatFxCore 对象池，
    /// 世界换绑走 ClearAll；本 director 不持有常驻字典。
    /// <para>预留分级门面（#386）：当前条目残留演出由 AbilityCodexFx.SpawnResidue → CombatFxCore 对象池
    /// 直接承载，本类 Spawn 在 Code/ 内暂无调用方；四类 kind 实现保留不删，待相位链路统一收口时再接线，本期不做门面替换。</para>
    /// </summary>
    public static class ResidueDirector
    {
        // 档位倍率：低 1–2 / 中 3–5 / 高 6–9 / 顶 ≥10。
        private const float LifeLow = 0.8f, RadiusLow = 0.85f, SizeLow = 0.9f;
        private const float LifeMid = 1.0f, RadiusMid = 1.0f, SizeMid = 1.0f;
        private const float LifeHigh = 1.15f, RadiusHigh = 1.15f, SizeHigh = 1.1f;
        private const float LifeTop = 1.3f, RadiusTop = 1.3f, SizeTop = 1.2f;

        // 地面贴片起始 alpha（BrightnessBudget 口径，避免与法阵/残像抢亮度）。
        private const float PatchAlpha = 0.40f;

        /// <summary>
        /// 预留分级门面入口：当前残留演出由 CombatFxCore.SpawnResidue 池承载，本方法暂未接线（0 调用方），
        /// 四类 kind 实现保留，待相位链路统一收口时接入；内部寿命/回收口径与上述类头注释一致。
        /// </summary>
        public static void Spawn(ResidueKind kind, Vector2 point, Color color, int tier)
        {
            if (!Code.Core.PerfGovernor.FxAllowed) return;
            // 高倍速早退口径沿用 CombatFx.ApplyTerrain。
            if (Code.Core.AnnualTickManager.IsHighSpeed) return;

            int t = Mathf.Clamp(tier, 1, 13);
            switch (kind)
            {
                case ResidueKind.EmbersFalling:
                    SpawnEmbers(point, color, t);
                    break;
                case ResidueKind.SigilEcho:
                    SpawnSigilEcho(point, color, t);
                    break;
                case ResidueKind.ScorchedEarth:
                    SpawnScorchedEarth(point, color, t);
                    break;
                case ResidueKind.FrostField:
                    SpawnFrostField(point, color, t);
                    break;
            }
        }

        // ---- 档位倍率（只缩放既有基准常量，不新造数值词表） ----

        private static float LifeScale(int tier)
        {
            if (tier <= 2) return LifeLow;
            if (tier <= 5) return LifeMid;
            if (tier <= 9) return LifeHigh;
            return LifeTop;
        }

        private static float RadiusScale(int tier)
        {
            if (tier <= 2) return RadiusLow;
            if (tier <= 5) return RadiusMid;
            if (tier <= 9) return RadiusHigh;
            return RadiusTop;
        }

        private static float SizeScale(int tier)
        {
            if (tier <= 2) return SizeLow;
            if (tier <= 5) return SizeMid;
            if (tier <= 9) return SizeHigh;
            return SizeTop;
        }

        private static int MaxByBand(int low, int mid, int high, int top, int tier)
        {
            if (tier <= 2) return low;
            if (tier <= 5) return mid;
            if (tier <= 9) return high;
            return top;
        }

        private static Color Tint(Color color, float alpha)
        {
            return new Color(color.r, color.g, color.b, alpha);
        }

        // ---- 四类环境残留 ----

        /// <summary>落灰余烬：FallingAsh 场，Life/FieldLife/Radius/Size 随档位缩放，粒子数 8→14。</summary>
        private static void SpawnEmbers(Vector2 point, Color color, int tier)
        {
            float sizeScale = SizeScale(tier);
            var profile = ParticleFieldProfile.For(ParticleFieldKind.FallingAsh)
                .WithLife(1.8f * LifeScale(tier))
                .WithFieldLife(3.5f * LifeScale(tier))
                .WithRadius(2.5f * RadiusScale(tier))
                .WithSize(0.12f * sizeScale, 0.08f * sizeScale)
                .WithMax(MaxByBand(8, 10, 12, 14, tier));
            ParticleFieldDirector.AttachPoint(point, profile, color);
        }

        /// <summary>符印回响：Rings[1] 环，寿命/尺寸/起始 alpha 随档位；alpha 上限 0.45 防过亮。</summary>
        private static void SpawnSigilEcho(Vector2 point, Color color, int tier)
        {
            Sprite ring = CombatFxArt.Rings != null && CombatFxArt.Rings.Length > 1
                ? CombatFxArt.Rings[1] : CombatFxArt.White;
            if (ring == null) return;

            float sizeScale = SizeScale(tier);
            float alpha = Mathf.Min(0.45f, 0.35f * sizeScale);
            FxEase.Ring(ring, point, 0.1f, 2.5f * LifeScale(tier), FxLayer.Ground, 11,
                Tint(color, alpha), 1.6f * sizeScale, 2.4f * sizeScale);
        }

        /// <summary>焦土残留：HandScorch 地面贴片短寿命淡出 + 少量 RisingSpark 余烬；缺省回退 Rings[0]/White。</summary>
        private static void SpawnScorchedEarth(Vector2 point, Color color, int tier)
        {
            Sprite patch = CombatFxArt.HandScorch;
            if (patch == null)
                patch = CombatFxArt.Rings != null && CombatFxArt.Rings.Length > 0
                    ? CombatFxArt.Rings[0] : CombatFxArt.White;
            if (patch != null)
            {
                float sizeScale = SizeScale(tier);
                FxEase.SpawnFadeOut(patch, point, 0.1f, 2.0f * LifeScale(tier),
                    FxLayer.Ground, 10, Tint(color, PatchAlpha),
                    0.5f * sizeScale, 0.6f * sizeScale);
            }

            // 少量上扬火星余烬：短寿命场，半径/尺寸/寿命随档位。
            float emberSize = SizeScale(tier);
            var embers = ParticleFieldProfile.For(ParticleFieldKind.RisingSpark)
                .WithLife(0.55f * LifeScale(tier))
                .WithFieldLife(1.6f * LifeScale(tier))
                .WithRadius(1.2f * RadiusScale(tier))
                .WithSize(0.10f * emberSize, 0.06f * emberSize)
                .WithMax(MaxByBand(3, 4, 5, 6, tier));
            ParticleFieldDirector.AttachPoint(point, embers, color);
        }

        /// <summary>霜渍残留：HandWaterStain 地面贴片淡入淡出；缺省回退 FlowMist 场。尺寸/半径随档位。</summary>
        private static void SpawnFrostField(Vector2 point, Color color, int tier)
        {
            Sprite stain = CombatFxArt.HandWaterStain;
            if (stain != null)
            {
                float sizeScale = SizeScale(tier);
                FxEase.SpawnFadeIn(stain, point, 0.1f, 2.6f * LifeScale(tier),
                    FxLayer.Ground, 10, Tint(color, PatchAlpha),
                    0.5f * sizeScale, 0.6f * sizeScale);
                return;
            }

            float mistSize = SizeScale(tier);
            var mist = ParticleFieldProfile.For(ParticleFieldKind.FlowMist)
                .WithLife(2.6f * LifeScale(tier))
                .WithFieldLife(3.0f * LifeScale(tier))
                .WithRadius(3f * RadiusScale(tier))
                .WithSize(1.6f * mistSize, 2.2f * mistSize)
                .WithMax(MaxByBand(4, 5, 6, 6, tier));
            ParticleFieldDirector.AttachPoint(point, mist, color);
        }
    }
}
