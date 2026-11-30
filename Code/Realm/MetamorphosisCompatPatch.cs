using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using ai;
using Code.Data;
using Code.Core;

namespace Code.Realm
{
    [HarmonyPatch(typeof(ActorTool), nameof(ActorTool.copyUnitToOtherUnit))]
    public static class MetamorphosisCompatPatch
    {
        private static FieldInfo _dataField;
        private static FieldInfo _customIntField;
        private static FieldInfo _customFloatField;
        private static FieldInfo _customStringField;
        private static FieldInfo _customBoolField;

        [HarmonyPostfix]
        public static void Postfix(Actor pParent, Actor pCloneTarget, bool pCopyAge = true)
        {
            try
            {
                if (pParent == null || pCloneTarget == null) return;

                if (_dataField == null)
                {
                    _dataField = typeof(Actor).GetField("data",
                        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                    if (_dataField == null) return;

                    Type dataType = _dataField.FieldType;
                    _customIntField = dataType.GetField("custom_data_int",
                        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                    _customFloatField = dataType.GetField("custom_data_float",
                        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                    _customStringField = dataType.GetField("custom_data_string",
                        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                    _customBoolField = dataType.GetField("custom_data_bool",
                        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                }

                object parentData = _dataField.GetValue(pParent);
                object cloneData = _dataField.GetValue(pCloneTarget);
                if (parentData == null || cloneData == null) return;

                bool hasDsData = false;
                if (_customIntField != null && _customIntField.GetValue(parentData) != null) hasDsData = true;
                if (_customFloatField != null && _customFloatField.GetValue(parentData) != null) hasDsData = true;
                if (_customStringField != null && _customStringField.GetValue(parentData) != null) hasDsData = true;
                if (_customBoolField != null && _customBoolField.GetValue(parentData) != null) hasDsData = true;

                if (!hasDsData) return;

                if (_customIntField != null)
                {
                    object val = _customIntField.GetValue(parentData);
                    if (val != null) _customIntField.SetValue(cloneData, val);
                }
                if (_customFloatField != null)
                {
                    object val = _customFloatField.GetValue(parentData);
                    if (val != null) _customFloatField.SetValue(cloneData, val);
                }
                if (_customStringField != null)
                {
                    object val = _customStringField.GetValue(parentData);
                    if (val != null) _customStringField.SetValue(cloneData, val);
                }
                if (_customBoolField != null)
                {
                    object val = _customBoolField.GetValue(parentData);
                    if (val != null) _customBoolField.SetValue(cloneData, val);
                }

                CultivationData.SyncFromTraits(pCloneTarget);
            }
            catch (Exception e)
            {
                DSDebug.Warning("[GeneCultivation] MetamorphosisCompatPatch 异常: " + e.Message);
            }
        }
    }
}


