using System.Collections.Generic;
using UnityEngine;
using Code.Combat.Fx.PixelFx;

namespace Code.Combat.Fx.BigFx
{
    /// <summary>在跑的整屏演出实体（长轨迹 / 浪弧共用）：供舞台做取消与死亡摘层。</summary>
    internal interface IBigFxEntity
    {
        /// <summary>施法者（可空；空表示不绑定施法者）。</summary>
        Actor Caster { get; }

        /// <summary>目标（可空；空表示不绑定目标）。</summary>
        Actor Target { get; }

        /// <summary>目标连锁的逐节点实体（节点 0 = 施法者、1..N = 各跳目标）；非连锁实体返回 null。</summary>
        Actor[] NodeActors { get; }

        /// <summary>本实体占用的瓦片数（只读统计）。</summary>
        int TileCount { get; }

        /// <summary>是否演完（到期 / 绑定单位死亡）。</summary>
        bool Done { get; }

        /// <summary>推进一拍。</summary>
        void Tick(float pDt);

        /// <summary>释放瓦片与 GameObject。</summary>
        void Dispose();
    }

    /// <summary>
    /// 整屏级演出（长时跨格轨迹 / 大尺度浪弧）的统一舞台：实体列表 + 根节点。
    /// 瓦片数由构造期约束（轨迹 ≤ 6×3 = 18 张、浪弧固定 3×2 = 6 张），这里不做运行时预算裁剪或挤占。
    /// 由 <see cref="Code.Combat.Fx.CombatFxFramePatch"/> 既有帧拍驱动（与 PxStage 同一处），不自己起轮询。
    /// 时间只吃传入 dt，不读 <see cref="UnityEngine.Time"/>。
    /// </summary>
    public static class BigFxStage
    {
        private static readonly List<IBigFxEntity> Live = new List<IBigFxEntity>();
        private static Transform _root;
        private static MapBox _boundWorld;

        /// <summary>排障观测：历史同时在场瓦片峰值（只读统计，不做上限裁剪）。</summary>
        public static int PeakTiles { get; private set; }

        /// <summary>当前在跑实体数。</summary>
        public static int LiveEntities { get { return Live.Count; } }

        /// <summary>当前在跑瓦片总数（按各实体 TileCount 累计）。</summary>
        public static int LiveTiles
        {
            get
            {
                int n = 0;
                for (int i = 0; i < Live.Count; i++) n += Live[i].TileCount;
                return n;
            }
        }

        /// <summary>根节点（懒建，DontDestroyOnLoad，与 PxStage.Root 同款）。</summary>
        public static Transform Root
        {
            get
            {
                if (_root == null)
                {
                    GameObject go = new GameObject("GeneCultivationBigFxStage");
                    UnityEngine.Object.DontDestroyOnLoad(go);
                    _root = go.transform;
                }
                return _root;
            }
        }

        /// <summary>起一条长轨迹（两点直线 / 折线）。</summary>
        public static void PlayTrail(TrailRequest pRequest, Vector2 pCastWorldPos, Actor pCaster = null,
            Actor pTarget = null, bool pFollowCaster = false, PxRenderLayer pLayer = PxRenderLayer.UnitGround)
        {
            BindWorld();
            Live.Add(new LongTrailFx(pRequest, pCastWorldPos, pCaster, pTarget, pFollowCaster, pLayer));
            TrackPeak();
        }

        /// <summary>
        /// 起一条「目标连锁」长轨迹：<paramref name="pNodeActors"/>[0] = 施法者、[1..N] = 各跳目标。
        /// 逐跳点亮与死亡断跳由 <see cref="TrailPlan"/> 与 <see cref="LongTrailFx"/> 处理。
        /// </summary>
        public static void PlayTrail(TrailRequest pRequest, Vector2 pCastWorldPos, Actor[] pNodeActors,
            PxRenderLayer pLayer = PxRenderLayer.UnitGround)
        {
            BindWorld();
            Live.Add(new LongTrailFx(pRequest, pCastWorldPos, pNodeActors[0], null, true, pLayer, pNodeActors));
            TrackPeak();
        }

        /// <summary>起一条浪弧。</summary>
        public static void PlayWaveArc(WaveArcSpec pSpec, Vector2 pCastWorldPos, Actor pCaster = null,
            Actor pTarget = null, PxRenderLayer pLayer = PxRenderLayer.Main)
        {
            BindWorld();
            Live.Add(new WaveArcFx(pSpec, pCastWorldPos, pCaster, pTarget, pLayer));
            TrackPeak();
        }

        /// <summary>摘掉绑定该施法者的实体，返回摘掉的实体数。</summary>
        public static int CancelByCaster(Actor pCaster)
        {
            if (pCaster == null) return 0;
            BindWorld();
            int n = 0;
            for (int i = Live.Count - 1; i >= 0; i--)
            {
                IBigFxEntity e = Live[i];
                if (!ReferenceEquals(e.Caster, pCaster)) continue;
                e.Dispose();
                Live.RemoveAt(i);
                n++;
            }
            return n;
        }

        /// <summary>摘掉绑定该目标的实体，返回摘掉的实体数。</summary>
        public static int CancelByTarget(Actor pTarget)
        {
            if (pTarget == null) return 0;
            BindWorld();
            int n = 0;
            for (int i = Live.Count - 1; i >= 0; i--)
            {
                IBigFxEntity e = Live[i];
                if (!MatchesTarget(e, pTarget)) continue;
                e.Dispose();
                Live.RemoveAt(i);
                n++;
            }
            return n;
        }

        private static bool MatchesTarget(IBigFxEntity pEntity, Actor pTarget)
        {
            if (ReferenceEquals(pEntity.Target, pTarget)) return true;
            Actor[] nodes = pEntity.NodeActors;
            if (nodes == null) return false;
            for (int i = 0; i < nodes.Length; i++)
            {
                if (ReferenceEquals(nodes[i], pTarget)) return true;
            }
            return false;
        }

        /// <summary>推进一拍：逐实体 Tick，演完即释放。dt ≤ 0 不推进。</summary>
        public static void Tick(float pDt)
        {
            BindWorld();
            if (World.world == null) return;
            if (pDt <= 0f || float.IsNaN(pDt) || float.IsInfinity(pDt) || Live.Count == 0) return;
            for (int i = Live.Count - 1; i >= 0; i--)
            {
                IBigFxEntity e = Live[i];
                e.Tick(pDt);
                if (e.Done)
                {
                    e.Dispose();
                    Live.RemoveAt(i);
                }
            }
        }

        /// <summary>清场：释放全部实体瓦片，不碰地形（换场 / 读档安全）。</summary>
        public static void Clear()
        {
            for (int i = 0; i < Live.Count; i++) Live[i].Dispose();
            Live.Clear();
        }

        private static void TrackPeak()
        {
            int tiles = LiveTiles;
            if (tiles > PeakTiles) PeakTiles = tiles;
        }

        /// <summary>世界切换清场：与 PxStage 同款；世界为 null 时清场并返回。</summary>
        private static void BindWorld()
        {
            MapBox world = World.world;
            if (world == null)
            {
                if (!ReferenceEquals(null, _boundWorld)) { _boundWorld = null; Clear(); }
                return;
            }
            if (!ReferenceEquals(world, _boundWorld))
            {
                _boundWorld = world;
                Clear();
            }
        }
    }
}