// ============================================================
// 战斗数值定义表（v0.28.82）
// 目的：特效尺寸、地形破坏半径、伤害半径**由同一张定义表决定**，
//       不再各处写魔法数字（此前"特效大小/破坏范围"互相不一致的根源）。
// 同时提供单位碰撞分离（战斗贴身时把彼此推开）。
// ============================================================

using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat
{
    public static class CombatBalance
    {
        /// <summary>单阶定义</summary>
        public struct TierDef
        {
            public float FxScale;        // 特效整体倍率
            public float TerrainRadius;  // 地形破坏半径（格）
            public float DamageRadius;   // 伤害半径（格）
        }

        // 13 阶定义：伤害半径 ≈ 1.2 + 0.45×阶；破坏半径 ≈ 0.8×伤害半径；特效 0.85→1.35
        public static readonly TierDef[] Tiers = Build();

        private static TierDef[] Build()
        {
            var list = new TierDef[13];
            for (int i = 0; i < 13; i++)
            {
                int tier = i + 1;
                list[i] = new TierDef
                {
                    FxScale = 0.85f + (tier - 1) * (0.50f / 12f),
                    DamageRadius = 1.2f + 0.45f * tier,
                    TerrainRadius = (1.2f + 0.45f * tier) * 0.8f
                };
            }
            return list;
        }

        public static TierDef Of(int pTier)
        {
            int t = Mathf.Clamp(pTier, 1, 13);
            return Tiers[t - 1];
        }

        // ---------------- 单位碰撞分离 ----------------
        private static float _nextSep;
        private static readonly List<Actor> _buf = new List<Actor>(128);

        /// <summary>v0.28.82：战斗中贴身/起飞时把重叠单位推开（只改 move_jump_offset，不瞬移）</summary>
        public static void StepSeparation(float pNow)
        {
            try
            {
                if (pNow < _nextSep) return;
                _nextSep = pNow + 0.2f;    // 5Hz 足够
                if (World.world == null || World.world.units == null) return;
                var alive = World.world.units.units_only_alive;
                if (alive == null) return;

                _buf.Clear();
                foreach (var a in alive)
                {
                    if (_buf.Count >= 96) break;
                    if (a == null || !a.isAlive()) continue;
                    _buf.Add(a);
                }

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
                        if (dist >= minDist || dist < 0.0001f) continue;

                        // 双方都离地时（飞行）需要更大间距
                        float need = (a.isFlying() || b.isFlying()) ? minDist * 1.6f : minDist;
                        if (dist >= need) continue;

                        Vector2 push = d.normalized * ((need - dist) * 0.5f);
                        try { a.move_jump_offset += push * 0.35f; } catch (System.Exception) { }
                        try { b.move_jump_offset -= push * 0.35f; } catch (System.Exception) { }
                    }
                }
            }
            catch (System.Exception) { }
        }
    }
}