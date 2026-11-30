// ============================================================
// 虚空裂隙演出（v1.0.3 从 Code/Disaster/DisasterManager.cs 上移）
//
// 三段演出：破开 → 持续期定格 → 收拢；全部程序化旋涡（手绘帧书已于 2026-11-29 隔离出模组）。
// 另有虚空能量爆发（贴地暗紫涟漪环 + 上升旋涡），全程序化，零原版 fx_* 素材。
//
// 内容层（Code/Disaster）只通过 Code.Core.FxBridge 描述意图，
// 不再直接引用本命名空间——World → Combat 的逆向依赖由此消除。
// ============================================================
using Code.Core;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>虚空裂隙的表现层实现：由 ModClass 启动时装配到 FxBridge。</summary>
    public static class VoidRiftFx
    {
        // 手绘帧书（gc_space_tear）已隔离出模组，破开/定格/收拢三段全部程序化重建。

        /// <summary>把三个演出入口挂到 Code.Core.FxBridge（幂等，重复调用无副作用）。</summary>
        public static void Register()
        {
            FxBridge.RiftOpening = PlayOpening;
            FxBridge.RiftClosing = PlayClosing;
            FxBridge.VoidBurst = PlayVoidBurst;
            FxBridge.SpaceTear = CombatFx.SpaceTear;
            FxBridge.ShakeAllowed = () => FxShakeGate.Enabled;
        }

        // ---------------------------------------------------- 裂隙三段 --

        /// <summary>生成瞬间：先播破开段，随后把最大张开帧挂成常驻定格（持续期不再周期重放）。</summary>
        public static IFxHandle PlayOpening(RiftLook look)
        {
            Vector2 pos = new Vector2(look.X, look.Y);
            float scale = Mathf.Max(0.8f, look.Scale);

            // 手绘帧书已隔离出模组（2026-11-29）：裂隙一律走程序化旋涡常驻定格。
            return SpawnFallbackVortex(look, pos, scale);
        }

        /// <summary>消散：程序化旋涡收拢淡出（替代原帧书的雾化收拢段）。定格由内容层先行 Kill。</summary>
        public static void PlayClosing(RiftLook look)
        {
            Vector2 pos = new Vector2(look.X, look.Y);
            float scale = Mathf.Max(0.8f, look.Scale);
            Sprite[] frames = CombatFxArt.MakePrototypeFrames(
                (int)(look.X * 17 + look.Y * 31) + 7, GlyphShape.Moon, GlyphShape.ShadowArc, 5);
            if (frames == null || frames.Length == 0) return;
            float fw = frames[0].rect.width; if (fw <= 0f) fw = 64f;

            CombatFxParticle close = CombatFxCore.Spawn(
                frames, pos + new Vector2(0f, 0.15f), 1f / fw, 0.55f, FxLayer.Over, 8);
            if (close == null) return;
            close.Loop = true;
            close.Sized(scale * 4.6f, scale * 0.9f);   // 由张开缩到近乎闭合
            close.Spin = 320f;
            close.Color(new Color(0.05f, 0f, 0.1f, 0.95f), new Color(0.35f, 0.1f, 0.55f, 0f));
            close.Fps = 12f;
        }

        /// <summary>程序化旋涡：紫黑常驻定格（原帧书回退路径，现为唯一实现）。</summary>
        private static CombatFxParticle SpawnFallbackVortex(RiftLook look, Vector2 pos, float scale)
        {
            Sprite[] vortexFrames = CombatFxArt.MakePrototypeFrames((int)(look.X * 17 + look.Y * 31) + 7, GlyphShape.Moon, GlyphShape.ShadowArc, 5);
            if (vortexFrames == null || vortexFrames.Length == 0) return null;
            float fw = vortexFrames[0].rect.width; if (fw <= 0f) fw = 64f;
            CombatFxParticle vortex = CombatFxCore.Spawn(vortexFrames, pos + new Vector2(0f, 0.15f), 1f / fw, 9999f, FxLayer.Over, 8);
            if (vortex == null) return null;
            vortex.Loop = true;
            vortex.Sized(scale * 4.6f, scale * 7.4f);
            vortex.Spin = 260f;
            vortex.Color(new Color(0.05f, 0f, 0.1f, 0.95f), new Color(0.35f, 0.1f, 0.55f, 0.6f), new Color(0f, 0f, 0f, 0f));
            vortex.Fps = 12f;
            return vortex;
        }

        // ---------------------------------------------------- 能量爆发 --

        /// <summary>全程序化虚空能量爆发：替代原版 fx_cast_ground_purple / fx_cast_top_purple。
        /// 地面暗紫涟漪环 + 上升虚空旋涡，零素材零原版 fx_*。</summary>
        public static void PlayVoidBurst(Vector2 position, float scale)
        {
            try
            {
                if (World.world == null) return;
                float x = position.x, y = position.y;
                float worldW = scale * 0.5f;   // 目标世界宽（原 scale×0.25，程序化放大2倍更醒目）
                int seed = (int)(x * 17 + y * 31);

                // 地面涟漪环（暗紫，贴地扩散）
                Sprite[] ringFrames = CombatFxArt.MakePrototypeFrames(seed, GlyphShape.Ripple, null, 4);
                if (ringFrames != null && ringFrames.Length > 0)
                {
                    float fw = ringFrames[0].rect.width; if (fw <= 0f) fw = 64f;
                    CombatFxParticle ring = CombatFxCore.Spawn(ringFrames,
                        position + new Vector2(0f, 0.02f), 1f / fw, 2.5f,
                        FxLayer.Behind, 4);
                    if (ring != null)
                    {
                        ring.Sized(worldW * 1.5f, worldW * 0.6f);
                        ring.Color(new Color(0.45f, 0.2f, 0.7f, 0.7f), new Color(0.3f, 0.1f, 0.5f, 0f));
                        ring.Fps = 8f;
                    }
                }

                // 上升虚空旋涡（深紫，自转升腾）
                Sprite[] vortexFrames = CombatFxArt.MakePrototypeFrames(seed + 7, GlyphShape.Moon, GlyphShape.ShadowArc, 5);
                if (vortexFrames != null && vortexFrames.Length > 0)
                {
                    float fw = vortexFrames[0].rect.width; if (fw <= 0f) fw = 64f;
                    CombatFxParticle vortex = CombatFxCore.Spawn(vortexFrames,
                        position + new Vector2(0f, 0.17f), 1f / fw, 2.0f,
                        FxLayer.Over, 6);
                    if (vortex != null)
                    {
                        vortex.Sized(worldW, worldW * 1.8f);
                        vortex.Spin = 150f;
                        vortex.Color(new Color(0.55f, 0.25f, 0.8f, 0.8f), new Color(0.4f, 0.15f, 0.6f, 0f));
                        vortex.Fps = 10f;
                    }
                }
            }
            catch (System.Exception e)
            {
                DSDebug.Warning($"[灾变特效] 虚空爆发失败: {e.Message}");
            }
        }
    }
}
