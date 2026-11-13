// ============================================================
// 战斗数值定义表 + 单位碰撞分离（v0.28.90 整理版）
// 特效尺寸 / 地形破坏半径 / 伤害半径统一由 Tiers 表决定。
// ============================================================

using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat
{
    public static class CombatBalance
    {
        public struct TierDef
        {
            public float FxScale;
            public float TerrainRadius;
            public float DamageRadius;
        }

        public static readonly TierDef[] Tiers = Build();

        private static TierDef[] Build()
        {
            var list = new TierDef[13];
            for (int i = 0; i < 13; i++)
            {
                int tier = i + 1;
                // v0.38.8：伤害/破坏半径不再是独立公式，而是从"演出实际画多大"反推
                float fx = VisualRadius(tier);
                list[i] = new TierDef
                {
                    FxScale = 0.85f + (tier - 1) * (0.50f / 12f),
                    DamageRadius = fx * 1.90f,   // 略大于视觉环（打到环外一点点，手感不空）
                    TerrainRadius = fx * 1.35f   // 破坏范围 = 视觉环，纹理遮罩再按 alpha 收缩
                };
            }
            return list;
        }

        /// <summary>
        /// v0.38.8: 一次施法的"视觉半径"（格）——与 FxComposition.Cast 的收束环终点一致：
        ///   s = 0.8 + tier * 0.06，环终点 = 1.2 * s
        /// 伤害/破坏都由它派生，避免"特效一小圈、判定半个屏幕"。
        /// </summary>
        public static float VisualRadius(int pTier)
        {
            int t = Mathf.Clamp(pTier, 1, 13);
            float s = 0.8f + t * 0.06f;
            return s * 1.2f;
        }

        /// <summary>v0.38.8: 冲击波（重击/受击）的视觉半径，用于大范围判定。</summary>
        public static float VisualRadiusHeavy(int pTier)
        {
            int t = Mathf.Clamp(pTier, 1, 13);
            float s = 0.55f + t * 0.05f;
            return s * 1.9f;
        }

        public static TierDef Of(int pTier)
        {
            return Tiers[Mathf.Clamp(pTier, 1, 13) - 1];
        }

        // ---------------- 交手节奏：打一下就后撤半步 ----------------
        internal struct Impulse { public Vector2 Offset; public float Remain; public float Duration; public Vector2 Applied; }
        internal static readonly Dictionary<Actor, Impulse> _impulses = new Dictionary<Actor, Impulse>();

        /// <summary>v0.28.92：近战交手时给双方一个**短暂后撤位移**（衰减到 0），
        /// 让「贴近—挥击—弹开—再贴近」形成节奏，而不是两个人贴着不动。</summary>
        public static void SkirmishPulse(Actor pAttacker, Actor pVictim, float pStrength = 0.45f)
        {
            try
            {
                if (pAttacker == null || pVictim == null || pAttacker == pVictim) return;   // v0.28.94：不打自己
                if (pAttacker.isFlying() || pVictim.isFlying()) return;
                Vector2 dir = pVictim.current_position - pAttacker.current_position;
                if (dir.sqrMagnitude < 0.0001f) dir = Vector2.up;
                dir.Normalize();

                // v0.28.97：只做**水平**后撤——竖直分量会把单位"抬到天上"（就是你看到的空中攻击）
                Vector2 backDir = new Vector2(-dir.x, 0f);
                Vector2 pushDir = new Vector2(dir.x, 0f);
                AddImpulse(pAttacker, backDir * pStrength * 1.2f, 0.28f);
                AddImpulse(pVictim, pushDir * pStrength * 0.8f, 0.28f);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        private static void AddImpulse(Actor a, Vector2 offset, float duration)
        {
            try
            {
                if (a == null || !a.isAlive()) return;
                Impulse imp;
                _impulses.TryGetValue(a, out imp);
                imp.Offset += offset;
                imp.Duration = Mathf.Max(0.1f, duration);
                imp.Remain = imp.Duration;
                _impulses[a] = imp;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>v0.28.92：每帧推进后撤位移（撤回上帧、按剩余时间缓出、再应用）</summary>
        public static void StepSkirmish(float pDt)
        {
            try
            {
                if (_impulses.Count == 0) return;
                var dead = new List<Actor>();
                var keys = new List<Actor>(_impulses.Keys);
                foreach (var a in keys)
                {
                    Impulse imp = _impulses[a];
                    try { if (a != null) a.move_jump_offset -= imp.Applied; } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    if (a == null || !a.isAlive() || imp.Remain <= 0f)
                    {
                        dead.Add(a);
                        continue;
                    }
                    imp.Remain -= pDt;
                    float k = Mathf.Clamp01(imp.Remain / ImpulseDurationSafe(imp));
                    imp.Applied = imp.Offset * (k * k);   // 末段收得干净
                    try { a.move_jump_offset += imp.Applied; } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    _impulses[a] = imp;
                }
                foreach (var a in dead) _impulses.Remove(a);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        private static float ImpulseDurationSafe(Impulse imp)
        {
            return imp.Duration > 0.01f ? imp.Duration : 0.28f;
        }
        // ---------------- 单位碰撞分离 ----------------
        private static float _nextSep;
        private static readonly List<Actor> _buf = new List<Actor>(128);
        internal static readonly Dictionary<Actor, Vector2> _applied = new Dictionary<Actor, Vector2>();
        internal static readonly Dictionary<Actor, Vector2> _pending = new Dictionary<Actor, Vector2>();

        /// <summary>v0.28.90：战斗中/起飞时把重叠单位推开。
        /// 关键：每帧先撤回上一帧的推力再重新计算，否则 move_jump_offset 会累积，
        /// 单位被永久顶偏（表现为贴图偏移、常驻法阵留在原地）。</summary>
        public static void StepSeparation(float pNow)
        {
            try
            {
                if (pNow < _nextSep) return;
                _nextSep = pNow + 0.2f;
                if (World.world == null || World.world.units == null) return;
                var alive = World.world.units.units_only_alive;
                if (alive == null) return;

                // v0.40.9：先复制到临时数组再遍历——原版 units_only_alive 在遍历时可能被修改（单位出生/死亡），
                // 直接 foreach 会抛 "Collection was modified" 异常
                var snapshot = new Actor[alive.Count];
                alive.CopyTo(snapshot, 0);

                // ① 撤回上一帧推力
                foreach (var kv in _applied)
                {
                    try { if (kv.Key != null) kv.Key.move_jump_offset -= kv.Value; }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                }
                _applied.Clear();
                _pending.Clear();

                // ② 收集参与计算单位
                _buf.Clear();
                foreach (var a in snapshot)
                {
                    if (_buf.Count >= 96) break;
                    if (a == null || !a.isAlive()) continue;
                    _buf.Add(a);
                }

                // ③ 计算本帧推力
                float minDist = 0.55f;
                for (int i = 0; i < _buf.Count; i++)
                {
                    Actor a = _buf[i];
                    for (int j = i + 1; j < _buf.Count; j++)
                    {
                        Actor b = _buf[j];
                        if (b == null || !b.isAlive()) continue;
                        bool combatA = a.has_attack_target || a.isFighting();
                        bool combatB = b.has_attack_target || b.isFighting();
                        if (!combatA && !combatB) continue;

                        Vector2 d = a.current_position - b.current_position;
                        float dist = d.magnitude;
                        if (dist < 0.0001f) continue;

                        // v0.28.91：飞行单位不参与地面推挤（否则会干扰 flying 的贴图高度）
                        if (a.isFlying() || b.isFlying()) continue;
                        float need = minDist;
                        if (dist >= need) continue;

                        // v0.28.97：分离同样只走水平方向，避免把单位顶到空中
                        Vector2 push = new Vector2(d.x, 0f);
                        if (push.sqrMagnitude > 0.0001f) push.Normalize();
                        push *= ((need - dist) * 0.5f) * 0.35f;
                        Vector2 na, nb;
                        _pending.TryGetValue(a, out na); _pending[a] = na + push;
                        _pending.TryGetValue(b, out nb); _pending[b] = nb - push;
                    }
                }

                // ④ 应用并记账
                foreach (var kv in _pending)
                {
                    try
                    {
                        if (kv.Key != null && kv.Key.isAlive())
                        {
                            kv.Key.move_jump_offset += kv.Value;
                            _applied[kv.Key] = kv.Value;
                        }
                    }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }

    /// <summary>
    /// v0.34.7：基因 base_stats 的换算系数（原先是散落在注册器里的魔数）。
    /// 语义：机制基因的 EffectValue 是"效果点"，这里定义 1 效果点折算成多少原版属性。
    /// </summary>
    public static class GeneStats
    {
        /// <summary>生命效果点 → 原版 health（血量基数大，1 点折算 10）</summary>
        public const float HealthPerPoint = 10f;
        /// <summary>减伤效果点 → 原版 armor（减伤不等价护甲，按半量折算）</summary>
        public const float ArmorPerReduction = 0.5f;
        /// <summary>吸血效果点 → 原版 lifesteal（1 点 = 1%，即 0.01）</summary>
        public const float LifestealPerPoint = 0.01f;
        /// <summary>本质基因：攻击向统一加成</summary>
        public const float EssenceDamage = 5f;
        /// <summary>本质基因：生存向统一加成</summary>
        public const float EssenceHealth = 50f;
        /// <summary>本质基因：速度向统一加成</summary>
        public const float EssenceSpeed = 3f;
        /// <summary>本质基因：防御向统一加成</summary>
        public const float EssenceArmor = 4f;
        /// <summary>本质基因：特殊向统一加成</summary>
        public const float EssenceIntelligence = 3f;
        /// <summary>特殊能力型机制基因的可见副属性（避免面板空白）</summary>
        public const float SpecialAbilityVisibleStat = 3f;
    }
}