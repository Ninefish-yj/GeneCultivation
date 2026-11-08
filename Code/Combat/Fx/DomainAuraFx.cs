// ============================================================
// 文件: Code/Combat/Fx/DomainAuraFx.cs
// 职责: 高阶单位脚下"持续场域纹路"——谁该亮、亮多亮、多久画一次
// 组成: 跟踪名单（参战者 + 选中/操控单位） + 能量驱动的透明度 + 节流补图
// 约束: 纹路 sprite 由 ElementSigilFx.Get() 缓存，本类只取引用，不建纹理
// ============================================================

using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class DomainAuraFx
    {
        private const int MIN_TIER = 6;              // 场域从 6 阶起
        private const int MAX_TRACKED = 16;          // 名单上限，防极端战场爆量
        private const float SPAWN_INTERVAL = 0.10f;  // 同一条纹路的补图间隔

        // 能量 → 透明度：饱和曲线，不依赖能量面值的量级
        private const float ENERGY_HALF = 120f;
        private const float ALPHA_MIN = 0.18f;
        private const float ALPHA_MAX = 0.72f;
        private const float DEEP_AWAKEN_BONUS = 0.12f;

        private sealed class TrackState
        {
            public float NextSpawn;
        }

        private static readonly Dictionary<Actor, TrackState> _tracked = new Dictionary<Actor, TrackState>();
        private static readonly List<Actor> _removeBuf = new List<Actor>();

        /// <summary>把一个单位加入场域跟踪名单（幂等；满了就忽略）</summary>
        public static void Track(Actor actor)
        {
            if (actor == null) return;
            if (_tracked.ContainsKey(actor)) return;
            if (_tracked.Count >= MAX_TRACKED) return;
            _tracked[actor] = new TrackState();
        }

        /// <summary>每帧驱动：刷新名单 → 逐个补纹路</summary>
        public static void Tick()
        {
            SeedFromPlayer();          // 选中/被操控单位永远在名单里

            if (_tracked.Count == 0) return;
            float now = Time.unscaledTime;

            _removeBuf.Clear();
            foreach (var kv in _tracked)
            {
                Actor a = kv.Key;

                // 已销毁 / 已死 / 掉到 6 阶以下 → 退出名单
                if (a == null || !a.isAlive() || Code.Data.CultivationData.GetRealmTier(a) < MIN_TIER)
                {
                    _removeBuf.Add(a);
                    continue;
                }

                if (now < kv.Value.NextSpawn) continue;

                Vector2 pos = a.current_position;
                if (!CombatFxCore.OnScreen(pos, 3f)) continue;   // 屏幕外不生成（不占粒子池）

                kv.Value.NextSpawn = now + SPAWN_INTERVAL;

                int tier = Code.Data.CultivationData.GetRealmTier(a);
                string element = ElementTraceFx.PrimaryElement(a);
                Color color = ElementTraceFx.ColorFor(a, new Color(0.8f, 0.85f, 1f));
                float radius = Mathf.Min(1.25f + (tier - MIN_TIER) * 0.12f, 2.4f);

                ElementSigilFx.ShowPersistent(pos, element, color, tier, radius, AlphaOf(a, tier));
            }

            for (int i = 0; i < _removeBuf.Count; i++) _tracked.Remove(_removeBuf[i]);
            _removeBuf.Clear();
        }

        /// <summary>清空（换档/世界销毁）</summary>
        public static void Clear()
        {
            _tracked.Clear();
            _removeBuf.Clear();
        }

        /// <summary>把"选中单位 / 被操控单位"补进名单</summary>
        private static void SeedFromPlayer()
        {
            try
            {
                Track(SelectedObjects.getSelectedNanoObject() as Actor);
                if (ControllableUnit.isControllingUnit()) Track(ControllableUnit.getControllableUnit());
            }
            catch (System.Exception) { }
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

            // 高阶本身也给一点底光（6 阶 0，13 阶 +0.12）
            alpha += Mathf.Clamp01((tier - MIN_TIER) / 7f) * 0.12f;

            return Mathf.Clamp01(alpha);
        }
    }
}
