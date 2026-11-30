using UnityEngine;

namespace Code.Combat.Fx
{
    public static class FxInteractionHooks
    {
        private const float Px = 0.1f;

        public static void Spawn(FxInteractionKind pKind, Vector2 pAt, Actor pAttacker,
            Actor pTarget, Color pTint, float pSize)
        {
            if (pSize <= 0f) pSize = 1f;
            Vector2 dir = ResolveDir(pAt, pAttacker, pTarget);
            switch (pKind)
            {
                case FxInteractionKind.Reflect: SpawnReflect(pAt, dir, pTint, pSize); break;
                case FxInteractionKind.Absorb: SpawnAbsorb(pAt, pTint, pSize); break;
                case FxInteractionKind.Fuse: SpawnFuse(pAt, dir, pTint, pSize); break;
                case FxInteractionKind.Cut: SpawnCut(pAt, dir, pTint, pSize); break;
                case FxInteractionKind.Conduct: SpawnConduct(pAt, pAttacker, pTarget, dir, pTint, pSize); break;
            }
        }

        private static Vector2 ResolveDir(Vector2 pAt, Actor pAttacker, Actor pTarget)
        {
            if (pTarget != null && pTarget.isAlive())
            {
                Vector2 d = pTarget.current_position - pAt;
                if (d.sqrMagnitude > 1e-6f) return d.normalized;
            }
            if (pAttacker != null && pAttacker.isAlive())
            {
                Vector2 d = pAt - pAttacker.current_position;
                if (d.sqrMagnitude > 1e-6f) return d.normalized;
            }
            return Vector2.right;
        }

        private static void SpawnReflect(Vector2 pAt, Vector2 pDir, Color pTint, float pSize)
        {
            Sprite beam = CombatFxArt.AtomBeam;
            if (beam == null) return;
            float baseAng = Mathf.Atan2(pDir.y, pDir.x);
            for (int s = -1; s <= 1; s += 2)
            {
                float ang = baseAng + s * 0.55f;
                Vector2 d = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                Vector2 mid = pAt + d * pSize * 0.25f;
                SpawnSegment(mid, ang, pSize * 0.5f, pSize * 0.08f, beam, pTint, 0.22f, 35);
            }
        }

        private static void SpawnAbsorb(Vector2 pAt, Color pTint, float pSize)
        {
            Sprite ring = CombatFxArt.AtomRing;
            if (ring == null) return;
            CombatFxParticle p = CombatFxCore.Spawn(ring, pAt, Px, 0.3f, FxLayer.Top, 35);
            if (p == null) return;
            p.Sized(pSize * 1.1f, pSize * 0.5f);
            p.Spin = -120f;
            FadeOut(p, pTint, 0.9f, 0f);
        }

        private static void SpawnFuse(Vector2 pAt, Vector2 pDir, Color pTint, float pSize)
        {
            Sprite orb = CombatFxArt.AtomOrb;
            if (orb == null) return;
            Vector2 side = new Vector2(-pDir.y, pDir.x);
            Color hi = new Color(
                Mathf.Min(1f, pTint.r * 0.55f + 0.45f),
                Mathf.Min(1f, pTint.g * 0.55f + 0.45f),
                Mathf.Min(1f, pTint.b * 0.55f + 0.45f), pTint.a);
            SpawnOrb(orb, pAt - side * pSize * 0.2f, pTint, pSize);
            SpawnOrb(orb, pAt + side * pSize * 0.2f, hi, pSize);
        }

        private static void SpawnCut(Vector2 pAt, Vector2 pDir, Color pTint, float pSize)
        {
            Sprite beam = CombatFxArt.AtomBeam;
            if (beam == null) return;
            float ang = Mathf.Atan2(pDir.y, pDir.x);
            SpawnSegment(pAt, ang, pSize * 1.2f, pSize * 0.06f, beam, pTint, 0.15f, 36);
        }

        private static void SpawnConduct(Vector2 pAt, Actor pAttacker, Actor pTarget,
            Vector2 pDir, Color pTint, float pSize)
        {
            Sprite link = CombatFxArt.AtomCurrent ?? CombatFxArt.AtomChain;
            if (link == null) return;
            Vector2 from = pAttacker != null && pAttacker.isAlive()
                ? FxAnchors.Of(pAttacker, pAttacker.current_position)
                : pAt - pDir * pSize;
            Vector2 to = pTarget != null && pTarget.isAlive()
                ? FxAnchors.Of(pTarget, pTarget.current_position)
                : pAt + pDir * pSize;
            Vector2 delta = to - from;
            float dist = delta.magnitude;
            if (dist < 0.05f) return;
            Vector2 dir = delta / dist;
            const int count = 3;
            for (int i = 0; i < count; i++)
            {
                float t0 = i / (float)count;
                float t1 = (i + 1) / (float)count;
                Vector2 a = Vector2.Lerp(from, to, t0);
                Vector2 b = Vector2.Lerp(from, to, t1);
                Vector2 seg = b - a;
                float ang = Mathf.Atan2(seg.y, seg.x);
                CombatFxParticle p = CombatFxCore.Spawn(link, (a + b) * 0.5f, Px, 0.25f, FxLayer.Top, 36 + i);
                if (p == null) continue;
                p.Rot = ang * Mathf.Rad2Deg;
                p.Sized(pSize * 0.5f, pSize * 0.4f);
                FadeOut(p, pTint, 0.85f, 0f);
            }
        }

        private static void SpawnOrb(Sprite pArt, Vector2 pPos, Color pTint, float pSize)
        {
            CombatFxParticle p = CombatFxCore.Spawn(pArt, pPos, Px, 0.3f, FxLayer.Top, 35);
            if (p == null) return;
            p.Sized(pSize * 0.6f, pSize * 0.2f);
            FadeOut(p, pTint, 0.9f, 0f);
        }

        private static void SpawnSegment(Vector2 pMid, float pAngDeg, float pLen, float pWidth,
            Sprite pArt, Color pTint, float pLife, int pOrder)
        {
            CombatFxParticle p = CombatFxCore.Spawn(pArt, pMid, Px, pLife, FxLayer.Top, pOrder);
            if (p == null) return;
            p.Vel = Vector2.zero;
            p.Gravity = 0f;
            p.Drag = 0f;
            p.Bounce = -1f;
            FadeOut(p, pTint, 0.9f, 0f);

            float texW = Mathf.Max(1f, pArt.rect.width);
            float texH = Mathf.Max(1f, pArt.rect.height);
            float ppu = Mathf.Max(1f, pArt.pixelsPerUnit);
            p.Tr.localScale = new Vector3(pLen * ppu / texW, pWidth * ppu / texH, 1f);
            p.Rot = pAngDeg;
            p.Tr.localRotation = Quaternion.Euler(0f, 0f, pAngDeg);
            p.LockTransform = true;
        }

        private static void FadeOut(CombatFxParticle p, Color pTint, float pA0, float pA1)
        {
            Color clear = new Color(pTint.r, pTint.g, pTint.b, 0f);
            Color mid = new Color(pTint.r, pTint.g, pTint.b, Mathf.Clamp01(pA0));
            Color end = new Color(pTint.r, pTint.g, pTint.b, Mathf.Clamp01(pA1));
            p.Color(clear, mid, end);
        }
    }
}
