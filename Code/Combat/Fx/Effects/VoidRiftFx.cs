// ============================================================
// 虚空裂隙演出（v1.0.3 从 Code/Disaster/DisasterManager.cs 上移）
//
// 三段演出：破开动画 → 持续期定格最大张开帧 → 消散收拢动画；
// 帧书缺失时回退到程序化旋涡（老存档不会突然变空白）。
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
        // gc_space_tear 共 32 帧、24fps：0-9 裂纹破开成缝；15 为最大张开竖缝（定格帧）；24-31 雾化收拢消散。
        private const string TearBookId = "gc_space_tear";
        private const int TearOpenStart = 0;
        private const int TearOpenEnd = 9;
        private const int TearHoldFrame = 15;
        private const int TearCloseStart = 24;
        private const int TearCloseEnd = 31;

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

            ExternalFxBook book;
            if (ExternalFxLibrary.TryGet(TearBookId, out book) && book.Ready)
            {
                float fps = Mathf.Max(1f, book.Fps);

                // 第一段：破开动画（裂纹展开成缝，单次播完即隐）
                Sprite[] open = SliceTearFrames(book.Frames, TearOpenStart, TearOpenEnd);
                if (open != null)
                {
                    float life = (TearOpenEnd - TearOpenStart + 1) / fps;
                    SpawnTearFrames(open, pos, scale * 4.6f, life, fps);
                }

                // 第二段：持续期定格在最大张开帧（单帧常驻，直到裂隙消散）
                Sprite hold = book.Frames[Mathf.Clamp(TearHoldFrame, 0, book.FrameCount - 1)];
                if (hold != null) return SpawnTearFrames(new Sprite[] { hold }, pos, scale * 4.6f, 9999f, fps);
                return null;
            }

            // 帧书缺失回退：程序化旋涡常驻定格（老版本存档不突然变空白）
            return SpawnFallbackVortex(look, pos, scale);
        }

        /// <summary>消散：播收拢段淡出（裂隙闭合、雾化消散）。定格帧由内容层先行 Kill。</summary>
        public static void PlayClosing(RiftLook look)
        {
            ExternalFxBook book;
            if (!ExternalFxLibrary.TryGet(TearBookId, out book) || !book.Ready) return;

            float fps = Mathf.Max(1f, book.Fps);
            Sprite[] close = SliceTearFrames(book.Frames, TearCloseStart, TearCloseEnd);
            if (close == null) return;
            float life = (TearCloseEnd - TearCloseStart + 1) / fps;
            SpawnTearFrames(close, new Vector2(look.X, look.Y), Mathf.Max(0.8f, look.Scale) * 4.6f, life, fps);
        }

        private static Sprite[] SliceTearFrames(Sprite[] all, int start, int end)
        {
            if (all == null) return null;
            start = Mathf.Clamp(start, 0, all.Length - 1);
            end = Mathf.Clamp(end, 0, all.Length - 1);
            if (end < start) return null;
            var arr = new Sprite[end - start + 1];
            System.Array.Copy(all, start, arr, 0, arr.Length);
            return arr;
        }

        private static CombatFxParticle SpawnTearFrames(Sprite[] frames, Vector2 pos, float worldTiles, float life, float fps)
        {
            if (frames == null || frames.Length == 0) return null;
            Sprite first = frames[0];
            float texW = Mathf.Max(1f, first.rect.width);
            float ppu = Mathf.Max(1f, first.pixelsPerUnit);
            float px = worldTiles * ppu / (texW * 100f);
            CombatFxParticle p = CombatFxCore.Spawn(frames, pos, px, life, FxLayer.Ground, 8);
            if (p == null) return null;
            p.Fps = fps;
            return p;
        }

        /// <summary>帧书缺失时的程序化回退：紫黑旋涡常驻定格。</summary>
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
