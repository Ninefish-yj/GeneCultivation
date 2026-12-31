using System;
using Code.Core;
using Code.Data;
using Code.Realm;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.UI
{
    /// <summary>
    /// 承用状态条的取数与绘制。不占屏、不管位置，只按给到的矩形画四行——
    /// 气血，以及体温（Sense）／血肉（Flesh）／心神（Mind）三桶债务。
    /// HUD 贴在技能栏上方，超能树右栏嵌在导航里，两处共用这一份，口径不会走岔。
    /// 只读账本快照与血量，不改任何机制。
    /// </summary>
    internal sealed class CultivationStatusView
    {
        private const float RowHeight = 9f;
        private const float RowGap = 3f;
        private const float LabelWidth = 38f;
        private const float ValueWidth = 40f;
        private const float MeasureInterval = 0.2f;

        private static int FontPx(float pScale)
        {
            return Code.Core.GeneCultivationConfig.ScaleFont(Mathf.RoundToInt(10f * pScale));
        }

        private static float RowH(float pScale)
        {
            return Mathf.Ceil(FontPx(pScale) * 1.35f) + 1f;
        }

        private static float GapH(float pScale)
        {
            return Mathf.Max(2f, RowGap * pScale);
        }

        // 债务条按档位压缩量程：第一档占前 45%，深伤 28%，反噬 17%，封顶段 10%。
        // 单次代价通常只有零点零几，按线性量到六几乎看不出动静；压第一档才看得见累积。
        private const float Seg0 = 0.45f;
        private const float Seg1 = 0.73f;
        private const float Seg2 = 0.90f;

        private readonly float[] _value = new float[4];
        private readonly string[] _text = new string[4];
        private readonly int[] _tier = new int[4];
        private float _nextMeasure;

        private static readonly string[] _labels = { "气血", "体温", "血肉", "心神" };
        private static readonly string[] _labelsEn = { "HP", "Heat", "Flesh", "Mind" };
        private static readonly CostBucket[] _buckets =
        {
            CostBucket.None, CostBucket.Sense, CostBucket.Flesh, CostBucket.Mind
        };

        /// <summary>当前单位是否入修行；未入修行不显示，免得凡人身上挂一条空条。</summary>
        internal bool Visible { get; private set; }

        internal static float Height(float pScale)
        {
            return _labels.Length * RowH(pScale) + (_labels.Length - 1) * GapH(pScale);
        }

        /// <summary>按刷新间隔取数；树里可强制刷新，避免刚打开时读到上一帧的空值。</summary>
        internal void Refresh(Actor pUnit, bool pForce = false)
        {
            if (!pForce && Time.unscaledTime < _nextMeasure) return;
            _nextMeasure = Time.unscaledTime + MeasureInterval;
            Measure(pUnit);
        }

        private void Measure(Actor pUnit)
        {
            Visible = false;
            if (pUnit == null || !pUnit.isAlive() || World.world == null) return;
            if (CultivationData.GetRealmTier(pUnit) <= 0) return;

            Visible = true;

            float hp = 1f;
            try { hp = Mathf.Clamp01(pUnit.getHealthRatio()); }
            catch (Exception ex) { Code.Core.Safe.Report("CultivationStatusVie", ex); }
            _value[0] = hp;
            _text[0] = Mathf.RoundToInt(hp * 100f) + "%";
            _tier[0] = hp < 0.3f ? 3 : hp < 0.6f ? 2 : hp < 1f ? 1 : 0;

            for (int i = 1; i < _buckets.Length; i++)
            {
                float debt;
                int tier;
                bool has = AbilityCostLedger.TrySnapshot(pUnit, _buckets[i], out debt, out tier);
                _value[i] = has ? Mathf.Clamp01(debt / AbilityCostLedgerCore.DebtCap) : 0f;
                _tier[i] = tier;
                _text[i] = has ? debt.ToString("0.00") : "0.00";
            }
        }

        /// <summary>在给定矩形内画四行。高度取 <see cref="Height"/>，调用方自己留边距。</summary>
        internal void Draw(Rect pArea, float pScale)
        {
            if (!Visible) return;
            float rowH = RowH(pScale);
            float rowGap = GapH(pScale);
            int fs = FontPx(pScale);
            float labelW = Mathf.Max(LabelWidth * pScale, fs * 3.2f);
            float valueW = Mathf.Max(ValueWidth * pScale, fs * 2.8f);
            float bx = pArea.x + labelW;
            float bw = Mathf.Max(24f * pScale, pArea.width - labelW - valueW);

            for (int i = 0; i < _labels.Length; i++)
            {
                float ry = pArea.y + i * (rowH + rowGap);
                GUI.Label(new Rect(pArea.x, ry - 1f * pScale, labelW - 4f * pScale, rowH + 2f * pScale),
                    UILocalization.IsEnglishUI ? _labelsEn[i] : _labels[i], LabelStyle(pScale, i == 0 ? 0 : _tier[i]));

                DrawBar(i, new Rect(bx, ry, bw, rowH), pScale);

                GUI.Label(new Rect(bx + bw, ry - 1f * pScale, valueW, rowH + 2f * pScale),
                    _text[i], ValueStyle(pScale, i == 0 ? 0 : _tier[i]));
            }
        }

        private void DrawBar(int pIndex, Rect pTrack, float pScale)
        {
            DSUIRoundArt.DrawRound(pTrack, DSUITheme.InputBg, 4f * pScale);

            float v = _value[pIndex];
            float ratio = pIndex == 0 ? v : FillRatio(v * AbilityCostLedgerCore.DebtCap);
            if (ratio > 0.0001f)
            {
                Color fill = BarColor(pIndex, _tier[pIndex]);
                float width = pTrack.width * Mathf.Clamp01(ratio);
                DSUIRoundArt.DrawRound(new Rect(pTrack.x, pTrack.y, width, pTrack.height), fill, 4f * pScale);
                if (width > 8f * pScale)
                    DSUIRoundArt.DrawRound(new Rect(pTrack.x + 3f * pScale, pTrack.y + pScale,
                        width - 6f * pScale, 1.5f * pScale), new Color(1f, 1f, 1f, 0.38f), pScale);
            }

            if (pIndex == 0) return;

            // 三道刻度：浅伤、深伤、反噬，标在债务条上，越线就是跨档。
            for (int k = 0; k < 3; k++)
            {
                float tx = pTrack.x + pTrack.width * SegmentOf(k);
                GUI.color = new Color(1f, 1f, 1f, 0.5f);
                GUI.DrawTexture(new Rect(tx, pTrack.y, 1f, pTrack.height), Texture2D.whiteTexture);
                GUI.color = Color.white;
            }
        }

        private static float SegmentOf(int pStep)
        {
            switch (pStep)
            {
                case 0: return Seg0;
                case 1: return Seg1;
                default: return Seg2;
            }
        }

        private static float FillRatio(float pDebt)
        {
            const float t1 = AbilityCostLedgerCore.Tier1Debt;
            const float t2 = AbilityCostLedgerCore.Tier2Debt;
            const float t3 = AbilityCostLedgerCore.Tier3Debt;
            const float cap = AbilityCostLedgerCore.DebtCap;
            if (pDebt <= 0f) return 0f;
            if (pDebt < t1) return pDebt / t1 * Seg0;
            if (pDebt < t2) return Seg0 + (pDebt - t1) / (t2 - t1) * (Seg1 - Seg0);
            if (pDebt < t3) return Seg1 + (pDebt - t2) / (t3 - t2) * (Seg2 - Seg1);
            return Seg2 + Mathf.Clamp01((pDebt - t3) / Mathf.Max(0.01f, cap - t3)) * (1f - Seg2);
        }

        private static Color BarColor(int pIndex, int pTier)
        {
            if (pIndex == 0)
            {
                if (pTier >= 3) return new Color(0.82f, 0.34f, 0.32f, 0.95f);
                if (pTier >= 2) return new Color(0.80f, 0.56f, 0.32f, 0.95f);
                return new Color(0.52f, 0.66f, 0.44f, 0.95f);
            }
            switch (pIndex)
            {
                case 1: return pTier >= 2 ? new Color(0.92f, 0.50f, 0.22f, 0.95f) : new Color(0.80f, 0.64f, 0.36f, 0.92f);
                case 2: return pTier >= 2 ? new Color(0.84f, 0.36f, 0.34f, 0.95f) : new Color(0.66f, 0.44f, 0.40f, 0.92f);
                default: return pTier >= 2 ? new Color(0.62f, 0.48f, 0.84f, 0.95f) : new Color(0.52f, 0.48f, 0.68f, 0.92f);
            }
        }

        private static GUIStyle LabelStyle(float pScale, int pTier)
        {
            return DSGUIStylePool.LabelColored(Mathf.RoundToInt(10f * pScale), FontStyle.Normal, TextAnchor.MiddleLeft,
                pTier >= 2 ? DSUITheme.WarningOrange : DSUITheme.SecondaryText, false);
        }

        private static GUIStyle ValueStyle(float pScale, int pTier)
        {
            return DSGUIStylePool.LabelColored(Mathf.RoundToInt(10f * pScale), FontStyle.Normal, TextAnchor.MiddleRight,
                pTier >= 2 ? DSUITheme.WarningOrange : DSUITheme.BodyText, false);
        }
    }
}
