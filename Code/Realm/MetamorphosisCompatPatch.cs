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

                // 四个容器逐项复制为同类型新实例，避免父子单位共享同一个字典互相回写污染；
                // 克隆结果为 null（容器结构异常）时跳过赋值，不清空克隆体原有容器。
                CopyContainerField(_customIntField, parentData, cloneData);
                CopyContainerField(_customFloatField, parentData, cloneData);
                CopyContainerField(_customStringField, parentData, cloneData);
                CopyContainerField(_customBoolField, parentData, cloneData);

                CultivationData.SyncFromTraits(pCloneTarget);
            }
            catch (Exception e)
            { Code.Core.Safe.Report("MetamorphosisCompatP", e); }
        }

        /// <summary>把父单位某容器逐项复制到克隆体的同名字段；源容器为空或副本构建失败时不覆盖克隆体原有容器。</summary>
        private static void CopyContainerField(FieldInfo field, object parentData, object cloneData)
        {
            if (field == null) return;
            object source = field.GetValue(parentData);
            if (source == null) return;
            object clone = MetamorphosisDataCopy.CloneContainer(source);
            if (clone != null) field.SetValue(cloneData, clone);
        }
    }
}


