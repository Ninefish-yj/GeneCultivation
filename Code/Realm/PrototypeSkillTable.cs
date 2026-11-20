// ============================================================
// 图鉴超能技能表：396 条 cx_ 技能的薄适配器。
// 每个单位只能使用自己持有的当前图鉴能力（ds_codex_ability）。
// ============================================================

using System.Collections.Generic;
using Code.Data;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Realm
{
    /// <summary>图鉴技能视图：直接持有条目，不再复制名称/描述，避免与数据源漂移。</summary>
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
        internal static readonly Dictionary<Actor, float> _nextCast = new Dictionary<Actor, float>();
        private static float _nextSweep;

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

        /// <summary>返回单位当前显式绑定的图鉴技能；无绑定时不提供替代技能。</summary>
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

        public static bool CastSpecific(Actor pActor, ProtoSkill pSkill, out string pReason)
        {
            return CastSpecific(pActor, pSkill, null, out pReason);
        }

        /// <summary>校验当前归属后，进入唯一的图鉴代价、演出与玩法结算管线。</summary>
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

        /// <summary>战斗 AI 在冷却结束后，对真实敌对目标施放当前图鉴能力。</summary>
        public static void TryCast(Actor pActor, float pNow)
        {
            try
            {
                if (pActor == null || !pActor.isAlive()) return;
                Actor target = pActor.attack_target as Actor;
                if (target == null || !target.isAlive() || target == pActor) return;

                bool hostile = false;
                try
                {
                    hostile = pActor.kingdom != null && target.kingdom != null
                        && pActor.kingdom.isEnemy(target.kingdom);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                if (!hostile) return;

                // 交战判定：原来只要全图有 attack_target 就施法（行军路上也放），
                // 看起来就是"技能到处乱甩"。现在必须真正贴脸交战，且射程有上限。
                float dist = Vector2.Distance(pActor.current_position, target.current_position);
                if (dist > 9f) return;
                if (!pActor.isFighting() && dist > 4.5f) return;

                float next;
                if (_nextCast.TryGetValue(pActor, out next) && pNow < next) return;
                ProtoSkill skill = ForActor(pActor);
                if (skill == null) return;

                // 冷却拉长并加抖动：避免一群单位同一时刻集体开大（同屏满屏技能）
                float interval = Mathf.Max(3f, 8f - skill.Tier * 0.4f) * (0.85f + Random.value * 0.3f);
                _nextCast[pActor] = pNow + interval;
                string reason;
                CastSpecific(pActor, skill, target, out reason);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>以快照遍历存活单位，避免施法击杀改变正在遍历的集合。</summary>
        public static void TryCastAll(float pNow)
        {
            try
            {
                if (pNow < _nextSweep) return;
                _nextSweep = pNow + 0.5f;
                if (World.world == null || World.world.units == null) return;

                // 只扫描镜头附近的单位（原来遍历全世界存活单位，行军中的军队也会全图放技能，
                // 观感就是"技能一直在乱放"，而且每 0.5 秒复制一次全量列表很吃性能）。
                Camera cam = Camera.main;
                if (cam == null) return;
                WorldTile centerTile = World.world.GetTileSimple(
                    (int)cam.transform.position.x, (int)cam.transform.position.y);
                if (centerTile == null) return;
                var units = Code.Core.WorldQuery.SnapshotNearby(centerTile, 24, 60f, false);
                if (units == null) return;

                int guard = 0;
                for (int i = 0; i < units.Count && guard++ < 80; i++)
                    TryCast(units[i], pNow);
                Prune(pNow);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        public static void Prune(float pNow)
        {
            try
            {
                if (_nextCast.Count == 0) return;
                var dead = new List<Actor>();
                foreach (var kv in _nextCast)
                    if (kv.Key == null || !kv.Key.isAlive()) dead.Add(kv.Key);
                foreach (var actor in dead) _nextCast.Remove(actor);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }
}
