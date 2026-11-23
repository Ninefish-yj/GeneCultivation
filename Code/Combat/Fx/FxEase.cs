// ============================================================
// 平滑过渡工具（v0.28.34）
// 目的：让特效"淡入 → 保持 → 淡出"，而不是突然出现又突然消失。
//   SpawnEased —— 透明→本色→透明 三段渐变（带缓动尺寸）
//   SpawnThrow —— 同渐变 + 初速/重力/阻力（v0.59.31：会"飞出去"的那一版）
//   SpawnFadeIn —— 只淡入（法阵/光柱这类需要"长出来"的）
//   SpawnFadeOut —— 只淡出（已存在的环/尘）
// 所有方法只是包装 CombatFxCore.Spawn，不改变其签名。
// ============================================================

using UnityEngine;

namespace Code.Combat.Fx
{
    public static class FxEase
    {
        /// <summary>v0.28.41：按贴图像素宽反推 Px，使 Sized 参数 = 世界格数（修复"96px 贴图 + px=0.1 = 放大 9.6 倍"的粗大问题）
        /// v0.48.4：用 PPU 还原"设计宽度"——高分辨率图元（PPU≠100）不会因像素变多而缩小世界尺寸。</summary>
        private static float PxFor(Sprite pSprite)
        {
            if (pSprite == null) return 0.1f;
            float w = pSprite.rect.width;
            float ppu = pSprite.pixelsPerUnit;
            if (w <= 1f || ppu <= 0f) return 0.1f;
            float designW = w * 100f / ppu;
            return designW > 1f ? 1f / designW : 0.1f;
        }

        private static float PxFor(Sprite[] pFrames)
        {
            if (pFrames == null || pFrames.Length == 0) return 0.1f;
            return PxFor(pFrames[0]);
        }
        /// <summary>三段式渐变：0→1→0（淡入保持淡出），尺寸从 from 缓动到 to</summary>
        public static CombatFxParticle SpawnEased(Sprite pSprite, Vector2 pPos, float pPx, float pLife,
            FxLayer pLayer, int pOrder, Color pColor, float pSizeFrom, float pSizeTo, float pHold = 0.45f)
        {
            var p = CombatFxCore.Spawn(pSprite, pPos, PxFor(pSprite), pLife, pLayer, pOrder);
            if (p == null) return null;
            // 5 段：透明 → 本色 → 高光 → 本色 → 透明（中间更亮，像真正"亮起来"）
            ApplyEased(p, pColor, pSizeFrom, pSizeTo, pHold);
            return p;
        }

        /// <summary>淡入（保持到寿命结束再淡出）</summary>
        public static CombatFxParticle SpawnFadeIn(Sprite pSprite, Vector2 pPos, float pPx, float pLife,
            FxLayer pLayer, int pOrder, Color pColor, float pSizeFrom, float pSizeTo)
        {
            var p = CombatFxCore.Spawn(pSprite, pPos, PxFor(pSprite), pLife, pLayer, pOrder);
            if (p == null) return null;
            Color clear = new Color(pColor.r, pColor.g, pColor.b, 0f);
            p.Color(clear, pColor, pColor, clear);
            p.Sized(pSizeFrom, pSizeTo);
            return p;
        }

        /// <summary>
        /// 抛射式生成（v0.59.31）：三段渐变 + 初速 / 垂直初速 / 阻力 / 重力，可选按速度朝向。
        /// 引擎本来就支持速度积分（CombatFxParticle 的 Vel/VZ/Drag/Gravity），
        /// 但业务层过去全走 SpawnEased 把速度留空，于是九成技能特效 = 一张图原地胀大再淡出。
        /// 凡是要"打出去 / 抛出去 / 甩出去"的图元都该走这里，而不是 SpawnEased。
        /// </summary>
        public static CombatFxParticle SpawnThrow(Sprite pSprite, Vector2 pPos, float pPx, float pLife,
            FxLayer pLayer, int pOrder, Color pColor, float pSizeFrom, float pSizeTo,
            Vector2 pVel, float pVz = 0f, float pDrag = 1.2f, float pGravity = 0f,
            bool pFaceVel = false, float pHold = 0.35f)
        {
            var p = CombatFxCore.Spawn(pSprite, pPos, PxFor(pSprite), pLife, pLayer, pOrder);
            if (p == null) return null;
            ApplyEased(p, pColor, pSizeFrom, pSizeTo, pHold);
            p.Moving(pVel, pVz, pDrag, pGravity);
            p.FaceVel = pFaceVel;
            return p;
        }

        /// <summary>多帧（逐帧动画）抛射重载。</summary>
        public static CombatFxParticle SpawnThrow(Sprite[] pFrames, Vector2 pPos, float pPx, float pLife,
            FxLayer pLayer, int pOrder, Color pColor, float pSizeFrom, float pSizeTo,
            Vector2 pVel, float pVz = 0f, float pDrag = 1.2f, float pGravity = 0f,
            bool pFaceVel = false, float pHold = 0.35f)
        {
            var p = CombatFxCore.Spawn(pFrames, pPos, PxFor(pFrames), pLife, pLayer, pOrder);
            if (p == null) return null;
            ApplyEased(p, pColor, pSizeFrom, pSizeTo, pHold);
            p.Moving(pVel, pVz, pDrag, pGravity);
            p.FaceVel = pFaceVel;
            return p;
        }

        /// <summary>五段渐变（透明→本色→高光→本色→透明）的公共写法，避免三条路径各抄一遍。</summary>
        private static void ApplyEased(CombatFxParticle p, Color pColor, float pSizeFrom, float pSizeTo, float pHold)
        {
            // pHold 是 v0.28.34 起的保留参数（各调用点仍在传）：颜色停靠点是均匀五分，
            // 位置无法按比例偏移，所以它目前只作为接口兼容保留，不参与插值。
            _ = pHold;
            Color clear = new Color(pColor.r, pColor.g, pColor.b, 0f);
            Color mid = new Color(pColor.r, pColor.g, pColor.b, pColor.a);
            Color hi = new Color(Mathf.Min(1f, pColor.r * 0.35f + 0.65f),
                                 Mathf.Min(1f, pColor.g * 0.35f + 0.65f),
                                 Mathf.Min(1f, pColor.b * 0.35f + 0.65f), pColor.a);
            p.Color(clear, mid, hi, mid, clear);
            p.Sized(pSizeFrom, pSizeTo);
        }

        /// <summary>淡出（一开始最亮，逐渐消失）</summary>
        public static CombatFxParticle SpawnFadeOut(Sprite pSprite, Vector2 pPos, float pPx, float pLife,
            FxLayer pLayer, int pOrder, Color pColor, float pSizeFrom, float pSizeTo)
        {
            var p = CombatFxCore.Spawn(pSprite, pPos, PxFor(pSprite), pLife, pLayer, pOrder);
            if (p == null) return null;
            Color clear = new Color(pColor.r, pColor.g, pColor.b, 0f);
            p.Color(pColor, clear);
            p.Sized(pSizeFrom, pSizeTo);
            return p;
        }

        // ---- v0.28.36：多帧（逐帧动画）图元的同名重载 ----
        public static CombatFxParticle SpawnEased(Sprite[] pFrames, Vector2 pPos, float pPx, float pLife,
            FxLayer pLayer, int pOrder, Color pColor, float pSizeFrom, float pSizeTo, float pHold = 0.45f)
        {
            var p = CombatFxCore.Spawn(pFrames, pPos, PxFor(pFrames), pLife, pLayer, pOrder);
            if (p == null) return null;
            ApplyEased(p, pColor, pSizeFrom, pSizeTo, pHold);
            return p;
        }

        public static CombatFxParticle Ring(Sprite[] pFrames, Vector2 pPos, float pPx, float pLife,
            FxLayer pLayer, int pOrder, Color pColor, float pSizeFrom, float pSizeTo)
        {
            return SpawnEased(pFrames, pPos, pPx, pLife, pLayer, pOrder, pColor, pSizeFrom, pSizeTo, 0.25f);
        }
        /// <summary>环状扩散（透明度与尺寸同时缓动，避免"啪"地出现一圈）</summary>
        public static CombatFxParticle Ring(Sprite pSprite, Vector2 pPos, float pPx, float pLife,
            FxLayer pLayer, int pOrder, Color pColor, float pSizeFrom, float pSizeTo)
        {
            return SpawnEased(pSprite, pPos, pPx, pLife, pLayer, pOrder, pColor, pSizeFrom, pSizeTo, 0.25f);
        }
    }
}