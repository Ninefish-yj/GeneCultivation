
using System.Collections.Generic;
using Code.Data;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Realm
{
    public sealed class ProtoSkill
    {
        internal readonly AbilityCodexEntry Entry;

        public string Id { get; }
        public string NameZh => Entry.Name;
        public string NameEn => Entry.NameEn;
        public string DescZh => Entry.Mechanism + "｜代价：" + Entry.CostText;
        public string DescEn => Entry.Scene;
        public int Tier => Mathf.Clamp(Entry.Tier, 1, 13);

        internal ProtoSkill(AbilityCodexEntry pEntry)
        {
            Entry = pEntry;
            Id = AbilityCodexEffect.SkillPrefix + pEntry.Id;
        }
    }

    public static class PrototypeSkillTable
    {
        private static Dictionary<string, ProtoSkill> _byKey;

        private static void Build()
        {
            _byKey = new Dictionary<string, ProtoSkill>(AbilityCodexDb.Count);
            IReadOnlyList<AbilityCodexEntry> all = AbilityCodexDb.All;
            for (int i = 0; i < all.Count; i++)
            {
                AbilityCodexEntry e = all[i];
                if (e == null) continue;
                var skill = new ProtoSkill(e);
                _byKey[skill.Id] = skill;
            }
        }

        public static ProtoSkill ForActor(Actor pActor)
        {
            try
            {
                if (pActor == null || !pActor.isAlive()) return null;
                if (_byKey == null) Build();
                if (CultivationData.GetRealmTier(pActor) <= 0) return null;

                AbilityCodexEntry codex = AbilityCodexIdentity.Get(pActor);
                if (codex == null) return null;
                ProtoSkill skill;
                return _byKey.TryGetValue(AbilityCodexEffect.SkillPrefix + codex.Id, out skill)
                    ? skill
                    : null;
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[异常] " + e.Message);
                return null;
            }
        }

        public static ProtoSkill ById(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            if (_byKey == null) Build();
            ProtoSkill skill;
            return _byKey.TryGetValue(id, out skill) ? skill : null;
        }

        public static bool CastSpecific(Actor pActor, ProtoSkill pSkill, out string pReason)
        {
            return CastSpecific(pActor, pSkill, null, out pReason);
        }

        public static bool CastSpecific(Actor pActor, ProtoSkill pSkill, Actor pTarget, out string pReason)
        {
            pReason = null;
            if (pActor == null || !pActor.isAlive()) { pReason = "单位无效"; return false; }
            if (pSkill == null) { pReason = "招式无效"; return false; }
            if (World.world == null || World.world.isPaused()) { pReason = "世界暂停"; return false; }
            if (!AbilityCodexEffect.IsCodexSkill(pSkill.Id)) { pReason = "非图鉴技能"; return false; }

            ProtoSkill bound = ForActor(pActor);
            if (bound == null) { pReason = "未绑定图鉴超能或尚未踏入修行"; return false; }
            if (!string.Equals(pSkill.Id, bound.Id, System.StringComparison.Ordinal))
            {
                pReason = "不属于本单位当前绑定的图鉴超能";
                return false;
            }

            return AbilityCodexEffect.Cast(pActor, bound, pTarget, out pReason);
        }
    }
}
