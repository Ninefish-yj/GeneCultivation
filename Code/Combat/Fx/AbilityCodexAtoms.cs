// ============================================================
// 文件: AbilityCodexAtoms.cs
// 职责: 为每条超能挑选第二层"点缀原子"，按流派池 + 稳定哈希轮换。
// 说明: 主图元保留流派识别，原子负责把同一流派的 33 条超能拉开差异。
// ============================================================
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static class AbilityCodexAtoms
    {
        private static readonly string[] ElementPool = { "AtomSpark", "AtomWave", "AtomSmoke" };
        private static readonly string[] BeastPool = { "AtomCrack", "AtomChain", "AtomWave" };
        private static readonly string[] BodyPool = { "AtomShard", "AtomCrack", "AtomSpark" };
        private static readonly string[] PerceptionPool = { "AtomRune", "AtomArc", "AtomSpark" };
        private static readonly string[] MindPool = { "AtomRune", "AtomWave", "AtomOrb" };
        private static readonly string[] SpacePool = { "AtomPortal", "AtomFoldSeam", "AtomGravityLens", "AtomRing" };
        private static readonly string[] TimePool = { "AtomClockHand", "AtomSandFlow", "AtomTimeRipple", "AtomArc" };
        private static readonly string[] LifePool = { "AtomVineWhip", "AtomSporeCloud", "AtomHeartbeatRing", "AtomOrb" };
        private static readonly string[] DeathPool = { "AtomBoneSpike", "AtomUnderworldMist", "AtomSoulFlame", "AtomSmoke" };
        private static readonly string[] FatePool = { "AtomFateThread", "AtomConstellation", "AtomDiceMark", "AtomRune" };
        private static readonly string[] MachinePool = { "AtomBeam", "AtomPillar", "AtomChain", "AtomSpark" };
        private static readonly string[] ConceptPool = { "AtomRune", "AtomCrack", "AtomShard", "AtomArc" };

        private static string[] Pool(AbilitySeries pSeries)
        {
            switch (pSeries)
            {
                case AbilitySeries.Element: return ElementPool;
                case AbilitySeries.Beast: return BeastPool;
                case AbilitySeries.Body: return BodyPool;
                case AbilitySeries.Perception: return PerceptionPool;
                case AbilitySeries.Mind: return MindPool;
                case AbilitySeries.Space: return SpacePool;
                case AbilitySeries.Time: return TimePool;
                case AbilitySeries.Life: return LifePool;
                case AbilitySeries.Death: return DeathPool;
                case AbilitySeries.Fate: return FatePool;
                case AbilitySeries.Machine: return MachinePool;
                case AbilitySeries.Concept: return ConceptPool;
                default: return null;
            }
        }

        /// <summary>FNV-1a：跨会话稳定的轻量哈希，避免 GetHashCode 随机化导致特效每次登录变样。</summary>
        internal static uint StableHash(string pText)
        {
            uint h = 2166136261u;
            if (pText == null) return h;
            for (int i = 0; i < pText.Length; i++)
            {
                h ^= pText[i];
                h *= 16777619u;
            }
            return h;
        }

        /// <summary>按条目 id 稳定轮换；跳过与主图元相同的键。</summary>
        internal static Sprite ResolveAccent(AbilityCodexEntry pEntry, string pBaseKey)
        {
            if (pEntry == null) return null;
            string[] pool = Pool(pEntry.Series);
            if (pool == null || pool.Length == 0) return null;
            uint h = StableHash(pEntry.Id);
            for (int i = 0; i < pool.Length; i++)
            {
                string key = pool[(int)((h + (uint)i) % (uint)pool.Length)];
                if (key == pBaseKey) continue;
                Sprite sp = AbilityCodexArt.TryResolve(key);
                if (sp != null) return sp;
            }
            return null;
        }
    }
}
