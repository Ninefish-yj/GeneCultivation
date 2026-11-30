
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
            catch { return null; }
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
                Code.Core.DSDebug.Verbose("[GeneCultivation] 自建统计行失败: " + ex.Message);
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
            {
                Code.Core.DSDebug.Verbose("[GeneCultivation] 清理自建统计行异常: " + ex.Message);
            }
            _ownRows.Clear();
        }
    }
}
