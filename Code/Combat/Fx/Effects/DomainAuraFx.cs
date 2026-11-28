// ============================================================
// 文件: Code/Combat/Fx/DomainAuraFx.cs
// 职责: 高阶单位"战斗领域"
//
// 核心改动（v0.45.0 重构）：
//   旧版：6 阶起常驻挂着，满屏法阵，手机端容易崩
//   新版：11 阶登神以上才有，且**只在战斗时展开**，脱战 1.1 秒淡出
//
// 构成（战斗时脚下半径 4 格）：
//   ① 贴地光盘：半透明元素色圆，**脱体留地**（v0.59.31：人走出 0.85 半径才重立）；
//   ② 外环法环：分段圆环缓慢旋转，同心盘；
//   ③ 周期脉冲：每 1.2 秒往外扩散一圈淡环；
//   ④ 上升光点：从领域边缘往上飘的小像素。
//
// 性能控制（防手机闪退）：
//   - 同屏上限按世界人口分档：24/18/12/8；
//   - 屏幕外单位只保留光盘，不生成光点和脉冲；
//   - 脱战自动淡出，不常驻挂在脚下；
//   - 扫描间隔 0.8 秒，不每帧遍历全图。
// ============================================================

using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class DomainAuraFx
    {
        private const int MIN_TIER = 11;             // 登神以上才有领域
        private const float COMBAT_MEMORY = 3.5f;    // 战斗后领域还亮多久
        private const float FADE_SECONDS = 1.1f;     // 脱战淡出时间
        private const float SCAN_INTERVAL = 0.8f;    // 全图扫描间隔
        private const float PULSE_EVERY = 1.2f;      // 脉冲扩散环间隔
        private const float MOTE_EVERY = 0.4f;       // 光点生成间隔
        private const float RADIUS_TILES = 4f;       // 领域半径

        internal sealed class TrackState
        {
            public Actor Actor;
            public long Id;
            public int Tier;
            public string Element;
            public float CombatUntil;   // 战斗记忆截止时间
            public float Alpha;         // 当前透明度 0..1
            public float NextPulse;
            public float NextMote;
            /// <summary>v0.59.31：领域展开的位置。法阵脱体留地，人走出半径才重立。</summary>
            public Vector2 Anchor;
            public CombatFxParticle Disk;   // 贴地光盘
            public CombatFxParticle Ring;   // 外环法环
        }

        internal static readonly Dictionary<long, TrackState> _tracked = new Dictionary<long, TrackState>();
        private static readonly List<long> _removeBuf = new List<long>();
        private static float _nextScan;

        /// <summary>当前被场域纹路跟踪的单位数量（调试面板只读监控）。</summary>
        public static int LiveCount => _tracked.Count;

        /// <summary>记录一次战斗（挨打/打人都算）。由 CombatFxDirector 在伤害时调用。</summary>
        public static void Track(Actor actor)
        {
            if (actor == null || actor.data == null) return;
            long id = actor.data.id;
            if (id < 0) return;
            TrackState st;
            if (!_tracked.TryGetValue(id, out st))
            {
                // 不在名单里但在战斗中：尝试加入
                if (_tracked.Count >= MaxActive()) return;
                int tier = Code.Data.CultivationData.GetRealmTier(actor);
                if (tier < MIN_TIER) return;
                st = new TrackState { Actor = actor, Id = id, Tier = tier, Anchor = actor.current_position };
                _tracked[id] = st;
            }
            st.CombatUntil = Time.unscaledTime + COMBAT_MEMORY;
        }

        /// <summary>每帧驱动。</summary>
        public static void Tick()
        {
            // v0.47.28：档位关闭常驻光环时不做任何跟踪/更新（UltraLow/Minimal 直接返回）
            if (!Code.Core.PerfGovernor.ShowUnitAura) { if (_tracked.Count > 0) Clear(); return; }

            float now = Time.unscaledTime;
            ScanWorld(now);

            if (_tracked.Count == 0) return;

            _removeBuf.Clear();
            foreach (var kv in _tracked)
            {
                if (!UpdateOne(kv.Value, now)) _removeBuf.Add(kv.Key);
            }
            for (int i = 0; i < _removeBuf.Count; i++)
            {
                KillParticles(_tracked[_removeBuf[i]]);
                _tracked.Remove(_removeBuf[i]);
            }
        }

        /// <summary>清空（换档/世界销毁）。</summary>
        public static void Clear()
        {
            foreach (var kv in _tracked) KillParticles(kv.Value);
            _tracked.Clear();
            _nextScan = 0f;
        }

        /// <summary>
        /// 按存活名单清理（StaticDictionaryCleaner 每 60s 调用）。
        /// 法阵脱体留地、life=∞，直接删字典会留下永不回收的盘/环。
        /// </summary>
        internal static void PruneDead(HashSet<long> pAliveIds)
        {
            if (_tracked.Count == 0) return;
            _removeBuf.Clear();
            foreach (var kv in _tracked)
            {
                if (!pAliveIds.Contains(kv.Key)) _removeBuf.Add(kv.Key);
            }
            for (int i = 0; i < _removeBuf.Count; i++)
            {
                TrackState st;
                if (!_tracked.TryGetValue(_removeBuf[i], out st)) continue;
                KillParticles(st);
                _tracked.Remove(_removeBuf[i]);
            }
        }

        /// <summary>
        /// 单位死亡时立即摘掉其领域法阵（脱体留地的 Disk/Ring 不绑跟随，内核释放抓不到，需在此主动回收）。
        /// </summary>
        internal static void ClearForActor(Actor actor)
        {
            if (actor == null || actor.data == null) return;
            long id = actor.data.id;
            TrackState st;
            if (!_tracked.TryGetValue(id, out st)) return;
            KillParticles(st);
            _tracked.Remove(id);
        }

        // ------------------------------------------------------------ 内部

        /// <summary>同屏上限按世界人口分档。</summary>
        private static int MaxActive()
        {
            int pop = 0;
            try { if (World.world != null && World.world.units != null) pop = World.world.units.units_only_alive.Count; } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            if (pop > 800) return 8;
            if (pop > 400) return 12;
            if (pop > 150) return 18;
            return 24;
        }

        /// <summary>节流扫描全图：把 11 阶+、在屏幕内的单位收进名单。</summary>
        private static void ScanWorld(float now)
        {
            if (now < _nextScan) return;
            _nextScan = now + SCAN_INTERVAL;
            if (World.world == null || World.world.units == null) return;
            if (_tracked.Count >= MaxActive()) return;

            try
            {
                var units = World.world.units.units_only_alive;
                if (units == null) return;
                for (int i = 0; i < units.Count && _tracked.Count < MaxActive(); i++)
                {
                    Actor a = units[i];
                    if (a == null || !a.isAlive() || a.data == null) continue;
                    long id = a.data.id;
                    if (id < 0 || _tracked.ContainsKey(id)) continue;
                    int tier = Code.Data.CultivationData.GetRealmTier(a);
                    if (tier < MIN_TIER) continue;
                    if (!CombatFxCore.OnScreen(a.current_position, 4f)) continue;
                    // 只给正在战斗的单位建领域（脱战不常驻）
                    if (!a.isFighting()) continue;
                    var st = new TrackState { Actor = a, Id = id, Tier = tier, CombatUntil = now + COMBAT_MEMORY, Anchor = a.current_position };
                    _tracked[id] = st;
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>维护单个单位的领域；返回 false 表示该移出名单。</summary>
        private static bool UpdateOne(TrackState st, float now)
        {
            if (st.Actor == null || !st.Actor.isAlive()) return false;

            int tier = Code.Data.CultivationData.GetRealmTier(st.Actor);
            if (tier < MIN_TIER) return false;

            // 更新战斗状态
            bool fighting = st.Actor.isFighting() || now < st.CombatUntil;
            float targetAlpha = fighting ? 1f : 0f;
            st.Alpha = Mathf.MoveTowards(st.Alpha, targetAlpha, Time.deltaTime / FADE_SECONDS);
            if (!fighting && st.Alpha <= 0.01f) return false;   // 完全淡出，移除

            // v0.59.31：领域脱体留地——法阵扎在展开的位置，人走出 0.85 半径才重立。
            //   旧版 FollowActor 把 8 格大圆粘在脚下，读起来是"人物身上贴了一张大圆盘"，
            //   而且人一动整片法阵跟着平移，完全没有"领域"是该在地面上的东西。
            float stay = RADIUS_TILES * 0.85f;
            if ((st.Actor.current_position - st.Anchor).sqrMagnitude > stay * stay)
            {
                KillParticles(st);
                st.Anchor = st.Actor.current_position;
            }

            // 粒子丢了就重建
            if (st.Disk == null || st.Disk.Life <= 0.01f)
            {
                SpawnDisk(st, tier);
                if (st.Disk == null) return true;   // 池满，下帧再试
            }
            if (st.Ring == null || st.Ring.Life <= 0.01f)
            {
                SpawnRing(st, tier);
            }

            // 境界/元素变了就重建
            string element = ElementTraceFx.PrimaryElement(st.Actor);
            if (tier != st.Tier || element != st.Element)
            {
                KillParticles(st);
                st.Tier = tier;
                st.Element = element;
                return true;
            }

            Color c = ElementTraceFx.ColorFor(st.Actor, new Color(0.95f, 0.82f, 0.42f));
            float breathe = 1f + 0.03f * Mathf.Sin(now * 2.1f);

            // 更新光盘
            if (st.Disk != null && st.Disk.Alive)
            {
                float diskAlpha = 0.22f * st.Alpha * breathe;
                st.Disk.Color(new Color(c.r, c.g, c.b, diskAlpha));
                st.Disk.Sized(RADIUS_TILES * 2f, RADIUS_TILES * 2f);
            }
            // 更新外环
            if (st.Ring != null && st.Ring.Alive)
            {
                float ringAlpha = 0.6f * st.Alpha;
                st.Ring.Color(new Color(c.r, c.g, c.b, ringAlpha), new Color(c.r, c.g, c.b, 0f));
                st.Ring.Sized(RADIUS_TILES * 2f, RADIUS_TILES * 2f);
                st.Ring.Spin = 1.5f;   // 缓慢旋转
            }

            // 脉冲扩散环（只在屏幕内、有透明度时生成）
            st.NextPulse -= Time.deltaTime;
            if (st.NextPulse <= 0f && st.Alpha > 0.3f && CombatFxCore.OnScreen(st.Actor.current_position, 5f))
            {
                st.NextPulse = PULSE_EVERY;
                SpawnPulse(st.Anchor, c, st.Alpha);
            }

            // 上升光点（屏幕外不生成，省性能）
            st.NextMote -= Time.deltaTime;
            if (st.NextMote <= 0f && st.Alpha > 0.3f && CombatFxCore.OnScreen(st.Actor.current_position, 5f))
            {
                st.NextMote = MOTE_EVERY;
                SpawnMote(st.Anchor, c);
            }
            return true;
        }

        /// <summary>建贴地光盘。</summary>
        private static void SpawnDisk(TrackState st, int tier)
        {
            try
            {
                Sprite sp = ElementSigilFx.GetSprite(st.Element ?? "", tier);
                if (sp == null) return;
                var p = CombatFxCore.Spawn(sp, st.Anchor, 1f / 160f, 9999f, FxLayer.Ground, 5);
                if (p == null) return;
                p.Sized(RADIUS_TILES * 2f, RADIUS_TILES * 2f);
                st.Disk = p;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>建外环法环。</summary>
        private static void SpawnRing(TrackState st, int tier)
        {
            try
            {
                Sprite sp = CombatFxArt.Rings != null && CombatFxArt.Rings.Length > 1 ? CombatFxArt.Rings[1] : null;
                if (sp == null) return;
                var p = CombatFxCore.Spawn(sp, st.Anchor, 1f / 100f, 9999f, FxLayer.Ground, 6);
                if (p == null) return;
                p.Sized(RADIUS_TILES * 2f, RADIUS_TILES * 2f);
                p.Spin = 1.5f;
                st.Ring = p;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>脉冲扩散环（临时粒子，从中心往外扩然后消失）。</summary>
        private static void SpawnPulse(Vector2 center, Color c, float alpha)
        {
            try
            {
                Sprite sp = CombatFxArt.Rings != null && CombatFxArt.Rings.Length > 0 ? CombatFxArt.Rings[0] : null;
                if (sp == null) return;
                var p = CombatFxCore.Spawn(sp, center, 1f / 100f, 0.9f, FxLayer.Ground, 7);
                if (p == null) return;
                p.Sized(0.5f, RADIUS_TILES * 2.2f);
                p.Color(new Color(c.r, c.g, c.b, 0.5f * alpha), new Color(c.r, c.g, c.b, 0f));
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>上升光点。</summary>
        private static void SpawnMote(Vector2 center, Color c)
        {
            try
            {
                float side = Random.value < 0.5f ? -1f : 1f;
                Vector2 at = center + new Vector2(side * RADIUS_TILES * 0.5f, Random.Range(-0.2f, 0.3f));
                var p = CombatFxCore.Spawn(CombatFxArt.Rings != null && CombatFxArt.Rings.Length > 2 ? CombatFxArt.Rings[2] : null, at, 1f / 100f, 0.6f, FxLayer.Ground, 8);
                if (p == null) return;
                p.Sized(0.15f, 0.15f);
                p.Moving(new Vector2(side * 0.3f, 1.2f), 0f, 2f);
                p.Color(new Color(c.r, c.g, c.b, 0.8f), new Color(c.r, c.g, c.b, 0f));
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        private static void KillParticles(TrackState st)
        {
            try { if (st.Disk != null) st.Disk.Kill(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            try { if (st.Ring != null) st.Ring.Kill(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            st.Disk = null;
            st.Ring = null;
        }
    }
}
