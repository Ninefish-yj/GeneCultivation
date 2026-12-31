using System;
using System.IO;

namespace Code.Core
{
    /// <summary>
    /// sidecar JSON 登记表损坏重建的公共策略（无 UnityEngine / Actor 依赖，可无头单测）。
    /// 读取分支：
    /// <list type="bullet">
    /// <item>文件不存在：返回 <c>new T()</c>，不备份；是否落一份干净空表由
    /// <paramref name="writeDefaultWhenMissing"/> 决定（沿用各登记表原有语义）。</item>
    /// <item>文件存在但内容为空 / 纯空白：按损坏处理。</item>
    /// <item>反序列化抛异常或结果为 null：先把原坏文件备份为 <c>&lt;path&gt;.corrupt</c>
    /// （已存在则追加时间戳，绝不覆盖丢档），返回 <c>new T()</c> 并经 <see cref="AtomicFile"/>
    /// 原子落一份干净空表，Warning 留痕。</item>
    /// </list>
    /// 序列化 / 反序列化由调用方注入，本工具不绑定 Newtonsoft / System.Text.Json 任一运行时。
    /// </summary>
    public static class SidecarJson
    {
        /// <summary>坏文件备份后缀：<c>&lt;path&gt; + CorruptSuffix</c>。</summary>
        public const string CorruptSuffix = ".corrupt";

        /// <summary>
        /// 读取 sidecar 登记表；损坏 / 空表 / null 结果时重建为干净空表并保留坏文件备份。
        /// </summary>
        /// <typeparam name="T">登记表 DTO 类型（需有无参构造函数）。</typeparam>
        /// <param name="path">登记表绝对路径。</param>
        /// <param name="logTag">日志标签（如 "DivineNameRegistry"）。</param>
        /// <param name="deserialize">反序列化委托：传入文件文本，返回 DTO；失败可抛异常。</param>
        /// <param name="serialize">序列化委托：传入空表 DTO，返回落盘文本。</param>
        /// <param name="writeDefaultWhenMissing">文件不存在时是否立即落一份干净空表（原逻辑有存档即写 / 不写两种语义）。</param>
        /// <returns>永不为 null 的登记表实例；损坏时为重建的干净空表。</returns>
        public static T LoadOrRebuild<T>(string path, string logTag,
            Func<string, T> deserialize, Func<T, string> serialize,
            bool writeDefaultWhenMissing = false) where T : class, new()
        {
            if (string.IsNullOrEmpty(path)) throw new ArgumentException("path 不能为空", nameof(path));
            if (deserialize == null) throw new ArgumentNullException(nameof(deserialize));
            if (serialize == null) throw new ArgumentNullException(nameof(serialize));

            if (!File.Exists(path))
            {
                var fresh = new T();
                if (writeDefaultWhenMissing)
                {
                    Safe.Run(logTag, () => AtomicFile.WriteAllText(path, serialize(fresh)));
                }
                return fresh;
            }

            string text;
            try
            {
                text = File.ReadAllText(path);
            }
            catch (Exception ex)
            {
                Safe.Report(logTag, ex);
                return Rebuild(path, logTag, serialize, null);
            }

            if (string.IsNullOrWhiteSpace(text))
            {
                return Rebuild(path, logTag, serialize, text);
            }

            T data;
            try
            {
                data = deserialize(text);
            }
            catch (Exception ex)
            {
                Safe.Report(logTag, ex);
                return Rebuild(path, logTag, serialize, text);
            }
            if (data == null)
            {
                return Rebuild(path, logTag, serialize, text);
            }
            return data;
        }

        /// <summary>备份坏文件 → 落干净空表 → 留 Warning。</summary>
        private static T Rebuild<T>(string path, string logTag, Func<T, string> serialize, string originalText) where T : class, new()
        {
            string backup = BackupCorrupt(path, originalText);
            var fresh = new T();
            Safe.Run(logTag, () => AtomicFile.WriteAllText(path, serialize(fresh)));
            DSDebug.Warning($"[{logTag}] 登记表损坏已重建：原坏文件备份至 {backup}，当前档已替换为默认空表");
            return fresh;
        }

        /// <summary>
        /// 把坏文件复制到备份路径；<c>.corrupt</c> 已存在时追加时间戳，绝不覆盖已有备份。
        /// 读取阶段就失败（originalText 为 null）时直接复制原文件。
        /// </summary>
        private static string BackupCorrupt(string path, string originalText)
        {
            string backup = path + CorruptSuffix;
            if (File.Exists(backup))
            {
                backup = path + CorruptSuffix + "." + DateTime.Now.ToString("yyyyMMddHHmmss");
                if (File.Exists(backup))
                {
                    backup = path + CorruptSuffix + "." + DateTime.Now.Ticks;
                }
            }
            try
            {
                if (originalText != null)
                {
                    File.WriteAllText(backup, originalText);
                }
                else
                {
                    File.Copy(path, backup, true);
                }
            }
            catch (Exception ex)
            {
                Safe.Report("SidecarJson", ex);
            }
            return backup;
        }
    }
}
