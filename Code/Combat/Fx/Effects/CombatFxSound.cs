using UnityEngine;

namespace Code.Combat.Fx
{
    public static class CombatFxSound
    {
        public const string HitGeneric = "event:/SFX/HIT/HitGeneric";
        public const string HitStone = "event:/SFX/HIT/HitStone";
        public const string HitMetal = "event:/SFX/HIT/HitMetal";
        public const string ExplosionSmall = "event:/SFX/EXPLOSIONS/ExplosionSmall";
        public const string ExplosionMeteorite = "event:/SFX/EXPLOSIONS/ExplosionMeteorite";
        public const string ExplosionForce = "event:/SFX/EXPLOSIONS/ExplosionForce";
        public const string DropImpact = "event:/SFX/DESTRUCTION/DropSimpleImpact";
        public const string Powerup = "event:/SFX/POWERS/Powerup";
        public const string Inspiration = "event:/SFX/POWERS/Inspiration";
        public const string Blessing = "event:/SFX/POWERS/Blessing";
        public const string Whoosh = "event:/SFX/UNIQUE/SpawnWhoosh";

        public static void Play(string eventPath, Vector2 pos)
        {
            try
            {
                MusicBox.playSound(eventPath, pos.x, pos.y, false, false);
            }
            catch
            {
            }
        }
    }
}
