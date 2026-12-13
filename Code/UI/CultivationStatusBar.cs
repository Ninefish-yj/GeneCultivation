using System;
using Code.Core;
using Code.Data;
using Code.Realm;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.UI
{
    /// <summary>
    /// 承用状态条：贴在技能栏正上方，显示选中修行者的气血与三类代价债务（体温、血肉、心神）。
    /// 只读账本快照与血量，不改任何机制；债务条上标出浅伤、深伤、反噬三道刻度，
    /// 让"放这一下要付什么"当场看得见。
    /// </summary>
    public sealed class CultivationStatusBar : MonoBehaviour
    {
        private const float RowHeight = 9f;
        private const float RowGap = 3f;
        private const float LabelWidth = 40f;
        private const float MeasureInterval = 0.2f;

        private readonly float[] _value = new float[4];
        private readonly string[] _text = new string[4];
        private readonly int[] _tier = new int[4];
        private float _nextMeasure;
        private bool _visible;

        private static readonly string[] _labels = { "气血", "体温", "血肉", "心神" };
        private static readonly CostBucket[] _buckets =
        {
            CostBucket.None, CostBucket.Sense, CostBucket.Flesh, CostBucket.Mind
        };

        private void OnGUI()
        {
            try { Draw(); }
            catch (Exception ex) { DSDebug.Verbose("[StatusBar] gui: " + ex.Message); }
        }

        private void Measure()
        {
            _visible = false;
            Actor unit = SelectedUnit.unit;
            if (unit == null || !unit.isAlive() || World.world == null) return;
            if (CultivationData.GetRealmTier(unit) <= 0) return;

            _visible = true;

            float hp = 1f;
            try { hp = Mathf.Clamp01(unit.getHealthRatio()); }
            catch (Exception ex) { DSDebug.Verbose("[StatusBar] hp " + ex.Message); }
            _value[0] = hp;
            _text[0] = Mathf.RoundToInt(hp * 100f) + "%";
            _tier[0] = hp < 0.3f ? 3 : hp < 0.6f ? 2 : hp < 1f ? 1 : 0;

            for (int i = 1; i < _buckets.Length; i++)
            {
                float debt;
                int tier;
                bool has = AbilityCostLedger.TrySnapshot(unit, _buckets[i], out debt, out tier);
                _value[i] = has ? Mathf.Clamp01(debt / AbilityCostLedgerCore.DebtCap) : 0f;
                _tier[i] = tier;
                _text[i] = has ? debt.ToString("0.00") : "0.00";
            }
        }

        private void Draw()
        {
            if (Time.unscaledTime >= _nextMeasure)
            {
                _nextMeasure = Time.unscaledTime + MeasureInterval;
                Measure();
            }
            if (!_visible) return;

            float s = TechniqueBarLayout.Scale;
            float w = TechniqueBarLayout.Width(s);
            float rowH = RowHeight * s;
            float rowGap = RowGap * s;
            float stripH = _value.Length * rowH + (_value.Length - 1) * rowGap;

            float x0 = TechniqueBarLayout.X0(s);
            float barTop = TechniqueBarLayout.Y0(s);
            float y0 = barTop - stripH - 6f * s;

            Rect plate = new Rect(x0, y0 - 4f * s, w, stripH + 8f * s);
            DSUIRoundArt.DrawRound(plate, new Color(0.09f, 0.10f, 0.13f, 0.80f), 6f * s);
            DSUIRoundArt.DrawRound(new Rect(plate.x + 1f * s, plate.y + 1f * s,
                plate.width - 2f * s, plate.height - 2f * s), new Color(0.13f, 0.14f, 0.18f, 0.45f), 5f * s);

            float lw = LabelWidth * s;
            float bx = x0 + 7f * s + lw;
            float bw = w - 14f * s - lw - 46f * s;

            for (int i = 0; i < _value.Length; i++)
            {
                float ry = y0 + i * (rowH + rowGap);
                GUI.Label(new Rect(x0 + 7f * s, ry - 1f * s, lw, rowH + 2f * s),
                    _labels[i], LabelStyle(s, i == 0 ? 0 : _tier[i]));

                Rect track = new Rect(bx, ry, Mathf.Max(10f, bw), rowH);
                DrawBar(i, track, s);

                GUI.Label(new Rect(bx + bw + 5f * s, ry - 1f * s, 42f * s, rowH + 2f * s),
                    _text[i], ValueStyle(s, i == 0 ? 0 : _tier[i]));
            }
        }

        private void DrawBar(int pIndex, Rect pTrack, float pScale)
        {
            DSUIRoundArt.DrawRound(pTrack, new Color(0.07f, 0.08f, 0.10f, 0.95f), 4f * pScale);

            float v = _value[pIndex];
            float ratio = pIndex == 0 ? v : FillRatio(v * AbilityCostLedgerCore.DebtCap);
            if (ratio > 0.0001f)
            {
                Color fill = BarColor(pIndex, _tier[pIndex]);
                DSUIRoundArt.DrawRound(new Rect(pTrack.x, pTrack.y,
                    Mathf.Max(2f, pTrack.width * ratio), pTrack.height), fill, 4f * pScale);
            }

            if (pIndex == 0) return;

            // 三道刻度：浅伤、深伤、反噬，标在债务条上，越线就是跨档。
            for (int k = 0; k < 3; k++)
            {
                float tx = pTrack.x + pTrack.width * SegmentOf(k);
                GUI.color = new Color(1f, 1f, 1f, 0.22f);
                GUI.DrawTexture(new Rect(tx, pTrack.y, 1f, pTrack.height), Texture2D.whiteTexture);
                GUI.color = Color.white;
            }
        }

        // 债务条按档位压缩量程：第一档占前 45%，深伤 28%，反噬 17%，封顶段 10%。
        // 单次代价通常只有零点零几，按线性量到六几乎看不出动静；压第一档才看得见累积。
        private const float Seg0 = 0.45f;
        private const float Seg1 = 0.73f;
        private const float Seg2 = 0.90f;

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
            var style = new GUIStyle(DSGUIStylePool.Label(Mathf.RoundToInt(10f * pScale)))
            {
                alignment = TextAnchor.MiddleLeft
            };
            style.normal.textColor = pTier >= 2
                ? new Color(0.95f, 0.72f, 0.56f, 1f)
                : DSUITheme.SecondaryText;
            return style;
        }

        private static GUIStyle ValueStyle(float pScale, int pTier)
        {
            var style = new GUIStyle(DSGUIStylePool.Label(Mathf.RoundToInt(10f * pScale)))
            {
                alignment = TextAnchor.MiddleRight
            };
            style.normal.textColor = pTier >= 2 ? new Color(1f, 0.80f, 0.62f, 1f) : DSUITheme.DimText;
            return style;
        }
    }
}
