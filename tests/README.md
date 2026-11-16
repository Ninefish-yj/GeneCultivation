# 测试目录约定（源码模组）

1. 所有测试文件必须整体包在 `#if UNIT_TESTS` / `#endif` 中：
   - NML 在游戏内编译源码模组时不会定义 `UNIT_TESTS`，测试代码会被预处理剔除；
   - 只有测试工程（`DefineConstants` 含 `UNIT_TESTS`）才会编译这些文件。
2. `GeneCultivation.csproj` 已排除 `tests/**/*.cs`，避免 IDE/本地构建把测试并入模组。
3. 测试只针对纯逻辑（`Domain`）：基因编解码、战力公式、境界表、布局算法等；
   不引用 `UnityEngine`、`Actor`、`World`，需要时通过接口或桩替代。
4. 发布包 `release.sh` 只打包白名单目录，`tests/` 不会进入 zip。
5. 推荐命名：`tests/<Module>/<Class>Tests.cs`，例如 `tests/Genome/GenomeCodecTests.cs`。

测试工程放在 `tests/GeneCultivation.Tests.csproj`（net8.0），只链接纯逻辑源文件，不引用 Unity/WorldBox；运行：

```powershell
dotnet test tests/GeneCultivation.Tests.csproj -c Release
```
