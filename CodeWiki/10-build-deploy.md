# 10 构建与部署

> 模组以 **NeoModLoader 源码模组**形式分发：发布包里是 `Code/*.cs` 源码 + 资源 + 清单，由 NML 在启动时编译加载；`GeneCultivation.csproj` 用于本地 IDE 编译校验。

## 1. 环境要求

| 项 | 要求 |
| --- | --- |
| 游戏 | WorldBox，目标 build **725**（见 `mod.json.targetGameBuild`） |
| 加载器 | NeoModLoader（NML） |
| 运行时 | .NET Framework 4.8（`net48`） |
| 语言 | C# 11（`LangVersion=11`） |
| 构建工具 | .NET SDK（`dotnet build`）或 Visual Studio / Rider |
| 目标平台 | Windows（游戏本体），开发脚本为 PowerShell |

## 2. 依赖 DLL（`refs/`）

仓库**不包含** `refs/` 目录，需要从游戏安装目录与 NML 复制以下程序集：

| DLL | 用途 |
| --- | --- |
| `Assembly-CSharp-Publicized.dll` | 游戏主体（publicized 版本，可访问 internal） |
| `NeoModLoader.dll` | 模组加载器 API |
| `0Harmony.dll` | Harmony 补丁 |
| `UnityEngine.dll` | Unity 核心 |
| `UnityEngine.CoreModule.dll` | Unity 核心模块 |
| `UnityEngine.IMGUIModule.dll` | IMGUI |
| `UnityEngine.InputLegacyModule.dll` | 旧输入系统 |
| `UnityEngine.UIModule.dll` / `UnityEngine.UI.dll` | uGUI |
| `UnityEngine.TextRenderingModule.dll` | 字体/文本 |
| `UnityEngine.JSONSerializeModule.dll` | JSON |
| `Newtonsoft.Json.dll` | 序列化（圣所/神名） |

> `Assembly-CSharp-Publicized.dll` 必须用 Publicizer 处理过，否则大量 internal 字段（`Actor.data`、`BaseSimObject.a` 等）无法直接访问，只能全靠反射。

## 3. 编译

### 3.1 命令行

```bash
dotnet build GeneCultivation.csproj -c Debug -p:UseSharedCompilation=false
```

产物：`bin/Debug/net48/GeneCultivation.dll`（仅用于校验，不参与发布）。

### 3.2 工程配置要点

[GeneCultivation.csproj](../GeneCultivation.csproj)：

- `OutputType=Library`，`RootNamespace=Code`，`AssemblyName=GeneCultivation`；
- `ImplicitUsings=disable`、`Nullable=disable`（与原版代码风格一致）；
- 排除 `_decompile/`、`_backup_before_rollback/`、`基因修炼体系/` 等研究产物，避免误编译；
- `Content` 包含 `mod.json`、`default_config.json`、`icon.png`、`Locales/en.json`、`Locales/zh.json`。

## 4. 部署到游戏

### 4.1 目录结构

```text
<WorldBox>/worldbox_Data/StreamingAssets/mods/GeneCultivation/
├── mod.json
├── ModClass.cs
├── default_config.json
├── icon.png
├── Code/                 # 全部 .cs 源码（NML 运行时编译）
├── GameResources/        # 904 个 PNG + 26 份 sprites.json
├── Locales/              # 9 个语言 JSON
└── README.md / LICENSE
```

### 4.2 方式 A：开发脚本（Windows）

```powershell
powershell -ExecutionPolicy Bypass -File tools/gc.ps1
# 菜单：build / sync / pack / status / logs / push / launch / all
powershell -ExecutionPolicy Bypass -File tools/gc.ps1 -Action all
```

| Action | 作用 |
| --- | --- |
| `build` | 编译工程 |
| `sync` | 同步到游戏 mods 目录 |
| `pack` | 打包发布 zip |
| `status` | 查看版本/产物/日志状态 |
| `logs` | 打开/查看日志 |
| `push` | 提交并推送 |
| `launch` | 启动游戏 |
| `all` | build → sync → pack |

### 4.3 方式 B：手动

1. 构建或直接复制源码目录；
2. 将整个 `GeneCultivation/` 放入 `mods/`；
3. 启动游戏，在 NML 模组列表启用；
4. 进入世界，按 `F3` 检查运行时状态。

> NML 首次加载会编译 380 个 `.cs`，启动时间会明显变长；编译失败会写入 `error_log.txt`。

## 5. 发布流程

### 5.1 `release.sh`

文件：[release.sh](../release.sh)

```bash
./release.sh patch              # 0.47.89 → 0.47.90
./release.sh minor changelog.md # 次版本 + 自定义更新日志
./release.sh 0.48.0             # 指定版本
```

流程：

1. 校验/切换 `origin` 为 SSH；
2. 按语义化版本递增（patch/minor/major 或显式 `x.y.z`）；
3. 更新 `README.md` 的「当前版本」并插入 `### vX.Y.Z` 更新日志；
4. 更新 `mod.json` 的 `version`；
5. 可选编译校验（`SKIP_BUILD=0` 时执行）；
6. `git add -A && git commit -m "vX.Y.Z"`；
7. 推送 `main`，失败自动 rebase 重试 3 次；
8. 打包 `dist/GeneCultivation_vX.Y.Z.zip`：**转调 `tools/pack.ps1`**（唯一打包实现，见 5.2）。
   以前这里自带一套 python 打包逻辑，与开发菜单的 `pack.ps1` 结构不一致（包内少了 `GeneCultivation/` 外壳、
   多了 `README.md`），现统一到同一份实现，两条路径产出的包完全一致。

> 脚本内**不含 token**，凭据走 `~/.ssh`（`Host github.com`）。

### 5.2 打包与同步脚本

- `tools/pack.ps1`：**唯一打包实现**，`gc.ps1` 的 `[3]` 与 `release.sh` 第 8 步都调用它。
  - 包结构：一层 `GeneCultivation/` 外壳 + `Code/`、`GameResources/`、`Locales/`（只收 `*.json`）
    + 根文件（`mod.json`、`ModClass.cs`、`default_config.json`、`icon.png`、`LICENSE`、`README.md`）；
  - 白名单式清理：`*.py / *.csv / *.txt / *.log / *.ps1`、`__pycache__`、`bin`、`obj` 一律不入包，
    `Locales/README.md` 等内嵌 `.md` 也会被剔除；`sprites.json`（帧书元数据）属运行期必需，保留；
  - 产出前自检：缺 `mod.json` / `ModClass.cs` / `.cs` / 9 个语言 json / `sprites.json` 直接失败，不产出坏包；
  - `-OutDir` 指定输出目录，默认 `E:\...\世界盒子mod\基因修炼压缩包`；结尾打印版本/体积/条目数/退出码。
- `tools/sync_game.ps1`：把开发目录 `/MIR` 镜像到各游戏 mod 目录
  （排除 `.git` / `bin` / `obj` / `tools` / `dist`）；robocopy 退出码 ≥ 8 视为失败并 `exit 1`
  ——以前无论成败都打印 `[sync] ok`，改完没生效也看不出来。
- `tools/menu.ps1`：桌面快捷方式入口（纳入版本控制）；`tools/setup-dev.ps1`：换机/重新 clone 后
  一键重建 `.git/hooks` 钩子与桌面快捷方式。
- `tools/gc.ps1`：上述能力的统一入口。

## 6. 配置项

文件：[default_config.json](../default_config.json)

- 51 项，NML 设置界面按 `ConfigGeneCultivation` 分组展示；
- 每项 `Callback` 指向 `GeneCultivationConfig:XXXCallBack`，回写 `DSConfigManager` 静态字段；
- 详细字段表见 [02-runtime-core.md](./02-runtime-core.md#1-配置系统dsconfigmanager--default_configjson)。

常见调参：

| 目标 | 配置 |
| --- | --- |
| 加快/减慢整体修炼 | `CultivationRateMultiplier` |
| 提高/降低突破难度 | `DifficultyScale` |
| 关闭觉醒 | `EnableAutoAwakening` + `MortalAwakenChance=0` |
| 关闭灾难 | `EnableDisasterSystem` / `EnableVoidRifts` |
| 关闭高级战斗压制 | `EnableRealmSuppression` |
| 性能优先 | `EnableFxTiering=true`、`EnableRichFx=false`、`EnablePerfProbe=false` |
| 调试性能 | `EnablePerfProbe=true` → `perf_log.txt` |

## 7. 本地化

- 目录：`Locales/`（9 个语言文件，各 3267 key）；
- 命名：`cz.json`（简中）、`ch.json`（繁中）、`en.json` 等；
- 新增 key 必须同步所有语言；`UILocalization.Get` 缺失时原样返回 key，便于排查；
- Trait 名称/描述、基因、超能、技能、UI 文案都走本地化。

## 8. 调试与诊断

| 工具 | 位置/方式 | 用途 |
| --- | --- | --- |
| `F3` 调试面板 | 游戏内 | 年度管线、队列、性能、境界分布 |
| `Shift+L` | 游戏内 | 登神录（查看系统状态/排行） |
| `F8` | 游戏内 | 基因编辑器接管预览 |
| `error_log.txt` | `persistentDataPath/GeneCultivation/error_log.txt` | 全局异常（`Application.logMessageReceived` 捕获 Error/Exception） |
| `boot_trace.txt` | `.../LocalLow/mkarpenko/WorldBox/GeneCultivation/boot_trace.txt` | 启动/卡死痕迹，64KB 自动截断 |
| `DIAG` 文件 | 在 `GeneCultivation/` 下新建空文件 | 开启 boot trace 落盘 |
| `SAFE_MODE` 文件 | 在 `GeneCultivation/` 下新建空文件 | **跳过所有 Harmony 挂载**，用于二分定位冲突 |
| `perf_log.txt` | 开启 `EnablePerfProbe` 后 | 慢单位/慢步骤归因 |
| `true_gods_global.json` | `GeneCultivation/data/` | 圣所数据（损坏会备份 `.corrupt-*`） |

### 8.1 闪退定位顺序

1. 建 `SAFE_MODE` → 若能进游戏，说明是补丁冲突；
2. 逐个关闭系统开关（灾难/宗门/战斗压制/特效）复现；
3. 看 `error_log.txt` 与 `boot_trace.txt` 最后一步；
4. 用 `F3` 看年度管线是否卡在某一步；
5. 若是读档闪退，检查损坏单位/亚种（`TrueGodManager.RepairBrokenWorldObjects` 日志）。

## 9. 性能调优清单

| 现象 | 处理 |
| --- | --- |
| 每年卡一下 | 检查 `AnnualTickManager` 步骤预算；高倍速补做年数是否过多 |
| 战场卡顿 | 降低 `EnableRichFx`；确认 `EnableFxTiering=true`；检查 AI 参与人数 |
| 人口多时变慢 | 单位结算积压（`PendingUnitCount`）；降低觉醒比例/上限 |
| 内存增长 | 检查静态字典/特效对象池；`StaticDictionaryCleaner` 是否执行 |
| 读档后重复结算 | 检查年份去重与 `ResetYearTracker` |
| UI 卡 | 检查是否在 `OnGUI` new GUIStyle；列表是否虚拟化 |

## 10. 版本兼容

- `mod.json.targetGameBuild=725`：原版内部方法签名变化会导致补丁失效，升级游戏后必须重新验证 `getHit`、`UnitWindow`、`GeneEditor`、`Religion` 等补丁点；
- `SaveSchema.Current`：存档结构升级必须走迁移；
- 第三方模组：只做**可选兼容**，禁止硬依赖；`Dependencies` 为空。

## 11. 发布检查单

- [ ] `tools/check-fast.ps1` 通过（模块边界 + 文档链接 + 单文件行数）；
- [ ] `dotnet test tests/GeneCultivation.Tests.csproj -c Release` 通过；
- [ ] 图鉴数据完整：396 条 `AbilityCodexEntry` 全部可达；觉醒/进化只写 `ds_codex_ability`（不兼容旧 `ds_prototype`）；
- [ ] `dotnet build` 零错误；
- [ ] `mod.json` 版本与 README 一致；
- [ ] 新增的本地化 key 已补齐 9 种语言；
- [ ] 存档可读：新档 `ds_codex_ability` 正常；旧档 `ds_prototype` 明确不兼容（版本说明已注明）
- [ ] 新档 → 读档 → 再读档，数据不翻倍；
- [ ] `F3` 无红色异常；`error_log.txt` 无新增堆栈；
- [ ] 高倍速（100×）跑 5 分钟不崩；
- [ ] `dist/*.zip` 包含 `Code`/`GameResources`/`Locales`/清单文件。
