// ============================================================
// 原版私有/内部字段访问辅助（v0.26.104）
// 背景：本模组编译时引用的是 publicized 程序集，运行时的程序集里
// `BaseSimObject.a`（internal Actor）这类字段不可见，直接点访问会在运行时
// 抛 FieldAccessException（日志表现：Field `BaseSimObject:a' is inaccessible ...）。
// 统一走反射缓存，避免每次异常 / 每次反射查找。
// ============================================================

using System.Reflection;
using UnityEngine;

namespace Code.Data
{
    public static class SimObjectAccess
    {
        private static FieldInfo _fieldA;
        private static bool _fieldASearched;

        /// <summary>取 BaseSimObject 内部持有的 Actor（BaseSimObject.a）。非 Actor 型 sim 对象返回 null。</summary>
        public static Actor GetActor(BaseSimObject pObject)
        {
            if (pObject == null) return null;
            if (pObject is Actor actor) return actor;
            try
            {
                if (!_fieldASearched)
                {
                    _fieldASearched = true;
                    _fieldA = typeof(BaseSimObject).GetField("a",
                        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                }
                if (_fieldA != null) return _fieldA.GetValue(pObject) as Actor;
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[GeneCultivation] SimObjectAccess.GetActor 反射失败: " + e.Message);
            }
            return null;
        }
    }
}