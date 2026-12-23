#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Xunit;

namespace GeneCultivation.Tests.Core
{
    /// <summary>
    /// IMGUI 鼠标穿透守卫（不依赖 Unity，纯源码扫描）。
    ///
    /// 背景：模组里所有自建 IMGUI 浮层（技能栏、技能库、修为条、法典/天机等）都直接画在
    /// <c>OnGUI</c> 里；若某层只画框不上报矩形，点在框上的鼠标事件会穿透到世界（选单位/拖地图），
    /// 表现为「技能栏没有做穿透（鼠标穿透拦截）」。靠人肉走查会漏，所以把这条规则固化成用例：
    ///   1. <c>Code/UI</c> 下（含子目录）凡是声明了 <c>OnGUI</c> 的源文件（<c>InputBlocker.cs</c> 自身除外），
    ///      都必须调用 <c>InputBlocker.ReportWindowRect</c> 上报其自建矩形；
    ///   2. 确有原版嵌窗等合理例外时，在 <c>OnGUI</c> 声明行（或其上一行）写注释
    ///      <c>// ui-input-ok: 理由</c> 放行，让例外在评审里看得见，而不是悄悄漏过。
    /// </summary>
    public class UiInputBlockerGuardTests
    {
        private const string OptOutMarker = "ui-input-ok";

        private const string InputBlockerFile = "InputBlocker.cs";

        private static readonly Regex OnGuiDecl =
            new Regex(@"\bvoid\s+OnGUI\s*\(", RegexOptions.Compiled);

        private static readonly Regex ReportCall =
            new Regex(@"\bInputBlocker\s*\.\s*ReportWindowRect\s*\(", RegexOptions.Compiled);

        [Fact]
        public void EveryOnGuiOverlayReportsWindowRect()
        {
            List<string> bad = new List<string>();
            int scanned = 0;
            ForEachUiSource((file, text) =>
            {
                Match decl = OnGuiDecl.Match(text);
                if (!decl.Success) return;
                scanned++;
                if (Path.GetFileName(file) == InputBlockerFile) return;
                if (ReportCall.IsMatch(text)) return;
                int line = LineOf(text, decl.Index);
                if (IsOptedOut(text, line)) return;
                bad.Add(Path.GetFileName(file) + ":" + line + "  声明了 OnGUI 但整文件未调用 InputBlocker.ReportWindowRect");
            });
            Assert.True(scanned >= 9, "Code/UI 下带 OnGUI 的文件数量异常（" + scanned + "），路径解析可能失效");
            if (bad.Count == 0) return;
            StringBuilder sb = new StringBuilder();
            sb.Append("自建 IMGUI 浮层必须调用 InputBlocker.ReportWindowRect 上报矩形（否则鼠标事件穿透到世界）；命中 ").Append(bad.Count).Append(" 处：\n");
            for (int i = 0; i < bad.Count && i < 40; i++) sb.Append("  · ").Append(bad[i]).Append('\n');
            Assert.Fail(sb.ToString());
        }

        [Fact]
        public void InputBlockerExposesReportWindowRect()
        {
            string root = RepoRoot();
            string path = Path.Combine(root, "Code", "UI", InputBlockerFile);
            string text = File.ReadAllText(path, Encoding.UTF8);
            Assert.True(text.IndexOf("ReportWindowRect", StringComparison.Ordinal) >= 0,
                "InputBlocker 必须提供 ReportWindowRect 供各 OnGUI 浮层上报矩形");
        }

        #region 基础设施

        private static void ForEachUiSource(Action<string, string> pVisit)
        {
            string root = RepoRoot();
            string uiDir = Path.Combine(root, "Code", "UI");
            foreach (string file in Directory.GetFiles(uiDir, "*.cs", SearchOption.AllDirectories))
                pVisit(file, File.ReadAllText(file, Encoding.UTF8));
        }

        private static string RepoRoot()
        {
            DirectoryInfo dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Code", "UI", "UIScale.cs"))) return dir.FullName;
                dir = dir.Parent;
            }
            throw new DirectoryNotFoundException("找不到仓库根（Code/UI/UIScale.cs）");
        }

        private static bool IsOptedOut(string pText, int pLine)
        {
            string[] lines = pText.Replace("\r\n", "\n").Split('\n');
            if (pLine - 1 < 0 || pLine - 1 >= lines.Length) return false;
            if (lines[pLine - 1].IndexOf(OptOutMarker, StringComparison.Ordinal) >= 0) return true;
            return pLine - 2 >= 0 && lines[pLine - 2].IndexOf(OptOutMarker, StringComparison.Ordinal) >= 0;
        }

        private static int LineOf(string pText, int pIndex)
        {
            int line = 1;
            for (int i = 0; i < pIndex && i < pText.Length; i++) if (pText[i] == '\n') line++;
            return line;
        }

        #endregion
    }
}
#endif