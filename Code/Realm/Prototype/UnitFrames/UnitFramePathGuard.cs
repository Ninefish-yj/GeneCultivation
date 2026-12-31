using System;
using System.IO;
using System.Linq;

namespace Code.Realm.Prototype.UnitFrames
{
    /// <summary>
    /// 单位帧资源路径安全校验（纯逻辑，无 Unity 依赖）。
    /// 模组 id / 文件名来自清单或磁盘枚举，必须限制在 <c>GameResources/units/&lt;id&gt;/</c> 之内，
    /// 拒绝绝对路径、盘符、<c>..</c> 穿越段与跨目录拼接，避免实机上把外部文件当成单位帧读入。
    /// </summary>
    public static class UnitFramePathGuard
    {
        /// <summary>单位 id 允许的字符：字母数字、小写连字符、下划线。</summary>
        private const string SafeIdPattern = "abcdefghijklmnopqrstuvwxyz0123456789_-";

        /// <summary>校验单位 id 是否安全（非空、无路径分隔 / 穿越 / 盘符）。</summary>
        public static bool IsSafeUnitId(string pId)
        {
            if (string.IsNullOrWhiteSpace(pId)) return false;
            if (Path.IsPathRooted(pId)) return false;
            if (pId.IndexOfAny(new[] { '/', '\\', ':' }) >= 0) return false;

            foreach (char c in pId)
            {
                if (SafeIdPattern.IndexOf(char.ToLowerInvariant(c)) < 0) return false;
            }
            return true;
        }

        /// <summary>
        /// 校验清单里的文件名是否安全：只允许文件名（不含目录分隔），不含 <c>..</c> 段。
        /// </summary>
        public static bool IsSafeRelativeFile(string pFileName)
        {
            if (string.IsNullOrWhiteSpace(pFileName)) return false;
            if (Path.IsPathRooted(pFileName)) return false;
            if (pFileName.IndexOf('/') >= 0 || pFileName.IndexOf('\\') >= 0) return false;

            var segments = pFileName.Split('.');
            if (segments.Any(s => s == "..")) return false;
            return true;
        }

        /// <summary>
        /// 在 <paramref name="pRoot"/> 下拼相对路径；任一环节不安全返回 null（调用方静默跳过该单位 / 帧）。
        /// </summary>
        public static string CombineSafe(string pRoot, string pRelative)
        {
            if (string.IsNullOrEmpty(pRoot) || string.IsNullOrEmpty(pRelative)) return null;
            if (Path.IsPathRooted(pRelative)) return null;

            var combined = Path.GetFullPath(Path.Combine(pRoot, pRelative));
            var rootFull = Path.GetFullPath(pRoot);
            if (!combined.StartsWith(rootFull, StringComparison.OrdinalIgnoreCase)) return null;
            return combined;
        }

        /// <summary>目录名枚举过滤：只保留安全单位 id，其余（穿越 / 特殊字符）跳过。</summary>
        public static bool IsSafeDirectoryName(string pName)
        {
            return IsSafeUnitId(pName);
        }
    }
}
