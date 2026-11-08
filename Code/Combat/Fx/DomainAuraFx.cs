// ============================================================
// 文件: Code/Combat/Fx/DomainAuraFx.cs
// 职责: 高阶单位脚下"持续场域纹路"——谁该亮、亮多亮、怎么贴住单位
// 组成: 全图节流扫描 + 每单位一个 FollowActor 粒子（核心每帧贴位置）
// 约束: 纹路 sprite 走 ElementSigilFx 的缓存，本类不建纹理；
//       每单位只占 1 个粒子（旧版每 0.1s 补一张，会堆 4~5 个）
// ============================================================

using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class DomainAuraFx
    {
        private const int MIN_TIER = 6;              // 场域从 6 阶起
        private const int MAX_TRACKED = 16;          // 同屏最多 16 个光环（性能上限）
        private const float SCAN_INTERVAL = 1.0f;    // 全图扫描间隔
        private const float ALPHA_REFRESH = 0.1f;    // 透明度刷新间隔（能量变化不需要每帧读）
        private const float LONG_LIFE = 999999f;     // 常驻粒子：靠 Kill() 回收

        // 能量 → 透明度：饱和曲线，不依赖能量面值的量级
        private const float ENERGY_HALF = 120f;
        private const float ALPHA_MIN = 0.18f;
        private const float ALPHA_MAX = 0.72f;
        private const float DEEP_AWAKEN_BONUS = 0.12f;

        private sealed class TrackState
        {
            public CombatFxParticle Particle;
            public string Element;
            public int Tier;
            public float NextAlpha;
        }

        private static readonly Dictionary<Actor, TrackState> _tracked = new Dictionary<Actor, TrackState>();
        private static readonly List<Actor> _removeBuf = new List<Actor>();
        private static float _nextScan;

        /// <summary>把一个单位加入场域名单（幂等；满了就忽略）</summary>
        public static void Track(Actor actor)
        {
            if (actor == null) return;
            if (_tracked.ContainsKey(actor)) return;
            if (_tracked.Count >= MAX_TRACKED) return;
            _tracked[actor] = new TrackState();
        }

        /// <summary>每帧驱动：节流扫描全图 → 逐个维护光环</summary>
        public static void Tick()
        {
            float now = Time.unscaledTime;
            SeedFromPlayer();          // 先占位：玩家正在看的单位优先入列
            ScanWorld(now);

            if (_tracked.Count == 0) return;

            _removeBuf.Clear();
            foreach (var kv in _tracked)
            {
                if (!UpdateOne(kv.Key, kv.Value, now)) _removeBuf.Add(kv.Key);
            }
            for (int i = 0; i < _removeBuf.Count; i++)
            {
                KillParticle(_tracked[_removeBuf[i]]);
                _tracked.Remove(_removeBuf[i]);
            }
            _removeBuf.Clear();
        }

        /// <summary>清空（换档/世界销毁）</summary>
        public static void Clear()
        {
            foreach (var kv in _tracked) KillParticle(kv.Value);
            _tracked.Clear();
            _removeBuf.Clear();
            _nextScan = 0f;
        }

        // ------------------------------------------------------------ 内部

        /// <summary>节流扫描全图：把 6 阶以上、在屏幕内的单位收进名单</summary>
        private static void ScanWorld(float now)
        {
            if (now < _nextScan) return;
            _nextScan = now + SCAN_INTERVAL;
            if (_tracked.Count >= MAX_TRACKED) return;

            try
            {
                if (World.world == null) return;
                var units = World.world.units.getSimpleList();   // ActorManager：全部单位
                if (units == null) return;

                for (int i = 0; i < units.Count && _tracked.Count < MAX_TRACKED; i++)
                {
                    Actor a = units[i];
                    if (a == null || !a.isAlive()) continue;
                    if (_tracked.ContainsKey(a)) continue;
                    if (Code.Data.CultivationData.GetRealmTier(a) < MIN_TIER) continue;
                    if (!CombatFxCore.OnScreen(a.current_position, 3f)) continue;
                    Track(a);
                }
            }
            catch (System.Exception) { }
        }

        /// <summary>玩家正在看/正在操控的单位优先入列（不在扫描范围内的也能亮）</summary>
        private static void SeedFromPlayer()
        {
            try
            {
                Track(SelectedObjects.getSelectedNanoObject() as Actor);
                if (ControllableUnit.isControllingUnit()) Track(ControllableUnit.getControllableUnit());
            }
            catch (System.Exception) { }
        }

        /// <summary>维护单个单位的光环；返回 false 表示该移出名单</summary>
        private static bool UpdateOne(Actor a, TrackState st, float now)
        {
            if (a == null || !a.isAlive()) return false;

            int tier = Code.Data.CultivationData.GetRealmTier(a);
            if (tier < MIN_TIER) return false;

            // 粒子丢了（池满/被回收/换了档）就重建
            if (st.Particle == null || st.Particle.Life <= 0.01f)
            {
                SpawnParticle(a, st, tier);
                if (st.Particle == null) return true;    // 池满：下帧再试
            }

            if (now < st.NextAlpha) return true;
            st.NextAlpha = now + ALPHA_REFRESH;

            // 境界变了（突破升阶）→ 换图重建
            if (tier != st.Tier)
            {
                KillParticle(st);
                SpawnParticle(a, st, tier);
                return true;
            }

            // 原素变了（觉醒/进化换超能）→ 换图重建
            string element = ElementTraceFx.PrimaryElement(a);
            if (!string.IsNullOrEmpty(element) && element != st.Element)
            {
                KillParticle(st);
                SpawnParticle(a, st, tier);
                return true;
            }

            Color c = ElementTraceFx.ColorFor(a, new Color(0.8f, 0.85f, 1f));
            st.Particle.Color(new Color(c.r, c.g, c.b, AlphaOf(a, tier)));
            st.Particle.Spin = 3f + tier * 0.5f;
            return true;
        }

        /// <summary>建一个常驻粒子：位置由 CombatFxCore.Update 每帧贴合 FollowActor</summary>
        private static void SpawnParticle(Actor a, TrackState st, int tier)
        {
            try
            {
                string element = ElementTraceFx.PrimaryElement(a);
                Sprite sp = ElementSigilFx.GetSprite(element, tier);
                if (sp == null) return;

                float radius = Mathf.Min(1.25f + (tier - MIN_TIER) * 0.12f, 2.4f);
                float diameter = Mathf.Clamp(radius * 2f, 2.2f, 8f);

                var p = CombatFxCore.Spawn(sp, a.current_position, 1f / 160f, LONG_LIFE, FxLayer.Ground, 8);
                if (p == null) return;

                p.FollowActor = a;                 // ← 核心每帧执行 Pos = actor.current_position + offset
                p.FollowOffset = Vector2.zero;
                p.Sized(diameter, diameter);

                Color c = ElementTraceFx.ColorFor(a, new Color(0.8f, 0.85f, 1f));
                p.Color(new Color(c.r, c.g, c.b, AlphaOf(a, tier)));
                p.Spin = 3f + tier * 0.5f;

                st.Particle = p;
                st.Element = element;
                st.Tier = tier;
                st.NextAlpha = 0f;

                Code.Core.DSDebug.Verbose($"[法阵] 场景=常驻光环 元素={element ?? "无"} 阶={tier} 半径={radius:F2}");
            }
            catch (System.Exception) { }
        }

        private static void KillParticle(TrackState st)
        {
            if (st == null) return;
            try { if (st.Particle != null) st.Particle.Kill(); } catch (System.Exception) { }
            st.Particle = null;
        }

        /// <summary>透明度：能量越高越亮，深度觉醒额外加亮，高阶自带一点底光</summary>
        private static float AlphaOf(Actor a, int tier)
        {
            float energy = 0f;
            try { energy = Code.Data.CultivationData.GetEnergy(a); } catch (System.Exception) { }
            if (energy < 0f) energy = 0f;

            float ratio = energy / (energy + ENERGY_HALF);       // 0 → 1 的饱和曲线
            float alpha = Mathf.Lerp(ALPHA_MIN, ALPHA_MAX, Mathf.Clamp01(ratio));

            try
            {
                if (a.hasStatus(Code.Core.DSStatusManager.STATUS_DEEP_AWAKENING))
                {
                    alpha += DEEP_AWAKEN_BONUS;
                }
            }
            catch (System.Exception) { }

            alpha += Mathf.Clamp01((tier - MIN_TIER) / 7f) * 0.12f;
            return Mathf.Clamp01(alpha);
        }
    }
}
