// ============================================================
// 战斗表现层·演出导演核心（门面）
// 这里只保留：延迟调度、演出门禁、配色/锚点等共享工具与静态状态。
// 具体特效按“一个文件一个特效族”放在 Effects/ 下（partial 分部）：
//   ImpactEffect / CastEffect / DeathEffect / DashEffect / SlashEffect /
//   GroundSlamEffect / ChainEffect / DomainEffect / BreakthroughEffect / AscensionEffect
// 业务侧仍只调用 CombatFxDirector，不直接依赖各分部。
// 门禁策略：近距（相机缩放 ≤ 60）才全演出；击停独立冷却；粒子总量预算。
// ============================================================
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {
        /// <summary>登神暗幕自动恢复的计时器（秒）。</summary>
        private static float _ascendVeilTimer;
        private const float MaxFullZoom = 60f;

        // v0.21.41 单招编排·延迟调度：多段打击节奏（双击/三连/级联）的第二段、第三段特效。
        private static readonly List<Action> _scheduled = new List<Action>();
        private static readonly List<float> _scheduledAt = new List<float>();

        /// <summary>延迟调度：delay 秒后执行 fn（Tick 每帧驱动；世界暂停/销毁自动跳过）。</summary>
        public static void Schedule(float delay, Action fn)
        {
            if (fn == null) return;
            if (World.world == null || World.world.isPaused()) return;
            // v0.47.0：队列上限 + 高倍速直接丢弃。
            // 高倍速下 CombatFxDirector.Tick() 是不跑的（见 CombatFxFramePatch），
            // 这里的入队原来只进不出 → 闭包无限堆积（每击 1~3 个），是内存与 GC 的隐性泄漏。
            if (Code.Core.AnnualTickManager.IsHighSpeed) return;
            if (_scheduled.Count >= MaxScheduled) return;
            _scheduled.Add(fn);
            _scheduledAt.Add(Time.unscaledTime + Mathf.Max(0.05f, delay));
        }

        private const int MaxScheduled = 256;

        private static void EnsureArt()
        {
            CombatFxArt.EnsureInit();
        }

        /// <summary>门禁：世界运行中、相机近距、目标在屏幕内——才允许全演出。</summary>
        internal static bool CanFull(Vector2 at)
        {
            if (World.world == null || World.world.isPaused()) return false;
            Camera cam = Camera.main;
            if (cam == null || cam.orthographicSize > MaxFullZoom) return false;
            return CombatFxCore.OnScreen(at, 0.1f);
        }

        /// <summary>按境界档选择主色。</summary>
        // 注意：与 RealmAuraFx / CombatMoveDirector 的 TierColor 是【有意的分档差异】，不是复制错误，不要合并
        private static Color TierColor(int tier)
        {
            if (tier >= 13) return new Color(1f, 0.85f, 0.25f); // 超神：金
            if (tier >= 11) return new Color(0.75f, 0.9f, 1f);  // 登神：苍蓝
            if (tier >= 6) return new Color(0.55f, 0.8f, 1f);   // 使徒：蓝
            return new Color(1f, 1f, 1f);                       // 低阶：白
        }

        // ----------------------------------------------------- 技能释放 --

        /// <summary>技能释放演出：中心光斑 + 命中星 + 火花迸发 + 音效；高境界追加轻击停。</summary>
        /// <summary>v0.28.23：单位演出锚点——飞行时抬到 position_height，避免特效贴地（虚空出手观感）</summary>
        private static Vector2 AnchorOf(Actor a, Vector2 fallback)
        {
            try
            {
                if (a == null) return fallback;
                Vector2 p = a.current_position + a.move_jump_offset;   // v0.28.30 对齐原版 updatePos
            // v0.28.94：position_height 是"抬高量"，但飞行单位会给出很大的值 → 特效飘到天上；压到 1.2 格内
            float h = a.position_height;
            if (h > 1.2f) h = 1.2f;
            if (h < -0.5f) h = -0.5f;
            p.y += h;
                return p;
            }
            catch (System.Exception) { return fallback; }
        }

        // v0.40.3：命中触发的自动施法期间静音"施法者脚下大爆发"（命中特效只留在目标处）
        private static int _suppressSpellBurst;
        public static void BeginSuppressSpellBurst() { _suppressSpellBurst++; }
        public static void EndSuppressSpellBurst() { if (_suppressSpellBurst > 0) _suppressSpellBurst--; }


        // ----------------------------------------------------- 伤害命中 --

        /// <summary>
        /// 伤害命中演出：低阈值（>20）+ 频率冷却防刷屏（同一单位 0.12s 内至多一次），规模随伤害上升。
        /// 在 Actor.getHit 前缀内调用（此时伤害尚未结算）。
        /// </summary>
        internal static readonly Dictionary<Actor, float> _hitCooldown = new Dictionary<Actor, float>();
        private static float _lastHitCooldownPrune = 0f;   // v0.45.30：定期清理死单位条目，防内存泄漏


        // ----------------------------------------------------- 打击感补充 --

        private static float _lastHitShakeTime = -1f;

        private static float _lastDeathBurstTime = -10f;

        // ----------------------------------------------------- 单位精灵 --

        /// <summary>取单位当前渲染精灵（自定义渲染/预制体单位返回 null 静默跳过）。</summary>
        private static Sprite UnitSprite(Actor a)
        {
            try
            {
                if (a == null || a.asset == null) return null;
                if (a.asset.ignore_generic_render || a.asset.has_avatar_prefab) return null;
                Sprite s = a.hasColoredSprite() ? a.getLastColoredSprite() : null;
                if (s == null) s = a.calculateMainSprite();
                return s;
            }
            catch { return null; }
        }

    }
}
