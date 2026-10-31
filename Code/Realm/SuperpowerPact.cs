// ============================================================
// 文件: SuperpowerPact.cs
// 模组: 基因修炼 (GeneCultivation)
// 职责: 《超能协定》机制落地（方案 A）——力量 / 控制力 / 斐波那契晋升门禁
//
// 原著依据（原文）：
//   「从此超能将分为十三个阶段，再不会有超能者的控制力跟不上无限增长的力量而导致的失控」
//   「由数十位超能顶点的强者共同制定，对根植于基因深处的第三条超能链作出了限制」
//
// 落点（全部复用仓库既有设定，不新增无关系统）：
//   力量 P = Σ(位点 ExprLevel) × 品质乘区        （LocusSlot.ExprLevel + PrototypeDef 品质档）
//   阶位桶 = 力量落入 [Fib(n), Fib(n+1)) 的 n      （只读派生，用于诊断/口径对齐）
//   门禁   = 晋升 n 阶需 控制力 C ≥ Fib(n+2)      （n=1 免检；接在既有唯一入口）
//   控制力 = 新增单位属性 ds_pact_control         （沿用 custom_data_float 框架，不封顶）
//   失控   = 失衡缺口推高既有失控指数（复用 EnergyTurbulenceCalculator，阈值不改）
//
// 数值来源标注：
//   Fib 数列 / 门禁错位两格 —— 用户确认的设计（【推断】自原文“十三个阶段”“无限增长”）
//   品质乘区 = 超能品质档 1~9 线性 —— 用户确认 Q1（仓库既有档位，无新增系数）
//   控制力年增 = 1 + 0.5×ln(1+C) —— 用户确认 C2（纯亚线性；13 阶常规修炼几乎不可达）
//   失衡缺口 ×0.5 → 失控指数 —— 用户确认 S1（复用既有管线，不新增惩罚）
// ============================================================

using System;
using System.Collections.Generic;
using Code.Core;
using Code.Data;
using Code.Realm.Genome;
using Code.Realm.Prototype;
using UnityEngine;

namespace Code.Realm
{
    /// <summary>《超能协定》——13 阶体系的立法依据（力量/控制力/门禁）</summary>
    public static class SuperpowerPact
    {
        /// <summary>斐波那契数列：下标 n=1..15（Fib(15)=610 = 13 阶门禁）</summary>
        private static readonly int[] Fib = { 0, 1, 1, 2, 3, 5, 8, 13, 21, 34, 55, 89, 144, 233, 377, 610 };

        /// <summary>阶位上限（13 阶：超神级）</summary>
        public const int MaxTier = 13;

        /// <summary>取斐波那契第 n 项（越界取上/下限，防越界）</summary>
        public static int FibAt(int n)
        {
            if (n < 1) return 0;
            if (n >= Fib.Length) return Fib[Fib.Length - 1];
            return Fib[n];
        }

        /// <summary>品质乘区：单位觉醒超能品质档（1~9 线性，Q1）；未觉醒取 1</summary>
        public static int GetQualityMultiplier(Actor actor)
        {
            try
            {
                var def = PrototypeRegistry.GetForActor(actor);
                if (def == null) return 1;
                int tier = PrototypeEvolution.GetTier(def);
                return Mathf.Clamp(tier, 1, 9);
            }
            catch { return 1; }
        }

        /// <summary>位点强化累计：全部染色体位点的 ExprLevel 之和（0~5/位点）</summary>
        public static int GetLocusTotal(Actor actor)
        {
            try
            {
                var chromosomes = GenomeData.GetChromosomes(actor);
                if (chromosomes == null) return 0;
                int total = 0;
                for (int c = 0; c < chromosomes.Count; c++)
                {
                    var chrom = chromosomes[c];
                    if (chrom == null || chrom.Loci == null) continue;
                    for (int i = 0; i < chrom.Loci.Count; i++)
                    {
                        var slot = chrom.Loci[i];
                        if (slot.IsEmpty) continue;
                        total += Mathf.Clamp(slot.ExprLevel, 0, 5);
                    }
                }
                return total;
            }
            catch { return 0; }
        }

        /// <summary>力量 P = 位点强化累计 × 品质乘区</summary>
        public static int GetPower(Actor actor)
        {
            if (actor == null) return 0;
            return GetLocusTotal(actor) * GetQualityMultiplier(actor);
        }

        /// <summary>阶位桶：力量落入 [Fib(n), Fib(n+1)) 的 n（只读派生；力量不足 Fib(1) 返回 0）</summary>
        public static int GetPowerTier(int power)
        {
            for (int n = MaxTier; n >= 1; n--)
            {
                if (power >= FibAt(n)) return n;
            }
            return 0;
        }

        /// <summary>门禁需求：n=1 免检（0）；n≥2 需 Fib(n+2)</summary>
        public static int GetControlRequirement(int tier)
        {
            if (tier <= 1) return 0;
            return FibAt(Mathf.Min(tier + 2, Fib.Length - 1));
        }

        /// <summary>读取超能控制力（新增属性；沿用 custom_data_float，不封顶）</summary>
        public static float GetControl(Actor actor)
        {
            try { return CultivationData.GetPactControl(actor); } catch { return 0f; }
        }

        /// <summary>增加超能控制力</summary>
        public static void AddControl(Actor actor, float amount)
        {
            try { CultivationData.AddPactControl(actor, amount); } catch { }
        }

        /// <summary>门禁检查（1 阶免检；n≥2 控制力 ≥ Fib(n+2)）</summary>
        public static bool CheckGate(Actor actor, int targetTier)
        {
            if (actor == null) return false;
            int need = GetControlRequirement(targetTier);
            if (need <= 0) return true;
            return GetControl(actor) >= need;
        }

        /// <summary>年度结算：控制力亚线性增长（C2）+ 失衡缺口推高失控指数（S1，复用既有管线）</summary>
        public static void SettleAnnual(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;
            try
            {
                float c = GetControl(actor);
                // C2：年增 = 1 + 0.5×ln(1+C)（纯亚线性；越强越难涨）
                float gain = 1f + 0.5f * Mathf.Log(1f + Mathf.Max(0f, c));
                AddControl(actor, gain);

                // S1：失衡（当前阶门禁未达标）→ 缺口×0.5 推高既有失控指数，阈值/惩罚不改
                int tier = CultivationData.GetRealmTier(actor);
                int need = GetControlRequirement(tier);
                float gap = need - GetControl(actor);
                if (gap > 1f)
                {
                    int amount = Mathf.Max(1, Mathf.CeilToInt(gap * 0.5f));
                    EnergyTurbulenceCalculator.AddExternalTurbulence(actor, amount);
                    DSDebug.Verbose("[GeneCultivation] 超能协定失衡 " + actor.getName() +
                        " tier=" + tier + " C=" + GetControl(actor).ToString("F1") +
                        " need=" + need + " → 失控+" + amount);
                }
            }
            catch (Exception e)
            {
                DSDebug.Warning("[GeneCultivation] SuperpowerPact.SettleAnnual 异常: " + e.Message);
            }
        }

        /// <summary>诊断串（DebugPanel / 日志口径）：P / 桶 / C / 门禁</summary>
        public static string Describe(Actor actor)
        {
            if (actor == null) return "pact: null";
            int tier = CultivationData.GetRealmTier(actor);
            int power = GetPower(actor);
            return "pact tier=" + tier + " P=" + power + " bucket=" + GetPowerTier(power) +
                   " C=" + GetControl(actor).ToString("F1") + " need=" + GetControlRequirement(tier) +
                   " q=" + GetQualityMultiplier(actor) + " loci=" + GetLocusTotal(actor);
        }
    }
}
