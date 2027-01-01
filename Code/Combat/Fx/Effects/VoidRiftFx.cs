using Code.Core;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>虚空裂隙（灾变）表现层：程序化裂纹三段演出——破开 → 常驻微闪循环 → 收拢消散。
    /// 裂纹贴图全部由 <see cref="RiftCrackFrames"/> 在运行时用算法绘制，不读取外部帧书。</summary>
    public static class VoidRiftFx
    {
        // 裂隙世界高度 = Scale × 4.8 瓦片；画布宽高比 128:288 = 4:9，所以宽度约为 Scale × 2.13 瓦片。
        private const float WorldHeightPerScale = 4.8f;

        /// <summary>把裂隙演出入口挂到 FxBridge（幂等，重复调用无副作用）。</summary>
        public static void Register()
        {
            FxBridge.RiftOpening = PlayOpening;
            FxBridge.RiftClosing = PlayClosing;
        }

        /// <summary>生成瞬间：播破开段，破开接近完成时把常驻微闪循环挂出来，返回常驻段句柄。</summary>
        public static IFxHandle PlayOpening(RiftLook look)
        {
            RiftCrackFrameSet frames = RiftCrackFrames.Get();
            Vector2 pos = new Vector2(look.X, look.Y);
            float heightTiles = Mathf.Max(0.8f, look.Scale) * WorldHeightPerScale;

            float openSeconds = frames.Open.Length / frames.OpenFps;
            SpawnFrames(frames.Open, pos, heightTiles, openSeconds, frames.OpenFps, false);

            float holdDelay = openSeconds * 0.85f;
            CombatFxParticle hold = SpawnFrames(frames.Hold, pos, heightTiles, 9999f, frames.HoldFps, true);
            if (hold == null) return null;
            hold.Delay = holdDelay;
            return new RiftHoldHandle(hold);
        }

        /// <summary>消散：定格句柄由内容层先行 Kill，本层只播收拢收束段。</summary>
        public static void PlayClosing(RiftLook look)
        {
            RiftCrackFrameSet frames = RiftCrackFrames.Get();
            Vector2 pos = new Vector2(look.X, look.Y);
            float heightTiles = Mathf.Max(0.8f, look.Scale) * WorldHeightPerScale;
            float closeSeconds = frames.Close.Length / frames.CloseFps;
            SpawnFrames(frames.Close, pos, heightTiles, closeSeconds, frames.CloseFps, false);
        }

        private static CombatFxParticle SpawnFrames(Sprite[] frames, Vector2 pos, float heightTiles,
            float life, float fps, bool loop)
        {
            if (frames == null || frames.Length == 0) return null;
            Sprite first = frames[0];
            float texH = Mathf.Max(1f, first.rect.height);
            float ppu = Mathf.Max(1f, first.pixelsPerUnit);
            float px = heightTiles * ppu / (texH * 100f);

            CombatFxParticle p = CombatFxCore.Spawn(frames, pos, px, life, FxLayer.Behind, 8);
            if (p == null) return null;
            p.Fps = fps;
            p.Loop = loop;
            return p;
        }

        /// <summary>常驻段句柄：Kill 前校验代际，避免句柄被池复用后误杀别的特效。</summary>
        private sealed class RiftHoldHandle : IFxHandle
        {
            private readonly CombatFxParticle _particle;
            private readonly int _generation;

            internal RiftHoldHandle(CombatFxParticle pParticle)
            {
                _particle = pParticle;
                _generation = pParticle.Generation;
            }

            public int Generation => _generation;

            public void Kill()
            {
                if (_particle != null && _particle.IsCurrent(_generation)) _particle.Kill();
            }
        }
    }
}
