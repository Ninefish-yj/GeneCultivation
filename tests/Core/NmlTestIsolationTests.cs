#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.IO;
using Xunit;

namespace GeneCultivation.Tests.Core
{
    public class NmlTestIsolationTests
    {
        [Fact]
        public void EveryTestSourceIsExcludedWhenNmlCompilesWithoutUnitTests()
        {
            var tests = new DirectoryInfo(AppContext.BaseDirectory);
            while (tests != null && !File.Exists(Path.Combine(tests.FullName, "GeneCultivation.Tests.csproj")))
                tests = tests.Parent;
            Assert.NotNull(tests);

            var exposed = new List<string>();
            foreach (var path in Directory.EnumerateFiles(tests.FullName, "*.cs", SearchOption.AllDirectories))
            {
                string relative = Path.GetRelativePath(tests.FullName, path).Replace('\\', '/');
                if (relative.StartsWith("bin/") || relative.StartsWith("obj/")) continue;
                string source = File.ReadAllText(path).Trim().Replace("\r\n", "\n");
                if (!source.StartsWith("#if UNIT_TESTS\n", StringComparison.Ordinal) ||
                    !source.EndsWith("\n#endif", StringComparison.Ordinal))
                    exposed.Add(relative);
            }
            Assert.Empty(exposed);
        }
    }
}
#endif
