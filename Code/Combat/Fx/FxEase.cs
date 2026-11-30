
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class FxEase
    {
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
        public static CombatFxParticle SpawnEased(Sprite pSprite, Vector2 pPos, float pPx, float pLife,
            FxLayer pLayer, int pOrder, Color pColor, float pSizeFrom, float pSizeTo, float pHold = 0.45f)
        {
            var p = CombatFxCore.Spawn(pSprite, pPos, PxFor(pSprite), pLife, pLayer, pOrder);
            if (p == null) return null;
            ApplyEased(p, pColor, pSizeFrom, pSizeTo, pHold);
            return p;
        }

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

        private static void ApplyEased(CombatFxParticle p, Color pColor, float pSizeFrom, float pSizeTo, float pHold)
        {
            _ = pHold;
            Color clear = new Color(pColor.r, pColor.g, pColor.b, 0f);
            Color mid = new Color(pColor.r, pColor.g, pColor.b, pColor.a);
            Color hi = new Color(Mathf.Min(1f, pColor.r * 0.35f + 0.65f),
                                 Mathf.Min(1f, pColor.g * 0.35f + 0.65f),
                                 Mathf.Min(1f, pColor.b * 0.35f + 0.65f), pColor.a);
            p.Color(clear, mid, hi, mid, clear);
            p.Sized(pSizeFrom, pSizeTo);
        }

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
        public static CombatFxParticle Ring(Sprite pSprite, Vector2 pPos, float pPx, float pLife,
            FxLayer pLayer, int pOrder, Color pColor, float pSizeFrom, float pSizeTo)
        {
            return SpawnEased(pSprite, pPos, pPx, pLife, pLayer, pOrder, pColor, pSizeFrom, pSizeTo, 0.25f);
        }
    }
}