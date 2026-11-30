using System.Collections.Generic;

namespace Code.Combat.Moves
{
    public enum MoveWeight
    {
        Light = 0,
        Heavy = 1,
        Ultimate = 2
    }

    public enum MoveKind
    {
        Lunge = 0,
        Slash = 1,
        Strike = 2,
        Chain = 3,
        Domain = 4,
        Blast = 5,
        Beam = 6,
        Summon = 7,
        Heal = 8,
        Buff = 9
    }

    public enum MoveTerrain
    {
        None = 0,
        Scorch = 1,
        Crater = 2,
        Furrow = 3,
        Magma = 4
    }


    public enum PoseVariation
    {
        Standard = 0,
        Flow = 1,
        Fierce = 2,
        Aerial = 3,
        Stealth = 4
    }

    public enum FxRhythm
    {
        Single = 0,
        Double = 1,
        Triple = 2,
        Pulse = 3,
        Cascade = 4
    }

    public enum HitFeel
    {
        Soft = 0,
        Medium = 1,
        Hard = 2,
        Launcher = 3
    }

    public sealed class CombatMove
    {
        public string Id;

        public string Name;

        public MoveWeight Weight;

        public MoveKind Kind;

        public MoveTerrain Terrain;

        public HashSet<string> Tags;

        public int MinTier;

        public float Cooldown;

        public string Desc;

        public LinkState LinkOut;

        public LinkState LinkIn;

        public bool IsGrapple;

        public bool IsCounter;

        public PoseVariation Pose;

        public FxRhythm Rhythm;

        public HitFeel Feel;

        public CombatMove WithChoreo(PoseVariation pose, FxRhythm rhythm, HitFeel feel)
        {
            Pose = pose;
            Rhythm = rhythm;
            Feel = feel;
            return this;
        }

        public CombatMove(string id, string name, MoveWeight weight, MoveKind kind,
            MoveTerrain terrain, int minTier, float cooldown, string desc, params string[] tags)
        {
            Id = id;
            Name = name;
            Weight = weight;
            Kind = kind;
            Terrain = terrain;
            MinTier = minTier;
            Cooldown = cooldown;
            Desc = desc;
            Tags = new HashSet<string>(tags);
        }
    }
}
