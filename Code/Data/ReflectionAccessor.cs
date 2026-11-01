// ============================================================

using System;
using Code.Core;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace Code.Data
{
    /// <summary>
    /// SystemManager扩展访问器
    /// </summary>
    public static class SystemManagerExtensions
    {
        /// <summary>通过ID查找Actor（直接访问units字典）</summary>
        public static Actor FindActorById(long id)
        {
            try
            {
                if (World.world == null || World.world.units == null) return null;
                // 用 SystemManager 公开 get(long) 查找，避免直接访问 protected 字段 dict
                // （跨程序集运行时 FieldAccessException）
                return World.world.units.get(id) as Actor;
            }
            catch (Exception e)
            {
                DSDebug.Warning("[GeneCultivation] FindActorById失败: " + e.Message);
            }
            return null;
        }

        /// <summary>
        /// 跨程序集安全设置原版对象 name（set_name 在运行时可能是 internal/protected，
        /// 直接赋值抛 MethodAccessException；反射取 setter 调用，反射不受可见性限制）
        /// </summary>
        public static void SetName(object target, string value)
        {
            if (target == null) return;
            var setter = AccessTools.Property(target.GetType(), "name")?.GetSetMethod(true);
            if (setter != null)
            {
                setter.Invoke(target, new object[] { value });
                return;
            }
            var prop = target.GetType().GetProperty("name", BindingFlags.Instance | BindingFlags.Public);
            if (prop != null && prop.CanWrite) prop.SetValue(target, value); // 兜底
        }
    }
}
