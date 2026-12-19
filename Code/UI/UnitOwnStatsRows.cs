
using System.Collections.Generic;
using UnityEngine;

namespace Code.UI
{
    public static class UnitOwnStatsRows
    {
        private static readonly List<KeyValueField> _ownRows = new List<KeyValueField>();

        internal static StatsRowsContainer GetContainer(UnitWindow window)
        {
            if (window == null) return null;
            try { return window.GetComponentInChildren<StatsRowsContainer>(true); }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("UnitOwnStatsRows", __safeEx); return null; }
        }

        internal static KeyValueField AddRow(UnitWindow window, string label, string value)
        {
            try
            {
                var container = GetContainer(window);
                if (container == null) return null;
                var prefab = Resources.Load<KeyValueField>("ui/KeyValueFieldStats");
                if (prefab == null) return null;
                var row = Object.Instantiate(prefab, container.transform, false);
                row.gameObject.name = "[GeneCultivation] " + label;
                row.icon.gameObject.SetActive(false);
                row.name_text.text = label;
                row.value.text = value;
                row.gameObject.SetActive(true);
                _ownRows.Add(row);
                return row;
            }
            catch (System.Exception ex)
            {
                Code.Core.Safe.Report("UnitOwnStatsRows", ex);
                return null;
            }
        }

        internal static void ClearOwnRows()
        {
            try
            {
                foreach (var row in _ownRows)
                {
                    if (row != null && row.gameObject != null)
                        Object.Destroy(row.gameObject);
                }
            }
            catch (System.Exception ex)
            { Code.Core.Safe.Report("UnitOwnStatsRows", ex); }
            _ownRows.Clear();
        }
    }
}
