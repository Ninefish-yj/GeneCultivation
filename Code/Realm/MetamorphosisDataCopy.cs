using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace Code.Realm
{
    /// <summary>
    /// 克隆体 custom_data 容器独立拷贝辅助（纯逻辑 + 反射层，不触碰 Actor / UnityEngine）。
    ///
    /// 背景：原版 <c>CustomDataContainer&lt;T&gt;</c> 内部包一个 <c>Dictionary&lt;string, T&gt;</c>；
    /// 克隆补丁原先把父单位的容器引用直接塞给克隆体，双方共享同一个字典，任一方回写都会互相污染。
    /// 这里逐项复制到同类型新容器，保证父子两侧字典引用隔离。
    /// </summary>
    public static class MetamorphosisDataCopy
    {
        private const string InnerDictField = "dict";

        /// <summary>纯字典拷贝：返回同类型新字典，逐项复制；null 入参返回 null；空字典返回空的新字典。</summary>
        public static Dictionary<string, T> CloneDictionary<T>(Dictionary<string, T> source)
        {
            if (source == null) return null;
            var copy = new Dictionary<string, T>(source.Count);
            foreach (KeyValuePair<string, T> entry in source)
            {
                copy[entry.Key] = entry.Value;
            }
            return copy;
        }

        /// <summary>
        /// 复制一个原版 <c>CustomDataContainer&lt;T&gt;</c>（或任何内部含 string 键字典字段的容器）为同类型新实例。
        /// 反射读取内部字典字段、逐项写入新实例；源容器为 null、内部字典字段缺失或内部字典不是字典时返回 null，
        /// 调用方据此跳过本次赋值（不把 null 覆盖到克隆体原有容器上）。返回的新容器与源容器不共享字典引用。
        /// </summary>
        public static object CloneContainer(object sourceContainer)
        {
            if (sourceContainer == null) return null;
            Type containerType = sourceContainer.GetType();
            FieldInfo dictField = containerType.GetField(InnerDictField,
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (dictField == null) return null;

            object sourceDict = dictField.GetValue(sourceContainer);
            if (!(sourceDict is IDictionary sourceMap)) return null;

            object cloneContainer = Activator.CreateInstance(containerType);
            if (cloneContainer == null) return null;
            object cloneDict = dictField.GetValue(cloneContainer);
            if (!(cloneDict is IDictionary cloneMap)) return null;

            cloneMap.Clear();
            foreach (DictionaryEntry entry in sourceMap)
            {
                cloneMap[entry.Key] = entry.Value;
            }
            return cloneContainer;
        }
    }
}
