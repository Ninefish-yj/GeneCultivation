# 基因修炼（Gene Cultivation）Code Wiki

> 面向开发者与维护者的项目结构化文档。基于仓库源码静态分析整理，对应版本 **v1.0.10**。

## 1. 项目是什么

**基因修炼** 是《WorldBox（世界盒子）》的一款大型玩法扩展模组（NeoModLoader 模组），用 C# 编写，通过 Harmony 运行时补丁接入原版游戏。它在不替换原版核心逻辑的前提下，为世界中的单位叠加了一整套**血脉/基因/超能/境界**体系：

- 凡人按概率觉醒，获得终身锁定的「超能」（12 大系、396 条图鉴）；
- 通过年度修炼积累超能能量、能力掌控度与深度觉醒经验；
- 收集并表达「基因」（34 种基础基因 × Ⅰ~Ⅳ 阶，共 138 个分级条目），驱动属性与战斗；
- 沿 13 阶境界突破，最终登神、立教、开辟维度空间、跨存档进入「圣所」；
- 战斗层用图鉴效果 + 程序化特效呈现招式、压制、领域与演出。

| 项目属性 | 值 |
| --- | --- |
| 模组名 / GUID | 基因修炼（Gene Cultivation） / `GeneCultivation` |
| 当前版本 | `1.0.10`（[mod.json](../mod.json)） |
| 目标游戏版本 | WorldBox build `725` |
| 语言 / 框架 | C# 11 / .NET Framework 4.8（`net48`） |
| 宿主 | NeoModLoader（NML）+ Harmony（0Harmony） |
| UI 技术 | UnityEngine IMGUI（`OnGUI`）+ 原版 uGUI 页面嵌入 |
| 源码规模 | 225 个 `.cs` 文件，约 69,400 行 |
| 资源 | 214 个 PNG（Trait/技能/基因图标），全部随包分发 |
| 本地化 | 9 种语言 × 3273 个 key（`Locales/*.json`） |
| 依赖 | 无强制第三方模组依赖（`Dependencies: []`） |

## 2. 功能速览

| 系统 | 概要 | 详情 |
| --- | --- | --- |
| 13 阶境界 | 超能者 → 共振者 → … → 使徒/登神/真神/超神；每阶独立倍率、机制、技能、名额 | [04-realm-cultivation.md](./04-realm-cultivation.md) |
| 基因系统 | 本质/机制双染色体、138 分级基因、表达层级、突变、填点进度、基因编辑器 | [05-genome.md](./05-genome.md) |
| 超能系统 | 396 条图鉴超能、12 大系、1~9 阶（F~SSS）、真实代价、定相/进化、召唤 | [06-prototype.md](./06-prototype.md) |
| 战斗系统 | 战力公式、境界压制、状态标签、战斗 AI、招式、全程序化特效 | [07-combat.md](./07-combat.md) |
| 年度结算 | 以「世界年」驱动的分帧管线，含性能预算与队列削峰 | [02-runtime-core.md](./02-runtime-core.md) |
| 维度 / 宗门 / 灾难 | 维度空间居民与修炼加成、超能组织、天地屏障与虚空裂隙 | [09-world-systems.md](./09-world-systems.md) |
| UI | 单位窗基因页签、超能图鉴、协定法典、维度窗、调试面板 | [08-ui.md](./08-ui.md) |
| 跨存档 | 真神圣所、神名全局唯一、先驱者记录 | [03-data-persistence.md](./03-data-persistence.md) |

## 3. 文档导航

| # | 文档 | 内容 |
| --- | --- | --- |
| 01 | [整体架构](./01-architecture.md) | 分层架构、启动生命周期、运行时主循环、模块依赖、设计约束 |
| 02 | [Core 运行时](./02-runtime-core.md) | 配置、年度 Tick、队列、性能治理、安全封装、状态/事件/历史/通知 |
| 03 | [数据与持久化](./03-data-persistence.md) | `custom_data` 容器、存档键、Schema 迁移、读档重置、跨存档数据 |
| 04 | [境界与修炼](./04-realm-cultivation.md) | 13 阶定义、觉醒、年度修炼、突破判定与副作用链、纪元/称号/种族 |
| 05 | [基因系统](./05-genome.md) | 数据模型、编码格式、效果聚合、突变、编辑器宿主与桥接 |
| 06 | [超能系统](./06-prototype.md) | 图鉴数据、单位身份、觉醒定相、进化、召唤、代价结算 |
| 07 | [战斗系统](./07-combat.md) | 数值与压制、`getHit` 补丁、AI、招式、特效演出、地形破坏 |
| 08 | [UI 系统](./08-ui.md) | 窗口清单、热键、单位窗挂载、主题/本地化、输入拦截 |
| 09 | [世界系统](./09-world-systems.md) | 维度空间、宗门、灾难、事件钩子、兼容层、宗教/信仰 |
| 10 | [构建与部署](./10-build-deploy.md) | 依赖 DLL、编译、配置项、打包、发布、调试与性能调优 |
| 11 | [API 速查](./11-api-reference.md) | 按模块整理的关键类 / 方法 / 文件位置 |
| 12 | [扩展指南](./12-extension-guide.md) | 新增境界/基因/超能/招式/状态的步骤与常见坑 |

> 本套文档是静态分析产物，**不会随代码自动同步**。改完代码请按 [扩展指南 §17 文档同步对照表](./12-extension-guide.md#17-文档同步对照表) 定位需要更新的篇章，或直接要求"同步 CodeWiki"。
>
> 本 Wiki 只讲**代码怎么运作**。超能机制、技能体系、特效规划等**设计侧文档**在 [AbilitySystemDesign](../AbilitySystemDesign/README.md)；全仓库文档的职责边界见 [文档地图](../docs/文档地图.md)。

## 4. 目录结构总览

```text
/workspace
├── ModClass.cs                  # NeoModLoader 入口（OnModLoad / OnWorldLoaded）
├── GeneCultivation.csproj       # net48 类库工程
├── mod.json                     # 模组元数据（版本/GUID/目标构建）
├── default_config.json          # NML 设置界面配置（51 项）
├── Code/
│   ├── Core/                    # 运行时骨架：年度 Tick、配置、性能、状态、事件
│   │   └── Persistence/         # SaveKeys / SaveSchema
│   ├── Data/                    # 原版 ActorData 访问层（custom_data 读写）
│   ├── Realm/                   # 境界、突破、技能、纪元、真神、种族
│   │   ├── Genome/              # 基因数据模型/编码/效果/编辑会话
│   │   └── AbilityCodex/        # 396 条图鉴超能：数据/身份/定相/进化/代价/效果/演出
│   ├── Traits/                  # 原版 ActorTrait 注册（境界/状态/组织）
│   ├── Combat/                  # 战斗数值、补丁、AI、招式、特效
│   │   ├── AI/                  # 战斗决策、威胁、走位、读招反击
│   │   ├── Moves/               # 招式定义、注册表、导演
│   │   └── Fx/                  # 程序化特效、演出、性能分级
│   ├── UI/                      # IMGUI 窗口 + 原版单位窗集成
│   ├── Dimension/               # 维度空间（居民/能量/存档目录）
│   ├── Sect/                    # 超能组织（宗门）
│   ├── Disaster/                # 天地屏障 / 虚空裂隙
│   ├── Patches/                 # 宗教/特质同步等兼容补丁
│   ├── Compat/                  # 虫族/Worldfall/AssetLibrary 兼容
│   ├── Integration/             # Worldfall 桥接与技能注册
│   └── Events/                  # 死亡钩子、年度事件、失控指数
├── GameResources/               # Trait/技能/基因图标（212 PNG）
├── Locales/                     # 9 语言 JSON（各 3267 key）
├── tools/                       # gc.ps1 / menu.ps1 / pack.ps1 / sync_game.ps1 / setup-dev.ps1
├── release.sh                   # 版本递增 → 构建校验 → 提交推送 → 打包
└── .devcontainer/               # 开发容器配置
```

## 5. 五分钟上手

> 前置：已安装 WorldBox（build 725）与 NeoModLoader，并准备原版程序集 DLL。

```bash
# 1) 把原版 DLL 放到 refs/（仓库中不包含 refs/ 目录）
#    Assembly-CSharp-Publicized.dll, NeoModLoader.dll, UnityEngine*.dll,
#    0Harmony.dll, Newtonsoft.Json.dll

# 2) 编译
dotnet build GeneCultivation.csproj -c Debug -p:UseSharedCompilation=false

# 3) 部署：将产物目录整体复制到 NeoModLoader 的模组目录
#    <游戏目录>/worldbox_Data/StreamingAssets/mods/GeneCultivation/
#    需包含 编译产物 + GameResources + Locales + mod.json + default_config.json

# 4) 启动游戏，在 NML 模组列表启用后进入世界
```

更完整的构建、打包与调试说明见 [10-build-deploy.md](./10-build-deploy.md)。

## 6. 核心术语

| 术语 | 含义 |
| --- | --- |
| 超能（AbilityCodex） | 觉醒后终身锁定的能力，如「火焰操控」；一条图鉴条目即完整机制与代价 |
| 图鉴条目（sprite_NNN） | 超能的唯一身份，存放于 `ds_codex_ability`；每条含效果/形态/图元/代价 |
| 境界（Realm / Tier） | 1~13 阶成长阶段，决定倍率、名额、机制与技能 |
| 基因能量（Gene Energy） | `√超能能量 × 境界系数 × (1+基因加成) × 纪元乘数`，属性的统一来源 |
| 掌控度（Mastery） | 0~100，突破硬条件；每阶突破后重置 |
| 失控指数（Turbulence） | 0~100+，杀戮/灾难推高，过高无法突破并触发惩罚 |
| 深度觉醒经验（EnlightenmentExp） | 高阶突破门槛，年度积累 |
| 本质 / 机制染色体 | 基因组的两个逻辑分组：本质偏属性/元素，机制偏战斗行为 |
| 圣所（Sanctuary） | 真神跨存档保存池（`true_gods_global.json`），可回归世界 |
| 年度 Tick | 以世界年（60 游戏秒）为周期的结算管线，分帧执行 |
| custom_data | 原版 `ActorData` 上的通用字典容器，模组所有单位数据都存于此 |

## 7. 阅读建议

- **想快速改数值**：先看 [02-runtime-core.md](./02-runtime-core.md) 的配置表，再看 [04-realm-cultivation.md](./04-realm-cultivation.md) 的突破阈值与 [07-combat.md](./07-combat.md) 的公式。
- **想加内容**：直接看 [12-extension-guide.md](./12-extension-guide.md)，按「数据表 → 注册 → UI → 存档兼容」的顺序操作。
- **想排查卡顿/闪退**：看 [02-runtime-core.md](./02-runtime-core.md) 的性能治理与 [10-build-deploy.md](./10-build-deploy.md) 的调试工具。
- **想理解存档**：看 [03-data-persistence.md](./03-data-persistence.md) 的键表与迁移机制。
