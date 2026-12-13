using System.Collections.Generic;
using Code.Data;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 招式表。当前只落火源一篇：每条招式以某条火律为前置途径，境界达标才可用。
    /// 后续其它本源成篇时按同一结构追加，不改施放与界面。
    /// </summary>
    public static class TechniqueDb
    {
        private static readonly TechniqueDef[] _all =
        {
            // 燎刃：引火途径的近身一击，刃上带火。
            new TechniqueDef(
                "tq_liaoren", "燎刃", "Blaze Edge",
                "把余温压进刃口，贴上去的一下不只是砍，还烧。",
                TechniqueId.Melee, "sprite_001", 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandEmber", "HandScorch", 0xFF6A2B,
                1.00f, 1.6f, 0.6f,
                "burning", 2.5f, 3.0f, 1),

            // 流矢：引火途径的远射，一道窄火线。
            new TechniqueDef(
                "tq_liushi", "流矢", "Ember Bolt",
                "火不必等贴脸，把一点余温顺着手甩出去，就是一支箭。",
                TechniqueId.Ranged, "sprite_001", 2,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandScorch", "AtomBeam", 0xFF8C42,
                1.10f, 1.2f, 0.5f,
                "burning", 3.0f, 5.0f, 2),

            // 灼环：薪火途径的落点，脚下推出成环的火，一片同时被烧（三阶只算落点，不留场）。
            new TechniqueDef(
                "tq_zhuohuan", "灼环", "Scorch Ring",
                "一圈火从脚下推出去，扫过之处同时被烧，推完就散。",
                TechniqueId.Field, "sprite_002", 3,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandRuneRing", "HandEmbersFloat", 0xFF7A18,
                0.90f, 1.90f, 6.0f,
                "burning", 3.0f, 10.0f, 3),

            // 灰步：焚风途径的身法，化灰移位，原地留下一道灼痕。
            new TechniqueDef(
                "tq_huibu", "灰步", "Ash Step",
                "被焚风抽干的那一片空气还在，借它一步跨开，落脚处留灰。",
                TechniqueId.Mobility, "sprite_003", 4,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "HandAsh", "HandEmber", 0xFF5E1A,
                0.60f, 1.8f, 0.4f,
                "weakened", 2.0f, 6.0f, 3),
        };

        public static IReadOnlyList<TechniqueDef> All { get { return _all; } }

        private static readonly Dictionary<string, TechniqueDef> _byId = new Dictionary<string, TechniqueDef>(_all.Length);

        static TechniqueDb()
        {
            for (int i = 0; i < _all.Length; i++)
                if (_all[i] != null && !string.IsNullOrEmpty(_all[i].Id)) _byId[_all[i].Id] = _all[i];
        }

        public static TechniqueDef Get(string pId)
        {
            if (string.IsNullOrEmpty(pId)) return null;
            TechniqueDef def;
            return _byId.TryGetValue(pId, out def) ? def : null;
        }

        /// <summary>该单位可列出的招式：前置途径须与当前持有途径一致。境界不够的仍列出但不可用。</summary>
        public static void CollectForActor(Actor pActor, List<TechniqueDef> pOut)
        {
            if (pOut == null) return;
            pOut.Clear();
            string entryId = pActor != null ? AbilityCodexIdentity.GetId(pActor) : null;
            if (string.IsNullOrEmpty(entryId)) return;
            for (int i = 0; i < _all.Length; i++)
            {
                TechniqueDef def = _all[i];
                if (def == null) continue;
                if (!string.Equals(def.RequireEntryId, entryId, System.StringComparison.Ordinal)) continue;
                pOut.Add(def);
            }
        }

        /// <summary>资格判定：持有前置途径，且境界达到门槛。</summary>
        public static bool CanUse(Actor pActor, TechniqueDef pDef)
        {
            if (pActor == null || pDef == null || !pActor.isAlive()) return false;
            string entryId = AbilityCodexIdentity.GetId(pActor);
            if (string.IsNullOrEmpty(entryId)) return false;
            if (!string.Equals(pDef.RequireEntryId, entryId, System.StringComparison.Ordinal)) return false;
            int tier = CultivationData.GetRealmTier(pActor);
            return tier >= pDef.RequireRealmTier;
        }
    }
}
