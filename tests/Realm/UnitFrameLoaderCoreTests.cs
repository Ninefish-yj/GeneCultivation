#if UNIT_TESTS
using System.Collections.Generic;
using Code.Realm.Prototype.UnitFrames;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 原创单位帧加载器·纯逻辑核心回归（不依赖 Unity / Actor）：
    /// 帧名解析分组与数值排序、清单校验、PNG IHDR 头判定、容错、路径穿越防护。
    /// Unity 侧的 Texture2D 解码、Sprite.Create 与反射注入不在本文件覆盖，列入实机验收清单。
    /// </summary>
    public class UnitFrameLoaderCoreTests
    {
        // 标准 1×1 透明 PNG（70 字节，IHDR 宽高均为 1）。
        private const string Png1x1Base64 =
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg==";

        private static byte[] Png1x1() => System.Convert.FromBase64String(Png1x1Base64);

        // ---------------------------------------------------------- 帧名解析 --

        [Theory]
        [InlineData("idle_0", UnitFrameAnim.Idle, 0)]
        [InlineData("walk_2", UnitFrameAnim.Walk, 2)]
        [InlineData("swim_5", UnitFrameAnim.Swim, 5)]
        [InlineData("idle_10", UnitFrameAnim.Idle, 10)]
        public void Parse_KnownFrameNames_Succeeds(string pName, UnitFrameAnim pAnim, int pSeq)
        {
            Assert.True(UnitFrameNameParser.TryParse(pName, out var anim, out int seq));
            Assert.Equal(pAnim, anim);
            Assert.Equal(pSeq, seq);
        }

        [Theory]
        [InlineData("attack_0")]   // 未知动画前缀
        [InlineData("walking_0")]  // 行走前缀是 walk_，不是 walking_
        [InlineData("idle_")]      // 缺序号
        [InlineData("idle_x")]     // 序号非整数
        [InlineData("idle_-1")]     // 负序号
        [InlineData("idle")]       // 缺下划线
        [InlineData("")]
        [InlineData(null)]
        public void Parse_InvalidFrameNames_Fail(string pName)
        {
            Assert.False(UnitFrameNameParser.TryParse(pName, out _, out _));
        }

        [Fact]
        public void ParseFile_ExtractsFrameNameFromPrefixedFileName()
        {
            Assert.True(UnitFrameNameParser.TryParseFile("myunit_walk_3.png", out var name, out var anim, out int seq));
            Assert.Equal("walk_3", name);
            Assert.Equal(UnitFrameAnim.Walk, anim);
            Assert.Equal(3, seq);
        }

        [Theory]
        [InlineData("weird.png")]
        [InlineData("idle.png")]
        [InlineData("")]
        public void ParseFile_InvalidNames_Fail(string pFile)
        {
            Assert.False(UnitFrameNameParser.TryParseFile(pFile, out _, out _, out _));
        }

        [Fact]
        public void CompareSeq_NumericOrder_NotLexicographic()
        {
            var a = new UnitFrameEntry { Name = "walk_2", Seq = 2 };
            var b = new UnitFrameEntry { Name = "walk_10", Seq = 10 };
            Assert.True(UnitFrameNameParser.CompareSeq(a, b) < 0);
            Assert.True(UnitFrameNameParser.CompareSeq(b, a) > 0);
            Assert.Equal(0, UnitFrameNameParser.CompareSeq(a, a));
        }

        // ---------------------------------------------------------- PNG 头判定 --

        [Fact]
        public void PngHeader_ValidOnePixel_ParsesSize()
        {
            var info = PngHeaderInspector.Inspect(Png1x1());
            Assert.True(info.Valid);
            Assert.Equal(1, info.Width);
            Assert.Equal(1, info.Height);
        }

        [Theory]
        [InlineData(new byte[0])]
        [InlineData(new byte[] { 137, 80 })] // 过短
        public void PngHeader_NullOrShort_Fail(byte[] pBytes)
        {
            Assert.False(PngHeaderInspector.Inspect(pBytes).Valid);
        }

        [Fact]
        public void PngHeader_WrongSignature_Fail()
        {
            var bytes = Png1x1();
            bytes[0] = 0;
            Assert.False(PngHeaderInspector.Inspect(bytes).Valid);
        }

        [Fact]
        public void PngHeader_TruncatedAfterSignature_Fail()
        {
            var bytes = new byte[16];
            System.Array.Copy(Png1x1(), bytes, 16);
            Assert.False(PngHeaderInspector.Inspect(bytes).Valid);
        }

        [Fact]
        public void PngHeader_NegativeDimension_Fail()
        {
            var bytes = Png1x1();
            bytes[16] = 0xFF; bytes[17] = 0xFF; bytes[18] = 0xFF; bytes[19] = 0xFF;
            Assert.False(PngHeaderInspector.Inspect(bytes).Valid);
        }

        // ---------------------------------------------------------- 清单校验 --

        private static UnitFrameManifest BuildManifest()
        {
            var m = new UnitFrameManifest();
            m.Ppu = 1f;
            AddFrame(m, "idle_0", "myunit_idle_0.png");
            AddFrame(m, "idle_1", "myunit_idle_1.png");
            AddFrame(m, "walk_0", "myunit_walk_0.png");
            AddFrame(m, "walk_1", "myunit_walk_1.png");
            AddFrame(m, "swim_0", "myunit_swim_0.png");
            return m;
        }

        private static void AddFrame(UnitFrameManifest m, string pName, string pFile)
        {
            m.Frames.Add(new UnitFrameEntry { File = pFile, Name = pName });
        }

        [Fact]
        public void Validate_ValidManifest_Ok_AndOrdersGroups()
        {
            var m = BuildManifest();
            var existing = new HashSet<string> { "myunit_idle_0.png", "myunit_idle_1.png", "myunit_walk_0.png", "myunit_walk_1.png", "myunit_swim_0.png" };

            var report = UnitFrameManifestValidator.Validate(m, existing);
            Assert.True(report.Ok, string.Join("; ", report.Errors));

            Assert.Equal(new[] { "idle_0", "idle_1" }, UnitFrameManifestValidator.FrameNames(m, UnitFrameAnim.Idle));
            Assert.Equal(new[] { "walk_0", "walk_1" }, UnitFrameManifestValidator.FrameNames(m, UnitFrameAnim.Walk));
            Assert.Equal(new[] { "swim_0" }, UnitFrameManifestValidator.FrameNames(m, UnitFrameAnim.Swim));
        }

        [Fact]
        public void Validate_BadFrameName_Error()
        {
            var m = BuildManifest();
            m.Frames.Add(new UnitFrameEntry { File = "x.png", Name = "attack_1" });
            var report = UnitFrameManifestValidator.Validate(m, null);
            Assert.False(report.Ok);
        }

        [Fact]
        public void Validate_DuplicateName_Error()
        {
            var m = new UnitFrameManifest();
            AddFrame(m, "idle_0", "a.png");
            AddFrame(m, "idle_0", "b.png");
            var report = UnitFrameManifestValidator.Validate(m, null);
            Assert.False(report.Ok);
        }

        [Fact]
        public void Validate_MissingReferencedFile_Error()
        {
            var m = BuildManifest();
            var existing = new HashSet<string> { "myunit_idle_0.png" }; // 只给一个，其余缺失
            var report = UnitFrameManifestValidator.Validate(m, existing);
            Assert.False(report.Ok);
        }

        [Fact]
        public void Validate_BadPpuOrPivot_Error()
        {
            var m = BuildManifest();
            m.Ppu = 0f;
            m.PivotY = 1.5f;
            var report = UnitFrameManifestValidator.Validate(m, null);
            Assert.False(report.Ok);
        }

        [Fact]
        public void Validate_EmptyFrames_Error()
        {
            var report = UnitFrameManifestValidator.Validate(new UnitFrameManifest(), null);
            Assert.False(report.Ok);
        }

        [Fact]
        public void Validate_RepeatedCall_IsDeterministic()
        {
            var m = BuildManifest();
            UnitFrameManifestValidator.Validate(m, null);
            var names1 = UnitFrameManifestValidator.FrameNames(m, UnitFrameAnim.Walk);
            UnitFrameManifestValidator.Validate(m, null);
            var names2 = UnitFrameManifestValidator.FrameNames(m, UnitFrameAnim.Walk);
            Assert.Equal(names1, names2);
        }

        // ---------------------------------------------------------- 路径安全 --

        [Theory]
        [InlineData("myunit")]
        [InlineData("fire_beast-01")]
        [InlineData("ABC")]
        public void PathGuard_SafeUnitId_Allowed(string pId)
        {
            Assert.True(UnitFramePathGuard.IsSafeUnitId(pId));
        }

        [Theory]
        [InlineData("../etc")]
        [InlineData("a/b")]
        [InlineData("a\\b")]
        [InlineData("c:")]
        [InlineData("/absolute")]
        [InlineData("")]
        [InlineData(null)]
        public void PathGuard_TraversalOrRooted_Rejected(string pId)
        {
            Assert.False(UnitFramePathGuard.IsSafeUnitId(pId));
        }

        [Fact]
        public void PathGuard_RelativeFile_RejectsDirectorySegment()
        {
            Assert.True(UnitFramePathGuard.IsSafeRelativeFile("idle_0.png"));
            Assert.False(UnitFramePathGuard.IsSafeRelativeFile("../secret.png"));
            Assert.False(UnitFramePathGuard.IsSafeRelativeFile("sub/idle_0.png"));
        }

        [Fact]
        public void PathGuard_CombineSafe_StaysInsideRoot()
        {
            string root = "/mods/MyMod/GameResources/units";
            Assert.NotEmpty(UnitFramePathGuard.CombineSafe(root, "myunit"));
            Assert.Null(UnitFramePathGuard.CombineSafe(root, "../../etc"));
        }
    }
}
#endif
