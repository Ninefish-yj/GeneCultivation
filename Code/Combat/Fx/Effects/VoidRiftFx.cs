using Code.Core;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class VoidRiftFx
    {

        public static void Register()
        {
            FxBridge.RiftOpening = PlayOpening;
            FxBridge.RiftClosing = PlayClosing;
            FxBridge.VoidBurst = PlayVoidBurst;
            FxBridge.SpaceTear = CombatFx.SpaceTear;
            FxBridge.ShakeAllowed = () => FxShakeGate.Enabled;
        }


        public static IFxHandle PlayOpening(RiftLook look)
        {
            Vector2 pos = new Vector2(look.X, look.Y);
            float scale = Mathf.Max(0.8f, look.Scale);

            return SpawnFallbackVortex(look, pos, scale);
        }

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
            close.Sized(scale * 4.6f, scale * 0.9f);
            close.Spin = 320f;
            close.Color(new Color(0.05f, 0f, 0.1f, 0.95f), new Color(0.35f, 0.1f, 0.55f, 0f));
            close.Fps = 12f;
        }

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


        public static void PlayVoidBurst(Vector2 position, float scale)
        {
            try
            {
                if (World.world == null) return;
                float x = position.x, y = position.y;
                float worldW = scale * 0.5f;
                int seed = (int)(x * 17 + y * 31);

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
