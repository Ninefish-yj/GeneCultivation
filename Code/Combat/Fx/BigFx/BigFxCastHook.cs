using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Combat.AI;
using Code.Combat.Fx.PixelFx;
using Code.Combat.TerrainRewrite;
using Code.Core;

namespace Code.Combat.Fx.BigFx
{
    /// <summary>
    /// 整屏演出能力层 → 现役招式释放路径的唯一接入点（只读上下文、不改结算）。
    /// 命中现役编号就直接调用整屏能力层，不做运行时回退；传入的施法者 / 目标 / 规格不合法属于调用方 bug，
    /// 让它在测试 / 开发期暴露并修源头。保留的是业务规则：火只改陆地、水只改水面；失律斩断由
    /// <see cref="PxPassiveFx.OnHit"/> 先行拦截；死亡收尾与换场 / 读档清理由运行态负责，不写存档结构。
    ///
    /// 挂接对照（全部用现役编号与现役名，不新增图鉴条目）：
    ///   · 雷 · 连锁闪·串跳（tq_chain_leap / sprite_284）→ 目标连锁跨格轨迹（1 施法者 + 最多 4 跳目标）
    ///   · 雷 · 麻索·缠筋（tq_lash_wrap / sprite_285）→ 目标连锁跨格轨迹（1 施法者 + 主目标 + 最多 2 个近邻）
    ///   · 水 · 水之九律·倾天·大潮（sprite_143 / wave-fall）→ 整屏浪弧 PlayWaveArc + 水面改写 BeginArc(WaterToLand)
    ///   · 火 · 火之九律·燎原·焦土（sprite_005 / scorch-crack）→ 地面焦土改写 BeginCircle(Scorch)
    /// </summary>
    internal static class BigFxCastHook
    {
        /// <summary>目标连锁总节点上限（与 TrailPlan.MaxNodes = 5 对齐：1 施法者 + 4 跳目标）。</summary>
        private const int MaxChainNodes = 5;
        /// <summary>连锁闪·串跳：主目标 + 最多 3 个后续跳（总 4 个目标节点）。</summary>
        private const int ChainLeapHops = 4;
        /// <summary>麻索·缠筋：主目标 + 最多 2 个近邻（总 3 个目标节点）。</summary>
        private const int LashWrapHops = 3;
        /// <summary>逐跳搜索下一目标的半径（格）：在上一跳落点附近找最近的未选敌人。</summary>
        private const float ChainHopRadiusTiles = 9f;
        private const float ChainDurationSeconds = 4.5f;
        /// <summary>绕开逐跳搜索的区块扫描半径（与 TechniqueAim.ChunkRadius 同口径）。</summary>
        private const int ChunkRadius = 8;
        /// <summary>连锁纵向总跨度上限（格）：3 行瓦片 15 格 − 上下各 40px 留边 2.5 格 = 12.5，取 12。</summary>
        private const float ChainMaxVerticalTiles = 12f;

        // 节流：同一施法者同一九律被动在演出存续期内不重复起播（否则每次普攻命中都叠一圈焦土 / 一条浪弧）。
        private const float ScorchCooldownSeconds = 6f;
        private const float TideCooldownSeconds = 5f;
        private static readonly Dictionary<Actor, float> NextScorchAt = new Dictionary<Actor, float>();
        private static readonly Dictionary<Actor, float> NextTideAt = new Dictionary<Actor, float>();

        /// <summary>换场 / 读档清场：丢掉节流时间戳（运行态，不写存档）。</summary>
        public static void Reset()
        {
            NextScorchAt.Clear();
            NextTideAt.Clear();
        }

        /// <summary>技巧施放像素层的接入：命中雷系两条现役链技时叠加目标连锁整屏轨迹。</summary>
        public static void OnTechniqueCast(string pTechniqueId, Actor pCaster, Actor pTarget)
        {
            switch (pTechniqueId)
            {
                case "tq_chain_leap": PlayChainTrail(pCaster, pTarget, ChainLeapHops, 284); break;
                case "tq_lash_wrap": PlayChainTrail(pCaster, pTarget, LashWrapHops, 285); break;
            }
        }

        /// <summary>
        /// 雷系目标连锁：节点 0 = 施法者，节点 1 = 主目标（无则搜索近敌），后续逐跳取上一跳落点附近最近未选敌人。
        /// 链长与纵向跨度在组链时按瓦片网格上限直接约束（路径 ≤ MaxChainSpanTiles = 40 格、纵向 ≤ 12 格）。
        /// </summary>
        public static void PlayChainTrail(Actor pCaster, Actor pTarget, int pMaxHops, int pSeed)
        {
            Actor[] actors = BuildChainActors(pCaster, pTarget, pMaxHops);
            if (actors.Length < TrailPlan.MinNodes) return; // 场上没有可连的第二个目标，不立链

            Vector2 anchor = FxAnchors.Of(pCaster, pCaster.current_position);
            float[] tx = new float[actors.Length];
            float[] ty = new float[actors.Length];
            for (int i = 0; i < actors.Length; i++)
            {
                Vector2 p = i == 0 ? anchor : FxAnchors.Of(actors[i], actors[i].current_position);
                tx[i] = p.x - anchor.x;
                ty[i] = p.y - anchor.y;
            }
            TrailRequest req = TrailRequest.FromActorChain(tx, ty, BigFxElement.Thunder, ChainDurationSeconds, pSeed);
            BigFxStage.PlayTrail(req, anchor, actors, PxRenderLayer.UnitGround);
        }

        /// <summary>
        /// 九律被动命中瞬间的接入（由 <see cref="PxPassiveFx.OnHit"/> 调用，入参是现役能力条目号）：
        /// sprite_005 燎原 → 地面焦土圈；sprite_143 倾天 → 整屏浪弧 + 水面改写。失律拦截已在 OnHit 入口完成。
        /// </summary>
        public static void OnPassiveHit(Actor pAttacker, Actor pVictim, string pEntryId)
        {
            switch (pEntryId)
            {
                case "sprite_005": PlayScorchCircle(pAttacker, pVictim); break;
                case "sprite_143": PlayTideWave(pAttacker, pVictim); break;
            }
        }

        /// <summary>火 · 燎原·焦土：只改地面（Scorch 规则只命中陆地格），10s 后逐格还原。</summary>
        public static void PlayScorchCircle(Actor pCaster, Actor pVictim)
        {
            if (!Throttle(NextScorchAt, pCaster, ScorchCooldownSeconds)) return;
            Vector2 foot = FxAnchors.GroundFootOf(pVictim, pVictim.current_position);
            TerrainRewriteRuntime.BeginCircle(foot.x, foot.y, TerrainRewriteCore.ScorchCircleRadiusTiles,
                TerrainRewriteKind.Scorch, TerrainRewriteCore.DefaultRestoreSeconds, false, pCaster);
        }

        /// <summary>
        /// 水 · 倾天·大潮：整屏浪弧（24 格幅宽，波峰自左向右推进）从目标左侧 12 格起浪扫过目标；
        /// Arc 水面改写只改水面（WaterToLand：浪退露出湿陆），不碰陆地 / 焦土；10s 后逐格还原。
        /// </summary>
        public static void PlayTideWave(Actor pCaster, Actor pVictim)
        {
            if (!Throttle(NextTideAt, pCaster, TideCooldownSeconds)) return;
            Vector2 foot = FxAnchors.GroundFootOf(pVictim, pVictim.current_position);
            // 浪弧锚点 = 波峰基准线左端：以目标为画幅中心左偏 12 格（WidthTiles/2），波峰线对齐目标脚下。
            Vector2 waveAnchor = new Vector2(foot.x - WaveArcSpec.WidthTiles * 0.5f, foot.y + 0.25f);
            BigFxStage.PlayWaveArc(WaveArcSpec.Default(BigFxElement.Water, 3.4f, 143),
                waveAnchor, pCaster, pVictim, PxRenderLayer.Main);

            // 水面改写：以浪弧起点为圆心、朝右（angle 0）±55° 的弧带，只把水面改成陆（WaterToLand）。
            TerrainRewriteRuntime.BeginArc(waveAnchor.x, foot.y, TerrainRewriteCore.WaveArcRadiusTiles,
                0f, TerrainRewriteCore.WaveArcHalfAngleDeg, TerrainRewriteKind.WaterToLand,
                TerrainRewriteCore.DefaultRestoreSeconds, false, pCaster);
        }

        /// <summary>节流：同一施法者两次被动大演出之间至少隔 pCooldownSeconds；换场 / 死亡清掉过期项。</summary>
        private static bool Throttle(Dictionary<Actor, float> pTable, Actor pActor, float pCooldownSeconds)
        {
            float now = Time.realtimeSinceStartup;
            if (pTable.Count > 64) PruneTable(pTable);
            if (pActor != null)
            {
                float due;
                if (pTable.TryGetValue(pActor, out due) && now < due) return false;
                pTable[pActor] = now + pCooldownSeconds;
            }
            return true;
        }

        private static void PruneTable(Dictionary<Actor, float> pTable)
        {
            float now = Time.realtimeSinceStartup;
            var dead = new List<Actor>();
            foreach (KeyValuePair<Actor, float> kv in pTable)
            {
                if (kv.Key == null || !kv.Key.isAlive() || kv.Value <= now - 30f) dead.Add(kv.Key);
            }
            for (int i = 0; i < dead.Count; i++) pTable.Remove(dead[i]);
        }

        /// <summary>组链：节点 0 施法者，节点 1 主目标（空则近敌），之后逐跳取上一落点附近最近未选敌人。</summary>
        private static Actor[] BuildChainActors(Actor pCaster, Actor pTarget, int pMaxHops)
        {
            int hops = pMaxHops > MaxChainNodes - 1 ? MaxChainNodes - 1 : pMaxHops;
            var list = new List<Actor>(hops + 1) { pCaster };
            Vector2 origin = FxAnchors.Of(pCaster, pCaster.current_position);
            float pathTiles = 0f;
            float minY = origin.y, maxY = origin.y;
            Vector2 prev = origin;

            Actor candidate = pTarget != null && pTarget != pCaster && pTarget.isAlive()
                ? pTarget
                : NearestEnemy(pCaster, origin, ChainHopRadiusTiles, list);
            while (list.Count < hops + 1 && candidate != null)
            {
                Vector2 p = FxAnchors.Of(candidate, candidate.current_position);
                float hop = Vector2.Distance(prev, p);
                if (pathTiles + hop > TrailPlan.MaxChainSpanTiles) break;
                float ny0 = Math.Min(minY, p.y), ny1 = Math.Max(maxY, p.y);
                if (ny1 - ny0 > ChainMaxVerticalTiles) break;
                list.Add(candidate);
                pathTiles += hop;
                minY = ny0;
                maxY = ny1;
                prev = p;
                candidate = list.Count < hops + 1
                    ? NearestEnemy(pCaster, prev, ChainHopRadiusTiles, list)
                    : null;
            }
            return list.ToArray();
        }

        private static Actor NearestEnemy(Actor pCaster, Vector2 pFrom, float pRadiusTiles, List<Actor> pExclude)
        {
            WorldTile tile = World.world.GetTileSimple((int)pFrom.x, (int)pFrom.y);
            List<Actor> nearby = WorldQuery.SnapshotNearby(tile, ChunkRadius, pRadiusTiles, false);
            Actor best = null;
            float bestD = float.MaxValue;
            for (int i = 0; i < nearby.Count; i++)
            {
                Actor a = nearby[i];
                if (a == null || a == pCaster || !a.isAlive()) continue;
                if (pExclude.Contains(a)) continue;
                if (!CombatBrain.IsEnemy(pCaster, a)) continue;
                float d = Vector2.Distance(pFrom, a.current_position);
                if (d > pRadiusTiles + 0.25f) continue;
                if (d < bestD) { bestD = d; best = a; }
            }
            return best;
        }
    }
}
