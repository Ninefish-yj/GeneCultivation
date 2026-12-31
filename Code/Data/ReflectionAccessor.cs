
using System;
using Code.Core;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace Code.Data
{
    public static class SystemManagerExtensions
    {
        public static Actor FindActorById(long id)
        {
            return ActorLookup.ById(id);
        }

        public static void SetName(object target, string value)
        {
            if (target == null) return;
            // 字面量例外：target 是运行期任意类型（GetType()），编译期无具体类型可 nameof。
            var setter = AccessTools.Property(target.GetType(), "name")?.GetSetMethod(true);
            if (setter != null)
            {
                setter.Invoke(target, new object[] { value });
                return;
            }
            var prop = target.GetType().GetProperty("name", BindingFlags.Instance | BindingFlags.Public);
            if (prop != null && prop.CanWrite) prop.SetValue(target, value);
        }
    }
}
