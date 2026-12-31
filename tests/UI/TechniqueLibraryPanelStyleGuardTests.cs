#if UNIT_TESTS
using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Xunit;

namespace GeneCultivation.Tests.UI
{
    /// <summary>
    /// 技巧库样式池化守卫（纯源码扫描，不依赖 Unity / GUIStyle 实例）。
    /// 约束：
    ///   1. <c>TechniqueLibraryPanel.cs</c> 不再 <c>new GUIStyle</c>；7 个样式 helper 全部走
    ///      <see cref="DSGUIStylePool.LabelColored"/>（样式外观字段由池入口按旧定义逐项对齐）。
    ///   2. 面板代码不得回改池共享实例的 <c>normal.textColor</c> / alignment（共享实例被改会污染同字号其它标签）。
    ///   3. 池入口颜色进缓存键，复用 label 池（随字号倍率变化整池清空重建）。
    /// </summary>
    public class TechniqueLibraryPanelStyleGuardTests
    {
        private static readonly string[] HelperNames =
        {
            "CloseStyle", "SlotBtnStyle", "TitleStyle", "SubStyle", "SubRightStyle", "IndexStyle", "NameStyle", "QueryStyle"
        };

        [Fact]
        public void Panel_NoNewGuiStyle_AllHelpersRouteThroughLabelColored()
        {
            string panel = ReadSource("TechniqueLibraryPanel.cs");

            Assert.DoesNotContain("new GUIStyle(", panel);
            // 池共享实例不在面板侧回改前景色/对齐（颜色由 LabelColored 入参带进键与实例）。
            Assert.DoesNotContain(".normal.textColor =", panel);

            foreach (string name in HelperNames)
            {
                string body = MethodBody(panel, name);
                Assert.Contains("DSGUIStylePool.LabelColored(", body);
            }
            Assert.Equal(HelperNames.Length, Regex.Matches(panel, "DSGUIStylePool.LabelColored\\(").Count);
        }

        [Fact]
        public void Pool_LabelColored_CachesByColor_ReusesLabelPool()
        {
            string skin = ReadSource("DSGUISkinHelper.cs");
            string body = MethodBody(skin, "LabelColored");

            // 颜色进键；样式进 label 池（EnsureScale 清空 label 池时一并失效）。
            Assert.Contains("ColorKey(color)", body);
            Assert.Contains("_labelPool[key]", body);
            // 只设 normal.textColor，与旧 helper 写法保持一致（不动 hover/active）。
            Assert.Contains("style.normal.textColor = color;", body);
        }

        #region 基础设施

        private static string ReadSource(string fileName)
        {
            string path = Path.Combine(RepoRoot(), "Code", "UI", fileName);
            return File.ReadAllText(path, Encoding.UTF8);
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

        /// <summary>按方法名抠出花括号配对的方法体（含签名行除外，只取花括号内内容）。</summary>
        private static string MethodBody(string text, string methodName)
        {
            Match sig = Regex.Match(text,
                @"(?:static|private|public|internal|sealed|override|async|\s)+" + Regex.Escape(methodName) + @"\s*\([^)]*\)\s*\{",
                RegexOptions.Compiled);
            if (!sig.Success) throw new Exception("未找到方法 " + methodName);
            int open = text.IndexOf('{', sig.Index);
            int depth = 0;
            for (int i = open; i < text.Length; i++)
            {
                if (text[i] == '{') depth++;
                else if (text[i] == '}')
                {
                    depth--;
                    if (depth == 0) return text.Substring(open + 1, i - open - 1);
                }
            }
            throw new Exception("方法体花括号未配对: " + methodName);
        }

        #endregion
    }
}
#endif
