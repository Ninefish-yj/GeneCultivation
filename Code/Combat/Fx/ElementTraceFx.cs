
using System.Collections.Generic;
using UnityEngine;
using Code.Realm.AbilityCodex;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 单位主元素判定（机制层）：从技能条目反推元素 id，供领域法则、元素协同等机制读取。
    /// 仅承载元素归属判定与短周期缓存，不含任何配色、命中或残像演出。
    /// </summary>
    public static class ElementTraceFx
    {
        internal sealed class ElemCacheEntry
        {
            public string Element;
            public int ProtoVersion;
            public float Expire;
        }

        private const float ELEM_CACHE_TTL = 2f;
        private const int ELEM_CACHE_PRUNE_AT = 256;

        internal static readonly Dictionary<Actor, ElemCacheEntry> _elemCache =
            new Dictionary<Actor, ElemCacheEntry>();
        private static readonly List<Actor> _pruneBuf = new List<Actor>();

        public static string PrimaryElement(Actor pActor)
        {
            if (pActor == null) return null;
            return GetCacheEntry(pActor).Element;
        }

        private static ElemCacheEntry GetCacheEntry(Actor pActor)
        {
            float now = Time.unscaledTime;
            int ver = AbilityCodexIdentity.Version;
            ElemCacheEntry e;
            if (_elemCache.TryGetValue(pActor, out e) && now < e.Expire && e.ProtoVersion == ver) return e;

            e = new ElemCacheEntry { Expire = now + ELEM_CACHE_TTL, ProtoVersion = ver };
            e.Element = ComputePrimaryElement(pActor);

            _elemCache[pActor] = e;
            if (_elemCache.Count > ELEM_CACHE_PRUNE_AT) PruneElemCache(now);
            return e;
        }

        private static void PruneElemCache(float now)
        {
            _pruneBuf.Clear();
            foreach (var kv in _elemCache)
            {
                if (kv.Key == null || now >= kv.Value.Expire) _pruneBuf.Add(kv.Key);
            }
            for (int i = 0; i < _pruneBuf.Count; i++) _elemCache.Remove(_pruneBuf[i]);
            _pruneBuf.Clear();

            if (_elemCache.Count > ELEM_CACHE_PRUNE_AT * 2) _elemCache.Clear();
        }

        private static string ComputePrimaryElement(Actor pActor)
        {
            try
            {
                if (pActor == null) return null;
                AbilityCodexEntry entry = AbilityCodexIdentity.Get(pActor);
                return entry != null ? CodexElement(entry) : null;
            }
            catch (System.Exception) { return null; }
        }

        private static string CodexElement(AbilityCodexEntry e)
        {
            switch (e.Art ?? "")
            {
                case "DetailedFireVortex":
                case "Flame": return "fire";
                case "DetailedIceLotus":
                case "IceCrystal": return "ice";
                case "DetailedStormCloud":
                case "Bolt": return "thunder";
                case "DetailedWaterSpout":
                case "Vapor":
                case "Wave": return "water";
                case "DetailedWindCyclone":
                case "WindEdge": return "wind";
                case "DetailedRockSpikes":
                case "DetailedDebrisCone":
                case "Rock": return "earth";
                case "DetailedMetalLotus":
                case "MetalEdge": return "metal";
                case "DetailedWorldTree":
                case "Vine": return "wood";
                case "DetailedHolyWheel":
                case "DetailedHealingBloom":
                case "DetailedRuneMandal":
                case "DetailedSealArray":
                case "HolyRay":
                case "Prism": return "light";
                case "DetailedAbyssRift":
                case "ShadowArc":
                case "DetailedPoisonBloom": return "dark";
                case "DetailedVoidDistortion":
                case "DetailedTimeHourglass":
                case "DetailedStarChart":
                case "Hourglass":
                case "Star": return "space";
                case "DetailedSoulLantern":
                case "DetailedSoulChain":
                case "BoneScythe": return "spirit";
                case "DetailedBloodMoon":
                case "BloodDrop": return "blood";
            }

            switch (e.Series)
            {
                case AbilitySeries.Space:
                case AbilitySeries.Time: return "space";
                case AbilitySeries.Death: return "spirit";
                case AbilitySeries.Life:
                case AbilitySeries.Fate: return "light";
                case AbilitySeries.Machine: return "metal";
                default: return null;
            }
        }
    }
}
