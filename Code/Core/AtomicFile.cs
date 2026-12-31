using System;
using System.IO;

namespace Code.Core
{
    /// <summary>
    /// 统一原子写工具：先写 <c>path + ".tmp"</c>，再原子替换目标；目标不存在时直接 Move；
    /// 任何一步失败都清理临时文件并把异常抛回调用方（由调用方 Safe.Report 留痕）。
    /// 目的：杜绝 sidecar JSON 直写被中断后的半截文件毁档。
    /// </summary>
    public static class AtomicFile
    {
        public const string TempSuffix = ".tmp";

        public static void WriteAllText(string path, string contents)
        {
            if (string.IsNullOrEmpty(path)) throw new ArgumentException("path 不能为空", nameof(path));

            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

            string tmp = path + TempSuffix;
            try
            {
                File.WriteAllText(tmp, contents);
                if (File.Exists(path))
                {
                    try
                    {
                        File.Replace(tmp, path, null);
                    }
                    catch (Exception ex) when (ex is PlatformNotSupportedException || ex is NotSupportedException)
                    {
                        // 个别 Unity/Mono 运行时没有 File.Replace：退化为 Delete + Move。
                        File.Delete(path);
                        File.Move(tmp, path);
                    }
                }
                else
                {
                    File.Move(tmp, path);
                }
            }
            catch
            {
                TryDelete(tmp);
                throw;
            }
        }

        private static void TryDelete(string path)
        {
            try
            {
                if (File.Exists(path)) File.Delete(path);
            }
            catch
            {
                // 清理临时残留本身失败不覆盖原始异常
            }
        }
    }
}