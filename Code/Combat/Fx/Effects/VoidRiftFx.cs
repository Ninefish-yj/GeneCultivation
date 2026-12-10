using Code.Core;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>虚空裂隙（灾变）表现层：三段演出——破开动画 → 最大张开帧常驻定格 → 收拢消散。
    /// 帧书 gc_space_tear 共 32 帧、24fps：0-9 裂纹破开成缝；15 为最大张开竖缝（定格帧）；24-31 雾化收拢消散。
    /// 帧书缺失时静默跳过，不影响裂隙本身的数据流转。</summary>
    public static class VoidRiftFx
    {
        private const string TearBookId = "gc_space_tear";
        private const int TearOpenStart = 0;
        private const int TearOpenEnd = 9;
        private const int TearHoldFrame = 15;
        private const int TearCloseStart = 24;
        private const int TearCloseEnd = 31;

        /// <summary>把裂隙演出入口挂到 FxBridge（幂等，重复调用无副作用）。</summary>
        public static void Register()
        {
            FxBridge.RiftOpening = PlayOpening;
            FxBridge.RiftClosing = PlayClosing;
        }

        /// <summary>生成瞬间：先播破开段，随后把最大张开帧挂成常驻定格（持续期不再周期重放）。</summary>
        public static IFxHandle PlayOpening(RiftLook look)
        {
            Vector2 pos = new Vector2(look.X, look.Y);
            float scale = Mathf.Max(0.8f, look.Scale);

            RiftTearBook book;
            if (!RiftTearBookLoader.TryGet(TearBookId, out book) || !book.Ready) return null;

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
            if (hold == null) return null;
            return SpawnTearFrames(new Sprite[] { hold }, pos, scale * 4.6f, 9999f, fps);
        }

        /// <summary>消散：播收拢段淡出（定格帧由内容层先行 Kill）。</summary>
        public static void PlayClosing(RiftLook look)
        {
            Vector2 pos = new Vector2(look.X, look.Y);
            float scale = Mathf.Max(0.8f, look.Scale);

            RiftTearBook book;
            if (!RiftTearBookLoader.TryGet(TearBookId, out book) || !book.Ready) return;

            float fps = Mathf.Max(1f, book.Fps);
            Sprite[] close = SliceTearFrames(book.Frames, TearCloseStart, TearCloseEnd);
            if (close == null) return;
            float life = (TearCloseEnd - TearCloseStart + 1) / fps;
            SpawnTearFrames(close, pos, scale * 4.6f, life, fps);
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
            CombatFxParticle p = CombatFxCore.Spawn(frames, pos, px, life, FxLayer.Behind, 8);
            if (p == null) return null;
            p.Fps = fps;
            return p;
        }
    }
}
