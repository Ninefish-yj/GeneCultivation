using UnityEngine;

namespace Code.Combat.Fx
{
    public static class ResidueDirector
    {
        public static void Spawn(ResidueKind kind, Vector2 point, Color color, int tier)
        {
            switch (kind)
            {
                case ResidueKind.EmbersFalling:
                    SpawnEmbers(point, color);
                    break;
                case ResidueKind.SigilEcho:
                    SpawnSigilEcho(point, color);
                    break;
                case ResidueKind.ScorchedEarth:
                case ResidueKind.FrostField:
                    break;
            }
        }

        private static void SpawnEmbers(Vector2 point, Color color)
        {
            var profile = ParticleFieldProfile.For(ParticleFieldKind.FallingAsh)
                .WithLife(1.8f)
                .WithFieldLife(3.5f)
                .WithRadius(2.5f);
            ParticleFieldDirector.AttachPoint(point, profile, color);
        }

        private static void SpawnSigilEcho(Vector2 point, Color color)
        {
            Sprite ring = CombatFxArt.Rings != null && CombatFxArt.Rings.Length > 1
                ? CombatFxArt.Rings[1] : CombatFxArt.White;
            if (ring == null) return;

            Color clear = new Color(color.r, color.g, color.b, 0f);
            FxEase.Ring(ring, point, 0.1f, 2.5f, FxLayer.Ground, 11,
                new Color(color.r, color.g, color.b, 0.35f), 1.6f, 2.4f);
        }
    }
}
