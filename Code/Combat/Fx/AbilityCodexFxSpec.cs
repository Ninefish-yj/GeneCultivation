// ============================================================
// 文件: AbilityCodexFxSpec.cs
// 职责: 三段演出参数表与查询。数据由 AbilitySystemDesign/gen_fx_stage.py 生成。
// v0.53.0：一段也走规格表——时序五相位、粒子参数、震屏、环境全部由文档驱动。
// ============================================================

using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal sealed class CodexStageFx
    {
        internal readonly string EntryId;
        internal readonly int Stage;
        internal readonly string Art;
        internal readonly string SubArt;
        /// <summary>
        /// 段级外部帧书 id（历史字段）。手绘帧书已于 2026-11-29 隔离出模组，
        /// 生成数据仍保留该列以兼容旧规格，运行时**不再消费**；演出统一走程序化图元。
        /// </summary>
        internal readonly string FrameBook;
        internal readonly float Scale;
        internal readonly float TimeMult;
        internal readonly uint Rgb;
        internal readonly bool Capped;

        // 时序（秒，文档五相位）
        internal readonly float Windup, Charge, Release, Impact, Settle;
        // 粒子（尺寸为世界单位，运行时乘 Scale）
        internal readonly float Size0, Size1, Alpha0, Alpha1, Life, Spin;
        internal readonly int Count;
        internal readonly float Ring0, Ring1;
        // 附加层（二/三段 upgrade_add；一段 cast.aux）
        internal readonly string[] Extras;
        // 震屏档位 0~3 / 地形 0~8 / 残留 0~6 / 氛围 0~5
        internal readonly int Shake, Terrain, Residue, Ambient;
        // 命中停顿（秒，0 = 无）
        internal readonly float HitStop;

        // ---- 补全参数通道（方案第 10 节；缺列走默认值 = 现状行为） ----
        internal readonly float Brightness, Intensity, PulseFreq, WaveAmp;
        internal readonly float LengthScale, WidthScale, Curve, Twist;
        internal readonly BallisticKind Ballistic;
        internal readonly float HomingTurn, ArcHeight, CurveBend;
        internal readonly FxBlend Blend;
        internal readonly FxAnchor Anchor;

        internal CodexStageFx(string pEntryId, int pStage, string pArt, string pSubArt,
            float pScale, float pTimeMult, uint pRgb, bool pCapped, float[] p, string pExtras,
            int pShake, int pTerrain, int pResidue, int pAmbient, string pFrameBook = null)
        {
            EntryId = pEntryId;
            Stage = pStage;
            Art = pArt;
            SubArt = pSubArt;
            FrameBook = pFrameBook ?? "";
            Scale = pScale;
            TimeMult = pTimeMult;
            Rgb = pRgb;
            Capped = pCapped;

            Windup = p[0];
            Charge = p[1];
            Release = p[2];
            Impact = p[3];
            Settle = p[4];
            Size0 = p[5];
            Size1 = p[6];
            Alpha0 = p[7];
            Alpha1 = p[8];
            Life = p[9];
            Spin = p[10];
            Count = Mathf.Max(1, Mathf.RoundToInt(p[11]));
            Ring0 = p[12];
            Ring1 = p[13];
            HitStop = p.Length > 14 ? p[14] : 0f;

            // 补全通道：数组缺列（老规格）走默认值，不报错
            Brightness = p.Length > 15 ? Mathf.Max(0f, p[15]) : 1f;
            Intensity = p.Length > 16 ? Mathf.Max(0f, p[16]) : 1f;
            PulseFreq = p.Length > 17 ? Mathf.Max(0f, p[17]) : 0f;
            WaveAmp = p.Length > 18 ? Mathf.Clamp01(p[18]) : 0f;
            LengthScale = p.Length > 19 ? Mathf.Max(0.05f, p[19]) : 1f;
            WidthScale = p.Length > 20 ? Mathf.Max(0.05f, p[20]) : 1f;
            Curve = p.Length > 21 ? p[21] : 0f;
            Twist = p.Length > 22 ? p[22] : 0f;
            Ballistic = p.Length > 23 ? (BallisticKind)Mathf.Clamp(Mathf.RoundToInt(p[23]), 0, 3) : BallisticKind.Straight;
            HomingTurn = p.Length > 24 ? Mathf.Max(0f, p[24]) : 0f;
            ArcHeight = p.Length > 25 ? p[25] : 0f;
            CurveBend = p.Length > 26 ? p[26] : 0f;
            Blend = p.Length > 27 ? (FxBlend)Mathf.Clamp(Mathf.RoundToInt(p[27]), 0, 2) : FxBlend.Auto;
            Anchor = p.Length > 28 ? (FxAnchor)Mathf.Clamp(Mathf.RoundToInt(p[28]), 0, 3) : FxAnchor.Center;

            Extras = string.IsNullOrEmpty(pExtras) ? new string[0] : pExtras.Split('|');
            Shake = pShake;
            Terrain = pTerrain;
            Residue = pResidue;
            Ambient = pAmbient;
        }

        internal Color Tint
        {
            get
            {
                return new Color(((Rgb >> 16) & 255) / 255f, ((Rgb >> 8) & 255) / 255f, (Rgb & 255) / 255f, 1f);
            }
        }

        /// <summary>释放前的准备时长（起手 + 蓄力）。</summary>
        internal float LeadTime
        {
            get { return (Windup + Charge) * TimeMult; }
        }

        /// <summary>释放到命中开始的时长。</summary>
        internal float ImpactDelay
        {
            get { return (Windup + Charge + Release) * TimeMult; }
        }
    }

    internal static class AbilityCodexFxSpecs
    {
        private const int Stages = 3;
        private static readonly Dictionary<string, CodexStageFx[]> ByEntry =
            new Dictionary<string, CodexStageFx[]>(396);

        static AbilityCodexFxSpecs()
        {
            Add(AbilityCodexFxSpecData.Element);
            Add(AbilityCodexFxSpecData.Beast);
            Add(AbilityCodexFxSpecData.Body);
            Add(AbilityCodexFxSpecData.Perception);
            Add(AbilityCodexFxSpecData.Mind);
            Add(AbilityCodexFxSpecData.Space);
            Add(AbilityCodexFxSpecData.Time);
            Add(AbilityCodexFxSpecData.Life);
            Add(AbilityCodexFxSpecData.Death);
            Add(AbilityCodexFxSpecData.Fate);
            Add(AbilityCodexFxSpecData.Machine);
            Add(AbilityCodexFxSpecData.Concept);
        }

        /// <summary>取指定段位的演出参数；数据缺失返回 null。</summary>
        internal static CodexStageFx Of(string pEntryId, int pStage)
        {
            if (string.IsNullOrEmpty(pEntryId) || pStage < 1) return null;
            CodexStageFx[] stages;
            if (!ByEntry.TryGetValue(pEntryId, out stages)) return null;
            int index = pStage - 1;
            return index >= 0 && index < stages.Length ? stages[index] : null;
        }

        private static void Add(CodexStageFx[] pItems)
        {
            if (pItems == null) return;
            for (int i = 0; i < pItems.Length; i++)
            {
                CodexStageFx fx = pItems[i];
                if (fx == null || string.IsNullOrEmpty(fx.EntryId)) continue;
                CodexStageFx[] stages;
                if (!ByEntry.TryGetValue(fx.EntryId, out stages))
                {
                    stages = new CodexStageFx[Stages];
                    ByEntry[fx.EntryId] = stages;
                }
                int index = fx.Stage - 1;
                if (index >= 0 && index < stages.Length) stages[index] = fx;
            }
        }
    }
}
