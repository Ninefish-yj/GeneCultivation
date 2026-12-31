using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Code.Realm.Prototype.UnitFrames
{
    /// <summary>
    /// 路径①（反射写原版私有全局帧列表）注入器。
    ///
    /// 反编译 719 核实：<c>SpriteTextureLoader._cached_sprite_list</c> 是私有静态
    /// <c>Dictionary&lt;string, Sprite[]&gt;</c>；<c>getSpriteList(path)</c> 先查该缓存，未命中才
    /// <c>Resources.LoadAll</c>。我们在克隆单位 <c>AnimationContainerUnit</c> 构造之前，把自制帧 Sprite[]
    /// 按与 <c>texture_path_main</c> 一致的虚拟路径写进该字典，容器构造即命中外部帧。
    ///
    /// 容错：所有反射调用包 try/catch；类型 / 字段在别的游戏版本或 IL2CPP 下取不到时，
    /// <see cref="IsAvailable"/> 为 false，<see cref="TryInject"/> 直接返回 false，不碰原版状态（回退原版外形）。
    /// 只清理本加载器注入过的路径，绝不删除原版缓存条目。
    /// </summary>
    internal static class UnitFrameSpriteCache
    {
        private const string LoaderTypeName = "SpriteTextureLoader";
        private const string ListFieldName = "_cached_sprite_list";

        private static FieldInfo _listField;
        private static bool _resolved;
        private static readonly HashSet<string> _injectedPaths = new HashSet<string>();

        /// <summary>反射目标是否解析成功；false 时整条注入路径不可用，调用方回退。</summary>
        public static bool IsAvailable => ResolveField() != null;

        /// <summary>把帧数组写入原版全局帧列表；成功返回 true，反射不可用 / 异常返回 false。</summary>
        public static bool TryInject(string pPath, Sprite[] pSprites)
        {
            if (string.IsNullOrEmpty(pPath) || pSprites == null || pSprites.Length == 0) return false;
            var fi = ResolveField();
            if (fi == null) return false;

            try
            {
                var dict = fi.GetValue(null) as IDictionary;
                if (dict == null) return false;
                dict[pPath] = pSprites;
                _injectedPaths.Add(pPath);
                return true;
            }
            catch (Exception e)
            {
                Code.Core.Safe.Report("UnitFrameSpriteCache", e);
                return false;
            }
        }

        /// <summary>移除本加载器注入的指定路径条目；原版条目不受影响。</summary>
        public static void Remove(string pPath)
        {
            if (string.IsNullOrEmpty(pPath)) return;
            var fi = ResolveField();
            if (fi == null) return;
            try
            {
                var dict = fi.GetValue(null) as IDictionary;
                if (dict == null) return;
                if (_injectedPaths.Remove(pPath)) dict.Remove(pPath);
            }
            catch (Exception e)
            {
                Code.Core.Safe.Report("UnitFrameSpriteCache", e);
            }
        }

        /// <summary>清掉本加载器注入的全部条目（换世界 / 模组卸载 / 热重载时调用）。</summary>
        public static void ClearAll()
        {
            var fi = ResolveField();
            if (fi == null) return;
            try
            {
                var dict = fi.GetValue(null) as IDictionary;
                if (dict == null) return;
                foreach (var path in _injectedPaths)
                {
                    if (dict.Contains(path)) dict.Remove(path);
                }
            }
            catch (Exception e)
            {
                Code.Core.Safe.Report("UnitFrameSpriteCache", e);
            }
            _injectedPaths.Clear();
        }

        private static FieldInfo ResolveField()
        {
            if (_resolved) return _listField;
            _resolved = true;
            try
            {
                Type loaderType = null;
                foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                {
                    loaderType = asm.GetType(LoaderTypeName);
                    if (loaderType != null) break;
                }
                if (loaderType == null) return null;
                _listField = loaderType.GetField(
                    ListFieldName, BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
            }
            catch (Exception e)
            {
                Code.Core.Safe.Report("UnitFrameSpriteCache", e);
                _listField = null;
            }
            return _listField;
        }
    }
}
