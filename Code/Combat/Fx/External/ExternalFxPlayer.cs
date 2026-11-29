// ============================================================
// 文件: ExternalFxPlayer.cs
// 归属: Code.Combat.Fx.External
// 职责: 外部序列帧播放门面——把 ExternalFxLibrary 加载的帧书挂到现有
//       池化粒子核心（CombatFxCore），复用其层级/材质/跟随/回收/帧翻页，
//       不另建播放器与 GameObject 池。
// 回退契约: 素材缺失/帧不足时 TryGet 失败，本门面返回 null，调用方按现有
//           程序化图元兜底；门面自身不抛异常。
// 素材边界: 帧书为本模组原创生产；本层只做播放接入，不复制第三方素材。
// ============================================================
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>外部序列帧播放门面。</summary>
    internal static class ExternalFxPlayer
    {
        /// <summary>
        /// 常驻循环去重表（v0.59.34）：同一单位同一种常驻帧书只保留一层。
        /// 之前每次施法都新建一个 Life=∞ 的循环粒子，反复叠 Buff 会越叠越亮，
        /// 且这些粒子永不到期、把帧书永久钉在缓存里。
        /// </summary>
        private static readonly Dictionary<string, Dictionary<Actor, CombatFxParticle>> _looped =
            new Dictionary<string, Dictionary<Actor, CombatFxParticle>>();
        private static int _loopOps;
        private static readonly List<string> _loopRemoveBuf = new List<string>();
        /// <summary>
        /// 单次演出：在 pPos 播放整段帧书。
        /// </summary>
        /// <param name="pId">特效目录 id（清单 gc_*）。</param>
        /// <param name="pPos">世界坐标。</param>
        /// <param name="worldTiles">目标世界宽（格）；超大尺寸仍受核心单粒子上限门禁压缩。</param>
        /// <param name="layerOverride">强制图层；传 null 用帧书 meta 建议图层。</param>
        /// <param name="follow">绑定单位（非空时每帧跟随，单位死亡自动回收）。</param>
        /// <param name="tint">染色；传 null 保持素材原色。</param>
        /// <param name="order">同层排序偏移。</param>
        /// <param name="from">弹道起点（世界坐标）；非空且无跟随/非循环时，帧书从起点匀速飞向目标点。</param>
        /// <param name="flightTime">弹道飞行时长（秒）；速度按距离/时长夹紧到 2~18 格/秒。</param>
        /// <returns>挂到核心的粒子；缺素材返回 null。</returns>
        public static CombatFxParticle Play(string pId, Vector2 pPos, float worldTiles,
            FxLayer? layerOverride = null, Actor follow = null, Color? tint = null, int order = 0,
            Vector2? from = null, float flightTime = 0f)
        {
            if (!ExternalFxLibrary.TryGet(pId, out ExternalFxBook book)) return null;
            FxLayer layer = layerOverride.HasValue ? layerOverride.Value : MapLayer(book.Layer);
            return SpawnBook(book, pPos, worldTiles, layer, follow, tint, order, looped: false, from, flightTime);
        }

        /// <summary>
        /// 常驻循环：跟随 follow 播放循环帧书；单位死亡由核心自动回收。
        /// 循环场必须绑定单位，避免无主帧书常驻泄漏。
        /// </summary>
        public static CombatFxParticle PlayLooped(string pId, Vector2 pPos, float worldTiles, Actor follow,
            FxLayer? layerOverride = null, int order = 0)
        {
            if (follow == null) return null;
            if (!ExternalFxLibrary.TryGet(pId, out ExternalFxBook book)) return null;
            FxLayer layer = layerOverride.HasValue ? layerOverride.Value : MapLayer(book.Layer);
            CombatFxParticle p = SpawnBook(book, pPos, worldTiles, layer, follow, null, order, looped: true);
            if (p != null) Remember(pId, follow, p);
            return p;
        }

        /// <summary>记录常驻粒子，并把同单位同 id 的旧层收掉。</summary>
        private static void Remember(string pId, Actor pFollow, CombatFxParticle pNew)
        {
            Dictionary<Actor, CombatFxParticle> byActor;
            if (!_looped.TryGetValue(pId, out byActor))
            {
                byActor = new Dictionary<Actor, CombatFxParticle>();
                _looped[pId] = byActor;
            }
            CombatFxParticle old;
            if (byActor.TryGetValue(pFollow, out old) && old != null && old.Alive) old.Kill();
            byActor[pFollow] = pNew;

            // 每 128 次顺手清一遍死单位，避免字典随历史施法者无限膨胀。
            if (++_loopOps < 128) return;
            _loopOps = 0;
            _loopRemoveBuf.Clear();
            foreach (var kv in _looped)
            {
                List<Actor> dead = null;
                foreach (var pair in kv.Value)
                {
                    if (pair.Key == null || !pair.Key.isAlive() || pair.Value == null || !pair.Value.Alive)
                    {
                        if (dead == null) dead = new List<Actor>();
                        dead.Add(pair.Key);
                    }
                }
                if (dead == null) continue;
                for (int i = 0; i < dead.Count; i++) kv.Value.Remove(dead[i]);
                if (kv.Value.Count == 0) _loopRemoveBuf.Add(kv.Key);
            }
            for (int i = 0; i < _loopRemoveBuf.Count; i++) _looped.Remove(_loopRemoveBuf[i]);
        }

        /// <summary>清空常驻去重表（换世界/换档）；粒子本身由 CombatFxCore.Clear 统一回收。</summary>
        internal static void ClearLooped()
        {
            _looped.Clear();
            _loopOps = 0;
        }

        /// <summary>单位死亡时从循环去重表摘除（粒子由内核 ReleaseActorFx 主动 Kill）。</summary>
        internal static void ClearForActor(Actor actor)
        {
            if (actor == null) return;
            try
            {
                foreach (var kv in _looped)
                {
                    if (kv.Value != null) kv.Value.Remove(actor);
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[ExternalFxPlayer] ClearForActor: " + e.Message); }
        }

        private static CombatFxParticle SpawnBook(ExternalFxBook book, Vector2 pPos, float worldTiles,
            FxLayer layer, Actor follow, Color? tint, int order, bool looped,
            Vector2? from = null, float flightTime = 0f)
        {
            Code.Core.DSDebug.Verbose("[GeneCultivation] 外部特效播放: " + book.SourceId
                + " frames=" + book.FrameCount + " layer=" + book.Layer + " blend=" + book.Blend
                + " loop=" + looped + " tiles=" + worldTiles);
            Sprite first = book.Frames[0];
            float texW = Mathf.Max(1f, first.rect.width);
            float ppu = Mathf.Max(1f, book.Ppu > 0f ? book.Ppu : first.pixelsPerUnit);

            // 核心 localScale = Px*100；世界宽 = localScale × texW/ppu，反解 Px 得到目标世界宽。
            float px = worldTiles * ppu / (texW * 100f);
            // 单次：帧长 = 帧数 / 帧率；循环：寿命交给跟随单位，不设到期。
            float life = looped ? float.PositiveInfinity : book.FrameCount / Mathf.Max(0.01f, book.Fps);

            // 弹道飞行：仅单次、无跟随、给起点时，从起点匀速直线飞向目标点（口径与程序化
            // SpawnProjectile 一致：时长 Release×TimeMult，速度按距离夹紧 2~18 格/秒）。
            // 手绘帧书姿态已含俯冲/扑击角度，保留原朝向，不按速度翻转。
            Vector2 start = pPos;
            Vector2 vel = Vector2.zero;
            bool ballistic = !looped && follow == null && from.HasValue;
            if (ballistic)
            {
                start = from.Value;
                Vector2 delta = pPos - start;
                float dist = delta.magnitude;
                if (dist > 0.0001f)
                {
                    float flight = Mathf.Max(0.12f, flightTime);
                    // 帧长可能短于飞行段：寿命覆盖到飞行结束，避免帧播完提前回收、断在半空。
                    life = Mathf.Max(life, flight);
                    vel = delta.normalized * Mathf.Clamp(dist / Mathf.Max(0.01f, flight), 2f, 18f);
                }
                else ballistic = false;
            }

            CombatFxParticle p = CombatFxCore.Spawn(book.Frames, start, px, life, layer, order, ignoreBudget: true);
            if (p == null) return null;

            // TakeCore 复位为 15fps/不循环，这里按帧书契约覆写。
            p.Fps = book.Fps;
            p.Loop = looped;
            // v0.59.8：单次演出按真实时间推进——大招击停时序列帧不停住；常驻循环仍随模拟时间走。
            p.ForceRealtime = !looped;

            // 跟随型帧书：避免单层贴皮——地面类贴地，其余按头部锚点悬浮周身/头顶；
            // 短滞后跟随形成绕体飞行感，低频脉冲做尺寸/明暗呼吸起伏。单次无跟随件不套用。
            p.FollowActor = follow;
            p.FollowOffset = Vector2.zero;
            if (follow != null)
            {
                bool grounded = book.Layer == ExternalFxLayer.Ground;
                p.Anchor(grounded ? FxAnchor.Center : FxAnchor.Head);
                p.Lagged(0.12f);
                p.Pulse(1.6f, 0.18f);
            }
            if (ballistic) p.Moving(vel, 0f, 0f, 0f);

            // 混合模式：加色用于能量核心发光，普通 alpha 用于烟尘/碎屑/血泊。
            Material mat = book.Blend == ExternalFxBlend.Additive
                ? CombatFxCore.AdditiveMaterial : CombatFxCore.NormalMaterial;
            if (mat != null) p.R.sharedMaterial = mat;

            Color baseC = tint.HasValue ? tint.Value : Color.white;
            if (looped)
            {
                // 常驻循环：寿命交给跟随单位，不做淡入淡出，单位死亡由核心回收。
                p.Grad = null;
                p.R.color = baseC;
            }
            else
            {
                // 单次演出：首尾补透明停靠点，避免末帧寿命到直接硬藏造成的跳变。
                Color clear = new Color(baseC.r, baseC.g, baseC.b, 0f);
                Color mid = new Color(baseC.r, baseC.g, baseC.b, baseC.a);
                p.Color(clear, mid, clear);
                p.R.color = mid;
            }
            return p;
        }

        private static FxLayer MapLayer(ExternalFxLayer layer)
        {
            switch (layer)
            {
                case ExternalFxLayer.Ground: return FxLayer.Ground;
                case ExternalFxLayer.Behind: return FxLayer.Behind;
                case ExternalFxLayer.Top: return FxLayer.Top;
                case ExternalFxLayer.Cine: return FxLayer.Cine;
                default: return FxLayer.Over;
            }
        }
    }
}
