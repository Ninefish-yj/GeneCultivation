// ============================================================
// 召唤引擎（v0.18.99 召唤体系）
// 单一职责：召唤物生成 + 生命周期管理（与超能数据/效果引擎解耦）。
// 效果入口：AbilityCodexEffect.Execute → SummonEngine.TrySummon；
// 帧驱动：CombatFxFramePatch.Postfix → SummonEngine.Tick（与演出层同节奏）。
// 实现：按超能小类映射原版生物 asset（wolf/bear/bee/crab/ghost），
//       在目标相邻格生成野生单位并 addAggro 当前目标，短暂作战后消散，
//       防世界污染与存档膨胀（召唤物不写任何模组数据）。
// ============================================================

using System.Collections.Generic;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Realm.Prototype
{
    public static class SummonEngine
    {
        /// <summary>召唤物同时存活上限（防堆叠刷屏）</summary>
        public const int MAX_ACTIVE = 4;

        /// <summary>召唤物存活时长（秒，现实时间，与特效层同节奏）</summary>
        private const float LIFETIME = 8f;

        private sealed class SummonedUnit
        {
            public Actor Actor;
            public float Remaining;
        }

        private static readonly List<SummonedUnit> _active = new List<SummonedUnit>();

        /// <summary>图鉴系别 → 原版生物 asset id（召唤物只借用外形，不写模组数据）</summary>
        private static string PickAsset(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return "wolf";
            switch (pEntry.Series)
            {
                case AbilitySeries.Beast: return RandomUnit("wolf", "bear");
                case AbilitySeries.Body: return "bear";
                case AbilitySeries.Perception:
                case AbilitySeries.Mind: return RandomUnit("bee", "ghost");
                case AbilitySeries.Space:
                case AbilitySeries.Time: return "ghost";
                case AbilitySeries.Life: return RandomUnit("bee", "crab");
                case AbilitySeries.Death: return RandomUnit("skeleton", "ghost");
                case AbilitySeries.Fate: return RandomUnit("ghost", "bee");
                case AbilitySeries.Machine: return "crab";
                case AbilitySeries.Concept: return RandomUnit("ghost", "bee");
                default: return RandomUnit("bee", "crab");
            }
        }

        private static string RandomUnit(string a, string b)
        {
            return UnityEngine.Random.value < 0.5f ? a : b;
        }

        /// <summary>
        /// 召唤入口（由图鉴效果等共享玩法调用）。
        /// 在锚点相邻格生成野生召唤物，专注攻击当前目标。
        /// </summary>
        /// <param name="count">本次尝试召唤数量，受 MAX_ACTIVE 存活上限截断。</param>
        /// <param name="atPos">目标为空时的落点锚点（领域类超能以领域中心为锚）。</param>
        /// <param name="overrideAssetId">指定单位 asset id；非空则绕过按系别的随机映射。</param>
        public static void TrySummon(Actor owner, Actor target, AbilityCodexEntry pEntry, int count = 1, Vector2? atPos = null, string overrideAssetId = null)
        {
            if (owner == null || pEntry == null) return;
            if (!owner.isAlive()) return;
            if (World.world == null || World.world.units == null) return;
            count = Mathf.Max(1, count);

            Vector2 anchor = target != null ? target.current_position
                : atPos.HasValue ? atPos.Value
                : owner.current_position;

            for (int i = 0; i < count; i++)
            {
                if (_active.Count >= MAX_ACTIVE) return;
                if (!SpawnOne(owner, target, anchor, pEntry, overrideAssetId)) return;
            }
        }

        /// <summary>在锚点相邻格生成一只召唤物并登记生命周期；失败返回 false。</summary>
        private static bool SpawnOne(Actor owner, Actor target, Vector2 anchor, AbilityCodexEntry pEntry, string overrideAssetId = null)
        {
            WorldTile tile = FindAdjacentTile(anchor);
            if (tile == null) return false;

            try
            {
                string asset = PickAsset(pEntry);
                // 专属单位 id 优先；库内不存在时回退按系别映射，避免传错 id 生成空单位
                if (!string.IsNullOrEmpty(overrideAssetId) && AssetManager.actor_library.has(overrideAssetId))
                    asset = overrideAssetId;
                Actor summoned = World.world.units.spawnNewUnit(asset, tile, false, false, 0.6f, null);
                if (summoned == null) return false;

                // v0.45.48：修复NullReferenceException——确保召唤物有kingdom，否则prepareForMetaChecks会崩
                if (summoned.kingdom == null)
                {
                    try
                    {
                        Kingdom wildKingdom = World.world.kingdoms_wild.get(summoned.asset.kingdom_id_wild);
                        if (wildKingdom != null)
                        {
                            summoned.setKingdom(wildKingdom);
                        }
                    }
                    catch (System.Exception ksEx)
                    {
                        Code.Core.DSDebug.Verbose("[Summon] 设置kingdom失败: " + ksEx.Message);
                    }
                }

                // 标记 + 登记生命周期（原版自定义数据容器为 float）
                var sumData = Code.Data.ActorDataAccessor.GetData(summoned);
                if (sumData == null) { sumData = new ActorData(); Code.Data.ActorDataAccessor.SetData(summoned, sumData); }
                if (sumData.custom_data_float == null)
                    sumData.custom_data_float = new CustomDataContainer<float>();
                sumData.custom_data_float["ds_summoned"] = 1f;
                _active.Add(new SummonedUnit { Actor = summoned, Remaining = LIFETIME });

                // 专注攻击当前目标（野生生物会与周围卷入战斗，短寿命限幅影响；目标缺失时不绑仇恨）
                if (target != null)
                {
                    try { summoned.addAggro(target); } catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[Summon] aggro: " + dsEx.Message); }
                }
                return true;
            }
            catch (System.Exception dsEx)
            {
                Code.Core.DSDebug.Verbose("[Summon] 召唤失败: " + dsEx.Message);
                return false;
            }
        }

        /// <summary>帧驱动：倒计时，超时消散召唤物（移出世界，不走死亡链）</summary>
        public static void Tick(float dt)
        {
            if (World.world == null)
            {
                if (_active.Count > 0) _active.Clear();
                return;
            }
            if (_active.Count == 0) return;

            for (int i = _active.Count - 1; i >= 0; i--)
            {
                var s = _active[i];
                if (s.Actor == null || !s.Actor.isAlive())
                {
                    _active.RemoveAt(i);
                    continue;
                }
                s.Remaining -= dt;
                if (s.Remaining <= 0f)
                {
                    try { s.Actor.removeByMetamorphosis(); } catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[Summon] 消散: " + dsEx.Message); }
                    _active.RemoveAt(i);
                }
            }
        }

        /// <summary>世界切换/卸载：清空召唤登记（召唤物随世界销毁）</summary>
        public static void ClearAll()
        {
            _active.Clear();
        }

        /// <summary>目标相邻格找可站立点（过滤液体/边界，最多尝试 12 次）</summary>
        private static WorldTile FindAdjacentTile(Vector2 pos)
        {
            try
            {
                for (int i = 0; i < 12; i++)
                {
                    int dx = UnityEngine.Random.Range(-2, 3);
                    int dy = UnityEngine.Random.Range(-2, 3);
                    if (dx == 0 && dy == 0) continue;
                    WorldTile t = World.world.GetTileSimple((int)(pos.x + dx), (int)(pos.y + dy));
                    if (t != null && !t.is_liquid) return t;
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            return null;
        }
    }
}
