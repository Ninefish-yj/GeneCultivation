// ============================================================
// 文件: Moves/CombatClone.cs
// 归属: CombatMoves（动作演出层）
// 职责: 分身独立出手脚本——把"一击"扩展成"多方位围斩"的分镜。
//
// 参考 仙道纪元 的 Clones 子系统（分身自己走一套 beat），但不去克隆 Actor：
//   —— 世界里的单位是原版对象，复制一份会牵进行为树/寻路/派系/AI，违反"纯表现不碰 AI"；
//   —— 这里用"本体精灵剪影（Afterimage）+ 各自一道斩击弧 + 速度线"伪造分身，
//      他们站在目标两侧、按节拍各自出手，视觉上成立，且对模拟层零影响。
//
// 与 PhantomSlashes 的分工：
//   PhantomSlashes —— 终极斩的"补斩"，只沿攻击轴前后各补一刀（近身连斩）；
//   CombatClone    —— 侧向分身，从 ±100° 方向围上来打（包围感），给召唤/连锁类招式用。
// ============================================================
using System;
using UnityEngine;
using Code.Combat.Fx;

namespace Code.Combat.Moves
{
    public static class CombatClone
    {
        /// <summary>
        /// 分身围斩：count 个分身从目标两侧按节拍依次出手。
        /// 纯表现——不追加伤害、不挖地形、不改目标姿态（真实受击反应由主击那一次负责）。
        /// </summary>
        public static void Surround(Actor by, Vector2 targetPos, Vector2 dir, Color tint, int tier, int count)
        {
            if (by == null || count <= 0) return;
            try
            {
                float baseAng = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                int n = Mathf.Clamp(count, 1, 4);
                for (int i = 0; i < n; i++)
                {
                    // 左右交替、逐次外扩：第一刀从右后，第二刀从左后，第三刀再远一点
                    float side = (i % 2 == 0) ? 1f : -1f;
                    float spread = 104f + 22f * (i / 2);
                    float ang = (baseAng + side * spread) * Mathf.Deg2Rad;
                    float rad = 0.95f + 0.16f * (i / 2) + UnityEngine.Random.Range(-0.06f, 0.06f);
                    Vector2 at = targetPos + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * rad;

                    float delay = 0.10f + 0.11f * i;
                    Vector2 to = targetPos;
                    int tierLocal = tier;
                    CombatFxDirector.Schedule(delay, () =>
                    {
                        try
                        {
                            Vector2 d = to - at;
                            if (d.sqrMagnitude < 0.0001f) return;
                            d.Normalize();
                            // 分身"立在那里"：本体剪影 + 出场瞬间的淡光
                            CombatFxDirector.Afterimage(by, at, 0.58f, 0.30f, tint);
                            CombatFxDirector.SpeedLines(Vector2.Lerp(at, to, 0.55f), d, 3, 0.22f, tint);
                            // 各自一刀（不挖地形）
                            CombatFxDirector.SlashArcAt(at, to, by, tint, tierLocal);
                        }
                        catch (Exception e) { Code.Core.DSDebug.Verbose("[CombatClone] strike: " + e.Message); }
                    });
                }

                // 收束：所有分身出手后，目标处收一圈小冲击波，把多刀"收紧"成一个结果
                float closeAt = 0.10f + 0.11f * (n - 1) + 0.12f;
                CombatFxDirector.Schedule(closeAt, () =>
                {
                    try
                    {
                        if (!CombatFxDirector.CanFull(targetPos)) return;
                        CombatFxDirector.Shockwave(targetPos, 2.4f + tier * 0.35f);
                    }
                    catch (Exception e) { Code.Core.DSDebug.Verbose("[CombatClone] close: " + e.Message); }
                });
            }
            catch (Exception e) { Code.Core.DSDebug.Verbose("[CombatClone] Surround: " + e.Message); }
        }

        /// <summary>按境界/轻重给分身数量：低阶 1 个，高阶 3 个，终极 4 个。</summary>
        public static int CountFor(int tier, MoveWeight weight)
        {
            if (weight == MoveWeight.Ultimate) return 4;
            if (tier >= 10) return 3;
            if (tier >= 6) return 2;
            return 1;
        }
    }
}
