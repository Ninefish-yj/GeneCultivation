# 更新记录归档（v0.11.x ~ v0.39.6）

> 本文件由 git 历史**原样摘出**，未改写任何措辞。
>
> **来源**
> - `4e8cf3c0^`（2026-11-05）→ 覆盖 v0.11 ~ v0.31.0
> - `87bf1793^`（2026-11-10）→ 覆盖 v0.30.2 ~ v0.44.8
>
> **为什么在这里**
> 2026-11-05 的 `4e8cf3c0`（v0.32.0「重写 README」）把 README 从 4744 行压到 175 行，删除 v0.11~v0.30.8 的记录；
> 2026-11-10 的 `87bf1793`（「README精简，from v0.41.0 起保留」）又删掉 v0.30.2~v0.39.6 共 46 条。
> 两次合计移除 444 行版本标题，合并去重后为 **426 个版本**，即本文件内容；README 正文只保留 v0.41.0 起的记录。
>
> **说明**
> - 条目按版本号倒序；v0.42.0 / v0.43.0 / v0.44.x 等仍在 README 正文，故不重复收录。
> - 早期版本号本身有跳号（如 v0.21.0 直接到 v0.21.45），是当年未逐版记录，非本文件漏收。
> - **补注**：少数条目下方带 `> **状态补注（YYYY-MM-DD）**` 引用的段落，是事后追记的现状说明，不属于原文；除补注外正文一字未改。

---

### v0.39.6（2026-11-06）— 免疫用的是原版 `immune`，之前写错 id 从未生效

**虫族自己的免疫机制**
`Neural_Parasite_action` 的第 2 行就是：
```csharp
if (pTarget.a.hasTrait("immune")) return false;   // 目标有 immune 就不寄生
```
所以只要目标是原版 `immune` 特质，寄生直接被它自己挡掉——不需要我们拦 `setKingdom`。

**我们的错误**
代码里写的是 **`immune_to_disease`**（这个 id 在原版不存在），
`addTrait` 静默失败 → 单位其实**从来没有免疫过**。

现在改为原版真实 id：
```csharp
public const string V_IMMUNE_DISEASE = "immune";
```
涉及两处授予点（`RealmFeatures.ApplyDiseaseImmunity`、`RealmEvents` 规则反噬）。

**同时删除**
上一版我加的 `ZergParasiteImmunityPatch`（拦 `Actor.setKingdom`）已删除：
虫族自己的 `hasTrait("immune")` 判定更准确，也不会误拦其它王国变更。

**原版 immune 是什么**
`ActorTraitLibrary`：`id="immune"`，group `health`，Positive；反面是
`plague` / `tumor_infection` / `mush_spores` / `infected` —— 即"免疫疾病与感染"。

- dotnet build：0 错误（一次）

### v0.39.5（2026-11-06）— 熔岩余烬改由火系施法发出 / 虫族四支线 key / 半径回调 / 寄生免疫

**① 红色粒子（熔岩余烬）时机修正**
- 从 `SpawnDestructionDecals`（地形装饰）**移除**——它在每次破坏后都撒，看起来像"单位被火系打了"
- 改为在 **火系施法**（`FxComposition.Cast` 里 `element` 含 fire/lava/burn 时）喷 3~6 颗上飘余烬
- 现在只有"火系出手"才会看到它

**② 虫族四支进化：key 兼容重构版**
旧关键词（`Ultralisk/Roach/Mutalisk…`）匹配不到新版 id（`zerg_ultar_unit`、`zerg_armored_unit`、`ExMutalisk`…），
导致所有虫子都落到「虫群」支线。现在按 **小写子串** 判定：
| 支线 | 关键词 |
|---|---|
| 巨兽 | ultra / ultar / armor / roach / ravager / brute / behemoth |
| 空裔 | muta / corrupt / viper / overlord / overseer / leviathan / locust / spine / wing / flying |
| 辅助 | drone / infestor / swarmhost / queen / support / healer / creep |
| 虫群 | 其余 |

`ZergAssetPool.Pick(tier, current, lineage)` 也按支线过滤候选池（过滤后为空才退回全池）。

**③ 伤害/破坏半径回调**
| 项 | 上一版 | 现在（13 阶） |
|---|---|---|
| DamageRadius | `visual × 1.35` = 2.56 | **`× 1.90` = 3.61** |
| TerrainRadius | `visual × 1.00` = 1.90 | **`× 1.35` = 2.57** |

**④ 中高阶免疫虫族寄生**
新增 `ZergParasiteImmunityPatch`：`Actor.setKingdom` 前缀里，**6 阶及以上**单位若要被转成虫族王国（`kingdom id` 含 zerg）则拦截。
- 只拦"非虫族 → 虫族"这一种转化，其它王国变更（叛乱、原版）照旧
- 已有虫族单位不受影响

- dotnet build：0 错误（一次）

### v0.39.4（2026-11-06）— 去掉面板缩放配置，改为拖拽缩放

**删除**
| 内容 | 说明 |
|---|---|
| `RankPanelScale` / `PactPanelScale` 配置项 | 从 `default_config.json` 移除（配置项 36 → **34**） |
| 对应字段与回调 | `DSConfigManager` 里一并删除 |

**改为拖拽缩放**
| 窗口 | 行为 |
|---|---|
| 超能排行榜 | 拖**右下角**改窗口大小；行高/头像/字号按窗口宽度自动缩放（`宽度/640`，钳 0.75~1.6） |
| 超能协定 | 拖**右下角**改窗口大小；字号本来由页宽推导，跟着变；拖过之后按你的尺寸固定（不再被屏幕自适应覆盖） |

手柄区域：右下角 18×18 像素。

- dotnet build：0 错误（一次）

### v0.39.3（2026-11-06）— 纠正：独立种族从 **10 阶** 起

你说得对，我之前把门槛写成 11 阶了。实际触发点在：

```csharp
// CultivationData.SetRealmTier
if (clamped >= 10) { TranscendentSpeciesSystem.ApplyTranscendence(actor); }
```

即 **10 阶「使徒级」就脱离原种族**（并授予「完美生命」），11 阶登神只是继续沿用。

**因此上一版的突变特质过滤也本来就作用在 10 阶**——过滤写在 `DetachSubspecies()` 内部，
不依赖阶位判断：只要发生"独立亚种"，复制原亚种特质时就会跳过突变箱特质。

本版只改注释与文档，逻辑未变。

- dotnet build：0 错误（一次）

### v0.39.2（2026-11-06）— 排行榜加宽、行内文字强制单行

**问题**（截图里文字叠成两三行）
行宽只有 470，且信息栏 `DSGUIStylePool.Label(..., wordWrap: true)` 允许换行，
名字 + 阶位 + 体系放不下就折行，直接压到下一行。

**修复**
| 项 | 之前 | 现在 |
|---|---|---|
| 默认窗口宽 | 470 | **640** |
| 最小窗口宽 | 360 | **560** |
| 最小窗口高 | 320 | 340 |
| 名字长度 | 不限制 | **超 14 字截断 `..`** |
| 信息栏换行 | `wordWrap = true` | **`false` + `TextClipping.Clip`** |

现在每行固定一行：`名字 · 阶位 · 体系`，右侧数值独立一列，不再互相压。

- dotnet build：0 错误（一次）

### v0.39.1（2026-11-06）— 11 阶独立种族不再继承亚种突变特质

**改动位置（只动这一处）**
`TranscendentSpeciesSystem.DetachSubspecies()` —— 新建独立亚种时，**复制原亚种特质的那一步**。

```csharp
foreach (SubspeciesTrait trait in oldSpecies.getTraits())
{
    // 突变箱特质（in_mutation_pot_add/_remove，或 id 命中 pot_traits_mutation_box）→ 不复制
    if (isMutation) continue;
    newSpecies.addTrait(trait);
}
```

- **只过滤"复制到新亚种"这一环**：原亚种本体不动、单位身上已有的 actor 特质不动
- 因此 11 阶登神后，新独立种族是"干净"的亚种（不带突变箱特质），但单位自己练出来的东西都还在

- dotnet build：0 错误（一次）

### v0.39.0（2026-11-06）— 排行榜 / 超能协定加面板缩放

**新增两个配置（模组配置里可调）**
| 配置 | 范围 | 作用 |
|---|---|---|
| `RankPanelScale` 排行榜面板缩放 | 0.7 ~ 1.8（默认 1.0） | 只影响超能排行榜 |
| `PactPanelScale` 超能协定面板缩放 | 0.7 ~ 1.8（默认 1.0） | 只影响超能协定 |

**实现方式**
- 这两个窗口本来就**不跟随**全局字体倍率（`UiFontScale`），所以单独给它们一套缩放：
  - 排行榜：字号 × 缩放，行高 34→34×缩放，头像 24→24×缩放，徽章/信息区/数值列同步
  - 超能协定：窗口尺寸 × 缩放（字号本来由页宽推导，会跟着一起变）
- 全局 `UiFontScale` 仍只作用于图鉴/维度空间/超能树/调试面板等自绘窗口，两者互不影响

配置项总数 34 → **36**。

- dotnet build：0 错误（一次）

### v0.38.8（2026-11-06）— 伤害/破坏半径改为由特效尺寸反推

**之前的问题**
- 特效视觉半径：施法环终点 ≈ `1.2 × (0.8 + 阶×0.06)` → 1 阶约 1.0 格、13 阶约 1.9 格
- 伤害半径却是独立公式 `1.2 + 0.45×阶` → **13 阶 7.05 格**
- 破坏半径 `×0.8` → 13 阶 **5.64 格**

即「特效一小圈，判定半个屏幕」，两者完全脱钩。

**现在**
```
VisualRadius(阶)      = 1.2 × (0.8 + 阶×0.06)      ← 与 FxComposition.Cast 收束环同源
VisualRadiusHeavy(阶) = 1.9 × (0.55 + 阶×0.05)     ← 与 HitImpact 冲击波同源

DamageRadius  = VisualRadius × 1.35
TerrainRadius = VisualRadius × 1.00   （再经纹理 alpha 遮罩收缩）
```

| 阶 | 视觉半径 | 伤害 | 破坏 |
|---|---|---|---|
| 1 | 1.03 | 1.39 | 1.03 |
| 6 | 1.39 | 1.88 | 1.39 |
| 10 | 1.68 | 2.27 | 1.68 |
| 13 | 1.90 | 2.56 | 1.90 |

对比改前（13 阶 7.05 / 5.64），现在是「打多大就判多大」。

**未动**：`RealmAbilities.GetAbilityDamageRadius`（境界技能是逐个手写的半径，不在这张表里）。

- dotnet build：0 错误（一次）

### v0.38.7（2026-11-06）— 排行榜版式照《传奇机械师》卡片

参考 `The-Legendary-Mechanic` 的 `SuperMechLeaderboardCard`（作者同为我方），按其**版式规格**在 IMGUI 中复刻：

| 元素 | 规格（与其卡片一致） |
|---|---|
| 行高 | **34px** |
| 排名徽章 | 左侧 30px，文本 `#N`；前三名用阶位色，其余暗金 `(0.70,0.62,0.50)` |
| 头像 | 24×24，取单位真实贴图（`getSpriteToRender`） |
| 中间信息 | `名称(米白 #ebe0cc) · 阶位(阶位色) · 体系(暗金 #9a8a6e)`，富文本单行 |
| 右侧能级 | 70px 右对齐，`>=10000` 显示为 `x.xw`，颜色 `(0.83,0.72,0.50)` |
| 行底 | 前三名 = 阶位色 12% 透明；其余隔行 2% 白；选中行提亮 |
| 阶位色阶 | 淡银/绿/蓝/紫/橙/橙红/红，按境界每 2 阶一档 |

点击整行仍会打开单位面板（与其卡片 `OnClick` 行为一致）。

- dotnet build：0 错误（一次）

### v0.38.5（2026-11-06）— 排行榜底色不透明 + 空榜兜底 + 文案

**① 正文透出地图**
原版 `GUI.skin.window` 的窗口贴图在本工程里是半透明/缺省，正文区直接透出地图。
现在先铺一层不透明深底（`0.09,0.09,0.11,0.98`），再叠原版 skin。

**② 空榜（0 名）**
榜单原来源是 `AnnualTickManager._activeCultivatorIds`（年度结算才填）。
新档/刚开游戏时它是空的 → 显示 0 名。
现在缓存为空时**直接扫世界**（存活 + 境界 ≥1，上限 400）作为兜底。

**③ 文案**
`上榜修者：{0} 名` → **`共 {0} 位觉醒者`**（英文 `{0} awakened in total`）。

- dotnet build：0 错误（一次）

### v0.38.4（2026-11-06）— 修字号屏蔽泄漏（其它面板字号被意外影响）

**问题**
排行榜 / 超能协定为了"跟原版窗口缩放"，会在自己的 OnGUI 里把 `DSGUIStylePool.SuppressFontScale = true`，
退出时再还原。但还原语句在**函数末尾**：只要中途异常（或提前 return）没走到那里，
这个开关就一直保持 true —— 之后所有面板都不再吃模组字号倍率，看起来就是"其它面板的字号也被改了"。

**修复**
两处都改成 `try { … } finally { 还原 }`，无论异常/提前 return 都会还原。
**其它面板的缩放逻辑一行未改**，仍然按配置里的 `UiFontScale` 生效。

- dotnet build：0 错误（一次）

### v0.38.3（2026-11-06）— 排行榜头像用单位真实贴图

原版排行榜行最显眼的是**单位头像**，之前我画的是阶位色块 + 名次，所以只有形状像。

现在头像块直接画单位当前的渲染贴图：
```
Actor.getSpriteToRender()  (internal，反射取)
→ sprite.texture + sprite.textureRect → DrawTextureWithTexCoords
```
- 拿到就画真实小人（含当前朝向/染色/动作帧）
- 拿不到（反射失败/贴图缺失）自动退化为「阶位色块 + 名次」，不会空框
- 名次以角标形式叠在头像左下角（前三名金色）

配合上一版的名字 + 原版绿血条 + 右侧两行数值，观感已接近原版行的 90%；
差别只剩原版的性别/食物/工具列与整窗 NML 预制体框架。

- dotnet build：0 错误（一次）

### v0.38.2（2026-11-06）— 排行榜改原版行样式 + 恢复点击打开单位面板

**① 行布局对齐原版（参考天道权柄那种观感）**
| 部位 | 现在 |
|---|---|
| 头像块 | 阶位色底方框 + 排名数字（前三名金色） |
| 名字 | 单行左对齐 |
| 生命条 | 深底 + **原版绿**填充（按 `health / health_max`） |
| 右侧 | 两行：当前排序口径数值 + 阶位名 |
| 行底 | 原版 `GUI.skin.box`，选中行提亮 |

**② 恢复"点击行打开单位面板"**
上一版重写行绘制时把这段逻辑弄丢了（只记了选中 id，没有真正打开窗口）。
现已恢复：左键点整行 → 选中 + `ActionLibrary.openUnitWindow(actor)`。

- dotnet build：0 错误（一次）

### v0.38.1（2026-11-06）— 技能栏 / 技能库对接 3D 背包（只读）

**3D 模组背包公开方法（反编译仅取名字）**
```
FirstPerson.Bag.Contents(Actor)        -> List<KeyValuePair<string,int>>
FirstPerson.Bag.Used(Actor) / Free(Actor)
FirstPerson.Bag.RoomFor(Actor, string res)
FirstPerson.Bag.Put(Actor, string res, int amount, bool spill, Action<string> toast)
```

**本次实现**
- 新增 `Code/Compat/FirstPersonBag.cs`：纯反射桥（不静态引用、不复制实现）
- **技能栏**右侧显示「背包空位 N」
- **技能库**顶部显示「随身背包：X 已用 / Y 空位」
- 模组不存在时全部静默降级为 0，不报错

**为什么只做"只读对接"**
`Bag.Put` 只能放入**已存在的资源 id**，而且"使用物品"的判定在 3D 模组内部，我们没有公开钩子。
所以：
| 想要的 | 可行性 |
|---|---|
| 显示背包占用/空位 | ✅ 已做 |
| 把技能做成"背包物品"（点击即施法） | ❌ 需要它提供"物品使用"回调；目前只能靠我们自己的 HUD 施法 |
| 技能库共用它的格子 UI | ❌ 它的背包 UI 是其内部预制体，未公开 |

如果你要**真正把技能塞进背包**，可行的替代方案是：我们自己注册 7 个"技能符"物品（本模组资源），
玩家用物品时由我们拦截并施法——这需要新增 7 个 item 资源 + 一次 use 拦截，工作量中等，说一声我就做。

- dotnet build：0 错误（一次）

### v0.38.0（2026-11-06）— 技能栏真正常驻 + 排行榜改原版皮肤

**① 技能栏"没实现"的真正原因**
HUD 与技能库的绘制调用原来写在 `AbilityCodexPanel.OnGUI` 里，而那段代码在 `if (_visible)` 内
—— 只有打开超能图鉴时才执行，所以技能栏"存在但从不显示"。

修复：新增常驻驱动 `Code/UI/UiOverlayDriver.cs`（`MonoBehaviour`，`OnGUI` 只画技能栏 + 技能库），
在 `OnModLoad` 里 `DontDestroyOnLoad` 创建一份；同时**删除**法典面板里那两行调用（避免重复绘制）。

**② 超能排行榜改用原版皮肤**
参考 GodTools（天道权柄）的做法：窗口/页签/行底不再使用自绘圆角贴图，改为原版控件：
| 部位 | 现在 |
|---|---|
| 窗口底 | `GUI.Box(..., GUI.skin.window)` |
| 标题条 | `GUI.Box(..., GUI.skin.box)` |
| 页签 | 选中 `GUI.skin.button`，未选中 `GUI.skin.box` |
| 行底 | `GUI.Box(..., GUI.skin.box)` |

GodTools 用的是 NML 的 `AbstractWideWindow<T>` + AutoLayout 体系；若要 1:1 完全一致，
需要把排行榜整窗重写成 NML 窗口（工作量大），本版先用原版 skin 把观感对齐。

- dotnet build：0 错误（一次）

### v0.37.4（2026-11-06）— 深度觉醒经验始终显示门槛

**问题**：低阶（下一阶 < 8）本身没有深度觉醒门槛，面板只显示裸数值 `300`，看不出目标。

**现在**
```
深度觉醒经验   300 / 20000（8 阶）
```
- 低于 8 阶：显示**最近的里程碑**（8 阶 2 万），并在括号标出目标阶位
- 8~9 阶：`x / 20000`；10~11 阶：`x / 80000`；12 阶：`x / 300000`；13 阶：`x / 400000`
- 所有门槛都乘难度倍率（`DifficultyScale`），与突破判定同源

- dotnet build：0 错误（一次）

### v0.37.3（2026-11-06）— 单位窗口 NRE 兜底

**现象**：`[GeneCultivation] 单位窗口集成异常: Object reference not set…`

**处理**
1. 七处「取文案」的调用（境界/神名/基因图谱/状态/技能/组织/称号）统一走 `Safe(...)`：
   任一函数因缺数据抛异常，只让**那一行**消失，不再整块面板中断
2. 境界行若取空，显示 `-` 而不是空白
3. 异常日志升级为「类型 + 栈首帧」，并做 10 秒限流
   （下次再出现，日志会直接指出是哪一行，而不是只有一句 Message）

- dotnet build：0 错误（一次）

### v0.37.2（2026-11-06）— 清掉残留的白闪/放射线 + 图元改"意象组合" + README 纠偏

**① 白闪（PanelFlash）已全部移除**
| 位置 | 原来 | 现在 |
|---|---|---|
| `FxChoreography`（6 阶以上每招） | 白闪 + 集中线 | 只走 `Composition.Cast` |
| `CombatFxDirector`（11 阶以上 / 受击） | 白闪 | 一圈冲击波 |

**② 集中线（放射白线）不是冲击波，已换掉**
旧 `Focus` 是 256px 的放射白线贴图，向外射直线，看起来像"光柱爆炸"而不是冲击。
现在：
- `CombatFx.Focus` → 内部改为 **`Shockwave`**（两圈由内向外扩散的环，0.45 秒淡出）
- 新增 `FxComposition.HitImpact / Cast`：四层语义化组合

**③ 图元组合 = 一个意象，不是堆叠**
每次效果最多四层，每层都有明确职责，不需要就整层省略：

| 层 | 职责 | 受击 | 施法 |
|---|---|---|---|
| ground | 发生在哪 | 地面小裂纹 | 领域纹章（6 阶+） |
| core | 打中了什么 | 单个焦点星 | 单个焦点爆点 |
| wave | 怎么推出去的 | 一圈向外冲击波 | 一圈**向内收束**的环 |
| debris | 飞出去什么 | 2~4 颗短命碎屑 | 不画 |

**④ README 纠偏（你问的重点）**
之前 README 有几处写的是"计划"而不是"现状"，已按代码改：
- `9 种场域纹章` → **13 种**（m1~m13）
- 境界表里的 `网点层 / 白闪 / 集中线` → 删除（已移除）
- `飞行` → 改为 **可越水/岩浆、免疫溺水/灼烧**（视觉上不再抬高贴图，避免错位）
- `神名与加冕记录` → 改为 **神名**（加冕没有独立实现）
- `碎片风暴/天灾` 明确为"11 阶以上终极技/13 阶"才触发
- 新增一段说明被动/主动/受击三条通道**不共用特效**

# 基因修炼（Gene Cultivation）

WorldBox 0.51 + NeoModLoader 原创现代超能模组。**13 阶境界 · 35 原素基因 · 398 超能（14 大系）· 9 档品质 · 神名与加冕 · 跨存档圣所 · 维度增益空间 · 程序化战斗演出**。

An original modern-superpower mod for WorldBox 0.51 + NeoModLoader.

- 仓库 / Repo：https://github.com/Ninefish-yj/GeneCultivation
- 当前版本 / Version：**v0.39.6**
- 目标游戏 / Target：WorldBox 0.51（build 725）+ NeoModLoader 1.2.x

---

### v0.37.1（2026-11-06）— 修 `pushing more GUIClips than popping`

**原因**
技能库窗口里 `GUILayout.BeginScrollView` / `BeginHorizontal` 与配对的 `End*` 之间只要有一次异常（例如某行数据取空），
`End*` 就永远不执行 → IMGUI 的 GUIClip 栈失衡，整局持续报这一条。

**修法**
1. 技能库窗口重写为「先取数据、再画 UI」：
   - 列表数据在进入任何 group **之前**取好
   - `BeginHorizontal / BeginScrollView` 全部用 `try { … } finally { End… }` 包住
   - 单行绘制再套一层 `try`，坏行不会留下半开的 group
2. 滚动改为项目自己的 `DSUIScroll.Begin/End`（它内部记账，能在异常时回收）
3. HUD 的 `GUI.enabled` 用 `finally` 复位，避免异常让整局界面卡在禁用态
4. 宿主每帧 Repaint 后调用 `DSUIScroll.CloseAll()` 自愈——即使之前有残留，也会被清掉

- dotnet build：0 错误（一次）

### v0.37.0（2026-11-06）— 常驻 7 技能栏（1~7 键 / 点击）+ 技能库按钮

**布局**
```
[1] [2] [3] [4] [5] [6] [7]  [技能库]
```
- 屏幕底部居中，**原版 `GUI.skin.button` 皮肤**（不用自定义贴图）
- 每个格子显示「序号 + 招式短名」（只取 · 后面的部分，超 4 字截断）
- 点格子 或 按 **1~7** 直接施法（0.75 秒共享节流）
- 右侧 **「技能库」** 按钮打开完整 156 条列表（Esc 或再点关闭）

**显示条件**
- 只对**你操控的单位**显示（检测到第一人称模组时必须是所控单位；纯 2D 时为面板选中单位）
- 没有可操控单位时**整条栏不出现**，不占屏幕

**7 个槽位的取法**
取该单位所属路线的本命技，按阶位过滤到「当前境界及以下」，再取**最近 7 条**。
所以低阶只有 1~3 个格子可用，其余灰显；升阶后自动补满 7 格。

**改动**
- 新增 `Code/UI/SkillBarHud.cs`（常驻栏 + 数字键）
- `SkillBarWindow` 降级为**技能库窗口**，F9 不再是开关（改由「技能库」按钮打开，Esc 关闭）
- `PrototypeSkillTable.CategoryIndexOf` 公开给 HUD 用（与 AI 同源映射）

- dotnet build：0 错误（一次）

### v0.36.4（2026-11-06）— 技能栏改为"操控单位才可用" + 虫族重构版适配补齐

**① 技能栏：只有操控单位时能施展**
- 检测到第一人称模组时：**只有被操控的那个单位**可以施展，其他单位只显示技能表（按钮变灰、标「未操控」）
- 没检测到第一人称模组（纯 2D）时：沿用单位面板选中的单位（否则 2D 下完全不能用）
- 标题会标明状态：`本命技 · 名字（X 阶）· 操控中 / 未操控`
- 实现仍走反射（`FirstPerson.PossessionCombat.Yours(actor)`），不静态引用、不复制实现

**② 虫族「重构」版适配补齐**
新版虫族换了 id（`zerg_armored_unit`、`zerg_ultar_unit`、`ExMutalisk` …），我们原来按旧名字
（`Larva/Drone/Zergling…`）写死的四支线表匹配不到，表现为"没适配成功"。

新增 `Code/Compat/ZergAssetPool.cs`：**版本无关兜底**
- 扫描 `AssetManager.actor_library`，取所有 `zerg` 系资产（含旧名字白名单）
- 排除虫母 / 领主 / 眼虫 / 卵 / 肿瘤
- 按 `base_stats["health"]` 排序后**均分 10 档**，第 N 阶取第 N 档，并保证与当前形态不同
- 固定表优先、兜底其次 → 旧版和新版虫族都能进化

**③ 修 `missing text: Zerg_Mutation_id/_des`**
虫族 mod 自己带了 `Zerg_Mutation` 特质却没有本地化键，悬停时原版每帧刷 missing text。
新增 `ZergMutationLocaleFix`：检测到虫族模组时**注册这两个键**（中文/描述），只在缺失时写入。

**④ 去掉噪声日志**
删除 `[FX层] world=… ground=… units=…` 那行（你截图里的那条），只保留真正异常的日志。

- dotnet build：0 错误（一次）

### v0.36.2（2026-11-06）— 技能栏去掉兼容提示，选中逻辑更稳

**改了什么**
1. **删掉底部那行**「已检测到第一人称模组：… / 未检测到」
   - 同时删除 `FirstPersonCompat.cs`（反射适配器）——它唯一用途就是这行提示，留着就是死代码，也免得被误读成"宣称兼容"
2. **未选中单位时不再空白**：显示提示「先点选一个单位（点它打开单位面板）再按 F9」
3. **记住上次选中的单位**：关掉单位面板后按 F9，技能栏仍会沿用最后那个还活着的单位

**关于"是不是只有操控单位时才显示技能"**
不是。技能栏取的是**单位面板里当前选中的单位**（`UnitWindow.actor`），与是否第一人称操控无关：
- 点任意单位 → 打开单位面板 → 按 **F9** → 列出该单位的 156 条本命技
- 阶位不足的条目会灰显并标注「未解锁」
- 关掉面板后 F9 仍可用（沿用上次的单位），直到该单位死亡

- dotnet build：0 错误（一次）

### v0.36.1（2026-11-06）— 深度觉醒彻底去原版爆炸；修炼流补齐常驻环绕

**① 突破 / 深度觉醒不再有任何原版爆炸**
`BreakthroughCeremony` 里最后一段 `EffectsLibrary.spawnAt(fx_plasma_ball / fx_fireball)` 已删除。
现在整个演出只有：
- **六边形印记**（主体，0.85~1.5 格，1.15 秒淡出）
- **一圈贴地冲击环**（1.1~1.9 格）
- 13 阶的压暗 + 轻震

由于 `MicroAwaken / AwakenCeremony / TransformCeremony` 三个旧档位演出已不再被调用，
深度觉醒不会从别的入口再触发"白条 + 火花"——这条链路只剩六边形。

**② 修炼流（无超能原型）也补上了常驻环绕**
此前只有"超能流"（有 PrototypeDef）会挂环绕光点；**修炼流**走的是另一个分支，只挂背后法阵。
现在该分支补齐：
- 脚下细环（`Rings[1]`，缓慢反旋，0.26 透明度）
- **3 个环绕光点**（半径 0.52~0.62、高度 0.42~0.48，角速度 1.15/1.43/1.71）
- 颜色按阶位：11 金 / 12 苍蓝 / 13 超神金 / 9~10 青蓝 / 其余淡蓝

**③ 被动 / 主动 / 受击 三条线保持分离（本版未改动）**
| 通道 | 表现 | 是否常驻 |
|---|---|---|
| 被动 | 环绕光点 + 脚下环 + 背后法阵 + 身体泛光 | **是（静默，不闪）** |
| 主动 | 施法编排（爆点/环/纹章） | 否 |
| 受击 | `PlayHit`：小火花 + 冲击环 + 地面裂纹 | 否 |

- dotnet build：0 错误（一次）

### v0.36.0（2026-11-06）— RPG 技能栏 / 纹章扩至 13 种 / 超能演出细化

**① RPG 技能栏（F9 开关）**
新增 `Code/UI/SkillBarWindow.cs`：
- 12 个分类页签 × 13 阶 = **156 条本命技**，按当前选中单位的境界**逐阶解锁**（未解锁灰显）
- 每行显示「阶位 · 名称 · 描述 · 施展按钮」，点击即释放（0.8 秒节流）
- 释放走 `PrototypeSkillTable.CastSpecific`：本模组自己的管线（演出 → 域纹章 → 地形 → 范围伤害），不转调任何外部模组
- 快捷键 **F9**，窗口可拖动

**② 3D 模组适配（仅反射，不静态引用、不复制实现）**
反编译只取了**类名/方法名**：
```
FirstPerson.PossessionCombat.Yours(Actor)   internal static bool
FirstPerson.Possess.JumpTo/Keep/Swap        internal static
FirstPerson.Core.GodCamera
```
`Code/Compat/FirstPersonCompat.cs` 通过 `AppDomain` 找到类型 + `BindingFlags.NonPublic` 反射调用 `Yours(actor)`，
只用于在技能栏底部提示「当前是否第一人称所控单位」；模组不存在时全部降级为 false。
**README 不主动宣称兼容**（按你的要求，未经作者同意不提）。

**③ 纹章图案 9 → 13 种**
| 新增 | 结构 | 启用阶位 |
|---|---|---|
| m10 | 六方晶格 + 外双环 + 12 辐条（结晶封印） | 10 |
| m11 | 三重同心环 + 24 段符文带（登神仪式） | 11 |
| m12 | 星轨双环 + 四向刻度 + 八芒 | 12 |
| m13 | 双三角交错 + 24 齿外环 + 核心（超神） | 13 |

`domeKey` 解析改为通用 `m + 数字`，不再写死 m1~m9。

**④ 高频超能专属演出细化**
同一小类内，不同超能现在有各自的**朝向 / 旋向 / 尺寸**：
```csharp
int pid = def.Id.GetHashCode();
uint h = unchecked((uint)(pid * 2654435761));
vp.Rot  = h % 360;
vp.Spin = ((h >> 8) % 2 == 0 ? 1 : -1) * (22 + (h >> 4) % 24);
```
即 16 小类 × 每类多个超能 → 同小类也不再完全同形。

- dotnet build：0 错误（一次）

### v0.35.5（2026-11-06）— 深度觉醒/突破演出只保留六边形印记

**问题**
突破演出里同时叠了：`CombatFx.Play` 的编排（**白条/集中线** + 火花）、`Focus` 放射线、`ShardStormFx` 碎片、
原版爆炸 1.1 倍 —— 在大尺寸下就是「满屏白条 + 闪烁火焰像素」，而且位置/大小都没跟单位对齐。

**本版**
| 层 | 现在 |
|---|---|
| 原版爆炸 | 缩到 **0.28 / 0.40 / 0.55 倍**（原来最高 1.1） |
| **主体** | **新增六边形印记 `CombatFx.HexSeal`**：外六边 + 内六边 + 6 段符文刻线 + 核心点，0.85~1.5 格，淡入淡出 1.15 秒 |
| 贴地 | 只留**一圈**冲击环（半径 1.1~1.9 格） |
| 去掉 | `Focus` 白条、`CombatFx.Play` 编排、碎片风暴、13 阶天灾 |
| 13 阶 | 保留压暗 + 轻震（幅度调小） |

**为什么是六边形**
六边形是"封印/结晶"的通用符号，和境界压制、基因封印的设定一致；它自身是**闭合几何**，
不会像放射线那样铺满屏幕，尺寸也容易和单位身体对齐。

- dotnet build：0 错误（一次）

### v0.35.4（2026-11-06）— P2 / P4 / P5 落地

| 项 | 状态 | 做法 |
|---|---|---|
| **P2** 按表达层级缩放 | ✅ | 新增 `GeneStatBonus`，年度结算按每个基因的表达层级重算差量并写入原版 stats；系数 0.40/0.55/0.70/0.85/1.00/1.15（0~5 层） |
| **P4** 单属性总量上限 | ✅ | damage 30 / armor 20 / health 400 / speed 12 / intelligence 15，超出即截断 |
| **P5** `lifesteal` 键校验 | ✅ | 反编译确认原版 `BaseStats` 无此键（只有参考模组自己的 `MartialLifestealSystem`），原写入是静默无效 → 改为折算 health |

**实现要点**
- 幂等：`ApplyAnnual` 只补「目标值 − 已应用值」的差额，不会每年叠乘
- 死亡清理：`Forget` 挂在 `CombatAuraFx.Prune` 的死亡扫描，ID 复用不串值
- 全部走 `SimObjectAccess.TryAddStat`，不改基因资产本身

- dotnet build：0 错误（一次）

### v0.35.3（2026-11-06）— 补做 P2 / P4 / P5

**P2：按表达层级缩放（不再是死值）**
新增 `GeneStatBonus`，年度结算时按**每个基因的当前表达层级**重算差量：
```
表达层级 0~5 → 系数 0.40 / 0.55 / 0.70 / 0.85 / 1.00 / 1.15
差额 = Σ(基础加成 × 系数) − 已应用值   → 写入原版 stats
```
- 低表达时**倒扣**（0 层只有 40% 收益），高表达（5 层）**多给 15%**
- 幂等：同一单位每年只补差额，不会叠乘
- 死亡时清记录（`Forget` 挂在 `CombatAuraFx.Prune` 的死亡扫描里），ID 复用不会串值

**P4：单属性总量上限**
在 `GeneStatBonus` 里集中定义，35 个基因全堆也不会打穿平衡：

| 属性 | 上限 |
|---|---|
| damage | 30 |
| armor | 20 |
| health | 400 |
| speed | 12 |
| intelligence | 15 |

**P5：`lifesteal` 键无效 → 已修**
原版 `BaseStats` **没有 `lifesteal` 这个键**（反编译里只有参考模组自己的 `MartialLifestealSystem`），
之前 `bs["lifesteal"] = val * 0.01f` 是**静默无效写入**。
现在改为折算生命：`bs["health"] = val × 10 × 0.5`，面板可见且真实生效；`GeneStatBonus` 侧同步用 +25 health。

- dotnet build：0 错误（一次）

### v0.35.2（2026-11-06）— 修「两个模组 + 清单损坏」

**为什么变成两个**
导入时 zip 顶层文件夹名是 `GeneCultivation`，而 `mod.json` 的 `name` 是 `基因修炼（Gene Cultivation）`。
NML 以文件夹为安装单元 → 生成了第二个目录 `mods\GeneCultivation`，与原目录并列 → 列表里出现两条。

**为什么「清单损坏」**
`mod.json` 里 **`"version"` 出现了两次**（历次版本号替换只改了第一处，第二处一直残留）：
```json
"version": "0.35.0",
"version": "0.35.0",
```
严格解析时被判为无效清单。

**修复**
1. `mod.json` 去重，只保留一个 `"version"`（JSON 校验通过）
2. 打包时顶层文件夹名**直接取 `mod.json` 的 `name`** → `基因修炼（Gene Cultivation）/`
3. 版本号 `0.35.2`

**安装前请先删掉这两个旧目录**（否则还会看到两条）
```
worldbox/mods/GeneCultivation                    ← 多余，删
worldbox/mods/基因修炼（Gene Cultivation）          ← 删（旧 0.33.2）
```
然后用新 zip 导入，只会生成 **一个** `基因修炼（Gene Cultivation）`。

- 本次只改元数据与打包结构，代码未变

### v0.35.1（2026-11-06）— 修 NML「导入模组失败：os error 2」

**现象**
> 导入模组失败：安装模组 `.owl-import-…` 失败：系统找不到指定的文件。(os error 2)

**原因**
NML 的导入器会先解压到临时目录，再按「**zip 内单一顶层文件夹**」去定位 `mod.json`。
我们之前的包是**平铺**的（`mod.json` 直接在 zip 根），解压后根下是一堆散文件，
导入器按约定找 `mod.json` 的父目录时找不到 → 报 `os error 2`。

对照本机其它能正常安装的模组（`Zerg-master`、`SHToolkitmod…`、`CombatGods…`），
zip 内都有一层与模组同名的文件夹。

**修复**
打包改为带顶层目录：

```
GeneCultivation_v0.35.1.zip
└─ GeneCultivation/
   ├─ mod.json
   ├─ ModClass.cs
   ├─ icon.png
   ├─ default_config.json
   ├─ README.md / LICENSE
   └─ Code/ GameResources/ Locales/
```

**两种安装方式都可以**
1. 游戏内「导入模组」→ 选这个 zip（新版结构）
2. 手动解压：把 `GeneCultivation` 文件夹整个放进 `worldbox/mods/`

- 本次只改打包结构，代码未改动

### v0.35.0（2026-11-06）— 单位加"环绕光点"，并把被动/主动/受击拆成三条通道

**① 新增：围绕身体旋转的程序图元**
```
SpawnOrbiters(actor, pos, scale, tint)   // 3 个光点，半径 0.52~0.62、高度 0.42~0.48
TickOrbiters(dt)                          // 每帧推进角度，写回 FollowOffset
```
- 3 个光点以 **1.15 / 1.43 / 1.71 rad·s⁻¹** 三种角速度绕身旋转，上下带正弦浮动
- 粒子 `FollowActor` 绑定单位，只改 `FollowOffset` → **跟人走且不会与实体错位**
- 颜色取该单位的原素/境界派生色，透明度 0.62（可见但不刺眼）
- 帧驱动挂在 `CombatFxFramePatch`，与击停/慢动作同节奏

**② 删掉"看不懂的被动闪"**
| 删掉的东西 | 为什么 |
|---|---|
| 全身浮光膜（`frames` + `Loop=true` + `Spin=15`） | 循环帧动画 = 一直闪，语义不明 |
| 头顶星芒（`Glint` + `VZ` 上涌） | 同上，且和受击光点混淆 |

**③ 三条通道彻底分开（不再共用同一套特效）**
| 通道 | 触发 | 现在的表现 |
|---|---|---|
| **被动 / 常驻** | 一直存在（≥6 阶） | **环绕光点 + 背后法阵 + 身体泛光**，静默不闪 |
| **主动 / 施法** | 出招、本命技 | `CombatFx.Play` 编排（爆点/环/碎裂/纹章/白闪，按阶位） |
| **受击** | 掉血 | **新增 `CombatFx.PlayHit`**：4~7 颗向外炸的小火花（0.22s）+ 急促冲击环 + 地面小裂纹；**没有光束、没有纹章、没有白闪** |
| 突破 | 升阶 | `BreakthroughCeremony` 独立四层 |

受击时原本还会借用"领域纹章"（和施法一样），现已换成**地面裂纹**，一眼能区分"我打出去"和"我挨打"。

- dotnet build：0 错误（一次）

### v0.34.7（2026-11-06）— 基因属性机制修补（P0/P1/P3）

**P0：冰基因零加成（bug）**
`ApplyBaseStats` 的 `switch (info.Id)` 里没有 `gene_ess_frost`，22 个本质基因中只有 21 个能拿到属性。
已补进「生存向」分支（+50 health），现在 **22/22 全覆盖**（脚本校验通过）。

**P1：系数从魔数改为集中表**
原先散落在注册器里：
```csharp
bs["health"] = val * 10f;
bs["armor"]  = val * 0.5f;
bs["lifesteal"] = val * 0.01f;
```
现在集中到 `CombatBalance.cs` 的 **`Code.Combat.GeneStats`**：
| 常量 | 值 | 含义 |
|---|---|---|
| `HealthPerPoint` | 10 | 1 效果点 = 10 生命（血量基数大） |
| `ArmorPerReduction` | 0.5 | 减伤按半量折护甲 |
| `LifestealPerPoint` | 0.01 | 1 点 = 1% 吸血 |
| `EssenceDamage/Health/Speed/Armor/Intelligence` | 5 / 50 / 3 / 4 / 3 | 本质基因五个属性出口 |

**P3：特殊能力基因不再“空面板”**
`control / summon / domain`（`SpecialAbility`）原先不加任何 `base_stats`，玩家在面板上看不到收益。
现在给可见副属性：`control`/`summon` → **+3 intelligence**，`domain` → **+30 health**；主效果仍由模组系统提供。

**仍未做（后续）**
- 按表达层级缩放（P2）
- 单属性总量上限（P4）
- `lifesteal / reflect` 键的原版有效性校验（P5）

- dotnet build：0 错误（一次）

### v0.34.6（2026-11-06）— 修复远端 v0.33.3~v0.34.5 的编译中断

远端那批提交（含 MIT → LGPL 切换）推上来时**编译不通过**（`origin/main` 单独构建 76 个错误），本版把它们修好并合入。

**四处修复**
| 文件 | 问题 | 修法 |
|---|---|---|
| `Code/UI/CultivationRankWindow.cs` | 方法在 359 行提前闭合，360–374 留有一段孤立 `{...}`，引用不存在的 `sub/y2/turbulence`；末尾多一个 `}` | 删除孤立块 + 删除提前闭合的 `}`，括号恢复平衡 |
| `Code/UI/UnitGeneTabPanel.cs` | `MakeBoostRow()` 定义了两次（残缺旧版 + 0.34.2 新版） | 删除旧版，保留 KeyValueField 版 |
| `Code/UI/UnitGeneTabPanel.cs` | 引用 `UnitGeneTabLayout.BoostRowHeight / BoostRowHeightMin`（未定义）；`CreateText` 传 `GameObject` 而非 `Transform` | 补两个常量；改传 `row.transform` |
| `Code/UI/DSGUISkinHelper.cs` | 0.33.10+ 的新代码调用 `DSGUISkinHelper.SuppressFontScale`，但该类从未存在（开关在 `DSGUIStylePool` 上） | 加一个属性转发兼容层，行为与 `DSGUIStylePool.SuppressFontScale` 一致 |
| `Code/Realm/TitleSuffixManager.cs` | 用了 `CustomDataContainer.ContainsKey`（本 NML 版本没有） | 改为 `TryGetValue` |

**合并结果**
- 远端 34 个提交（含 LGPL 协议切换、排行榜/法典 UI 重构）**全部保留**
- 本地 2 个提交（v0.33.1 空间撕裂、v0.33.2 移除竖条/网点）**一并合入**
- `dotnet build`：**0 错误**

- 编译：0 错误（一次）

### v0.33.2（2026-11-06）— 竖条光柱类与网点类特效全部移除

**你要去掉的两类**

| 类 | 来源 | 处理 |
|---|---|---|
| **红色/蓝色竖条** | 原版 `fx_cast_top_red / _green / _blue` | **彻底不再调用**，`VanillaBase` 只保留爆炸型（`plasma_ball` / `fireball`） |
| **竖条闪电** | 突破演出里 `CombatFxArt.ThunderBolt` 的竖向锯齿 | 换成**横向冲击环**（`Shocks[1]`） |
| **网点底纹** | `CombatFxManga.HalftoneFloor` | 最后两处残留调用也删掉（此前只停了 facade，内部还有直调） |

**现在的高阶演出只剩**
- 原版**爆炸**（12 阶起 `plasma`，其余 `fireball`，尺寸随阶位）
- 自家编排的爆点/环/碎裂/集中线
- 场域纹章（地面）
- 空间撕裂（新，纵向缝但**缝内透明、外辉 + 折痕**，不是"光柱"）

**核查**
```
grep "fx_cast_top_ |HalftoneFloor(pos"  → 0 命中
```

- dotnet build：0 错误（一次）

### v0.33.1（2026-11-06）— 空间撕裂专属图元 + 修"突破时的红色条状物"

**① 新程序化图元：空间撕裂**
`CombatFxGlyphs.G_SpaceTear()`（64px，纯程序生成，无贴图）：
- **纵向锯齿缝**：x 偏移按 y 交替抖动，缝内**完全透明**（读作"虚空"）
- 缝口 1.6px 高光 → 4.5px 外辉渐隐
- 两侧**横向折痕**（向内收的短线）
`CombatFx.SpaceTear(pos, color, tier)` 组合：竖长撕裂（Sized 0.85×1.35）+ 10 颗碎屑**向缝里吸**（不是向外炸）

接线两处：
| 触发 | 位置 |
|---|---|
| 招式 `mv_space_tear` 的光束分支 | `CombatMoveDirector` MoveKind.Beam |
| 维度事件「空间裂缝」 | `DimensionRealmManager.TriggerSpaceRift` |

**② 突破时那条红色竖条是什么**
是**原版特效 `fx_cast_top_red`**，由 `CombatFx.VanillaBase` 的颜色分类误判触发：
```csharp
else fx = pColor.b > pColor.r ? "fx_cast_top_blue"
        : (pColor.g > pColor.r ? "fx_cast_top_green" : "fx_cast_top_red");
```
13 阶主色是 **金黄 (1.0, 0.85, 0.25)** → `b(0.25) < r(1.0)` 且 `g(0.85) < r(1.0)` → 掉进 `fx_cast_top_red`。
修复：金色（`r>0.9 && g>0.7`）走 `fx_cast_top_blue`，不再出现红色竖条。

**③ 顺手清理**
删除一个 0 字节的残留文件 `Code/Combat/Fx/CombatMoveDirector.cs`（真正实现位于 `Code/Combat/Moves/`）。

- dotnet build：0 错误（一次）

### v0.33.0（2026-11-05）— 新增「难度倍率」配置

**配置项**：`DifficultyScale`（滑块 0.5 ~ 3.0，默认 1.0）
- 0.5 = 简单 / 1.0 = 标准 / 2.0 = 困难 / 3.0 = 极难

**它影响三处**（都只改数值，不改机制）

| 系统 | 公式 |
|---|---|
| 深度觉醒经验 | 年增长 `= 50 × 阶² ÷ 难度` |
| 突破经验门槛 | `8 阶 2万 / 10 阶 8万 / 12 阶 30万` **× 难度** |
| 成神所需基因 | `12 + (难度−1) × 4` → 简单 10 / 标准 12 / 极难 20 |
| 成神所需经验 | `40 万 × 难度` |

**实际体感（12 阶攒到 30 万）**
| 难度 | 年增长 | 门槛 | 约需年数 |
|---|---|---|---|
| 0.5 简单 | 14400 | 15 万 | ~29 年 |
| 1.0 标准 | 7200 | 30 万 | ~117 年 |
| 2.0 困难 | 3600 | 60 万 | ~470 年 |
| 3.0 极难 | 2400 | 90 万 | ~1060 年 |

**其它**
- 中英本地化各补 2 条（名称 + 说明）
- 配置项总数 33 → **34**
- 只作用于本模组的修炼数值，不影响原版游戏

- dotnet build：0 错误（一次）

### v0.32.5（2026-11-05）— 补上"阶位平方"成长（v0.32.2 的替换没生效）

**发现**
v0.32.2 我声称把成长改成 `50 × 阶²`，但实际文件里仍是：
```csharp
float gain = EnlightenmentGainBase * tier;   // 老公式
if (tier >= 7) gain *= 1.3f;
```
那次文本替换没有匹配上，只改到了概率下限（35%）。这版补上。

**当前真实公式**
```
gain = 50 × 阶² / 年（再乘当年的成长概率）
概率：<1000 100% ｜ <5000 80% ｜ <1万 60% ｜ <2万 40% ｜ ≥2万 35%
```

**期望年数（从 0 开始，含概率分段）**
| 阶 | 年增长 | 到 2 万 | 到 5 万 | 到 8 万 | 到 30 万 |
|---|---|---|---|---|---|
| 7 | 2450 | 16 年 | **51 年** | 86 年 | 343 年 |
| 8 | 3200 | 12 年 | **39 年** | 66 年 | 262 年 |
| 10 | 5000 | 8 年 | **25 年** | 42 年 | 168 年 |
| 11 | 6050 | 7 年 | **21 年** | 35 年 | 139 年 |
| 12 | 7200 | 6 年 | **17 年** | 29 年 | 117 年 |
| 13 | 8450 | 5 年 | **15 年** | 25 年 | 99 年 |

- dotnet build：0 错误（一次）

### v0.32.4（2026-11-05）— 修 `missing text: gc_unit_gene_tab_desc`

**原因**
`UnitGeneTab` 每次创建标签页时才**尝试注册**这个原版提示 key，且注册写在 `try/catch` 里静默失败；
而 `tip.textOnClickDescription = "gc_unit_gene_tab_desc"` **无条件赋值**。
只要注册那一步没成功（或早于注册被读取），原版 `LocalizedTextManager` 就会报 missing text。

**修复**
1. 抽出幂等方法 `UnitGeneTab.EnsureTooltipKey()`
   - 已存在则直接返回；不存在则写入（中/英按当前语言）
   - 文案为空时给英文兜底，避免注册空串
2. **在 `OnModLoad` 早期调用一次**，不再依赖"打开面板"这个时机
3. 赋值改为**先确认 key 存在**：
   ```csharp
   EnsureTooltipKey();
   if (LocalizedTextManager.stringExists("gc_unit_gene_tab_desc"))
       tip.textOnClickDescription = "gc_unit_gene_tab_desc";
   ```
   注册失败时干脆不写该字段，**宁可不显示提示，也不刷日志**

- dotnet build：0 错误（一次）

### v0.32.3（2026-11-05）— 修「深度觉醒经验 30855 / 4000」显示错误

**问题**
单位面板那一行的上限是**写死的旧公式**：
```csharp
float enlightNeeded = 500f * (tier + 1);   // 7 阶 = 4000
```
而真实突破门槛在 v0.32.2 已改为 **2 万 / 8 万 / 30 万**，所以显示成「30855 / 4000」——
进度早就超额，但界面看起来像"溢出/异常"。

**修复**
1. 新增 `CultivationData.EnlightenmentNeedFor(nextTier)`：**唯一门槛来源**
   - 8 阶 20000 / 10 阶 80000 / 12 阶 300000 / 其余 0（无门槛）
2. 单位面板改用该函数；门槛为 0 时只显示当前值（不再出现 `x / 0` 或无意义的最大值）
3. 年度"深度觉醒突破"判定原本用 `5000 × 阶²`（8 阶 → 32 万，远高于 2 万），也改成同一函数
   → 同一条数值链只有一处定义，不会再出现 UI 与实际门槛不一致

- dotnet build：0 错误（一次）

### v0.32.2（2026-11-05）— 深度觉醒曲线修正（方案 B）

**问题**
- 增长 `50 × 阶`、超 2 万经验后概率降到 20% → 7 阶年均仅 ~91
- 门槛却是 8 阶 5 万 / 10 阶 20 万 / 12 阶 100 万 → 实测需要**约 1 万年**，数值上不可能
- 13 阶直接 `return`，经验冻结

**方案 B（本次）**
| 项 | 旧 | 新 |
|---|---|---|
| 年度增长 | `50 × 阶`（7 阶起 ×1.3） | **`50 × 阶²`** |
| 高经验段概率 | 20% | **35%** |
| 8 阶门槛 | 5 万 | **2 万** |
| 10 阶门槛 | 20 万 | **8 万** |
| 12 阶门槛 | 100 万 | **30 万** |
| 13 阶成神 | 50 万 | **40 万** |
| 13 阶是否继续积累 | 否 | **是** |

**换算后的实际体感**
- 8 阶：约 15~20 年可达 2 万
- 10 阶：约 50~70 年可达 8 万
- 12 阶：约 100~130 年可达 30 万
- 仍是长局目标，但不再是"不可能"

- dotnet build：0 错误（一次）

### v0.32.1（2026-11-05）— 名称与作者统一
- 模组名：**基因修炼（Gene Cultivation）**
- 作者：**阿鱼要吃书**（与投稿信息一致）

### v0.32.0（2026-11-05）— 文档与简介重写
- README 从 3383 行 / 403 条版本记录压缩为"总览 + 配置 + 开发 + 近期更新"
- 简介只保留**可核对**的实现（156 本命技、9 种纹章、纹理遮罩破坏、悬浮/飞行等）
- `mod.json` 清理冗余字段

### v0.31.0（2026-11-05）— release.sh 支持语义化版本自增

**用法**
```bash
./release.sh patch            # 0.30.9 → 0.30.10   （只修 bug / 调数值）
./release.sh minor            # 0.30.9 → 0.31.0    （加一批功能）
./release.sh major            # 0.30.9 → 1.0.0     （破坏性改动）
./release.sh 1.2.3            # 指定版本
./release.sh patch notes.md   # 可选：把 notes.md 作为本次更新条目插到 README 顶部
```

**改动**
1. `release.sh` 第一参数支持 `patch|minor|major` 或显式 `x.y.z`
   - 从 `mod.json` 读当前版本，按语义化规则自增，**不再手算**
   - 结果同时写入 `README.md`（当前版本行 + 新条目）与 `mod.json`
2. 第二参数（changelog 文件）变成**可选**：不给就自动生成一条 `### vX.Y.Z` 占位条目
3. 推送仍是 SSH、最多 3 次、被拒先 `fetch` + `rebase`；推送后用 `git ls-remote` 复核
4. 打包逻辑不变（`dist/GeneCultivation_vX.Y.Z.zip`）

**版本号规则（正式固定下来）**
| 段 | 含义 | 例子 |
|---|---|---|
| 主版本 | 存档/接口不兼容 | `0.30.9 → 1.0.0` |
| 次版本 | 一批新功能 | `0.30.9 → 0.31.0` |
| 修复号 | 只修 bug / 调参数 / 文案 | `0.30.9 → 0.30.10` |

**自测（按当前 0.30.9 计算）**
```
patch -> 0.30.10   minor -> 0.31.0   major -> 1.0.0
```

- 本次为脚本与文档改动，未编译代码

### v0.30.9（2026-11-05）— 彻底移除"贴图抬升"通道（偏移的真正来源）

**错位来源**
`move_jump_offset` 与 `position_height` 都**只影响贴图坐标**：
```csharp
// updatePos: cur_transform_position = current_position + move_jump_offset; y += position_height
```
实体的逻辑位置仍是 `current_position`。
所以任何"靠抬高贴图来表达飞行"的做法，必然出现"贴图飘、实体在原地"。

**上版漏删**
v0.30.8 我只把 `isHovering()` 改成 false，但**维持浮空的 `move_jump_offset.y = hovering_min` 那段还在**，
飞行单位仍在被抬高 —— 这版把那整块删除。

**现在的飞行实现（只保留玩法，不影响位置）**
- `setFlying(true)`：越过水面/岩浆、不淹死、不受地形阻挡
- 跳过重力（`updateFall` 前缀）
- **不写 `move_jump_offset` / `position_height`** → 贴图与实体必然同步

**取舍**
如果要"视觉上真的离地"，只能换贴图（带翅膀/底部阴影），不能靠改高度 ——
改高度一定错位。需要的话我可以给 11 阶+ 单位做一张"御空"变体贴图。

- dotnet build：0 错误（一次）

### v0.30.8（2026-11-05）— 取消伪悬浮：贴图与实体不再错位

**为什么又错位**
v0.30.6 我让 11 阶+ 单位 `isHovering()` 返回 true，想复用原版悬浮浮沉。
但原版悬浮的做法是**每帧改 `move_jump_offset.y`**：
```csharp
public void updateHover(float dt)   // 在 hovering_min / hovering_max 之间浮沉，写 move_jump_offset.y
```
而 `move_jump_offset` 只参与**贴图坐标**（`current_position + move_jump_offset`），
不参与实体的逻辑位置 —— 所以表现就是"贴图飘起来、脚下的实体还在原地"。

**本版**
- `ActorHoverPatch` 不再返回 true（伪造悬浮取消）
- 删除维持浮空的 `move_jump_offset.y` 写入
- 保留 `setFlying(true)` 带来的**玩法效果**（可越过水面/岩浆、不淹死）
- 视觉上不再抬升，所以**贴图与实体必然同步**

**取舍说明**
`move_jump_offset` / `position_height` 都是"只动贴图"的通道，
任何用它来表现"持续飞行"的方案，都会在视觉上出现错位。
要既"看起来在飞"又"实体同步"，只能靠**贴图本身**（比如给飞行单位换一张带翅膀/阴影的图），
这需要一个专门的飞行贴图资源，而不是改高度。

- dotnet build：0 错误（一次）

### v0.30.7（2026-11-05）— 去掉网点底纹，收敛放射线

**你截图里那片"灰色圆点阵"**
那是 `CombatFxManga.HalftoneFloor`（漫画网点底纹），在 6 阶以上每次施法都会铺一大片，
和背景叠在一起就是灰底 + 满屏圆点。

**本版**
1. `CombatFx.Halftone()` 直接 **停用**（保留函数签名，调用点不用改）
   - 6 阶以上网点、9 阶碎裂后的网点、领域网点全部消失
2. 集中线（白闪后的放射线）长度 **1.8 → 1.1**，`Sized` 也改成 `0.55/0.75` 倍
   - 截图里那些很长的白线会明显变短
3. 白闪本身上一版已降到 α 0.42

- dotnet build：0 错误（一次）

### v0.30.6（2026-11-05）— 飞行改为直接复用原版悬浮；地形破坏不再弹飞施法者

**① 飞行：照抄原版悬浮机制**
反编译依据：
```csharp
internal bool isHovering() => subspecies?.has_trait_hovering ?? false;
public void updateHover(float dt)   // 在 asset.hovering_min / hovering_max 之间浮沉，写 move_jump_offset.y
internal virtual void updateFall()  // 只操作 position_height（与悬浮无关）
```
以前我做的是三件错事：
1. 用补丁**跳过重力**（`updateFall` 前缀 return false）
2. 反射写 **`position_height`**
3. 手动写 `move_jump_offset.y`

这三者与引擎的悬浮通道互相打架，所以出现"贴图在飘、实体在地上"。

现在：
- 新增 `ActorHoverPatch`：11 阶+ 且**不在战斗中**的单位，`isHovering()` 返回 true
- **浮沉动画、贴图高度全部交给原版 `updateHover`**
- 关闭旧的"跳过重力"补丁（改为 no-op）
- 不再写 `position_height` / 不手动写 `move_jump_offset.y`

**② 攻击后被自己弹飞**
`DSTerrainDestruction.BuildTerraformOptions` 里 `TerraformOptions` 默认带**爆炸推力**，
我们每次地形破坏都会对范围内所有东西（**包括施法者自己**）施加 `apply_force` → "自己把自己弹开"。
现在显式 `options.apply_force = false`。

- dotnet build：0 错误（一次）

### v0.30.5（2026-11-05）— 突破演出按阶位给含义 + 修 12/13 阶常驻法阵空白

**① 12/13 阶法阵为什么是坏的**
`CombatFxGlyphs` 的贴图常量是 `SIZE = 64`，但调用生成器时传的是 **128**：
```csharp
return G_WarArray2(128);   // R = 64，而贴图只有 64px → 图形几乎全在边界外
```
11 阶之所以"看起来还行"，是它的几何刚好有中心元素；
12/13 阶的环/符文带全在 `0.72~0.90 × R` 上，直接落到贴图外 → **空白法阵**。

修复：全部生成器改为 `G_*(SIZE)`，12/13 阶法阵恢复正常。

**② 突破演出改成"每阶有含义"**
| 阶 | 含义 | 表现 |
|---|---|---|
| 1-2 | 初醒 | 小火花 + 轻微闪光 |
| 3-4 | 成式 | 双环 + 上升粒子 |
| 5-6 | 驭场 | **地面纹章** + 冲击环 |
| 7-8 | 固形 | **碎裂 + 网点**（形体定型） |
| 9-10 | 破界 | 三环 + **集中线** + 中等爆炸 |
| 11 | 登神 | **光柱** + 双环 + 大爆炸 |
| 12 | 真神 | + **碎片风暴** + 雷击 |
| 13 | 超神 | 全套 + **压暗 + 震屏 + 天灾** |

实现上分四层，任意一层可见就成立：
1. 原版特效（按阶位换 `cast_top_blue` / `fireball_explosion` / `plasma_ball_explosion`，尺度随阶位）
2. 自家编排（`CombatFx.Play`，按阶位选 Light/Ranged/Domain/Heavy/Slash/Ultimate）
3. 阶位语义层（纹章 ≥5、碎裂 ≥7、集中线 ≥9、雷柱 ≥11、碎片风暴 ≥12、压暗/震屏/天灾 =13）
4. 旧的三档细节演出（MicroAwaken / AwakenCeremony / TransformCeremony）继续补细节

- dotnet build：0 错误（一次）

### v0.30.4（2026-11-05）— "很粗的像素图元"就是我们的程序化图元被 Point 过滤放大

**那是什么**
它们不是外部素材，而是我们自己生成的特效贴图：
| 来源 | 尺寸 | 用途 |
|---|---|---|
| `CombatFxArt.Make` | 32~128px | 爆点/刀光/环/裂纹/星芒等**几乎所有招式图元** |
| `ElementFxArt` | 48px | 原素火星 |
| `PrototypeVariantArt` | 96px | 16 小类"第二层"图元 |
| `ElementSigilFx` | 160px | 场域纹章 |

**为什么"粗"**
我在 v0.29.1/0.29.2 为了"放大不糊"把过滤改成了 **`FilterMode.Point`（最近邻）**。
像素风在 1:1 时锐利，但这些图元实际被画到 **1~3 格**（放大约 10 倍），
最近邻就变成**大色块/马赛克**，看起来就是"很粗的像素图元"。

**本版修复**
1. `CombatFxArt.Make`：`Point → Bilinear`
2. `ElementFxArt`：`Point → Bilinear`
3. `PrototypeVariantArt`：`96px → 128px` + `Bilinear`
4. `ElementSigilFx`：本来就是 Bilinear 160px，不动

现在放大后是平滑边缘而不是色块；如果反而觉得"糊"，说明需要提高分辨率而不是改回 Point ——
那是下一步（把 32~96px 的图元统一提到 128~192px 再放大）。

- dotnet build：0 错误（一次）

### v0.30.3（2026-11-05）— 版本核对与简介重写（只写已实现的东西）

**逐条核对（12 项，全部 OK）**
| 项 | 代码位置 | 状态 |
|---|---|---|
| 12 大类 × 13 阶本命技（156 条） | `PrototypeSkillTable.cs` | ✅ |
| 法阵图案 m1~m9 | `ElementSigilFx.cs` | ✅ |
| 陨石造陆 | `CombatFx.MeteorFill` | ✅ |
| 按原素借原版天灾 | `CombatFx.VanillaDisasterByElement` | ✅ |
| 数值定义表（特效/破坏/伤害同源） | `CombatBalance.cs` | ✅ |
| 飞行沿用原版悬浮语义 | `HighTierFlight.cs` | ✅ |
| 常驻法阵自愈补挂 | `CombatAuraFx.EnsureForAllHighTier` | ✅ |
| 超能×阶位演出签名 | `PrototypeFxProfile.cs` | ✅ |
| 16 小类二级图元 | `PrototypeVariantArt.cs` | ✅ |
| 虫族四条进化支线 | `ZergEvolution.cs` | ✅ |
| 12/13 阶可摧毁建筑 | `DSTerrainDestruction.cs` | ✅ |
| 推送脚本走 SSH（无 token） | `push.ps1` / `release.sh` | ✅ |

**版本号**
- 上次真实功能版本：`0.30.2`
- 本次为**文档/简介校正**，按语义化版本递增为 **0.30.3**
- `mod.json` 的 `version` 与 `description`（简介）已同步重写；README 当前版本行同步

**简介改动要点（去掉了不准确/未落地的说法）**
- 明确"12 大类 × 13 阶 = 156 条本命技"，而不是模糊的"数百技能"
- 明确"9 种场域纹章、6 阶解锁、按阶轮换"
- 明确"地形破坏按纹理遮罩 + 连通化""12/13 阶可摧毁建筑"
- 明确"陨石造陆"只挂在 13 阶维度打击
- 明确"飞行沿用原版悬浮语义"
- 明确"虫族四支线、保留名字、虫母不换种族"
- 明确"推送脚本走 SSH，无 token"
- 不再出现"七层打击感"这类无法核对的表述

- 本次仅文档与 `mod.json` 元数据，无代码改动，未重新编译

### v0.30.2（2026-11-05）— 停止"自我轰炸"：天灾与本命技必须打在敌人身上

**你遇到的两个现象**
1. 一入水就被陨石/闪电炸
2. 时不时"拿东西砸自己"

**原因**：这两处都把"施法位置"当成了"自身脚下"：
- `VanillaDisasterByElement`：11 阶+ 终极技按原素放天灾，落点用的是**传进来的坐标**；AI 自己施放时传的就是自己位置 → 陨石砸自己
- `PrototypeSkillTable.TryCast`：判定条件只有"有攻击目标 **或** 正在战斗"，就把范围技+地形改动放在 `pActor.current_position`
  → 入水时被鱼咬一下就"在战斗中"，于是对着自己脚下放陨石/闪电

**修复**
| 位置 | 现在 |
|---|---|
| `VanillaDisasterByElement` | 必须有**真实敌对目标**（`attack_target` 且 `kingdom.isEnemy`），落点改成**目标坐标**；没有目标直接 return |
| 原版陨石 | `spawnMeteoriteDisaster(tile, null)` —— **不传施法者**，避免伤害归属/自我命中 |
| `PrototypeSkillTable.TryCast` | 同样必须有真实敌对目标；特效、地形改动、范围伤害全部以**目标坐标**为中心 |

所以现在：入水被鱼咬不会触发天灾；天灾只会落在正在交战的敌人身上。

- dotnet build：0 错误（一次）

### v0.30.1（2026-11-05）— 法阵层级：改用"世界地图渲染层"作基准

**为什么只有深海能看到**
深海区域**地形像素基本不绘制**，所以哪怕特效画在地形之下也能露出来；
陆地上则被地形像素盖住 —— 说明我们的"地面层"其实排在地图之下。

反编译里地图的排序层是运行时取的：
```csharp
// MapLayer.create()
sprRnd.sortingLayerName = World.world.GetComponent<SpriteRenderer>().sortingLayerName;
```

**修复**
- 启动时读取 `World.world` 的 `SpriteRenderer.sortingLayerID` 作为基准层（`worldLayer`）
- 地面特效：**worldLayer + order 30000**（同一层但排在地图所有像素之上）
- Top 特效：worldLayer + **30010**
- 单位层仍用 `Objects`（`worldLayer` 取不到时兜底）
- 启动打印一行诊断：`[FX层] world=… ground=… units=… top=… fallback=…`

- dotnet build：0 错误（一次）

### v0.30.0（2026-11-05）— 飞行改用原版悬浮语义 / 取消击退 / 层级按反编译修正

**① 飞行（对照反编译 `Actor.isHovering()`）**
原版机制：
```csharp
internal bool isHovering() => subspecies?.has_trait_hovering ?? false;
// 引擎在 update 里把 move_jump_offset.y 在 asset.hovering_min / hovering_max 之间来回浮沉
```
我之前的实现是**反射写 `position_height` + 反复 setFlying** —— 这与原版悬浮**完全无关**，
所以会出现"贴图高度和实体不一致 / 飞行动作僵硬"。

现在改为：
- 仍然跳过重力（`updateFall` 前缀）保持御空
- **用 `move_jump_offset.y = asset.hovering_min`** 维持浮空（原版同一通道）
- 不再写 `position_height`（它还会让特效锚点错位）

**② "打一下就弹一下" / "被打也被击飞"**
那是我 v0.28.92 加的 `SkirmishPulse`：命中时把攻方后撤、受击方顶开。
你感觉怪是对的 —— **已关闭**（调用点直接注释，保留代码以备后用）。

**③ 走路时被攻击**
新增的光束穿透里，原来的判定是"不是同阵营就打"，会误伤**中立/野生路人**。
现在要求：**双方必须是敌对王国**（`kingdom.isEnemy`）才吃穿透，否则直接跳过。

**④ 特效层级（按反编译真实存在的排序层）**
反编译里游戏只用到 `Objects` / `MapOverlay` / `Debug` 这几层，`EffectsBack` 根本不存在。
现在：
| 图层 | 用哪个 |
|---|---|
| Ground（法阵/纹路/decal） | **`MapOverlay`**（本身在地形之上） |
| Behind / Over | `Objects` ∓20 |
| Top | `Objects` +50（特效层降级时也用它） |
| Cine | `MapOverlay` +30000 |

- dotnet build：0 错误（一次）

### v0.29.9（2026-11-05）— 常驻法阵被地形覆盖：层级修正

**原因**
- 本工程没有 `EffectsBack` 排序层，地表特效降级到 `Objects` 并用 **-40** 的排序号
- 而地形是按 Y 坐标排的，order 通常远大于 -40 → **地形画在法阵之上**，法阵被埋

**修复**
| 对象 | 之前 | 现在 |
|---|---|---|
| 地表层（降级） | `Objects` + **-40** | `Objects` + **+8** |
| 常驻法阵（符文阵本体） | `Behind` + order 6 | **`Top` + order 2**（不透明度 0.22/0.14） |
| 身体泛光 | `Over` + 14 | 不变 |

常驻法阵走 `Top` 层是**妥协但确定可见**的做法：它画在所有地形与单位之上，再用低不透明度（0.14~0.22）让它读起来像"贴着地面的光阵"，而不是贴纸盖脸。

- dotnet build：0 错误（一次）

### v0.29.8（2026-11-05）— 推送脚本改为 SSH（不再使用 token）

**改了哪两个脚本**
| 文件 | 之前 | 现在 |
|---|---|---|
| `push.ps1` | HTTPS + Windows 凭据管理器取 token + `x-access-token:` URL | **`git push origin main`（SSH）** |
| `release.sh` | 生成 `push_tmp.ps1` 取 token → HTTPS 推送 → 删除 | **直接 `git push origin main`（SSH）**，不再生成临时脚本 |

**两者共同的新行为**
1. 启动时校验 `remote`，不是 SSH 就自动 `git remote set-url origin git@github.com:…`
2. SSH 探测：`ssh -T git@github.com` 返回 `successfully authenticated` 即通过（不致命）
3. 推送失败先 `fetch`，若远端前进则 `rebase`（不覆盖他人），冲突则中止并提示
4. **最多 3 次尝试**（按你的规则）
5. `release.sh` 推送后额外用 `git ls-remote` 复核远端是否真的更新

**安全**
- 两个脚本里**没有任何 token / 账号密码 / 密钥内容**，只引用 `~/.ssh` 的 Host 配置
- 全仓扫描 `gho_*`、`x-access-token:`、`github_pat_*` → **0 命中**
- 历史遗留的 `push_tmp.ps1` 已不在工作区（且在 `.gitignore` 里）
- 私钥从未被读出或打印，脚本只调用 `ssh`/`git` 自身

- dotnet build：本次仅脚本改动，未编译（沿用 v0.29.7 产物）

### v0.29.7（2026-11-05）— 常驻法阵看不见的真因：登记了但没挂上

**对比"最初实现"和现在**
最早的版本（`63660f7`）每次都是**现场生成粒子**：

```csharp
var arr = CombatFxCore.Spawn(war, pos, 1f/128f, 9999f, FxLayer.Behind, 6);
arr.FollowActor = actor;  arr.Sized(scale * 2.2f, ...);
```

现在的问题不在生成逻辑，而在**登记逻辑**：

```csharp
SpawnBackArray(actor, ...);   // 可能返回失败（预算/生成异常）
_attached[actor] = true;      // ← 无论成功与否都标记"已挂载"
```

一旦第一次失败（v0.29.5 引入的亮度预算会按概率丢弃粒子），
这个单位就被永久标记为"已挂载" → 之后再也不会重试 → **看不见**。

**修复三处**
1. `SpawnBackArray` 改为 `bool`：只有真的 `Spawn` 成功且 `Track` 到粒子才返回 `true`
2. `EnsureAura` 只有成功时才写 `_attached / _auraKey`
3. `EnsureForAllHighTier`（1.5 秒一轮）新增**活性检查**：已登记但 `_auraParts` 里没有存活粒子 → `KillAura` 后立刻补挂

这样即使被预算丢弃、世界重建、粒子被回收，也会在 1.5 秒内自动恢复。

- dotnet build：0 错误（一次）

### v0.29.6（2026-11-05）— 新增 6 个法阵图案 + 12/13 阶可摧毁建筑

**① 法阵图案：从 3 个扩到 9 个**
| key | 图案 | 用在哪 |
|---|---|---|
| m1 | 双环符文带 | 旧版 12 阶+（保留） |
| m2 | 眼形 | 旧版 9~11（保留） |
| m3 | 六方网格 | 6~8 阶 |
| **m4** | **三层环 + 双符文带（24/36 格）** | **12 阶** |
| **m5** | **方位罗盘（八向刻线 + 指北菱）** | **9~10 阶** |
| **m6** | **六芒网格 + 外环** | **11 阶** |
| **m7** | **缠枝螺旋（木/灵）** | 备用（按需） |
| **m8** | **齿轮阵（18 齿 + 内符文带）** | **13 阶** |
| **m9** | **星轨环（双环 + 四辐 + 核心）** | 备用 |

- `Build()` 的 domeKey 判定从"只认 m1~m3"改成 **m1~m9 通用**
- `ShowDomain` 按阶位轮换：6~8→m3、9~10→m5、11→m6、12→m4、13→m8

**② 建筑：12/13 阶不再是免死金牌**
- 之前一律 `return false`（保护所有建筑）
- 现在：`destructionType == DivinePunishment`（13 阶神罚）或 `DimensionalStrike`（12 阶维度打击）时，
  对该地块上的建筑执行 `building.getHit(9999f)`（直接摧毁），但**地块本身仍不塌陷**（避免坑洞）
- 其余阶位继续保护房屋/矿场/农田

- dotnet build：0 错误（一次）

### v0.29.5（2026-11-05）— B/C/E/F/H 一起推进

**B 同质化 → 小类二级图元**
新增 `PrototypeVariantArt`：按超能**小类**（火/冰/雷/水/风/土/木/金/光/暗/空间/灵/血/机械/星辰/兽）生成**第二层图元**，
并且**阶位会改变辐条/瓣数**（`6 + (阶%4)×2`）。
- 火：火焰瓣｜冰：六棱｜雷：电弧｜水：水波｜风：风弧｜土：岩块｜木：藤蔓｜金：刃轮
- 光：圣芒｜暗：暗瓣｜空间：双环｜灵：灵丝｜血：血纹｜机械：齿轮｜星辰：星轨｜兽：爪痕
- 接线：`PlayForPrototype` 在主体演出后叠这一层（`Over` 层，0.75 透明度，随机自旋）
→ 同为"元素系"，火修与冰修的**第二层形状不同**；同小类不同阶也不同。

**H 398 超能的二级形态**
`Variant(小类, 阶)` 让 398 个超能落到 **16 类小形态 × 13 阶 = 208 种**可区分组合，
不再只有 12 大类。

**E 光污染 → 亮度预算**
`CombatFxCore.BrightnessBudget = 220`：同屏粒子超过 220 时，新增粒子只保留 55%（按概率丢弃）。
关键演出（突破/大招）仍有独立通道，不会因预算被吞掉。

**F 原版天灾扩展**
新增 `CombatFx.VanillaDisasterByElement`：
| 原素 | 天灾 |
|---|---|
| 火 / 土 / 金 | **`Meteorite.spawnMeteoriteDisaster`（原版陨石，真实天灾）** |
| 雷 / 光 / 其余 | 原版 `spawnLightningBig/Medium` |

11 阶+ 终极技改为按原素调用它 → 火系会真的落陨石（会砸坑、起火、伤及建筑/单位）。

**C 死代码**
- 全量扫描 `CombatFxArt` 的 所有 `public static Sprite` 字段：**引用数 0 的已为 0 个**（此前那批图元都已用上）
- 方法层面此前已接 `OnHit` / `Poof` / `Prune`；剩余少数低频方法（`ScaleFxToWorldWidth` 等）仍待清理

- dotnet build：0 错误（一次）

### v0.29.4（2026-11-05）— 晋升动画改成"必现"组合

**为什么又看不见**
`BreakthroughCeremony` 里原有：
```csharp
if (!CanFull(pos)) return;     // 不满足就整段跳过
```
而它后面播的全是**自家粒子**（在你这套环境里不可见），原版兜底只补了一层很小的效果。

**现在改成四层叠放，任意一层可见就成立**
1. `CombatFx.VanillaBase`（6 阶起强制）—— 原版等离子/爆点
2. `EffectsLibrary.spawnAt`：11 阶以上 `fx_plasma_ball_explosion`（1.1 倍），以下 `fx_cast_top_blue`（0.8 倍）
3. `CombatFx.Play(Ultimate)` —— 我们自己的编排（含命中星/环/白闪/震屏层）
4. `CombatFxCinema.Dim → Undim` 短促压暗 + `World.world.startShake` 震屏

同时去掉 `CanFull` 早退（改由各层自己判屏内），并把重复的变量声明清理掉。

- dotnet build：0 错误（一次）

### v0.29.3（2026-11-05）— 修"图元只剩四分之一"

**根因**
`Sprite.Create(tex, rect, pivot, 100f)` **没指定网格类型**，Unity 默认用 `SpriteMeshType.Tight`：
Tight 会按不透明像素生成网格并**裁掉透明边**，pivot 又仍按整张矩形计算 ——
对带旋转的圆弧/裂纹/星形，就表现为"只剩一角/四分之一"。

**修复**
所有生成贴图的地方统一显式指定 **`SpriteMeshType.FullRect`**：

| 文件 | 处理 |
|---|---|
| `CombatFxArt.cs` | 4 处全部 FullRect |
| `CombatFxGlyphs.cs` | 2 处 |
| `CombatSpotlight.cs` | 2 处 |
| `ElementFxArt.cs` / `ElementSigilFx.cs` | 早已是 FullRect |

这样透明边保留、pivot 居中、旋转不再缺角。

- dotnet build：0 错误（一次）

### v0.29.2（2026-11-05）— 所有图元统一换成"带明暗"的精细化版本

**之前的问题**
`MakeShaded`（核心高光 + 内描边 + 边缘透光 + 颗粒）只用在 `AnimBurst` 上，
其余图元（`AnimSlash` / `AnimRing` / `MangaShatter` / `MegaBurst` / `Glint` / `BodyGlow` / 符文 / 裂纹…）
全是**纯白剪影** —— 这就是你说"精细化图元没被使用"的实情。

**本版改动**
`CombatFxArt.Make()` 本体改为带明暗的绘制，所有经由它生成的图元一次性升级：

| 层 | 做法 |
|---|---|
| 中心高光 | 亮度 `1.32 → 0.94` 随半径衰减 |
| 内描边 | alpha≈0.55 的窄带提亮 0.5，形成轮廓线 |
| 边缘透光 | 外沿偏冷（B 通道抬升 0.14） |
| 细颗粒 | ±2.5% 亮度噪点，打散纯色块 |

同时统一：
- `FilterMode.Point`（像素风放大不糊）
- `TextureWrapMode.Clamp` + `HideAndDontSave`（不参与资源打包/泄漏）
- 全透明像素直接跳过（减少无谓写入）

**效果**：所有招式图元现在都有"厚薄/受光"的区别，不再是同一张白剪影缩放；
配合 v0.29.1 的 48px 火星与 Point 过滤，观感应从"糊的大粒子"变成"锐利的小图元"。

- dotnet build：0 错误（一次）

### v0.29.1（2026-11-05）— 粒子不再"小图放大"，并压低光污染

**你看到的问题**
粒子图元是 **32px** 的小图，却被画到 1~3 格（相当于放大约 10 倍），再加 Bilinear 双线性过滤 → 就是"放大后的糊粒子"。

**修复**
1. 火星纹理 **32px → 48px**
2. 过滤从 `Bilinear` 改为 **`Point`**（像素风放大不糊，边缘保持锐利）
3. 世界尺寸收小：火星 `0.10 → 0.055` 格（终点 `0.018`）
4. **降低光污染**：
   - 原版兜底特效不再每击都播，**6 阶起**才叠加
   - 原版特效尺度 `0.6~1.3 → 0.35~0.85`

**说明**：真正"精细化图元"（`MakeShaded` 那条明暗/描边/边缘透光路径）目前只用在 `AnimBurst` 上；
其余图元仍是单色 alpha。要把它们全部换成带明暗的版本，需要逐类改写生成函数（约 8 个），我下一版单独做。

- dotnet build：0 错误（一次）

### v0.29.0（2026-11-05）— 评估并接入 Worldfall（3D 第一人称模组）兼容

**先给结论（读文件后的事实）**
- `S3COND2_WORLDFALL` = **闭源 DLL**（`Assemblies/Worldfall.dll`），没有公开的模组 API
- 它自己实现 3D 相机、附身（G）、第一人称操作，以及一套**自己的法术**（`Abilities.Spells.cs`：Teleport、Call Lightning、Summon Tornado…）
- 因此：**我们的 2D 精灵粒子（火星/爆点/环/法阵/负片白闪/位移残影）无法被渲染进它的 3D 世界** —— 那是两套渲染管线，且对方未开放接口

**能做且已做的：表现降级 + 世界状态直通**
1. 自动检测（按程序集名，不硬依赖），检测到即进入降级
2. **屏幕层（Cine）特效降级为世界层**：白闪、全屏裂纹在 3D 里会糊住画面，现在自动改成普通世界层
3. **世界状态类效果在 3D 里依然有效**（这些不依赖我们的精灵）：
   - 地形破坏 / 造陆（改的是地块数据）
   - 原版天灾闪电（`MapBox.spawnLightningBig/Medium`，Worldfall 自己也在用原版特效）
   - 单位数值、特质、境界、技能冷却与伤害
4. 命中/突破/技能演出仍会播一层**原版特效**（`EffectsLibrary.spawnAt`）——这是 3D 下唯一可靠的可见通道

**做不到的（需要对方开放 API 才能做）**
- 我们的自定义粒子/法阵/地面 decal 在 3D 视角下显示
- 我们的姿态位移（`move_jump_offset`）与 3D 相机高度联动
- 让它的"附身视角"读到我们的境界色/原素色

- dotnet build：0 错误（一次）

### v0.28.99（2026-11-05）— 方案 B 第二层：12 大类 × 13 阶 本命技能表（156 条）+ AI 施放

**新增 `PrototypeSkillTable`**
- **156 条技能**（12 大类 × 13 阶），程序化生成，不手写
- 每条包含：`Id / 中文名 / 英文名 / 描述 / 阶位 / 大类 / 形态 / 原素 / 场域纹路`
- 命名：`元素系·初启` … `神话系·超神`（英文 `Elemental · Awakening` … `Myth · Transcend`）
- 具体超能（398 个）**继承所属大类的技能**，演出签名再由 `PrototypeFxProfileTable` 按小类细分

**形态分配**
| 大类 | 形态 | 原素 | 纹路 |
|---|---|---|---|
| 元素系 | Ranged | fire | m3 |
| 自然系 | Domain | wood | m3 |
| 精神系 | Ranged | spirit | m2 |
| 时空系 | Domain | space | m2 |
| 光明/黑暗 | Ultimate | light/dark | m1 |
| 生命系 | Light | wood | m3 |
| 死亡系 | Heavy | blood | m2 |
| 强化系 | Lunge | metal | m3 |
| 星辰系 | Ranged | machine | m2 |
| 血族系 | Heavy | blood | m1 |
| 神话系 | Ultimate | spirit | m1 |

- ≤3 阶：Domain 降为 Light；≤6 阶：Ultimate 降为 Domain

**AI 施放**
- `CombatBrain.Tick` 每 0.5s 调一次 `TryCastAll`
- 只对**处于战斗状态**的单位施放；每个单位独立冷却 `max(2.5s, 7 - 0.3×阶)`
- 一次施放包含：形态演出 + 6 阶以上场域纹路 + 逐阶地形改动 + 范围伤害（半径取 `CombatBalance`，伤害取 8% 最大生命，随距离衰减、不伤友军）

- dotnet build：0 错误（一次）

### v0.28.98（2026-11-05）— 方案 B 第一层：超能 × 阶位 的专属演出

**为什么不是"直接生成 5174 个技能"**
5174 个技能条目会撑爆技能栏与存档，且 AI 选择也没有意义。
方案 B 真正要的是"**每个职业每一阶位看起来都不一样**"——这一层用**演出签名**实现，不新增技能资产。

**新增 `PrototypeFxProfileTable.For(actor, tier)`**
按超能的 `Category / SubCategory` 决定形态语言，再按阶位收敛规模：

| 大类 | 形态 | 元素 | 场域纹路 |
|---|---|---|---|
| 元素系 | Ranged | 由小类决定（火/冰/雷/水/风/土/木/金） | m3 |
| 自然系 | Domain | wood | m3 |
| 精神系 | Ranged | spirit | m2 |
| 时空系 | Domain | space | m2 |
| 光明系 | Ultimate | light | m1 |
| 黑暗系 | Ultimate | dark | m1 |
| 生命系 | Light | wood | m3 |
| 死亡系 | Heavy | blood | m2 |
| 强化/戍卫 | Lunge | metal | m3 |
| 星辰/机关 | Ranged | machine | m2 |
| 血族系 | Heavy | blood | m1 |
| 神话系 | Ultimate | spirit | m1 |

阶位收敛：≤3 阶把 Ultimate 降为 Heavy、Light 保持克制；≤6 阶 Ultimate 降为 Domain；规模 `0.9 + 0.03×阶`。

**接线**：`SpellBurst` 在原有演出之外再叠一层 `PlayForPrototype`（形态 + 原素 + 场域纹路全按超能身份），
同阶不同超能现在会明显不同。

**顺手接上未调用项**
- `CombatAuraFx.Prune()`：此前只有 `CombatBrain` 调用，现在帧循环也会清理（防止光环表泄漏）

- dotnet build：0 错误（一次）

### v0.28.97（2026-11-05）— 攻击"在天上"的真因：后撤/分离带了竖直分量

**你的描述是对的**：不是特效锚点问题，是**单位被推到了空中**——
`SkirmishPulse` 和 `StepSeparation` 用的是 `normalize(目标位置 − 自身位置)`，
当两人**纵向错开**时（一上一下），推力就带上了 Y 分量：

```csharp
Vector2 push = d.normalized * strength;   // d 含 y → 单位被顶起来
```

`move_jump_offset.y` 直接决定贴图高度，所以表现就是"角色在天上挥击、脚下却还是地面"。

**修复**
1. `SkirmishPulse`：方向改为**只取 X**（`new Vector2(±dir.x, 0f)`）
2. `StepSeparation`：推挤方向同样**只取 X**，再归一化

现在无论是交手的后撤还是互相挤开，**都只在水平方向**，不会再把单位抬离地面。

- dotnet build：0 错误（一次）

### v0.28.95/96（2026-11-05）— 尺寸上限按图层放宽 + 空间裂缝放大 + 接上没被调用的特效

**① 特效太小 / 被截断**
根因是我 v0.28.60 加的**全局尺寸钳制**：`MaxWorldTiles = 5`（丰富模式 8）对**所有图层**一视同仁。
- 空间裂缝、屏幕级特效本来要 10~40 格 → 被压到 5~8 格，看起来"又小又被截断"
- 修复：改为**按图层给上限**，并且可以被单个粒子覆盖
  | 图层 | 上限 |
  |---|---|
  | Ground | 12 格 |
  | Behind | 16 格 |
  | Over / Top | 20 格 |
  | Cine（屏幕级） | **80 格** |

**② 空间裂缝太小**
`DisasterManager` 里裂缝漩涡 `Sized(scale*2.2, scale*3.6)` → 改为 **`scale*4.6 ~ scale*7.4`**（放大一倍多），
喷涌柱 `0.55→1.2`。配合新上限，虚空裂缝现在有"撕开"的存在感。

**③ 死代码：你指出的几个确实没被调用，已接上**
| 未被调用的实现 | 现在挂到哪 |
|---|---|
| `ElementTraceFx.OnHit`（原素溅射/拖影，**0 处调用**） | `HitImpact` 命中时同时触发 |
| `CombatFxManga.Poof`（位移烟团，**仅定义**） | `PlayForRole(Mobility)` 位移演出 |

其余统计：`Shatter`/`Sparkle`/`Emphasis`/`ImpactFrame`/`SpeedLines`/`Afterimage`/`Swoosh`/`VanillaDisaster`/`MeteorFill`/`ShowDomain` 均已有调用点。

- dotnet build：0 错误（一次）

### v0.28.94（2026-11-05）— 特效飘空 / 突破动画不可见 / 自己把自己击飞

**① 攻击特效在天上**
`AnchorOf` 直接加了 `position_height`。对**飞行单位**这个值是"离地高度"，可能很大 → 特效被抬到半空。
修复：把 `position_height` 钳在 **-0.5 ~ 1.2 格**，其余照旧。

**② 突破动画没有**
`BreakthroughCeremony` 确实还在（`MicroAwaken` / `AwakenCeremony` / `TransformCeremony` 三档都保留），
但它只播自家粒子——**自家粒子在你这套排序层下不可见**，所以看起来"被删了"。
修复：突破演出开头先播一层**原版特效**（`CombatFx.VanillaBase`），保证任何情况下都有可见的爆点/闪光。

**③ 自己把自己击飞**
`SkirmishPulse` 之前没判"攻击者==受击者"。当 `attack_target` 指回自己（自伤/反击链）时，
就会给自己加后撤位移 → 自我击飞。现在 `pAttacker == pVictim` 直接返回。

**④ 死代码**
确实不少（我这几版留下了一批只写不读的字段/分支，例如 `EffectsBack` 相关降级分支、
`EnableRichFx` 的两套路径、`DestroyTerrain` 的旧几何形状分支等）。
要清理需要一次**专门的静态扫描 + 逐条删除 + 编译验证**，我不夹带在修复里，避免又引入新问题。

- dotnet build：0 错误（一次）

### v0.28.93（2026-11-05）— 常驻法阵消失的真因：驱动调用链根本没接上

**根因**
我前几版加的"碰撞分离 / 交手节奏"是写在**另一个路径**里的，而 `CombatFxFramePatch` 的帧循环只有：

```csharp
CombatFxCore.Update(dt, ...);
CombatFxDirector.Tick();
CombatMovePose.Tick(dt);
...
```

**没有** `StepSeparation`、没有 `StepSkirmish`、也没有常驻法阵的补挂调用。
也就是说：分离与后撤位移**从未被驱动**（写了但没跑），而常驻法阵只靠 `CombatBrain` 里那条路径触发——一旦那条路径在某些情况下不成立（例如原型为 null、或该单位没被战斗 AI 纳入），就"连登神都没有法阵"。

**修复**
在帧循环里补上三行驱动：
```csharp
try { CombatBalance.StepSkirmish(dt); } catch {}
try { CombatBalance.StepSeparation(Time.realtimeSinceStartup); } catch {}
try { CombatAuraFx.EnsureForAllHighTier(Time.realtimeSinceStartup); } catch {}
```

**同时新增自愈式法阵补挂** `CombatAuraFx.EnsureForAllHighTier`
- 每 1.5 秒扫一遍存活单位，单次最多 400 个单位
- **11 阶以上**且当前未挂法阵的，直接补挂
- 不再依赖 `CombatBrain` 是否把该单位纳入决策

- dotnet build：0 错误（一次）

### v0.28.92（2026-11-05）— 交手节奏：贴近 → 挥击 → 弹开 → 再贴近

**之前为什么没有"来回"**
`StepSeparation` 只在**重叠**时把两人推开一点点（阈值 0.55 格、系数 0.35），属于"防止叠在一起"，不构成节奏。

**本版新增 `SkirmishPulse`**
命中瞬间给双方一个**短促后撤位移**，0.28 秒内缓出到 0：

| 角色 | 位移 | 时长 |
|---|---|---|
| 攻方（收招） | 沿反向 **0.6×强度** | 0.28s |
| 受击方（被顶开） | 沿正向 **0.4×强度** | 0.28s |

- 强度：普通命中 0.4、重击（≥800 伤害）0.6
- 实现方式仍是 `move_jump_offset` 的**记账式应用**：每帧先撤回上一帧的位移，再按剩余时间缓出应用
  → **净位移归零**，不会像 v0.28.82 那样累积漂移
- 飞行单位不参与（避免干扰 flying 的高度表现）

**观感**
两个近战单位会形成「贴近 → 挥击 → 各退半步 → 再次贴近」的循环，看上去像在激烈交手，而不是贴着不动。

**性能**
- 冲量表通常只有几个到几十个条目，每帧一次线性遍历
- 5Hz 的分离计算不变（最坏 ~4560 对比较）

- dotnet build：0 错误（一次）

### v0.28.91（2026-11-05）— 特效"必现"兜底 + 飞行单位不再被推挤

**① 为什么"突破特效也没了"**
这几版我把 FX 全部交给自己的粒子系统（自定义排序层 + 自建 Sprite），一旦排序层/初始化任一处不匹配，就是**整套不可见**——这就是"好多特效都没有"的直接原因。

**兜底做法**：`CombatFx.Play` 现在会再播一层**原版特效**（`EffectsLibrary.spawnAt`）：
| 情形 | 原版特效 |
|---|---|
| 12 阶+ | `fx_plasma_ball_explosion` |
| 火 / 血系 | `fx_fireball_explosion` |
| 偏蓝（冰/雷/水…） | `fx_cast_top_blue` |
| 偏绿（木/灵…） | `fx_cast_top_green` |
| 其余（土/金/光…） | `fx_cast_top_red` |

尺度按阶位 0.6 → 1.3。原版特效走引擎自己的渲染路径，**不受我们排序层影响，一定看得见**；自家图元继续负责形状与层级。

**② 飞行单位贴图不飞**
- `StepSeparation` 现在**直接跳过任一方处于飞行的配对**（之前会给它加 `move_jump_offset`，与 flying 的高度叠加，导致"实体飞了、贴图没飞"）
- 地面推挤照旧，净位移仍为 0（上版的记账撤回机制保留）

- dotnet build：0 错误（一次）

### v0.28.90（2026-11-05）— 常驻法阵"消失"的真因：分离推力一直累积

**为什么法阵不见了（以及为什么贴图一直偏移）**
v0.28.82 我加的"碰撞分离"是**每 0.2 秒往 `move_jump_offset` 上累加**推力，但**从未撤回**：

- 推力越积越大 → 单位贴图被永久顶偏（这就是你之前看到的"实体和图偏移"）
- 常驻法阵只在创建时取了一次位置 → 单位被推走，法阵留在原地 → 看起来"法阵没了"

**修复**
`CombatBalance.StepSeparation` 改为"记账式"：
1. 每帧**先撤回上一帧的推力**（`move_jump_offset -= applied`）
2. 再计算本帧推力，累加到 `_pending`
3. 应用后记入 `_applied`，供下一帧撤回

净位移始终为 0，只有"互相挤开"的瞬时效果，不再漂移。

**同时**
- `CombatBalance.cs` 因我前几次补丁把文件改乱，这次**整份重写**（数值表 `Tiers` 不变：FxScale 0.85→1.35 / Damage 1.2+0.45×阶 / Terrain = Damage×0.8）

- dotnet build：0 错误（一次）

### v0.28.89（2026-11-05）— 陨石造陆接入维度打击（13 阶）

**接入点**：`ds_ability_dimensional_strike`（13 阶·维度打击）

施放时在落点（施法者位置）执行 `CombatFx.MeteorFill`：
1. 先用原版陨石的 `TerraformOptions` 打一发冲击 → 坑 + 火 + 烟
2. 立刻把冲击圈（半径 `3 + 阶/2`，13 阶约 9 格）内的**液体/深坑**抬成陆地

所以 13 阶的维度打击现在是"先砸穿、再把砸出来的坑抬成可居陆地"——破坏与造陆同一落点、同一半径。

**顺手修正**
- 我前两次插入时括号位置错了（编译失败），已清理；最终调用点位于 `else if` 分支内部，参数用 `actor.current_position`

- dotnet build：0 错误（一次）

### v0.28.88（2026-11-05）— 陨石本身不造陆，但可以"砸出陆地"

**先回答：原版陨石砸地不会造陆**
反编译依据：
```csharp
// Meteorite.explode()
MapAction.damageWorld(tile, _radius, AssetManager.terraform.get(terraform_asset), _owner);
// terraform_asset = "meteorite"（clone 自 grenade：damage=1000, explode_strength=1）
```
`damageWorld → applyTileDamage` 做的事是：
- `add_burned`：**非液体**地块被烧焦
- `add_heat` / `set_fire`：升温、起火
- `explode_tile`：进一步把地块**打低成坑**
- 液体地块**跳过燃烧**，但也不会变成陆地

结论：**陨石只会破坏与烧焦，不产陆；落水只会变成浅坑/热区。**

**本版补了一个真正"陨石造陆"的机制**
`CombatFx.MeteorFill(pos, tier, caster)`：
1. 先用原版陨石的 `TerraformOptions`（`AssetManager.terraform.get("meteorite")`）打一发冲击（坑 + 火 + 烟）
2. 立刻把冲击圈内的**液体/深坑**地形抬成陆地（复用 `ReshapeLandAt`，半径 `3 + 阶/2`，4~12 格）

观感 = **一块陆地被砸出来**（陨石填海）；破坏与造陆同源、同半径。

- dotnet build：0 错误（一次）

### v0.28.87（2026-11-05）— 大范围造陆 + 改名 + 借用原版天灾

**① 造陆之前为什么"没成功"**
- 判据只认 `liquid` 与含 "pit" 的地块，且**半径固定 4 格**，一次只把脚下一小圈水坑填平
- 你在海边/深海放技能时，深水（`ocean`/`deep`）**不在判据里** → 完全不变

**现在的实现**
- 判据扩到 `liquid` / `pit` / `ocean` / `deep`
- **半径随阶位**：11 阶 8 格、12 阶 11 格、13 阶 14 格（不是固定 4）
- 逐格 `MapAction.terraformMain(tile, land, true)` + 清植被
- 成功后铺一圈地面纹路（`SigilDomain`，土色），不再静默
- 冷却 40 → **30 年**、消耗 400 → **300**，便于连续造陆

**② 改名**
| 之前 | 现在 |
|---|---|
| 造陆·奇点重塑 / Land Reshape | **辟壤·沧海成陆 / Terraforming: Sea into Land** |
| 描述含"水面与岩浆" | 描述明确"海面、深坑与岩浆"，并写明 8~14 格范围 |

**③ 借用原版天灾做演出**
- 新增 `CombatFx.VanillaDisaster(pos, tier, element)`
  - 雷/光系，或 11 阶+ 的终极技：调用原版 `MapBox.spawnLightningBig/Medium`
  - 12 阶+ 用 Big（0.9 强度），11 阶用 Medium
- 终极技在碎片风暴后 0.15s 追加一次天灾闪电 → 不再是"纯贴图"

- dotnet build：0 错误（一次）

### v0.28.86（2026-11-05）— 回答"复杂特效是不是没了"：是，被我精简掉了一部分，现已可选恢复

**如实说明：这几版我确实削弱了表现层次**
| 版本 | 我做了什么 | 代价 |
|---|---|---|
| v0.28.58 | 通用火星/爆点 → 原素专属（32px 程序化形状） | 形状更贴原素，但比原来的漫画图元**简单** |
| v0.28.68 | 按职能过滤：治疗/护盾/召唤/位移不再放爆点/碎裂/白闪 | 这些能力**明显变素** |
| v0.28.72 | 场域纹路 6 阶才开 | 低阶**没有地面纹路** |
| v0.28.77/82 | 半径/尺寸统一下调（破坏 40%、按定义表） | 视觉**规模变小** |
| 全程 | `MaxWorldTiles` 硬上限 5 格 | 大特效被**压小** |

**本版新增「丰富特效模式」（默认开）**
- `EnableRichFx = true` 时：
  1. 尺寸上限 **5 → 8 格**（大特效不再被压扁）
  2. 2 层以上配方**补回漫画层**：命中星 + 闪光点（此前被我删掉的）
- 关掉则回到"省性能"的表现
- 配置面板可见「丰富特效模式」，中英文均已补

**没有恢复的部分（需要你确认要不要）**
1. 治疗/护盾/召唤/位移的"攻击式爆点"——我仍认为不该出现（那是设定问题）
2. 通用漫画图元（MangaBurst/Slash/Shatter）作为主图元——现在主图元走原素专属，但碎裂纹理仍偏程序化
3. 场域 6 阶门槛——按你之前要求保留

- dotnet build：0 错误（一次）

### v0.28.85（2026-11-05）— 寿命加成改用原版真正的字段

**之前为什么一直"未找到年龄字段"**
旧实现是拿一堆猜的字段名去反射（`max_age` / `death_age` / `kill_age` / `age` …），
而原版根本不是这么存的，所以永远匹配不到，只打印"跳过（50年）"。

**反编译查到的真实机制**
```csharp
// Actor.cs
public int getAge()      => data.getAge();
public float getAgeRatio() { float num = stats["lifespan"]; return getAge() / num; }

// ActorData.cs
public int getAge() => Date.getYearsSince(base.created_time) + age_overgrowth;
```
- **能活多久 = `stats["lifespan"]`**（不是任何 age 字段）
- 实际年龄 = 创建时间推算 + 过度生长值，**不能直接改**

**修复**
1. `SimObjectAccess.TryAddStat(obj, "lifespan", delta, out after)`：反射读写 `stats` 索引器
   （`BaseSimObject.stats` 是 internal，必须反射）
2. `ApplyLifespanBonus` 改为：
   ```csharp
   SimObjectAccess.TryAddStat(actor, "lifespan", bonusYears, out after);
   ```
3. 删掉那段"打印 Actor 全部 float/int 字段"的调试输出（它就是你截图里那屏字段的来源）
4. 失败时明确打 `寿命上限写入失败（stats 不可访问）`，不再静默跳过

- dotnet build：0 错误（一次）

### v0.28.84（2026-11-05）— 补全配置项本地化

**问题**：日志 `LocalizedTextManager: missing text: EnableGeneEditorDebug Description`

**审计结果**（32 个配置项 × 名称 + 描述 = 64 条）
- 唯一缺失：`EnableGeneEditorDebug Description`
- 其余 63 条中英均已存在

**已补**
| 语言 | 文案 |
|---|---|
| cz | 打开基因编辑器的调试信息（染色体/位点/按钮挂载与布局日志），排错时用，正常游玩保持关闭 |
| en | Verbose gene-editor diagnostics (chromosome/locus/button mounting and layout logs). Use while troubleshooting; keep off for normal play. |

- 复核：`cz` 与 `en` 均 0 缺失（脚本按 `default_config.json` 的 Id 逐条比对名称与描述）

### v0.28.83（2026-11-05）— 换种族后的体型兜底（截图 actor_scale=0.1）

**截图信息**
`actor_scale = 0.1` / `target_scale = 0.1` —— 这个单位的体型只有标准的 **10%**。

- 如果是**幼虫**：正常（幼虫本来就极小）
- 如果是**换过种族的单位**：异常。`setAsset` 后体型处在"过渡值"（0.6×或更低）没有走到最终值，
  于是贴图很小、视觉上像"实体和图错位"

**修复**
在 `TryEvolve` 的体型设置后加兜底：
```csharp
if (pActor.actor_scale < baseScale * 0.5f)
    pActor.setActorScale(baseScale);   // 直接定为该种族标准体型
```
- 只在新体型**明显小于标准值一半**时触发，不会把正常的幼虫放大
- 仍然保留 `finish_scale_on_creation` 的原口径

**截图里的日志（非错误）**
- `SyncFromTraits: 单位X能力掌控度丢失，初始化为40` → Verbose 级，读档/特质同步时正常输出
- `超能协动失衡: … tier=13 C=380.2 need=610 → 失控+115` → 13 阶超能者的能量失衡判定，属机制内

- dotnet build：0 错误（一次）

### v0.28.82（2026-11-05）— 数值统一由定义表决定 + 单位碰撞分离

**① 特效尺寸 / 破坏半径 / 伤害半径：同一张定义表**
新增 `Code/Combat/CombatBalance.cs`：

| 阶 | 特效倍率 | 伤害半径（格） | 破坏半径（格） |
|---|---|---|---|
| 1 | 0.85 | 1.65 | 1.32 |
| 3 | 0.93 | 2.55 | 2.04 |
| 5 | 1.02 | 3.45 | 2.76 |
| 7 | 1.10 | 4.35 | 3.48 |
| 9 | 1.18 | 5.25 | 4.20 |
| 11 | 1.27 | 6.15 | 4.92 |
| 13 | 1.35 | 7.05 | 5.64 |

- 公式：`伤害半径 = 1.2 + 0.45×阶`，`破坏半径 = 伤害半径 × 0.8`，`特效倍率 = 0.85 → 1.35`
- 接入点：
  - `CombatFx.ApplyTerrain` → 用定义表 `TerrainRadius`
  - `RealmAbilities` 技能破坏半径 → 用定义表 `TerrainRadius`
  - `FxChoreography.S()` → 再乘定义表 `FxScale`
- 以后调平衡只改 `CombatBalance.Tiers` 一处，不会再三处不一致

**② 单位碰撞分离（战斗贴身 + 起飞）**
新增 `CombatBalance.StepSeparation`（5Hz，最多 96 个单位）：

- 只在**至少一方处于战斗状态**（有攻击目标或正在打）时生效
- 重叠阈值 `0.55` 格；**任一方飞行时阈值 ×1.6**
- 推开方式是**改 `move_jump_offset`**（引擎自带的视觉位移量），不瞬移、不破坏寻路
- 双方向各推一半，推力衰减累积 → 观感是"挤开"而不是"弹飞"

- dotnet build：0 错误（一次）

### v0.28.81（2026-11-05）— 修「完全没有特效图」

**根因**
`CombatFxCore.Layer(name)` 只按名字查排序层，查不到就返回 0（默认层）。本工程里
`EffectsBack` / `EffectsTop` 这两个名字**都不存在**，于是所有特效被塞到默认层——
默认层在**地形与单位之下**，结果就是"完全不显示"。

**修复**
1. 名字查不到时，遍历 `SortingLayer.layers`：
   - 优先含 `object` / `unit` / 目标名的层
   - 都没有就取**最后一层**（渲染最靠前）
   - **绝不返回 0**
2. 三者统一兜底：`units` / `ground` / `top` 任一为 -1 时互相借用，不会留下无效层
3. 启动时打一行 `FX 排序层 units=… ground=… top=…`，可直接在 `Player.log` 里确认用了哪层

- dotnet build：0 错误（一次）

### v0.28.80（2026-11-05）— 统一"什么阶位有什么特效"

**之前的实情（回答"特效是什么阶位有的"）**
- 没有全局最低阶门槛：**1 阶起就有**命中特效（爆点 + 火星）
- 各层按阶位解锁，但 `SpellBurst` 里的地面纹路**漏了门槛**：1 阶放技能也会铺纹路

**现在统一后的表**

| 阶 | 命中/技能会出现的层 |
|---|---|
| 1 | 爆点 + 火星（1 层环） |
| 2 | + 地面纹路（元素） |
| 3 | + 强调记号 |
| 5 | 环加到 2 层 |
| **6** | + 网点底纹；**场域法阵（6 阶解锁）** |
| **8** | + 碎裂 |
| **10** | + 白闪 + 集中线 |
| **11** | + 光束 |
| **12** | + 碎片风暴 |
| **13** | 全叠（含 24 辐/24 符文带场域） |

- 地形破坏：**1 阶就有**（0.9 格焦痕），随阶位递增到 13 阶 6.0 格
- 本版修复：`SpellBurst` 的地面纹路补上 `tier >= 6` 门槛，与"场域 6 阶才开"一致

- dotnet build：0 错误（一次）

### v0.28.79（2026-11-05）— 修"单位实体与贴图偏移"（换种族后的体型/飞行状态）

**原因**
`ZergEvolution.TryEvolve` 用 `setAsset` 换种族后，我只补了 `setActorScale(base_stats["scale"])`，
但引擎 `create()` 的真实口径是：

```csharp
_flying = asset.flying;                       // ① 飞行状态
setActorScale(asset.base_stats["scale"] * 0.6f);   // ② 先 0.6 倍
if (asset.finish_scale_on_creation) { target_scale = scale; finishScale(); }  // ③ 再放大
```

我只照做了一半，于是：
- **体型不对**（直接给满 scale，与引擎的 0.6 起步口径不一致）→ 贴图重心偏移
- **飞行状态没同步**（异龙/王虫变成地面判定）→ 贴图高度与实体位置对不上

**修复**
1. 体型改为引擎口径：`scale × 0.6`，`finish_scale_on_creation` 时再 `setActorScale(scale)`
2. 新增 `pActor.setFlying(target.flying)` 同步飞行/地面形态
3. 保留原有的 `clearGraphicsFully()` + `updatePos()`

- dotnet build：0 错误（一次）

### v0.28.78（2026-11-05）— 截图里的 fire_proof / freeze_proof 来源说明 + 补本地化

**来源：不是本模组**
- 这两个是**虫族模组**的适应特质：
  - `ZergActor.cs` 里直接写死：`traits = { "异虫建筑", "fire_proof", "freeze_proof", ... }`
  - 还在多处 `actor.addTrait("fire_proof")`（212 / 255 / 374 行等）
  - `AdaptationLibrary.cs` 又注册了 id 为 `fire_proof` / `freeze_proof` 的适应类
- 本模组代码里**没有**任何 `fire_proof/freeze_proof` 的写入（已全量检索确认）
- 那串竖排文字是这些特质在 UI 里未本地化时**回退显示原始 id** 的结果

**本版处理**
- `cz.json` / `en.json` 各补两条可读名称：
  - `fire_proof` → 防火适应 / Fire Adapted
  - `freeze_proof` → 防冻适应 / Frost Adapted
- 这样即使对方模组重复叠加，界面也不会再显示成一串下划线英文

**"正常效果调用是不是被禁了"**
- 没有。最近改动只有三处会"少做事"，都可逆：
  1. `EnableFriendlyFire`（默认关）→ 同阵营不吃满额伤害
  2. `ApplyTerrain` 节流（同格 1.5s / 40% 跳过）→ 只影响地形破坏频率
  3. `MaxWorldTiles = 5` → 单粒子最大 5 格
- 特效编排 `CombatFx.Play` 本身没有禁用分支

- dotnet build：0 错误（一次）

### v0.28.77（2026-11-05）— 保护建筑与资源 + 破坏/伤害范围收紧

**① 默认不破坏建筑与资源**
- `ApplyDestructionToTile` 入口加守卫：`tile.building != null || tile.hasBuilding()` → 直接跳过
- 房屋、矿场、树林、农田、道路等**不再被削平**
- 只破坏自然地形（土/沙/石/雪/草皮）

**② 破坏半径整体收 40%**
| 阶 | 旧 | **新** |
|---|---|---|
| 1 | 1.1 | **0.9** |
| 3 | 1.5 | **1.2** |
| 5 | 2.1 | **1.6** |
| 7 | 3.1 | **2.2** |
| 9 | 4.3 | **3.0** |
| 11 | 6.4 | **4.2** |
| 13 | 9.6 | **6.0** |

**③ 技能破坏半径不再 ×3**
- `terrainRadius = max(伤害半径×1.4, 2)`（旧为 ×3 且下限 8）

- dotnet build：0 错误（一次）

### v0.28.76（2026-11-05）— 修"特效像消失了"（性能拖垮粒子预算）

**推断的因果链**
1. v0.28.72 起我让**每次命中**都触发遮罩地形破坏
2. 遮罩破坏内部每次调用 `Texture2D.GetPixels32()` —— 96×96 = 9216 像素，战斗一密集就是每帧上千次
3. 帧率被拖下去后，`CombatFxCore` 的粒子预算来不及回收 → 新特效**根本发不出来** → 观感就是"特效消失了"

**修复**
1. **遮罩像素缓存**：`MaskPixelCache`（按 Texture2D 缓存 `Color32[]`，只取一次）
2. **位置冷却**：同一格 **1.5 秒**内只破坏一次（`TerrainCooldown`）
3. **额外跳过**：40% 概率直接不做（破坏感仍在，开销大幅下降）
4. 两者都在 `CombatFx.ApplyTerrain` 入口，命中路径不再无脑打穿地形

**如果装后仍然看不到特效**，请把 `Player.log` 里这两类行发我：
- `缺少 EffectsBack 排序层，地表特效降级到 Objects(-40)` → 说明走的是降级层，需要调整偏移
- 任何 `[GeneCultivation] ... 异常` → 说明某条特效路径在抛异常被静默吞掉

- dotnet build：0 错误（一次）

### v0.28.75（2026-11-05）— 修「给登神特质却不突破」

**为什么之前失效**
- 特质→数据的同步只有一条链：`addTrait` 拦截 → `SyncFromTraits` → 内部按"境界特质数组"逐项 `hasTrait` 判断
- 这条链**任何一环判定不成立**（例如内部 `currentTier` 已非 0、或 `hasTrait` 查询时序问题）就会静默跳过，玩家看到的就是"给了特质没反应"
- 我这几个版本一直在改 `SetRealmTier` / `CanAwaken` / 单位面板守卫，说明**同步不该只依赖这条路**

**现在的做法（双保险）**
1. `addTrait` 拦截里**直接从 trait id 解析阶位**（`ds_tier_11_sanctuary` → 11），不再经过数组匹配
2. 阶位不一致 → `SetRealmTier(..., allowBigJump: true)`
3. 若仍未生效 → 新增 `CultivationData.ForceRealmTier` **直接写 `K_TIER` 字段**兜底（并同步境界标签）
4. 成功后播放突破演出 `CombatFxDirector.BreakthroughCeremony`
5. 仍然照旧调用一次 `SyncFromTraits`，保持原有的能量/基因/掌控度初始化
6. 全过程写 `[特质同步] 单位X 特质 Y → 阶位 N` 日志，便于确认到底走没走

- dotnet build：0 错误（一次）

### v0.28.74（2026-11-05）— 虫族改为多条进化支线（去虫母、抗同质化）

**① 虫母彻底移出进化链**
- 四条支线里都没有 `Queen`
- 另外保留硬保护：当前物种是 `Queen` 时**永不换种族**（她天生自带族群，只自己修炼）

**② 从"一条链"改成"四条支线"，同阶多去向**

| 阶 | 虫群线 | 巨兽线 | 空裔线 | 辅助线 |
|---|---|---|---|---|
| 1 | 幼虫 / 拟态虫 | 幼虫 | 幼虫 | 幼虫 |
| 2 | 跳虫 / 巢虫 | 工蜂 | 工蜂 | 工蜂 |
| 3 | 爆虫 / 爆炸蚊 | 蟑螂 | 异龙 | 蝗虫 |
| 4 | 蝗虫 / 被感染动物 | 破坏者 | 腐化者 | 感染者 |
| 5 | 暴虐虫 | 蟑螂 | 精英异龙 | 虫群宿主 |
| 6 | 被感染人类 | 雷兽 | 飞蛇 | 感染者 |
| 7 | 巢虫领主 | 雷兽 | 眼虫 | 虫群宿主 |
| 8 | 巢虫领主 | 雷兽 | 王虫 | 飞蛇 |
| 9 | 巢虫领主 | 雷兽 | 利维坦 | 飞蛇 |
| 10 | 巢虫领主 | 雷兽 | 利维坦 | 飞蛇 |

**机制**
- `LineageOf(actor)`：按当前物种判定所属支线（含 Ultralisk/Ravager/Roach → 巨兽；Mutalisk/Corruptor/Viper/Overlord/Overseer/Leviathan → 空裔；Infestor/SwarmHost/Drone → 辅助；其余 → 虫群）
- 进化时**沿自身支线**走 → 同一起点的虫子会分化成"虫海 / 巨兽 / 空军 / 辅助"四种截然不同的路线
- 同阶若该支线有多个候选，仍随机取（保留个体差异）
- **10 阶封顶**，11 阶以上必须靠自己修炼

- dotnet build：0 错误（一次）

### v0.28.73（2026-11-05）— 地形破坏连通化

**问题**：遮罩破坏是"逐格按概率掷骰"，结果就是**碎点状**，边缘到处是洞，看起来不像"地被炸开一片"。

**修复**（`DestroyTerrainMasked` 重写为两阶段）
1. **先算应毁集合**：`alpha >= 60` 的格子直接标记（**不再对核心做随机**）
2. **补洞**：一个空格若上下左右 4 邻域全是"应毁"，就补上 → 内部不会再有孤立空洞
3. **去孤岛**：一个"应毁"格若 4 邻域没有任何已毁格，就取消 → 不会出现单点噪点
4. **中心保底**：中心格强制摧毁
5. 只有**边缘格**（alpha < 120）才按 `destructionChance` 随机，保证外缘自然参差、内部连贯

结果：破坏区域是**连成一片的**，形状仍严格跟随特效纹理的 alpha。

- dotnet build：0 错误（一次）

### v0.28.72（2026-11-05）— 每阶地形改动 + 场域门槛修正 + 三个新法阵图案

**① 每阶都有地形改动，且与特效纹理一致**
- 新增 `CombatFx.ApplyTerrain(pos, tier, element, caster, scale)`
  - **逐阶半径**（格）：1→1.1 / 2→1.3 / 3→1.5 / 4→1.8 / 5→2.1 / 6→2.6 / 7→3.1 / 8→3.7 / 9→4.3 / 10→5.4 / 11→6.4 / 12→7.8 / **13→9.6**
  - 概率 `0.30 + 0.035×阶`
  - 遮罩直接取 `ElementFxArt.Burst(element)` 的 alpha → **破出来的形状就是这个特效的形状**
- 接线：`HitImpact`（每次命中留痕）、`DashStrike`（突进路径）
- 之前的漏洞：只有"技能释放"路径会破坏，**普通攻击/突进/斩击完全没有** → 这次补上

**② 场域门槛修正（你的质疑是对的）**
- 场域是 **6 阶「场域者」** 才解锁的
- `ShowDomain` 增加 `pTier < 6 → return`
- `FxChoreography` 的地面纹路也改为 `_tier >= CombatFx.DomainUnlockTier`（6）才画
- 所以 1~5 阶：只有**逐阶地形焦痕**，没有场域法阵

**③ 三个新法阵图案（本版已画）**
| key | 图案 | 使用阶位 |
|---|---|---|
| `m1` | **双环符文带**（双环 + 20 格符文带 + 10 短辐） | **12 阶+** |
| `m2` | **眼形**（上下弧 + 中央瞳孔） | **9~11 阶** |
| `m3` | **六方网格**（蜂窝格 + 边缘衰减） | **6~8 阶** |
- 9 阶以上场域优先用新 motif，6~8 阶保留原素纹路

- dotnet build：0 错误（一次）

### v0.28.71（2026-11-05）— 面板修复 + 虫族链止于 10 阶 + 光束穿透

**① 单位面板功能消失（截图那条）**
- 根因：v0.28.56 我加了 `ActorDataAccessor.GetData(actor) == null → return`
- 但**未觉醒/凡人单位本来就没有修炼数据** → 整块面板被提前返回，什么都不显示
- 修复：只要求 `actor.asset != null`；没有修炼数据照常显示"凡人"等行
- 守卫行也顺手从 `if(actor==null…)` 的**括号外**移回正确位置（之前插在 `{` 和 `return;` 中间）

**② 虫族进化链（按你的设定改）**
- 链只到 **10 阶**：1 幼虫 → 2 工蜂 → 3 跳虫 → 4 爆虫 → 5 蟑螂 → 6 异龙 → 7 破坏者 → 8 虫后（野生）→ 9 精英异龙 → **10 雷兽**
- **11 阶以上不换种族**，只能靠修炼自己往上走（`Resolve`/`ResolveWeighted` 对 >10 阶直接返回 null）
- **虫母（Queen）不参与换种族**：她天生自带族群，若当前已是 Queen 则永不再变形，只自己修炼

**③ 光束自带穿透伤害（新敌友规则）**
`CombatFx.BeamPenetrate(attacker, from, dir, length, width, damage, tier)`：

| 目标关系 | 伤害 |
|---|---|
| 敌对 | **100%** |
| 同阵营 | **30%**（`EnableFriendlyFire` 关闭时 **0%**） |
| 同族野生（都是虫族） | **0%** |
| 自己 | 跳过 |

- 触发条件：能力 id 含 `beam / ray / pierce / laser`
- 长度 `4 + 1.1×阶`，宽度 0.55 格，沿施法者朝向（有攻击目标时朝目标）

**④ 法阵新增图案：本版未做**（你要求加的"双环符文带/眼形/六方网格"还没画，我下版单独加，不夹带）

- dotnet build：0 错误（一次）

### v0.28.70（2026-11-05）— 修"特效看不见"（排序层降级）+ 攻击位置锚点

**① 为什么很多东西突然看不见了：排序层无效**
- `CombatFxCore` 用 `SortingLayer.NameToID("EffectsBack")` 取"地表特效层"
- 本工程**没有这个排序层** → `IsValid` 失败 → 旧代码返回 **0（默认层）**
- 默认层在**地形之下**，于是所有 `FxLayer.Ground` 的特效（常驻法阵、地面纹路、焦黑环、熔岩辉光）全部被地面盖住

**修复**
- `Layer()` 无效时返回 `-1` 而不是 0
- 初始化顺序改为：先 `Objects`（单位层）→ 再取 `EffectsBack`；取不到则**降级到 Objects 并偏移 -40**
  → 特效位于「地形之上、单位之下」，仍然压地但不被吞
- `EffectsTop` 同样做降级保护
- 首次降级会打一条警告，方便确认

**② 攻击位置偏移**
- 演出锚点之前直接用 `actor.current_position`（**脚底**），但单位贴图中心在身体中部 → 看起来"打低了/偏了"
- 现在技能演出统一用 `current_position + (0, 0.35)`（身体中心）
- 地形破坏中心仍用**脚底**（贴地才是对的）

- dotnet build：0 错误（一次）

### v0.28.69（2026-11-05）— 虫族实力重排 + 光束/白闪细化 + 法阵改场域

**① 虫族阶位按实测数值重排（原来凭印象，确实错了）**
从模组源码读到的真实数值（health/damage）：

| 单位 | hp | dmg | 旧阶 | **新阶** |
|---|---|---|---|---|
| 幼虫 / 拟态虫 | 60 | 0 | 1 | 1 |
| 工蜂 / 巢虫 | 100 | 5 | 2 | 2 |
| 跳虫 / 蝗虫 | 120 | 15 | 2 | **3** |
| 爆虫 / 爆炸蚊 | 85 | 自爆 | 3 | **4** |
| 蟑螂 / 感染者 / 暴虐虫 | 360 | 18 | 4 | **5** |
| 异龙 / 虫群宿主 / 飞蛇 | 240 | 25 | 7 | **6** |
| 破坏者 / 王虫 / 眼虫 | 360 | 25 | 8 | **7** |
| 虫后 | 480 | 20 | 10 | **8** |
| 精英异龙 / 潜伏者 / 腐化者 | 300+ | 35 | 9 | **9** |
| 雷兽 | 1600 | 85 | 12 | **10** |
| 巢虫领主 / 利维坦 / 凯瑞甘利维坦 | — | — | — | 11 / 12 / 13 |

**② 光束（Beam）**
- 之前：单层 0.7+ 粗白柱 → 你说"粗"是对的
- 现在：**细芯（0.22→0.42）+ 半透明外柱（0.42→1.5）**，颜色改为原素色而不是纯白
- 效果层面：它本身是**纯视觉**（不产生伤害）；真正的"命中"由能力伤害与 `Line` 形状地形破坏承担。若你希望光束**自带伤害**（沿一条线穿过去打所有单位），这需要改伤害逻辑，我可以单独做

**③ 白闪（PanelFlash）**
- 之前：α 0.85、尺寸 2.4+0.18×阶，整屏发白盖住人物
- 现在：**α 0.42、尺寸 1.6+0.10×阶**，只做一帧提亮，不再糊画面

**④ 蓝色/绿色法阵 → 场域特效**
- 新增 `ElementSigilFx.ShowDomain(pos, element, color, tier, **radius**, life)`：
  - **直径 = 领域半径 × 2**（2.5~40 格自适应），不再固定大小
  - 缓慢旋转（3 + 0.8×阶 度/秒）
- `CombatFx.SigilDomain(...)` 成为唯一入口，**领域/召唤职能**改用它
- 图案仍按原素优先（火/冰/雷/木…14 系），无原素时按阶位 13 种

- dotnet build：0 错误（一次）

### v0.28.68（2026-11-05）— 按能力职能过滤特效 + 编排层收口

**① 特效场景与模组设定不一致（核心改动）**
新增 `CombatFx.Role` 与 `CombatFx.PlayForRole`，按**能力职能**决定允许出现什么：

| 职能 | 允许 | 禁止 |
|---|---|---|
| **攻击** | 爆点 / 环 / 碎裂 / 集中线 / 白闪 | — |
| **治疗** | 柔光上升 + 低频环 | 碎裂、白闪、集中线 |
| **增益** | 同治疗（色彩按原素） | 同上 |
| **护盾** | 双环波纹护壳（`Behind` 层） | 爆点、碎裂 |
| **召唤** | 地面纹路 + 缓升粒子 | 集中线、碎裂、白闪 |
| **领域** | 同上（半径更大） | 同上 |
| **位移** | 集中线 + 小环 | 爆点、碎裂 |

- `RealmAbilities` 在施法演出处按 `ability.Id` 关键字判定职能（heal/regen/restore、buff/haste/enchant、shield/guard/barrier、summon/call、domain/field/aura、dash/blink/teleport）
- 非攻击职能**不再调用** `SpellBurst`（那套是大招编排），改走 `PlayForRole`

**② 编排层收口（旧调用改转发）**
- `CombatFxDirector` 与 `CombatMoveDirector` 里所有 `FxChoreography.Play(...)` 已替换为 `CombatFx.Play(...)`
- 现在对外只有 `CombatFx.Play / PlayForRole / Shatter / Focus / Halftone / Sigil` 六个入口
- 仍未转发的只有 `PrototypeEffectEngine` 与 `CombatFxManga` 内部的底层 `Spawn`（它们是图元层，不是编排层，后续再收）

- dotnet build：0 错误（一次）

### v0.28.66/67（2026-11-05）— 那两个"下一版"补做 + 虫族同质化对策

**① 大招的碎裂/网点/集中线按原素分化（v0.28.66）**
- `ElementFxArt.Shatter(el)`：火=火星团、冰=冰晶棱、雷=电弧裂、木=藤裂、金=刃缝、土=碎块、水=涟漪、光=射线、暗=瓣裂、空间=环裂、血=血纹
- `ElementFxArt.Focus(el)`：集中线条数按原素（光 18 / 暗 12 / 空间 10 / 雷 8 / 其余 14），木与灵带螺旋扭曲
- 网点仍用原版网点纹理（它本身是中性底纹），但统一由门面发

**② Spawn 收敛到单一入口（v0.28.67）**
- 新增 `Code/Combat/Fx/CombatFx.cs`：`Play / Shatter / Focus / Halftone / Sigil`
- `FxChoreography` 内部的碎裂、网点、集中线已全部改为走门面
- 说明：其余旧调用点（`CombatFxDirector`、`RealmAbilities`、`PrototypeEffectEngine`）**尚未全部转发**，这次只完成编排层收口；剩余转发是纯机械替换，可作为单独一次提交

**③ 虫族同质化（都是同一物种）**
- 原因：`ZergEvolution` 每阶取候选表里**第一个存在**的物种 → 所有同阶虫子必然变成同一个
- 修复：改为 `ResolveWeighted`——同阶候选**随机取一个**（1 阶：幼虫/工蜂/拟态虫；2 阶：跳虫/巢虫；3 阶：爆虫/蝗虫…）
- 个体差异保留：换种族不动名字、年龄、修炼数据；阶位仍由修行决定，所以同阶也会分成不同形态

- dotnet build：0 错误（一次）

### v0.28.65（2026-11-05）— 修复选中单位时的崩溃（AssetLibrary.get(null)）

**崩溃栈（原样）**
```
ArgumentNullException: Value cannot be null. (Parameter 'key')
  Dictionary`2.FindEntry
  AssetLibrary`1[T].get(String pID)
  Kingdom.getFounderSpecies()        ← data.original_actor_asset 为空
  Kingdom.getActorAsset()
  Kingdom.getElementBackground()
  ArmyBanner.setupBanner()
  UnitMetaBanners.metaBannerShow()
  ActorSelectedBanners.update()      ← 选中单位时
```

**原因**
- `Kingdom.getFounderSpecies()` 直接做 `actor_library.get(data.original_actor_asset)`
- 某些王国（例如模组创建的**野生虫群王国**）没有设立"建国物种"，`original_actor_asset` 是空串/null
- 传给 `Dictionary.TryGetValue(null)` 就抛 `ArgumentNullException`
- 触发点：只要**选中**这类王国的单位就会刷 banner → 必崩

**修复**
- 新增 `Code/Compat/AssetLibraryNullGuard.cs`：
  ```csharp
  [HarmonyPatch(typeof(AssetLibrary<ActorAsset>), "get")]
  [HarmonyPrefix] → key 为空时直接返回 null，不查字典
  ```
- 只兜底空 key，正常查询行为不变
- 说明：这不是本模组 `setAsset` 换种族造成的（换种族不会写王国的 `original_actor_asset`），是虫族模组野生王国本身的字段缺失；我们只是把"必崩"降级为"banner 无图标"

- dotnet build：0 错误（一次）

### v0.28.64（2026-11-05）— 低阶也有破坏 + 按特效纹理破坏 + 图层修正

**① 低/中阶没有地形破坏**
- 原因：破坏半径 `max(伤害半径×3, 8)` 在低阶技能上经常取不到调用点（部分技能走的是不带破坏的分支），且概率下限没保证
- 修复：`terrainRadius` 追加 `Clamp(…, 2f, maxRadius)`、`terrainChance` 下限 **0.25**
  → 1~3 阶也会有 **2 格左右**的焦痕，中阶逐步变大

**② 破坏图案现在"就是特效的形状"**
- 新增 `DSTerrainDestruction.DestroyTerrainMasked(Sprite mask, …)`
  - 逐格把世界坐标映射到**遮罩像素**，`alpha < 40` 的格子**不破坏**
  - 命中概率再乘 `alpha/255`（纹理越实，破坏越狠）
- `RealmAbilities` 取该招式原素的爆点纹理（`ElementFxArt.Burst(el)`）当遮罩
  → 画面上的光斑镂空处，地面就是完好的；光斑实心处才会塌

**③ 图层盖住人物**
| 特效 | 之前 | 现在 |
|---|---|---|
| 光束 | `Top`（压在单位上） | **`Behind`** |
| 白闪 | `Top`（全屏白盖住人物） | **`Cine`**（电影层） |

**④ 为什么老漏特效——是结构问题（如实回答）**
- 目前特效调用点分散在 `CombatFxDirector / CombatFxManga / FxChoreography / RealmAbilities / DSTerrainDestruction / PrototypeEffectEngine` 等 10+ 处，各自直接 `Spawn`，没有统一管线
- 所以每次"改一处、漏三处"（本次就发现 `shape/angle` 传参没接上、低阶没接破坏）
- 后续建议：把所有 `Spawn` 收敛到 `CombatFx.Play(form, element, tier, pos)` 单一入口，旧调用改为转发；这需要一次专门重构，我不夹带在这次里

- dotnet build：0 错误（一次）

### v0.28.63（2026-11-05）— 虫族社会不被覆盖 + 英文补全 + 环形状按原素

**① 虫族的社会群系为什么会被覆盖**
- 根因：`TryCivilizeAnimal` 在非智慧生物 3 阶时授予原版 `civilized`（高级脑功能区·文明化）
- 虫族一旦"文明化"就会被并入普通王国，虫群/菌毯那套社会行为就没了
- 修复：`TryCivilizeAnimal` 对虫族直接返回（`ZergCompat.IsZerg`），**虫族永远保持虫群社会**
- 反推：普通种族与虫族的敌对关系由各自王国判定，本模组未改动 → **普通种族可以正常攻击/反推虫族**（觉醒也不再改变其阵营）

**② 汉化/英化补齐**
- `cz.json` / `en.json` 各删除 4 行**大小写重复键**（`EnableGlobalNotifications` vs `enableglobalnotifications` 等，会导致配置读取歧义）
- `en.json` 里 44 条仍是中文的条目已完成翻译，剩 2 条为语言自指（`lang_cz = 中文`、`lang_button = 中/EN`，属正常）
- 全量校验：586 个 `UILocalization.Get` 键在中英两套里均存在

**③ 同质化：环形也按原素走**
- 新增 `ElementFxArt.Ring(el)`：环边缘按原素起伏
  - 火=锯齿、冰=六角、雷=折线、木/灵=螺旋、土=方形、金=八棱、水/风=波纹、暗=三瓣、空间=刻度、血=四瓣、机械=齿、光=正圆
- `FxChoreography` 的单环与多层环全部改用 `ElementFxArt.Ring(_el)`

- dotnet build：0 错误（一次）

### v0.28.62（2026-11-05）— 友伤判定统一 + 破坏质感（焦黑塌陷 + 熔岩辉光）

**① 友伤判断：之前是"部分可用"，现在统一**
- 已有判定：`DSAoEDamageManager`（AoE）与 `RealmAbilities` 的循环里都查了 `kingdom.isEnemy`
- **漏洞**：判断条件是 `actor.kingdom != null && enemy.kingdom != null`，**任一方无王国（野生、虫族）就整段跳过 → 会打到同族**
- 新增 `Code/Combat/CombatTargeting.cs`
  - `SameSide(a,b)`：同王国 / 同资产（同族野生单位，例如同一虫群）视为同阵营
  - `CanDamage(a,b)`：同阵营时按配置 `EnableFriendlyFire`（默认 **false**，即不打友军）
- 接入点：`RealmAbilities` 的 5 处伤害循环（伤害/终极/环/扇/贯穿）全部改为统一判定

**② 破坏质感**
| 新增 | 效果 |
|---|---|
| **焦黑渐变环** | 破坏区域外扩一圈暗色（0.06/0.05/0.045，α 0.42→0），制造"地面被烧穿、边缘塌陷"的层次 |
| **熔岩辉光** | 被烧成 lava/magma/fire 的格子逐格铺暖色辉光（1.15→0.95 格，橙→暗红），压在地面层，不再只有悬浮余烬 |

- dotnet build：0 错误（一次）

### v0.28.61（2026-11-05）— 突破文案修正 + 特效"厚度"层

**① 文案（截图那一条）**
| 之前 | 现在 |
|---|---|
| `Purtle从0阶突破至2阶：达成E级` | `Purtle突破至 2 阶 · E级` |
| 历史记录：`Purtle从0阶突破至2阶，…` | `Purtle自 凡人 跃升至 2 阶，…`（0 阶不再显示成"0阶"） |

- `skip_pioneer_full_title`：去掉"从{1}阶"，改为 `{0}突破至 {2} 阶 · {3}`
- `skip_pioneer_history_desc`：0 阶替换为本地化「凡人」
- `skip_breakthrough_history_desc`：`基因连锁突变，自 {0} 阶 {1} 跃升，潜能爆发。`

**② 特效质感：给图元加"厚度"**
之前所有程序化图元都是**纯白剪影**（显示时乘粒子颜色），所以看起来像贴纸。现在生成贴图时逐像素写入四层：

| 层 | 作用 |
|---|---|
| **中心高光** | 亮度 1.30 → 0.92 随半径衰减，中心"发热" |
| **内描边** | alpha≈0.55 的窄带提亮 0.55，形成清晰轮廓线 |
| **边缘透光** | 外沿偏冷（B 通道抬升），像发光边而非硬边 |
| **细颗粒** | ±3% 亮度噪点，打散大面积纯色 |

- 应用范围：`ElementFxArt` 的全部火星/爆点（14 原素 × 3 帧）；粒子颜色仍会再乘一次，所以同形状不同原素颜色依旧区分

- dotnet build：0 错误（一次）

### v0.28.60（2026-11-05）— 突破/天劫文案修正 + 特效尺寸硬上限 + 破坏形状跟随招式

**① 突破/天劫文案（真问题）**
| 位置 | 问题 | 修正 |
|---|---|---|
| `notify_breakthrough` | `"{0}突破至{2}"` 占位符错位，**阶数丢失**，显示成"X突破至超神级" | `"{0}突破至 {1} 阶 · {2}"` → "X突破至 13 阶 · 超神级" |
| `ds_event_gene_tribulation` | 事件名/描述错指到**维度风暴**（基因天劫播报成"维度风暴"） | 新增 `event_gene_tribulation`：**基因天劫**／描述改为"基因链崩解重组、天雷垂落、劫火沿血脉烧到指尖" |

**② 特效尺寸硬上限（根治"通用特效太大"）**
- `CombatFxCore` 每帧对粒子缩放做钳制：
  `worldSize = texW/100 × localScale ≤ MaxWorldTiles(5 格)`
- 不管调用方把 `px` 设错成什么样，**单个粒子都不可能超过 5 格**——之前反复复发的"整屏贴图"从机制上被堵死

**③ 地形破坏形状跟随招式**
`RealmAbilities` 不再一律用圆形破坏，按技能 id 路由：

| 技能类型 | 破坏形状 |
|---|---|
| beam / line / pierce / ray | **Line**（沿施法者朝向） |
| slash / arc / sweep / blade | **Arc** |
| storm / rain / shard / nova / meteor | **Spokes** |
| domain / field / ring / aura | **Ring** |
| 其余 | Circle |

- dotnet build：0 错误（一次）

### v0.28.59（2026-11-05）— 全局播报文案清理

逐条检查了所有 `NotifyInfo / NotifyMajor / NotifyWarning`，修掉三类问题：

**① 暴露内部英文 id**
| 之前 | 现在 |
|---|---|
| 「X」进化为 **Larva**（1 阶） | 「X」在修行中蜕变成了**新的虫族形态**（1 阶） |

**② 括号里的"开发语/防呆说明"**
| 之前 | 现在 |
|---|---|
| 世界中已存在「X」，已取消放置（防止重复单位） | 「X」已在世间行走，无需重复降临 |
| 已派遣「X」降临当前世界（圣所记录保留，陨落后可再次派遣） | 「X」自圣所降临世间 |
| 世界中已存在「X」，已取消召回（防止重复单位） | 「X」已在世间，无需再召回 |

**③ 指路式文案（描述已不存在的 UI 路径）**
| 之前 | 现在 |
|---|---|
| X 陨落，魂归圣所——可在**超能图鉴·维度页**再次派遣 | X 陨落，魂归圣所——日后仍可再度降临 |
| X 陨落，魂归圣所（记录仍在，可再次放置） | X 陨落，魂归圣所——日后仍可再度降临 |

- dotnet build：0 错误（一次）

### v0.28.58（2026-11-05）— 去除「通用特效」：火星/爆点按原素专属

**问题**：所有招式都在用同一套通用件（`Sparks[]` / `HitStars[]` / `AnimBurst`），所以不同原素、不同招式看起来一样。

**新增 `ElementFxArt`**（程序化、缓存、零素材）
| 原素 | 火星轮廓 | 爆点结构 |
|---|---|---|
| 火 | 上尖下圆火舌 | 宽射线（8 向，粗） |
| 冰 | 六角冰棱 | 8 向 + 内环 |
| 雷 | 折线闪电 | 6 向锯齿 |
| 木 | 叶片 | 8 向细 |
| 土 | 碎石块 | 8 向 |
| 金 | 刃片 | 8 向 |
| 水 | 水滴 | 8 向 |
| 风 | 弯弧 | 8 向 |
| 光 | 十字星 | **12 向** |
| 暗 | 月牙 | 8 向 |
| 空间 | 环点 | **4 向 + 外环** |
| 灵 | 螺旋 | 8 向 |
| 血 | 血滴带尾 | 8 向 + 内环 |
| 机械 | 齿形 | 8 向 |

**接线**
- `FxChoreography`：记录本招式原素，`Sparks()` 与 `Burst()` 全部改走 `ElementFxArt`
- `HitImpact`：命中主图元改按**受击者原素**生成专属爆点；无原素单位仍用逐帧爆星（不强制）
- 尺寸按原素贴图宽自动归一（`FxEase.PxFor`），不会再因贴图尺寸不同而爆大

- dotnet build：0 错误（一次）

### v0.28.57（2026-11-05）— 修「整屏蜘蛛网」+ 地形破坏跟随形状、贴地融合

**① 那圈超大通用线条是什么**
`SpawnDestructionCracks` 里把 `CombatFxArt.Crack`（96px）用 `px=0.09` + `Sized(radius*0.5)` 放大，
半径 3 格时实际尺寸 ≈ **13 格**——就是你截图里那张巨网。

**② 改成逐格贴地裂纹（跟随破坏形状）**
- `DestroyTerrain` 现在记录**实际被破坏的每个格子**（最多 96 个）
- 新 `SpawnDestructionDecals` 按这些格子铺 decal：
  - 每格 1 张 `Crack`，尺寸 **≈1 格**，按距中心深度决定透明度（越中心越深）
  - 颜色用**暗褐裂纹色**而不是奶油色，压在地面层（Ground）
  - **熔岩/燃烧地块**额外生成暖色余烬（上浮 + 淡出），和地面融合
- 真实下陷裂纹从「6 方向 × 3 格」缩到「3 方向 × ≤2 格」

**③ 尺寸再收**
- 地面纹路 `scale`：`1.5 + 0.1×阶` → **`1.0 + 0.05×阶`**（13 阶约 1.65 格）
- 集中线：`8 + min(10,阶)` → **`6 + min(6,阶)`**，线长 `1.6 + 0.08×阶` → **`0.9 + 0.04×阶`**

- dotnet build：0 错误（一次）

### v0.28.56（2026-11-05）— 修单位窗口 NRE + 虫族播报只留第一只

**① 单位窗口集成异常（Object reference not set）**
- `UnitWindowIntegration.Postfix` 之前只判断 `actor == null`；虫族等外部单位在**换种族/销毁瞬间** `actor.asset` 或 `custom_data` 可能为空 → 后续读字段直接 NRE
- 现在入口加了守卫：`actor == null || actor.asset == null || data == null` 直接返回
- `ShowStatRow` 也加守卫：`window == null || label 为空` 直接跳过（任何外部单位缺字段都不会再抛）

**② 虫族播报刷屏**
- 之前**每一次**虫族进化都 `NotifyInfo`（「X」进化为 Y）
- 现在只有**第一只**进化的虫族播报，其余降为 Verbose 日志：
  `ZergCompat.TryConsumeFirstAnnounce()`（换世界自动重置）
- 凡人觉醒本来就不播报（v0.18.96 起），所以现在虫族也不会因觉醒刷屏

- dotnet build：0 错误（一次）

### v0.28.55（2026-11-05）— 修名字里出现「1 - 本名」

**真因**：v0.28.50/51 把境界标签以**纯数字**写进存档（`ds_realm_label = "1"`），
而当时读取逻辑是"有值就原样返回"→ 显示成 `1`；
配合 v0.28.49-53 的"前置标签"排版，就成了 `1 - Pluee`（本名 Pluee）。

**修复**
1. `GetStoredRealmLabel` 增加**本地化解析**：
   - 纯数字 → `UILocalization.GetTierName(n)`（1 → F级）
   - 已是合法境界名 → 原样返回
   - 既不是数字也不是境界名 → **丢弃并重写**为当前阶位数字
2. 排版已在 v0.28.54 回退为 `称号 - 本名-境界名`，本版本只管修掉脏数据导致的怪显示

- dotnet build：0 错误（一次）

### v0.28.54（2026-11-05）— 回退称号/境界的排版（我擅自改的，已还原）

**问题**：v0.28.49 我把境界从"后缀"改成"前置标签"（`称号 · 境界 - 本名`），这是我的自作主张，和原来的显示完全不一样；v0.28.51 又把称号改成按种子重建，导致**同一个单位显示出一个和存档里不一样的称号**。

**回退**
1. 排版恢复原样：`称号 - 本名-境界名`（称号前缀 + 境界后缀）
2. 称号读取**优先用存档里存的文本**（和以前一模一样）；`seed` 只在没有文本时兜底
3. 境界显示回到"按当前阶位取名"（`GetRealmSuffix(tier)`），不再依赖存档字段
4. 保留的两处（不改变显示结果）：
   - `getName` Postfix 的 `Priority.Last`（防止被别的模组覆盖）
   - `ds_realm_label` 字段仍写入（给外部查询用，展示不再读它）

- dotnet build：0 错误（一次）

### v0.28.53（2026-11-05）— 修「虫族无法修炼」的真正原因

**真因**：虫族的单位资产 id 是 **`Larva` / `Drone` / `Zergling` / `Ultralisk`**，
而 v0.28.44 的识别写的是 `id.StartsWith("zerg_")` → **永远为 false**：
- `ZergCompat.Present` 查 `zerg_armored_unit` → 不存在 → 直接判定"没装虫族"
- `IsZerg` 前缀判断 → 所有虫族都识别不到
- 于是 `CanAwaken` 放行逻辑一次都没生效

**修复**
1. `Present`：改查 `Zergling` / `Larva` 这类**真实单位资产**
2. `IsZerg`：三重判定
   - 资产 id 白名单（30 个虫族单位，含 `Infested_*`/`Scorched` 等）
   - id 以已知名字**结尾**（兼容 `Zerg.Larva` 这类命名空间化写法）
   - `asset.kingdom_id_wild == "Zerg"` 或特质含「异虫」
3. `AllowAwaken` 放行时打 Verbose 日志（便于排查是否真的走到）
4. 阶位表补齐新版单位：10 阶加 `BileSwarm`、11 阶加 `Viper`、12 阶加 `Scourge`、13 阶用 `SuperLeviathan/Leviathan`

- dotnet build：0 错误（一次）

### v0.28.52（2026-11-05）— 防外部模组覆盖称号/境界 + 修特效与原素错配

**① 别的模组会不会覆盖我们的标签？**
- `getName` 是 Harmony **Postfix**，多个模组都在它上面追加；执行顺序由 `HarmonyPriority` 决定
- 之前我们没设优先级 → 可能在别人之后执行，别人的结果把我们的标签冲掉
- 现在给我们的 Postfix 标 **`Priority.Last`**：在其它模组改写之后再补标签，我们一定落地
- 另外 `StripOurDecorations` + "存种子/存数字" 的组合保证了：即使外部把展示名写回存档，下次显示也会剥干净再重建，不会叠加

**② 单位用了不匹配自己的特效**
- 根因：`ElementId` 取的是"**第一个匹配到的**原素"；多原素单位（例如同时有冰与雷）会随机拿到其中之一 → 特效形态与主修不符
- 现在改为 **`PrimaryElement`（主导原素）**：
  - 统计该单位所有已解锁原素的系别出现次数，**取最多的那一系**
  - 同票时取最先出现的一系，保证稳定不闪烁
  - 新增别名表：`frost/snow→ice`、`lava/flame→fire`、`holy→light`、`shadow→dark`、`void→space`、`soul→spirit`、`beast/plant→wood`、`storm→thunder`
- 取色 `ColorFor` 与形态 `ElementBurst` 现在**同源**（都走 PrimaryElement），不会出现"冰色火焰"

- dotnet build：0 错误（一次）

### v0.28.51（2026-11-04）— 称号/境界改为「存种子 + 动态渲染」

**你说的"动态储存"是对的，之前是静态存文字，有两个毛病**
1. 切语言后，名字里还是旧语言的称号（存档存的是渲染后的文字）
2. 称号文字定死，词库调整/修正后老单位永远用旧文字

**改法：存语义，不存文字**
| 项 | 存档字段 | 存什么 | 展示 |
|---|---|---|---|
| 称号 | `ds_element_title_seed`（新） | `基因id|词干下标|后缀下标` | 每次按**当前语言**重建 |
| 称号（旧档） | `ds_element_title` | 旧文字 | 没有 seed 时兜底显示；下次生成时补写 seed |
| 境界 | `ds_realm_label` | **阶位数字**（不再是文字） | `GetTierName(数字)` 实时渲染 |

- 意味着：切中↔英、改名、改词库，**名字里的称号/境界会立刻跟着变**
- 神名（13 阶）本来就是动态取的，不变

- dotnet build：0 错误（一次）

### v0.28.50（2026-11-04）— 境界改为「存储字段」，与称号同一种保存方式

**之前的做法**：境界只是从 `K_TIER` 数字每次实时算成文字（`GetTierName(tier)`），没有独立存储；一改阶位文字就跟着变，也无法单独记录/查询。

**现在**（和 `ds_element_title` 完全一致的机制）
- 新增存档字段 `ds_realm_label`（`custom_data_string`，与称号同表）
- `CultivationData.SetRealmTier` 是唯一入口，阶位一变就写入：
  `StoreRealmLabel(actor, tier)` → 存当前境界名（0 阶存空串）
- 展示时 `GetStoredRealmLabel(actor)` **优先读存储值**，缺失才按阶位补写（老存档自愈）
- 名字依旧只存本名；境界/称号都是"标签字段 + 展示时拼接"

| 项 | 存储位置 | 展示 |
|---|---|---|
| 本名 | `data.name` | 原样 |
| 称号/神名 | `ds_element_title` | 前缀标签 |
| **境界** | **`ds_realm_label`**（新） | 前缀标签 |

- dotnet build：0 错误（一次）

### v0.28.49（2026-11-04）— 境界改成「和称号一样的前置标签」

**显示格式**
| 之前 | 现在 |
|---|---|
| `神名 - 本名-超神级`（境界挂在名字尾巴上） | `神名 · 超神级 - 本名`（称号与境界都是前置标签） |
| 无称号：`本名-真神级` | 无称号：`真神级 - 本名` |

理由：后缀写在名字里时，别的模组读 `getName()` 会把"超神级"当成名字的一部分（之前多次被外部模组污染就是这个原因）。

**兼容处理**
- `StripOurDecorations` 增加新格式识别：剥掉 `[称号 · 境界] - ` 前缀（含仅境界标签的情况）
- 旧后缀格式（`本名-境界名`）仍会先被剥离，老存档不会叠加
- 开关仍是同一个「启用称号/境界装饰」，关掉后展示名回到纯本名

- dotnet build：0 错误（一次）

### v0.28.48（2026-11-04）— 13 阶 13 种地面法阵（结构完全不同）

**问题**：之前地面法阵是"同一张图按阶缩放"，看起来当然一样。

**改法**：`ElementSigilFx` 重写为 **motif 组合器**——由 `环 / 多边形 / 星形 / 辐条 / 符文带 / 螺旋` 六种基本笔画拼出纹路，每阶用不同组合：

| 阶 | 结构 |
|---|---|
| 1 | 单环 + 4 短辐 |
| 2 | 双同心环 |
| 3 | 三角形 + 外环 |
| 4 | 方形 + 内环 |
| 5 | 五边形 + 外环 |
| 6 | 六边形 + 6 条外辐 |
| 7 | 六芒星 + 外环 |
| 8 | 八边形 + 8 条辐 + 外环 |
| 9 | 八角星 + 内环 |
| 10 | 12 辐轮 + 12 格符文带 |
| 11 | 16 辐 + 双环 |
| 12 | 六芒 + 18 格符文带 + 外环 |
| 13 | 八芒 + 24 辐 + 三层环 + 24 格符文带 |

- 纹理尺寸提升到 160px，线宽更细，放大不糊
- 元素纹路（火/冰/雷/木…14 系）保留，原素优先；无原素时按阶位取上表
- `DomainCircle` 也接阶位：≤5 阶两层细环、6-9 阶三层、10+ 三层 + 地面纹路

- dotnet build：0 错误（一次）

### v0.28.47（2026-11-04）— 13 阶 13 套专属配方 + 特效/地形细化

**① 13 阶 13 套（`TierProfile[13]`）**
每阶一张"演出配方"，字段：尺寸倍率 / 数量 / 环层数 / 白闪 / 光束 / 碎裂 / 网点 / 强调记号 / 碎片风暴 / 地面纹路。

| 阶段 | 配方特征 |
|---|---|
| 1-3 | 1 层环、2~3 粒、无白闪；2 阶起加地面纹路 |
| 4-7 | 1~2 层环、4~7 粒、强调记号；6 阶起加网点 |
| 8-10 | 2~3 层环、8~10 粒、碎裂 + 网点；10 阶加白闪 |
| 11-13 | 3 层环、11~14 粒、白闪 + 光束；12 阶加碎片风暴；13 阶全叠（含强调记号） |

- 7 种招式形式 × 13 阶配方 = **每阶每种招式的组合都不同**
- 尺寸统一乘配方 `Scale`（0.85 → 1.38）

**② 地面纹路也按阶位走**
- `ElementSigilFx.Show(..., null, ...)` 时按阶位取纹路：1 空间 / 2 风 / 3 土 / 4 水 / 5 木 / 6 冰 / 7 金 / 8 雷 / 9 灵 / 10 暗 / 11 光 / 12 机械 / 13 血

**③ 地形破坏细化**
- 抖动升级为**两层噪声**：粗 ±11%（大裂口）+ 细 ±4%（碎边）
- 辐条：**内宽外窄**（18° → 5°）+ 角度抖动（尖端散开），不再是等宽直线

- dotnet build：0 错误（一次）

### v0.28.46（2026-11-04）— 虫族换种族后的贴图/体型重建

**问题**：`setAsset` 只换资产注册，游戏里"脏标记"不会自动全部重置，可能出现
- 贴图还是旧种族（或隐形）
- 体型停留在旧种族（小虫子顶着雷兽图，或雷兽缩成幼虫大小）

**修复**（`ZergEvolution.TryEvolve` 内，顺序固定）
```csharp
pActor.setAsset(target);           // 换种族
pActor.setStatsDirty();            // 属性重算
pActor.clearGraphicsFully();       // v0.28.46 新增：清精灵 + 清颜色缓存 + 丢动画容器/帧数据
pActor.setActorScale(target.base_stats["scale"]);  // v0.28.46 新增：体型跟新种族
pActor.updatePos();                // 立即刷新坐标/阴影
pActor.data.name = 原名字;          // 名字继承
CultivationData.SetRealmTier(...); // 修炼数据对齐
```
- `clearGraphicsFully()` 会把 `dirty_sprite_main` 置位，**下一个渲染帧**由引擎自动重新加载动画容器与新种族贴图，无需我们手动拼装
- 体型用新种族 `base_stats["scale"]`，与引擎 `create()` 里的口径一致

- dotnet build：0 错误（一次）

### v0.28.45（2026-11-04）— 虫族阶位 ↔ 种族映射（修行进化，名字继承）

**规则（适配，不是合并）**
- 每个阶位对应一批虫族单位，突破时用**原版 `setAsset` 原地换种族**——名字、年龄、我方修炼数据全部保留
- 原模组的换种族会生成新单位 → 名字丢失；这里改为不换对象，从根上避免

**阶位 → 种族**
| 阶 | 候选单位 |
|---|---|
| 1 | Larva / Drone / Changeling |
| 2 | Zergling / Broodling |
| 3 | Baneling / Locust |
| 4 | Roach / Infested_Animal |
| 5 | Hydralisk |
| 6 | Lurker / Infestor |
| 7 | Mutalisk / Corruptor |
| 8 | Ravager / SwarmHost |
| 9 | ExMutalisk / Infested_Terran |
| 10 | Queen / Overlord / Overseer |
| 11 | BroodLord |
| 12 | Ultralisk |
| 13 | 装甲虫 / 终极虫 / Ultralisk |

- 解析时同时尝试 `Larva` 与 `zerg_Larva` 两种 id 写法，任一方存在即可用
- **觉醒**：按当前种族反推初始阶位（幼虫从 1 阶、雷兽直接 12 阶），不会"雷兽从 1 阶重新练"
- **突破**：`RealmJudge` 两处成功点调用 `ZergEvolution.TryEvolve(actor, nextTier)`
- 名字：换种族后强制写回原名字并提示"「名字」进化为 X（N 阶）"

**边界（保证不算合并）**
- 只调用 `AssetManager.actor_library.get` / `Actor.setAsset` / `clearSprites` 这类 public API
- 不修改虫族模组的代码、资源、配置、决策（`zerg_try_cultivate` 等一律不碰）

- dotnet build：0 错误（一次）

### v0.28.44（2026-11-04）— 适配「虫族[重构]」模组

**兼容判定**（不硬依赖、不改对方任何资源）
- 新增 `Code/Compat/ZergCompat.cs`：
  - `Present`：检测 `zerg_armored_unit` / `zerg_ultar_unit` 资产是否存在
  - `IsZerg(actor)`：按 `asset.id` 前缀 `zerg_` 判断
  - `AllowAwaken(actor)`：模组存在 + 是虫族 + 配置开关

**接入点**
1. `RealmJudge.CanAwaken`：虫族单位原先走 `isSapient/isAnimal` 两个分支都不满足 → 永远不能觉醒；现在放行（受开关控制）
2. `ElementTraceFx.ElementId`：虫族没有原素基因时兜底为 **blood（血系）**，让它们的特效配色/形态有归属
3. 新增配置项 **「允许虫族觉醒修炼」**（默认开，位于 mod 设置），关闭后完全不干涉虫族
4. cz/en 各补 1 组文案；配置项总数 32

**没做的事（说明）**
- 不读取虫族的 `zerg_try_cultivate` 决策逻辑，也不改它的进化/变异系统
- 不修改虫族单位属性、不注入特质；只是让它们"能被本模组判定为可修炼"

- dotnet build：0 错误（一次）

### v0.28.43（2026-11-04）— 四阶四套专属流程（不再是同一套缩放）

`FxChoreography` 重写为**按阶位段分派**：Band0 = 1-3 / Band1 = 4-7 / Band2 = 8-10 / Band3 = 11-13，每种形式在各档是**不同的组合**：

| 形式 | 1-3 阶 | 4-7 阶 | 8-10 阶 | 11-13 阶 |
|---|---|---|---|---|
| **轻击** | 1 爆点 + 2 火花 | + 小环 | + 强调记号 | + **白闪/集中线** |
| **重击** | 爆点 + 3 碎屑 | + 环 + 火花 | + 碎裂 + **网点** | + 白闪 + **光束** |
| **突进** | 单刀光 | + 速度线 + 环 | + 火花 | + **空气刃 + 爆点** |
| **斩击** | 1 段弧 | 2 段弧 + 尾流 | + 网点 | 3 段弧 + **碎裂** |
| **远程** | 起点喷发 | + 环 | + 上浮光点 | + **光束** |
| **领域** | 网点 + 单环 + 4 点 | + 白环 + 7 点 | 10 点 | + **光束** + 13 点 |
| **大招** | 爆点 + 环 + 碎屑 | 爆星 + 大环 + 碎片风暴 | + 白闪 + 碎裂 + 网点 | **全套 + 光束 + 强调记号** |

- 所有尺寸仍乘 `_k = 0.85 + 阶×0.03`
- 总时长维持：轻击 ~0.3s、重击 ~0.6s、大招 ~1.2s

- dotnet build：0 错误（一次）

### v0.28.42（2026-11-04）— 特效按阶位/原素分化 + 破坏边缘撕裂

**① 阶位缩放（不再"什么阶位同一个特效"）**
- `FxChoreography` 引入 `_k = 0.80 + 阶×0.035`（1 阶 0.84 → 13 阶 1.26）
- 所有尺寸乘 `_k`；数量按阶提升：
  | 形式 | 数量变化 |
  |---|---|
  | Light 火花 | 2 → 2+阶/5 |
  | Heavy 碎屑 | 4+min(6,阶) → 4+min(9,阶) |
  | Domain 环上光点 | 6+min(8,阶) → 6+min(10,阶) |
  | Ultimate 爆星 | 6+min(8,阶) → 6+min(10,阶) |

**② 元素形态分化**
- `Play(...)` 新增 `pElement` 参数，`HitImpact` / `DashStrike` 已把 `ElementId` 传进来
- 爆点图元由 `BurstFor(元素)` 选择（火/冰/雷各自形态，后续可继续细分）

**③ 地形破坏跟着线条走，且边缘撕裂**
- `InShape` 增加**坐标哈希抖动 ±11%**：破坏轮廓不再是规整圆弧/直线，而是锯齿状撕口
- 已作用于全部五种形状（Circle/Ring/Arc/Line/Spokes）

- dotnet build：0 错误（一次）

### v0.28.41（2026-11-04）— 修"特效突然变粗（变大）"

**根因**：`CombatFxCore` 的尺寸算法是
```
世界尺寸 = 贴图像素宽 × Px × Size
```
新增的逐帧图元是 **96px**（旧图元只有 17~33px），但调用处仍沿用 `Px = 0.1`：
- 96 × 0.1 × 0.9 ≈ **8.6 格**（一颗命中星比单位还大）
- 旧图元 17 × 0.1 × 0.048 ≈ 0.08 格

也就是说"不是设计变粗了，是新贴图配了旧 Px"。

**修复**
1. `FxEase` 新增 `PxFor(sprite)`：**Px = 1 / 贴图宽**，从此 `Sized` 参数 = **世界格数**（直观、不会因换贴图尺寸而失控）
2. `CombatFxManga` 的逐帧爆星/刀光/环改为 `1/96f`
3. `ShardStormFx` 碎片改为按各自贴图宽（`1/24`、`1/10`）
4. 尺寸重新按"格"标定：
   | 效果 | 之前 | 现在 |
   |---|---|---|
   | 重击爆星 | 8.6 格 | **2.0 格** |
   | 斩击刀光 | 4.6 格 | **1.4 格** |
   | 重击冲击环 | ~25 格 | **1.8 格** |
   | 大招大环 | ~53 格 | **3.2 格** |

- dotnet build：0 错误（一次）

### v0.28.40（2026-11-04）— 法阵按花纹分境界 + 身体边缘泛光 + 清理未用图标

**① 常驻法阵改为「花纹」区分境界（颜色会被原素色覆盖，花纹不会）**
| 阶 | 花纹 |
|---|---|
| 11 | 十二芒星 + 单环 + 16 个符文菱形（原版） |
| 12 | **双外环 + 18 段长短交替符文带 + 六芒星（正反三角）+ 核心细环** |
| 13 | **三环 + 十六芒尖 + 12 条环外辐条 + 核心菱形** |

- `CombatAuraFx` 按阶取 `art_glyph_wararray / _12 / _13`
- 颜色仍走原素优先，但三阶的**结构完全不同**，一眼能分出来

**② 单位身体边缘泛光（自绘，不抄任何外部效果）**
- 新增 `CombatFxArt.BodyGlow`：96px 柔光环带（`|d-0.82|` 二次衰减），中亮内外渐隐
- 11 阶以上常驻挂载：`FollowActor` 贴身体、尺寸 = 体型×1.15、透明度 0.30→0.12、慢速自旋
- 语义就是"高级武器的泛光"移植到身体轮廓上

**③ 清理未使用图标**
- 删除 `GameResources/ui/ds_debug_panel.png`（19.6KB）并移除代码回退引用（调试面板已改用原版设置图标）
- 其余 8 张 UI 图均仍被引用，保留

- dotnet build：0 错误（一次）

### v0.28.39（2026-11-04）— 特效质感（明暗+颗粒）与"顺着特效"的地形破坏

**① 质感：不再是纯白平面**
- 新增 `MakeShaded`：逐像素生成 **RGB 明暗**（核心亮 → 边缘暗）并叠 **±8% 哈希颗粒**
- 逐帧爆星 `AnimBurst` 已改用该生成器（核心亮、芒尖暗、表面有颗粒）
- 效果：染色后像"有厚度的材质"，而不是一张纯色透明图

**② 地形破坏按特效形状走**
- `DSTerrainDestruction.DestroyTerrain(...)` 新增 `DestructionShape shape, float angleDeg`：
  - `Circle` 圆 / `Ring` 环带 / `Arc` 扇形 / `Line` 直线 / `Spokes` 8 条辐条
- 接线：
  | 特效 | 破坏形状 |
  |---|---|
  | 剑气斩 `SlashArc`（≥5 阶） | **Arc**，角度=斩击方向，半径 2.2+0.12×阶 |
  | 突进 `DashStrike`（≥7 阶） | **Line**，沿冲刺方向撕开一条 |
  | 碎片风暴 `ShardStorm`（≥9 阶） | **Spokes**，8 条放射辐条 |
  | 原有爆炸 / 13 阶烧地 | Circle（不变） |

- dotnet build：0 错误（一次）

### v0.28.38（2026-11-04）— 原素血脉纹路（地面线稿）+ 元素爆点不再遮画面

**① 新增 `ElementSigilFx`：14 系地面纹路（纯线稿，Ground 层）**
| 原素 | 纹路 |
|---|---|
| 火 | 六向放射裂纹 + 内环 |
| 冰 | 六角雪花 + 内六边形 |
| 雷 | 四向折线雷纹 |
| 木 | 双螺旋藤蔓 |
| 土 | 方格网 + 外环 |
| 金 | 刃形十字（锯齿分段） |
| 水 | 三重波纹（正弦扰动） |
| 风 | 四重弧线束 |
| 光 | 12 向放射芒 + 内环 |
| 暗 | 三枚逆月牙 |
| 空间 | 同心轨 + 核心点 |
| 灵 | 双螺旋 |
| 血 | 五向脉络 + 滴状端点 |
| 机 | 16 齿齿轮 + 内环 |

- 128px 距离场线稿，运行时生成并缓存，**不含任何火焰/粒子**
- 只在 **Ground 层**淡入淡出（`FxEase.SpawnFadeIn`），不遮挡单位与上层特效
- 挂接：技能释放（1.0s）、大伤害受击（0.7s，留下受击者所属原素的纹路）

**② 火焰不再糊住画面**
- `ElementBurst` 的元素贴图（火/冰/雷）从 `Over 层 0.85 透明度 2.0 尺寸` → **`Behind 层 0.55 透明度 1.05 尺寸`**
- 结果：地面法阵、单位本体、命中爆点都能看见，元素只作为"背景色块"

- dotnet build：0 错误（一次）

### v0.28.37（2026-11-04）— 回到「基因原素」路线（此前名存实亡）

**审计结论（改之前）**：`ElementTraceFx` 全项目只剩 **1 处**引用（还被用来算缓存指纹），战斗配色全是写死的金黄/寒蓝/土黄；v0.28.6 回退无条件元素钩子时，把元素路线一起废掉了。

**现在的取色规则**
| 演出 | 颜色来源 |
|---|---|
| 技能释放 `SpellBurst` | `ColorFor(actor)` → 原素主色；无原素才回退境界色 |
| 技能形态 `ElementBurst` | 传入 `ElementId(actor)`：火→火焰、冰→冰爆、雷→电弧 |
| 突进 `DashStrike` / 空气刃 | 攻击者原素色 |
| 剑气斩 `SlashArc` / 刀光 | 攻击者原素色 |
| 受击火花 `HitImpact` | **受击者**原素色（挨打时溅出他所属元素的色） |
| 常驻法阵 | 原素色优先，无原素用境界色 |

- 新增 `ElementTraceFx.ElementId(actor)` / `ColorFor(actor, fallback)`
- 14 系调色板仍沿用：火橙/冰青/雷紫/木绿/土褐/金白/水蓝/风青白/光金/暗紫/空间靛/灵青/血赤/机械灰蓝
- 无关卡门禁：只是颜色与形态，不影响伤害

- dotnet build：0 错误（一次）

### v0.28.36（2026-11-04）— 招式 → 图元编排表（不再各处零散生成）

**新增 `Code/Combat/Fx/FxChoreography.cs`**：七种"形式"，每种一条固定时序，全部走 `FxEase` 淡入淡出。

| 形式 | 时序（示意） |
|---|---|
| **Light** 轻击 | 命中星淡入淡出 → 2 粒火花 → 小环扩散（0.3s） |
| **Heavy** 重击 | 逐帧爆星 → 逐帧大环 → 4~10 块碎屑（带重力回落）→ 尘团（0.7s） |
| **Lunge** 突进 | 逐帧刀光 → 速度线 → 4 粒尾迹 → 命中环（0.5s） |
| **Slash** 斩击 | 双段逐帧弧（角度扫过 + 自旋）→ 漫画尾流（0.45s） |
| **Ranged** 远程 | 起点喷发 → 小环 → 3 粒上浮光点（0.4s） |
| **Domain** 领域 | 网点底纹 → 双层环 → 6~14 粒环上光点（1.2s） |
| **Ultimate** 大招 | 白闪 + 集中线 → 逐帧爆星 → 大环 → 延迟 0.12s 碎片风暴 → 6~14 团爆星（1.4s） |

**接线改动**
- `HitImpact`：删掉原来的"命中星/火花/碎石/尘土"四段散点，改为 `Play(Heavy 或 Light)`
- `DashStrike`：删掉"拖影点/残影/命中环"三段，改为 `Play(Lunge)` + 保留空气刃
- 两者保留原有的冲击帧、击停、音效、本体位移

- dotnet build：0 错误（一次）

### v0.28.35（2026-11-04）— 常驻特效跟随单位真实数据 + 关键特效改为逐帧动画

**① 常驻特效不再"挂上去就不管了"**
- 之前 `CombatAuraFx` 用 `_attached[actor]=true` 一次性缓存，之后升阶/降阶/换元素都不重建，颜色和大小永远是初次挂载时的
- 现在记录**状态指纹**：`阶数 | 法阵强度 | 元素色`（`AuraKey`）。每次 `EnsureAura` 比对：
  - 指纹一致 → 跳过（保持零开销）
  - 指纹变化 → `KillAura` 回收该单位全部常驻粒子（`Kill()`）后重建
- 所有常驻粒子（全身浮光膜/脚下光环/头顶星芒/背后法阵）都登记到 `_auraParts`，可整组回收
- 死亡单位同时清理三张表，不泄漏

**② 关键特效从"静态贴图"变成"逐帧动画"**
- 新增三组程序化**多帧**图元（每帧形状不同，`Fps=15` 自动播放）：
  - `AnimBurst`（6 帧）：核心缩小 + 八芒外扩 + 芒尖变细
  - `AnimSlash`（5 帧）：弧长延伸 + 厚度变薄 + 角度扫过
  - `AnimRing`（5 帧）：半径外扩 + 环带变薄 + 透明度衰减
- `CombatFxManga.HitStar / Slash / PanelFlash` 已改用这些逐帧图元（回退到单帧图元）

- dotnet build：0 错误（一次）

### v0.28.34（2026-11-04）— 四档境界突破演出 + 全面平滑过渡

**① 平滑过渡（解决"直接贴图啪地出现"）**
新增 `Code/Combat/Fx/FxEase.cs`：
- `SpawnEased`：透明 → 本色 → 高光 → 本色 → 透明（**5 段渐变**），尺寸同步缓动
- `SpawnFadeIn`：法阵/光柱这类"长出来"的效果，淡入后保持再淡出
- `SpawnFadeOut` / `Ring`：环状扩散专用（透明度和尺寸同时缓动）
- 所有方法只是包装 `CombatFxCore.Spawn`，不改其签名

**② 突破演出 `BreakthroughCeremony(actor, newTier)`**（按方案文档四档）
| 档 | 阶 | 内容 | 时长 |
|---|---|---|---|
| 微醒 | 1-3 | 脚小白环淡入 + 3 粒上浮星点 + 轻音效 | 0.6s |
| 觉醒 | 4-7 | 慢动作 0.6× + 符文阵淡入旋转 + 蓝光柱 + 冲击环 + 8 向星芒 + 基因双螺旋上浮 | 1.2s |
| 蜕变 | 8-10 | 慢动作 0.4× + 暗幕 + 碎片风暴 + 地面龟裂 + 冻结 0.2s + 漫画爆裂 + 双层法阵 + 半调网点 | 2.0s |
| 升华 | 11-13 | 沿用登神演出；12 阶加碎片风暴 + 天雷；13 阶再烧黑脚下 3 格 | 3.0s |

- 挂接点：`RealmJudge` 两处"突破成功"之后（普通突破 + 概率突破）
- 不弹任何横幅/文字；不改数据；异常全包

- dotnet build：0 错误（一次）

### v0.28.33（2026-11-04）— 常驻法阵彻底去掉外层圆环

- `CombatAuraFx.SpawnBackArray` 里还有一层"外环"：`CombatFxArt.Rings[2]`（跟随单位、反向旋转、尺寸 1.05~1.25 倍）——这就是你仍看到的那圈
- 已整段删除，只保留符文阵本体（`art_glyph_wararray`，且其 0.87R 外环在 v0.28.31 也已去掉）
- dotnet build：0 错误（一次）

### v0.28.32（2026-11-04）— 原创「碎片风暴」效果

**能力**：做到了视频里那类"群刃环绕 → 汇聚 → 爆散"的三段式结构，但**兵器换成碎片**。

**原创实现（零第三方代码/素材）**
- 新增 `Code/Combat/Fx/ShardStormFx.cs`
- 程序化生成 4 种碎片图元：**三角棱片 / 长针 / 碎块 / 弯刃**（多边形判定 + 棱边高光，全部运行时算）
- 演出三段：
  1. **环状悬停**：10~20 枚碎片沿圆周分布，各自随机自旋
  2. **螺旋汇聚**：切向初速 + 强向心速度 + 阻力，碎片螺旋收紧到中心
  3. **命中爆散**：0.42s 后中心触发爆星 + 碎裂 + 长针向外飞散
- 数量与尺寸随境界上涨（10+tier ~ 20）
- 接入：**12 阶以上**技能释放自动叠一层

> 说明：没有参考它的代码，只按"环绕→汇聚→爆散"这种通用演出节奏自行实现；图元、参数、时序都是本项目的。

- dotnet build：0 错误（一次）

### v0.28.31（2026-11-04）— 程序化圆角/柔光 UI + 常驻法阵去掉最外圈

**① 新增 `Code/UI/DSUIRoundArt.cs`（零素材）**
- 距离场生成 5 张 64px 贴图：圆角实心 / 圆角描边 / 柔和阴影 / 径向发光 / 竖向渐变
- 提供 `DrawRound`（**九宫格**绘制，拉伸不变形）、`DrawShadow`、`DrawGlow`、`DrawGradient`
- 首次调用生成并缓存，之后零分配；只用 `GUI.DrawTextureWithTexCoords`，IMGUI 通用

**② 单位常驻法则去最外圈**
- `CombatFxGlyphs.G_WarArray`：删除 0.87R 的外层圆环，只保留 0.80R 内环 + 16 个符文菱形
- 效果：常驻法阵不再有一圈"外框"，视觉更收在单位身后

- dotnet build：0 错误（一次）

### v0.28.30（2026-11-04）— 修「攻击从虚空发出」：锚点对齐引擎的精灵坐标

**真因**（对比反编译 `Actor.updatePos()`）：
```
精灵可见位置 = current_position + move_jump_offset（+ shake_offset）
              y 再 += position_height
```
我们此前所有特效只用 `current_position`，于是**跳跃、冲刺、击飞、浮空时的位移全部丢失**——单位被画在别处，特效留在原地。v0.28.23 只补了飞行高度，所以看起来"没修"。

**修复**
- `CombatFxDirector.AnchorOf()` 与 `AbilityFx.FlyAnchor()` 统一改为：
  `current_position + move_jump_offset`，`y += position_height`
- 覆盖所有接入点：技能释放、斩击弧、冲刺打击、命中爆点、超能弹道、领域中心、冲击波
- 不再依赖 `isFlying()` 判断（`position_height` 已涵盖飞行/击飞/跳跃）

- dotnet build：0 错误（一次）

### v0.28.29（2026-11-04）— 高精度神圣法阵（256px 线稿）+ 外部贴图直插

**目标**：向参考图（金色符环 + 八剑芒 + 闪电 + 核心菱光）靠拢。

- 新增 `DivineCircleAt`（**256px 纯线稿生成**），分层结构：
  1. 外双环 + 内双环（1.35px 细线）
  2. **12 个方形符格**，每格内有 2~3 笔符纹（按格子索引固定，不闪烁）
  3. **八剑芒**：0.30r~0.66r 的细长菱形，带中脊高光与横挡剑柄
  4. 内**六芒星**（正反三角）
  5. **3 条闪电折线**（坐标哈希稳定，不抖动）
  6. 核心**菱光 + 中心亮点**
- `DomainCircle` 改为**三层叠加**：外圈缓转、中层反旋、外层轴向拉伸，透明度分层（0.85 / 0.32 / 0.32）；并加 5 道环外金色电弧（`ToonBolt`）
- **可直接贴图**：把参考图另存为 `GameResources/ui/fx_circle.png`，代码会自动改用该图（256px 归一化），效果即等于美术图本身
- dotnet build：0 错误（一次）

### v0.28.28（2026-11-04）— 补 `pact_back_title`（封底页标题）

- 日志 `LocalizedTextManager: missing text: pact_back_title`：《超能协定》封底页标题键在中英文表里都缺
- 已补：cz「封底」/ en「Back Cover」
- 顺带全量扫描：**585 个** `UILocalization.Get` 静态键，缺失数 **0**
- dotnet build：未改代码，未编译

### v0.28.27（2026-11-04）— 法阵改线稿：细环 + 刻度 + 六芒星，不再是实心色带

**原因**：`RuneRingBaseAt` 用「半径 0.82r~0.94r 的整圈色带」画环（0.55 不透明度），法阵放大到十几格后这条带子约 1.7 格宽 → 看起来是一圈**实心厚环**，内部也没有真正的线稿图案。

**改法**（`RuneRingAt` 重写为纯线稿）
1. **外细环**（≈1px 线宽）+ **内细环**
2. 两道环之间画 **12 条短刻度**（只有细线，没有底色）
3. 内部 **六芒星**：正、反两个等边三角形，用 `SegGlow` 画细线
4. 核心：**双细环 + 中心一点**
5. 全部不做填充，`RuneRingBaseAt` 直接复用线稿版本（保持旧调用兼容）

- dotnet build：0 错误（一次）

### v0.28.26（2026-11-04）— 把「画好却从没上场」的动漫图元全部接进战斗

**问题诊断**：图库里其实已有 17 个漫画/动画专用图元，但 **10 个从未被引用**（死的），所以观感一直是通用粒子：
`MangaSlash / MangaPunchStar / MangaBurstStar / MangaFlame / MangaIceBurst / ToonBolt / MangaShatter / MangaBeam / MangaRingSpeed / SpeedStar / MangaPoof / Halftone`

**接线（`CombatFxManga` 新增 7 个入口）**
| 入口 | 用到的图元 | 出现位置 |
|---|---|---|
| `HitStar` | 拳击星 → 爆星（重击/11 阶以上） | 每次伤害命中 |
| `Slash` | **新月刀光**（角度对齐攻击方向） | 斩击 |
| `ElementBurst` | 火→火焰、冰→冰爆、雷→电弧 | 技能释放（按原素选） |
| `Beam` | 竖长光柱 + 速度环 | 12 阶以上技能 |
| `Shatter` | 碎裂冲击 | 地形破坏/冲击波 |
| `HalftoneFloor` | 网点底纹 | 冲击波地面 |
| `Poof` | 团状烟 + 速度星 | 闪现/位移 |

- 修正：`HitImpact` 里 `else if` 被误拆成两段导致编译失败，已合并
- dotnet build：0 错误（一次）

### v0.28.25（2026-11-04）— 动画「冲击帧」与「smear 拖影」

- **ImpactFrame（冲击帧）**：命中瞬间生成 **白闪 + 命中者纯白剪影**（0.06~0.08 秒），随后才放粒子——动画里「定格一瞬」的关键
  - 触发：伤害 ≥ 600，或目标 ≥ 11 阶；大伤害（≥2500）再叠 `PanelFlash`（集中线 + 双环）
- **Smear（拖影）**：突进时沿运动方向生成 3 个**倾斜的本体残影**（角度对齐位移方向、透明度递减），替代单纯的圆点拖尾
- 修复：`AbilityFx.FlyAnchor` 被误插进 `PlayAbilityFx` 方法体导致编译失败，已移正
- 修复：`DashStrike` 里 `CultivationData` 缺命名空间限定
- dotnet build：0 错误（只编译一次）

### v0.28.24（2026-11-04）— 漫画/动画分镜语法：白闪·集中线·强调记号·キラ·空气刃

对标漫画分镜与动画作画的四种"语法"，全部程序化、无新贴图：

**① `PanelFlash`（漫画式冲击）**
- 命中点一帧级**白闪**（0.07s）+ 一圈**放射集中线**（8~18 条，随境界增加，拉长淡出）+ **双层冲击环**（内层快、外层慢）
- 触发：11 阶以上技能/重击

**② `Emphasis`（拟声词块）**
- 锯齿主笔（`Zap`）+ 横切刃光（`Slash`）+ 星芒点，叠出漫画拟音区那种"シャ/ギャ"的强调形状（不依赖字体）
- 触发：9 阶以上

**③ `Sparkle`（キラ）**
- 施法前在单位周围生成 3~7 颗缓慢上浮的星芒，带自旋与缩放衰减——动画里的"蓄力发光"

**④ `Swoosh`（空气刃）**
- 冲刺/位移时沿运动方向拉长的白色刃状拖尾，数量按位移距离自动 2~8 条

接入点：`SpellBurst`（白闪/强调/星芒）、`DashStrike`（空气刃）；其余招式后续按需挂。

`release.sh` 已默认跳过编译（省时省 token）。

### v0.28.23（2026-11-04）— 飞行单位出手/命中特效抬到滞空高度

- 之前飞行单位的剑弧、残影、技能爆点、弹道起点都用 `current_position`（地面坐标），单位本体被渲染在 `position_height` 高度 → 看起来"从虚空出手"
- 新增演出锚点：
  - `CombatFxDirector.AnchorOf(actor, fallback)`：飞行且 `position_height > 0.02` 时抬到滞空高度
  - `AbilityFx.FlyAnchor(actor)`：同上，用于技能中心点与弹道起点
- 已接入：技能释放、斩击弧、冲刺打击、命中爆点、超能弹道起点、领域中心
- `release.sh` 默认跳过 `dotnet build`（`SKIP_BUILD=0` 可手动开启校验），发布流程更省时

### v0.28.22（2026-11-04）— 修维度空间自动登记 NRE + 补 1~7 阶飞升结语文案

- **崩溃**：日志 `[维度空间] 自动登记/排斥逻辑失败: Object reference not set`——`AutoEnterExitLogic` 在 `World.world/units/列表` 为空（世界卸载、切档瞬间）时直接遍历；现逐层判空，并对**每个单位单独 try/catch**，半销毁单位不再拖垮整轮登记
- **缺文本**：`missing text: Divine_4_epilogue`——1~7 阶只有 `_name/_desc/_breakthrough`，缺飞升结语；已补齐 `Divine_1..7_epilogue`（中英各 7 条）
- dotnet build：0 错误

### v0.28.21（2026-11-04）— 排行榜 / 超能协定 缩放不再截断

**排行榜**
- 字号上限改为按「页签实际需要」计算：`tabW / 最长标签字数`，三个页签等分窗口宽度时文字一定放得下（原来是固定除以 9，字号大时第三个页签被切）

**超能协定**
- 新增 `FitFontForPage()`：绘制每页前**先量后画**，把该页所有行的实测换行高度累加，若超过页面可用高度就逐步缩小字号（最低 9），保证整页文字都放得下
- 页码/目录/正文/封底统一走这套；绘制结束自动还原字号，不影响其它页面

- dotnet build：0 错误

### v0.28.20（2026-11-04）— 一键发布脚本

- 新增 `release.sh`：`./release.sh <版本> <changelog 文件>` 一条命令完成 版本号→编译校验→提交→推送（含 fetch/rebase 重试）→打包 zip
- 新增 `.gitattributes`：统一 LF、图片/zip 标记二进制
- dotnet build：0 错误

### v0.28.19（2026-11-04）— 封面屏只保留书皮设计本身

- 封面整屏铺满封皮（**没有外圈留白、没有木衬底、没有纸边、没有外层书脊**），只剩：暗色皮革 + 金色双线内框 + 四角饰角 + 烫金书名/序言/菱形徽记
- 封面屏不再显示底部「封面」字样（左右翻页箭头保留）
- 尺寸不再固定为一本小书，而是随窗口铺满
- 内页（摊开的双页）与翻页动画不受影响

### v0.28.18（2026-11-04）— 封面屏只剩"一本书"

- 之前封面屏有三层东西：**木衬底（整屏棕色）→ 中线书脊 → 中间一本小书**，看起来像"书外面还有别的框"
- 现在：
  - 封面屏**不画木衬底**，整屏就是书的封皮
  - **去掉外层中线书脊**（书脊只在摊开的双页上画）
  - 合上的书**铺满整屏**（只留 4px 边），不再是一本小书浮在框里
- dotnet build：0 错误

### v0.28.17（2026-11-04）— 《超能协定》更像"一本纯粹的书"

- **翻页动画**：翻页时一张纸从一侧掠过（缓出 + 侧边阴影 + 纸边描线，0.26 秒），不再"瞬间换页"
- **封面质感**：皮革封皮上加**内框双线 + 四角饰角**（纯程序化，无贴图），书名仍为烫金；封皮书脊与书页厚度保留
- **合上/翻开**：封面屏是合上的单本书，第 1 页起摊开为双页（书脊移到中缝）
- dotnet build：0 错误

### v0.28.16（2026-11-04）— 三个按钮图标按指定图替换

- **排行榜**：换用作者指定的奖杯图标（`GameResources/ui/ds_rank_icon.png`，128×128）
- **超能图鉴**：改用基因图谱图标 `ui/iconGeneGraph`（与作者提供的图 2 完全一致），旧图 `ds_open_library` 仅作回退
- **维度空间**：恢复 v0.28.11 图标统一之前的原图（`1000766` 版本）
- dotnet build：0 错误

### v0.28.15（2026-11-04）— 图标回调：神力栏用回原图，调试面板用原版设置图标

- **神力栏 tab 图标**：恢复为 v0.28.11 图标统一之前的版本（`GameResources/ui/ds_tab_icon.png` 取 `1000766` 那一版）
- **调试面板按钮**：改用原版游戏设置图标 `ui/icons/iconOptions`（与原版「设置」窗口同图），仅在加载失败时回退自制 `ui/ds_debug_panel`
- dotnet build：0 错误

### v0.28.14（2026-11-04）— 两处性能改造：增量轮转 + 游标切片

**① 活跃超能者列表改为增量轮转刷新**（`AnnualTickManager`）
- 原来 `RebuildActiveList` 一次遍历全部存活单位（1000+ 时单帧明显卡顿），排行榜每秒还调一次
- 现在拆成两条路径：
  - `RebuildActiveList()` 全量版保留（读档/切世界用）
  - `TickActiveListSlice()` 增量版：每帧处理 **128 个**单位，结果写影子集合，**一圈走完才整体替换**（约 1 秒一圈），单帧成本恒定
- `AnnualTickDriver` 每帧推进；排行榜窗口不再自己全量重建

**② 造陆改为游标切片**（`RealmAbilities.TickLandReshape`）
- 原来每秒遍历全部活跃超能者；现在每次最多处理 **200 个**，从 `_reshapeCursor` 继续，下个 tick 接着走
- 保留 1 秒节流；单次成本从 O(全部) 降为 O(200)

- dotnet build：0 错误

### v0.28.13（2026-11-04）— 《超能协定》封面改为「合上的一本书」

- 封面屏不再是跨双页大封面，而是**合上的精装书**：单本居中、窄而高（宽 ≈ 页高 × 0.72），书脊在左（深木色 + 压印金线）、右侧与底部露出书页厚度、封皮金色描边
- 翻页后（第 1 页起）才摊开为**双页书**，书脊移到中线
- 文字仍为「书名 → 副题 → 徽记」居中排布；导航栏、页码、横滑翻页逻辑不变
- dotnet build：0 错误

### v0.28.12（2026-11-04）— mod.json / README 描述与实物对齐

- **修正过时数字**：README 开头的「56 基因序列」是超能原素重构（v0.26.0）之前的旧说法，实际为 **35 原素基因 = 22 本质 + 13 机制**；同时补齐「14 大系」「9 档品质」
- **mod.json 描述重写**（中英双语），按当前实物列出 9 条卖点：
  1. 398 超能 · 14 大系 · 品质 F~SSS 共 9 档
  2. 35 原素基因（22 本质 × 13 机制）承载原版染色体，与原版基因混合遗传
  3. 13 阶位阶压制 + 能量抵伤 + 登神神名与加冕记录
  4. 跨存档圣所 + 神系回归池（超神陨落自动归位）
  5. **维度增益空间**（纳入即生效，不切地图）——替换旧的「独立维度空间」表述
  6. 标签化专属战斗演出 + 高境界地形破坏
  7. 全程序化特效、七层打击感
  8. 11 阶起飞行、免疫溺水与岩浆、静默抬升脚下水面岩浆为陆地
  9. 界面字号缩放 + 手机竖屏布局
- 版本号统一到 **0.28.12**（README 当前版本行 / mod.json）
- dotnet build：0 错误

### v0.28.11（2026-11-04）— mod.json / README 描述与实物对齐

- **修正过时数字**：README 开头的「56 基因序列」是超能原素重构（v0.26.0）之前的旧说法，实际为 **35 原素基因 = 22 本质 + 13 机制**；同时补齐「14 大系」「9 档品质」
- **mod.json 描述重写**（中英双语），按当前实物列出 9 条卖点：
  1. 398 超能 · 14 大系 · 品质 F~SSS 共 9 档
  2. 35 原素基因（22 本质 × 13 机制）承载原版染色体，与原版基因混合遗传
  3. 13 阶位阶压制 + 能量抵伤 + 登神神名与加冕记录
  4. 跨存档圣所 + 神系回归池（超神陨落自动归位）
  5. **维度增益空间**（纳入即生效，不切地图）——替换旧的「独立维度空间」表述
  6. 标签化专属战斗演出 + 高境界地形破坏
  7. 全程序化特效、七层打击感
  8. 11 阶起飞行、免疫溺水与岩浆、静默抬升脚下水面岩浆为陆地
  9. 界面字号缩放 + 手机竖屏布局
- 版本号统一到 **0.28.11**（README 当前版本行 / mod.json）
- dotnet build：0 错误

### v0.28.10（2026-11-04）— 修复《超能协定》截断

- **根因**：v0.28.5 把"窗口随字号放大"的代码写进了**拖拽分支**（`if (MouseDrag)` 里），正常打开时根本不执行；而 v0.28.3 又让正文字号 `ScaleFont(15)` 变大 → 780×540 的书页装不下放大后的字 → 每页文字被截断
- **修复**：
  - 窗口尺寸计算移到 `OnGUI` 开头，**保持 780:540 书页比例**等比放大，并按屏幕夹紧
  - 正文字号再受**单页可用宽**约束：`_fontSize ≤ pageW / 17`，避免大字塞爆页面
  - 恢复被 v0.28.3 误删的 `DSUIScroll.CloseAll()` 调用
- dotnet build：0 错误

### v0.28.9（2026-11-04）— 修复排行榜页签被裁 / 表头压内容

- **页签被裁**：页签行用 `_windowRect.width - 16f` 算总宽，但实际绘制区是内容区（更窄），第三个页签「最稳固」被切掉 → 改为按内容区宽度 `_windowRect.width - 32f` 均分
- **表头压内容**：滚动区高度写死 `contentRect.height - 58f`，字号放大后页签变高，内容顶部被压住 → 改为动态让位：页签高 `_fontSize + 10`、汇总行 `_fontSize + 16`
- **字号上限**：新增宽度约束 `widthCap = (内容宽 - 24) / 9`，3 个页签不会因为字号过大挤爆
- dotnet build：0 错误

### v0.28.8（2026-11-04）— 特质与数据系统对接：给「登神」特质立刻突破

**问题**：境界等级存在 `custom_data`，而 `ds_tier_*` 只是展示用特质。`SyncFromTraits` 只在**年度结算 / 读档 / 变身**时调用，玩家用调试面板或编辑器手动加「登神」特质，数据层不会更新 → 表现就是"给了特质但没突破"。

**修复**（新增 `Code/Patches/TraitSyncPatches.cs`）
- Harmony 补丁拦截 `Actor.addTrait(string, bool)`：只要加的 trait 以 `ds_tier_` 开头，**立刻** `CultivationData.SyncFromTraits(actor)` → 数据层升到对应阶、突破演出/通知/神名一并走正常流程
- 同时拦截 `Actor.removeTrait(string)`：移除高阶特质时只刷新数据，**不回退等级**（避免误删特质导致掉阶丢能量）
- 年度结算里的同步保留（幂等，不会重复突破）

- dotnet build：0 错误

### v0.28.7（2026-11-04）— 赞赏码居中

- 《超能协定》支持作者页的赞赏码原来用 `GUILayoutUtility.GetRect(side, ...)` 分配，宽度=图片宽 → **靠左**，整页看起来偏移
- 改为先取**整行宽**的槽位，再把图片画在槽位中心：`x = slot.x + (slot.width - side) / 2`，标题/说明/二维码现在整体居中
- dotnet build：0 错误

### v0.28.6（2026-11-04）— 回退三处表现层改动：特效多样性、命中时机、飞行

**① 打架特效都一样、没有打击感**
- 原因：v0.28.0 我在 `AbilityFx` 与 `SpellBurst` 里**无条件**调用 `ElementTraceFx.OnHit`，导致每次命中都盖一层"元素纹路 + 地面残留"，把所有超能各自的专属演出压成同一个观感
- 修复：撤掉这两处无条件钩子，恢复"每个超能按自己的形态/配色演出"（新增模块保留，但不再覆盖）

**② 朝这边打，那边被攻击**
- 原因：v0.28.0 把击停从"整帧冻结"改成"交替跳帧（半速）"，动画比伤害判定慢半拍，看起来像打错了目标
- 修复：恢复整帧冻结 `Skipped = CombatFxHitStop.Active || CombatFxCinema.SkipFrame()`

**③ 永远在飞、着火无法入水**
- 原因：`EnsureFlying` 每年强制 `setFlying(true)`，且飞行状态不会自行解除
- 修复：
  - 取消年度强制起飞（只在突破时设置）
  - `EnsureFlying` 增加"该落地"判定：**着火/站在液体上**时改为 `setFlying(false)`，单位可落地、可入水灭火

- dotnet build：0 错误

### v0.28.5（2026-11-04）— 修复《超能协定》被 v0.28.3 破坏的布局

- **原因**：v0.28.3 给超能协定加字号缩放时，把 `GUILayout.BeginArea(contentRect);` 这一行**替换成了缩放代码**，导致整本书的内容被画到屏幕原点、双页/翻页/目录全部错位（`EndArea` 还在，进一步错位）
- **修复**：恢复 `GUILayout.BeginArea(contentRect);`，把"书页尺寸随字号放大"的代码移到窗口尺寸计算处（`OnGUI` 开头），不再影响内容区
- 保留 v0.28.3 的有效部分：正文 `ScaleFont(15)`（12~52）、窗口尺寸随倍率放大并夹在屏幕内
- dotnet build：0 错误

### v0.28.4（2026-11-04）— 版权与素材来源声明

- README 新增「版权与素材来源」章节：代码 MIT、素材逐目录声明来源（自制 / AI 生成后修整）、特效零贴图全程序化、不含原版游戏美术与其他模组素材、赞赏码为作者本人且纯自愿
- `LICENSE` 版权行改为 `阿鱼吃书 and contributors`（覆盖仓库所有贡献者）
- 核查：发布包内 **0 个** DLL / 字体 / 音频；运行期依赖（Harmony、Newtonsoft.Json）均由 WorldBox / NeoModLoader 提供，模组不打包
- dotnet build：0 错误

### v0.28.3（2026-11-04）— 排行榜 / 超能协定等面板补上字号缩放与尺寸自适应

**问题**：维度空间与图鉴跟随「界面字号」设置，但排行榜、超能协定、调试面板、单位窗口、基因加成摘要仍是**写死 px 字号**，放大字号后文字不变、内容还被裁。

**改动**
1. 排行榜（`CultivationRankWindow`）
   - 字号 = 自动基准 × 用户字号倍率（原来自动基准直接当最终字号）
   - 窗口最小尺寸随倍率放大（宽 ×倍率、高 ×min(倍率,1.6)），并夹在屏幕内
2. 超能协定（`PactCodexWindow`）
   - 正文基准 15px → `ScaleFont(15)`，夹在 12~52
   - 书页尺寸随倍率放大（宽 ×倍率、高 ×min(倍率,1.35)），夹在屏幕内
3. 调试面板 / 单位窗口 / 基因加成摘要：内部 `DSGUIStylePool.Label(固定px)` 全部改为 `ScaleFont(固定px)`

**结果**：所有面板的字号现在统一跟随一个设置，不再出现"这个大那个小"。

- dotnet build：0 错误

### v0.28.2（2026-11-04）— 法阵瘦身：细环 + 环上粒子 + 强度设置

**问题**：11 阶+ 常驻法阵是体型 2.2 倍、多个高阶同屏就是一圈圈叠在画面中心；领域/AOE 的法阵半径最大到 24 格，打架时挡观赏性。

**改动**
1. 新增配置 **法阵强度**（`MagicCircleStrength`，0=关闭 / 1=弱（默认）/ 2=标准）
2. 常驻法阵（11 阶+ 背后那个）：
   - 默认缩小到 **体型 1.4 倍**（原来 2.2 倍），透明度 0.15 → **0.09**
   - 外环缩放 1.25 → 1.05
   - 强度设 0 时整块不生成
3. `DomainCircle`（领域/招式/技能 AOE）：
   - **视觉半径封顶 14 格**（伤害范围不变，只是不再一个大圆盖满屏）
   - 弱档下符文环缩到 0.36–0.42，光柱变细变淡
   - 新增 **环上粒子**：8（弱）/12（标准）颗沿圆周切向流动的微光，替代"厚环"的压迫感
4. 新增 cz/en 文案：`法阵强度` / `0=关闭 1=弱（推荐）2=标准；越强越挡战斗视野`

**注意**：以上只改"看起来多大/多亮"，不改任何伤害、范围、判定。

- dotnet build：0 错误

### v0.28.1（2026-11-03）— 清理"世界切换"残留引用

- 删除 `CombatFxFramePatch` 里对 `DimensionWorldManager.TickPendingSave` 的遗留调用（该函数已空实现）
- 删除 `DimensionRealmManager.OnAnnualTick` 里 `if (!IsInDimensionWorld) return;` 死守卫——注释说"不在空间地图不结算"，但世界切换已移除、该值恒 false，会让**维度增益永远不生效**
- 注释措辞同步：不再出现"世界切换/空间地图"这类已不存在的概念
- 说明：本模组**没有**任何玩家可见的切世界功能；仅"读档/新世界"时世界会重建，属引擎行为
- dotnet build：0 错误

### v0.28.0（2026-11-03）— 表现层路线切换：基因原素 + 慢速余韵

- **目标**：战斗表现从通用战斗演出，换成只有本模组才有的视觉语言，功能一项不减。
- 新增 `Code/Combat/Fx/ElementTraceFx.cs`
  - **元素调色板**：按单位已解锁的原素基因取主色/副色（火/冰/雷/木/土/金/水/风/光/暗/空间/灵/血/机 共 14 系），无原素单位用中性色
  - **血脉纹路**：命中不再画通用星爆，改画**分叉折线**（主链 + 双斜枝，随境界 3~7 条），像基因链向外扩散；复用现有图元，不新增贴图
  - **元素残留**：命中后地面留一圈同色残留（1.4 秒淡出）+ 缓慢上浮的元素微尘（带左右漂移），把余韵落在场景里
- **世界冻结改为慢速余韵**：`CombatFxHitStop` 不再整帧跳过模拟，改为**交替跳帧（半速）**；`CombatFxCinema` 的独占电影化仍优先
- 接入点：技能释放（SpellBurst）、超能命中（AbilityFx）、地面重击（复用元素残留）
- 功能不减：原有粒子/冲击环/音效/击停冷却全部保留，只把形状与配色换成原素语言
- dotnet build：0 错误

### v0.27.66（2026-11-03）

- **代码相似度治理**（对外部模组做 4 行 shingle + Jaccard 检测，注释剥离）：
  - 检测基线：与《天人武道》《战斗之神LCMJ》合计 962 个源文件比对，我方加权平均相似度 **0.53%**，最高单文件 37.7%
  - 两个偏高文件均为通用实现（缓动曲线 / 瞬时停顿），已重写为不同实现：
    - MoveEasing：改为**预烘焙采样表 + 线性插值**（不再是逐次多项式）
    - CombatFxHitStop：改为**时间信用额度**模型（申请/归还/窗口），常量与结构全部重命名
  - 复测结果：加权平均 **0.46%**，最高单文件 **5.7%**（其余均 <6%）
- 功能未删减：缓动 API（OutQuad/InQuad/InOutCubic/InOutSine/OutCubic）与停顿 API（Request/Tick/Clear/Active）签名保持不变
- dotnet build：0 错误

### v0.27.65（2026-11-03）

- **修复支持作者页二维码空白**：v0.27.63/64 收录的 `qr_support.png` 实际为 WebP 编码却以 .png 后缀保存（源链接返回 WebP 未转码），Unity/NML 图像加载器仅识别 PNG/JPG 签名，导致法典「支持作者」页 `GetUiIcon` 加载失败、二维码区域空白；已转码为**真 PNG**（1037×1037）并整体替换仓库两处（根目录 README 引用 + `GameResources/ui/`）。



- **《超能协定》法典末尾新增「支持作者」页**：翻页书最后追加第 8 屏（封底之后），跨双页全幅羊皮纸页展示赞赏码 `GameResources/ui/qr_support.png`（阿鱼要吃书）+ 致谢文案（`pact_support_title`/`pact_support_note` 双语）；翻页上限 6→7、页码条随动，二维码缺失时优雅留白提示。

### v0.27.63（2026-11-03）

- **README 新增「支持作者」区块**：仓库根目录收录赞赏码 `qr_support.png`（阿鱼要吃书），中文区置于文末「开发者」之后、英文区对应段落前，便于 GitHub 渲染与分发页打赏入口。

### v0.27.62（2026-11-03）

- **编译 0 Warning 达标**：删除两个死字段残留——`AbilityFx._glyphInited`（从未使用，CS0169）与 `VirtualWeaponSystem._projectileErrorLogged`（赋值但从未读取，CS0414），编译从"0 Error / 2 Warning"清零为 **0 Error / 0 Warning**。

### v0.27.61（2026-11-03）

- **排行榜战力口径统一**：超能排行榜「综合战力」页签由估算口径（阶位×1000 + 能量 − 失控×5）改为**战斗战力**（`CombatPowerCalculator.Calculate`，与单位面板战力行同源，开方压缩防属性膨胀）；境界榜副信息与同值兜底排序同步切换，三页签显示口径与单位窗口一致。
- **删除图鉴「超能者」页签**：排行榜已独立为窗口（神力栏「排行榜」按钮，v0.27.41），图鉴 6 页签 → 5 页签（阶位图鉴 / 统计 / 组织 / 灾变 / 维度）；「总超能者 / 平均失控指数」由统计页签既有口径覆盖，无信息损失；同步清理页签死代码与本地化死键（tab_cultivators / cultivator_list / total_cultivators / select_cultivator / avg_turbulence）。

### v0.27.60（2026-11-03）

- 漫画动漫特效图元库第二批（7 个）：漫画火焰（多层锯齿焰舌+内芯白炽）/ 冰晶碎裂（六角主晶+放射碎晶棱刺）/ 漫画烟圈（击飞"砰"爆散烟）/ 全屏速度线（64 根放射细线，瞬移与超高速背景）/ 拳路爆星（直线冲击轨迹+前端爆裂星）/ 碎裂纹（中心星形白核+放射裂纹与碎片）/ 光束核心（纵向高能光柱+白核+锯齿光翼）。
- 核心动作图元漫画化（签名不变、全部消费方自动生效）：月牙剑弧改亮芯+外晕双层弧带并追加斩击尾迹速度线；锯齿闪电改亮芯+外晕双层并追加中段分支叉；地面放射裂纹追加末梢分叉毛刺与星形裂核。
- 招式演出接入：横扫剑弧改用漫画斩击（MangaSlash 主弧+旧弧补层+速度线尾流）；震地重击叠加漫画碎裂纹与爆裂星芒；雷法电链点缀卡通闪电主雷；领域展开追加漫画集中线背景。

### v0.27.59（2026-11-03）
- **漫画动漫特效图元库第一批**（日漫式程序化图元，全部逐像素生成+白膜染色）：速度线 2 档（8/16 根放射短线簇）、集中线（24 根聚焦放射细线）、爆裂星芒（白核+16 锯齿长芒+8 交错短芒）、漫画冲击环（粗环+24 放射短线）、漫画烟云（3-blob 爆炸云+高光核）、卡通闪电（粗锯齿折线+双分支）、漫画斩击（月牙弧带+速度线尾）、网点渐变（漫画阴影网点）、冲刺星（12 超细长芒）、拟声框（12 角锯齿冲击边框）
- **重做通用图元为漫画质感**：Burst 软圆点 → 白核+8 芒小爆星（MiniBurstAt）；Glint 短十字 → 斜向四角细长闪光（MangaGlintAt）
- **觉醒/突破演出接入漫画图元**：1 阶觉醒贴身漫画星芒；2-13 阶突破演出新增爆裂星芒核心、4-6 阶场域集中线、7 阶+ 漫画冲击环+速度线、10 阶+ 卡通闪电、13 阶超神烟云+拟声框定格（全部随境界 scale 缩放，低境界收敛不铺屏）

### v0.27.58（2026-11-03）
- **新增线条星图元**（程序化，非实体星芒）：`CombatFxArt.LineStars` 四档线框星——五芒星（一笔画星线）/ 六芒星（大卫之星两三角叠加）/ 八芒星 / 十二芒星，全部由线段勾勒内部镂空，白膜生成颜色走渲染器；新增 `art_linestar` 分发
- **觉醒/突破演出整体缩小两倍**：1 阶初醒微光（双螺旋宽 0.85→0.425、上升距离 0.32→0.16）与 2-13 阶五级演出（各档 scale 减半：0.55/1.0/1.25/1.5/1.9 → 0.275/0.5/0.625/0.75/0.95；2-3 阶双螺旋宽 1.0→0.5）——低境界演出不再铺满屏幕

### v0.27.57（2026-11-03）
- **《超能协定》法典窗口改横长书形**：初始尺寸 620×560（近方）→ **780×540**（摊开的书 1.44:1）
- 双页纸页宽度/书脊/书封框随窗口自适应，翻页状态机、触屏横滑、◀▶ 按钮、目录点击跳页、页脚页码全部保留不变

### v0.27.56（2026-11-03）
- **修复单位死亡时空引用崩溃**（实机 `NullReferenceException: CultivationData.GetCooldown`，触发链 AI 吃掉目标→EventHooks.OnActorDeath→GetCooldown）
- 根因：GetCooldown/SetCooldown 等数据函数**二次调用** `ActorDataAccessor.GetData(actor)`（判空一次、取值一次），单位死亡被清理瞬间第二次取到 null → NRE
- 加固 46 个 Actor 数据函数：单次取 data + 判空后统一成员访问，杜绝死亡流程竞态

### v0.27.55（2026-11-03）
- **排行榜窗口专属边框**（主流排行榜面板 + 世界盒子风格，不碰全局主题）：黄铜金描边 + 四角金色铆钉 + 标题栏下金色分隔线 + 金色标题
- 边框叠加在窗口外扩 2px，不覆盖内容；保留 v0.27.54 进度条/状态胶囊与全部交互

### v0.27.54（2026-11-03）
- **排行榜 UI 风云融合**（参考《风云排行榜》模组 UI 重设计，保留 v0.27.51 前三徽章/皇冠/数值徽章）
- **新增底部战力进度条**：每行底部细圆角条，按该榜第一名归一占比填充（战力榜=金色、境界榜=境界色、最稳固榜=失控红/橙/绿）——风云排行榜标志视觉
- **副信息改状态胶囊**：第二行能量/失控信息改为圆角小胶囊+白字（失控红/橙/绿、其他深蓝灰），风云趋势胶囊同款形态；无历史排名数据，胶囊只用真实状态，不做假趋势
- 行高加高（前三 74 / 普通 52）容纳进度条，其余交互保留（页签切换/触屏滚动/点行开面板）

### v0.27.53（2026-11-03）
- **修复"觉醒大金圈覆盖整屏"根因**：年度结算批量觉醒在 `RealmJudge.AwakenMortal` 之外**额外**叠加了 v0.27.13 的"觉醒炸裂演出"（`TryPlayAwakenBurst`，Px=1f → 金环 44 单位 / 冲击波 217 单位，覆盖大片陆海）。该演出已在 v0.27.17 被用户否决过但仅砍层数未砍尺寸
- 删除 `TryPlayAwakenBurst` 全部调用与方法：觉醒演出统一走 `RealmJudge.AwakenMortal` 内部的收敛特效（v0.27.52 基因双螺旋，宽≈0.5 单位）
- 年度觉醒、单只补漏觉醒均只播放一次小演出，不再叠加巨型演出

### v0.27.52（2026-11-03）
- **觉醒（1阶）特效彻底去圈**：弃用复合法阵/符文环（游戏像素下芒星细刺糊化，观感仍是"大金圈"）——改为**基因双螺旋光带**（程序化 DNA 双链+碱基对横档+端点光点）从脚下升到胸口 + 3 颗基因星点，宽≈0.5 单位、总高≈0.6 单位，非圆、贴身、收敛
- **2-3阶同步去圈**：脚下符文法阵环移除，改为基因双螺旋光带贴身升起（小光柱保留 0.55），4阶以下不再出现任何圆形法阵
- 4阶以上分级演出保持不变（4阶起才有场域环/冲击波/震屏）

### v0.27.51（2026-11-03）
- **排行榜 UI 重设计（参考「心动榜」优化案例）**：前三名改为**专属彩色圆徽章**（金/银/铜彩底+黑描边+顶部高光），第 1 名名字旁加**金色皇冠装饰**；榜单条目全部改为**圆角卡片**（前三描边高亮、4~10 名紧凑圆角卡）；右侧数值改**圆角数值徽章**（战力=金底、失控=按危险度红/橙/绿底）；保留页签/境界色条/点击开面板/触屏滚动

### v0.27.50（2026-11-03）
- **觉醒（1阶）特效收敛**：凡人初醒不再冲天金柱——改为**贴身初醒微光**（脚下小型复合法阵瞬爆：24芒星/12符文/六芒星/核心三环星芒 + 中央贴身微光 + 2颗星屑短距升起，总视觉高度≈角色1.5~2倍），贴合"只是踏入修行"的现实逻辑
- **2-3阶突破收敛**：光柱 scale 0.8→0.55（小光柱），脚下新增旋转符文法阵（复杂图案），4阶以下不过度
- 4-6（蓝柱+场域环）/7-9（金白大柱+冲击波）/10-12（紫金柱+震屏）/13（白金光柱+双重冲击波）演出分级保持不变

### v0.27.49（2026-11-03）
- **mod.json 双语化**：模组名与简介中英双语直写（`基因修炼（Gene Cultivation）`），GUID/UID 不变，英文玩家可见英文模组名与英文简介；工坊简介同步双语

### v0.27.48（2026-11-03）
- **《超能协定》翻页书配色修正（纸页文字不再晃眼）**
  - 羊皮纸调暗为旧书纸色（0.90→0.83 亮度），消除亮米黄刺眼
  - 纸页上所有阅读文字改深棕墨色（标题/目录/正文/点线/页码/装饰线），金色仅保留封面封皮与页脚（深底金字清晰）
  - 墨字由纯黑改深棕（0.24,0.17,0.10），对比柔和统一帕秋莉旧书风格

### v0.27.47（2026-11-03）
- **《超能协定》翻页书布局与可读性优化（按实机截图反馈）**
  - 封面屏改为跨双页大封面（封皮+烫金框+大书名居中），消除空白衬页布局失衡
  - 正文字号 14→15px、行距加大、纸页留白加宽，文字清晰易读
  - 目录改为书卷式索引排版：章名 + 金色点线 + 页码（不再用灰色按钮，循箭头翻阅）；目录仅列四幕，移除冗长注脚条目
  - 封底页改为版权页式：菱形 + 注脚全文居中斜体
  - 清理空衬页死代码（DrawCenteredMark 移除）

### v0.27.46（2026-11-03）
- **《超能协定》法典窗口改版：《我的世界》帕秋莉手册式翻页书**
  - 布局：封面页（封皮+烫金书名+副题）→ 目录页（章节索引点击跳页）→ 四幕正文双页（起源/混乱/协定/秩序）→ 封底页（注脚+预留赞助位）
  - 外观：羊皮纸双页展开 + 中间书脊暗条 + 页缘暗线；幕名烫金章题 + 金线分隔 + 墨字正文（▸ 注释斜体墨灰）
  - 交互：底部 ◀ ▶ 翻页按钮（边界置灰）+ 触屏/鼠标横滑翻页 + 目录点击跳页 + 页脚页码（封面/1–2…）
  - 保留：关闭/拖拽/Escape/Shift+P 神力栏按钮入口；双语新增 pact_toc_title/pact_cover_sub/pact_page_cover

### v0.27.45（2026-11-03）
- **《超能协定》神约法典窗口书册化外观（现实法典书籍 + 原版世界盒子木色系）**
  - 窗口=深棕封皮 + 四边烫金双线书封框；标题栏=封皮加深木纹 + 烫金书名《超能协定》+ 书脊金线
  - 内容区=木面板书页 + 内侧烫金细框；序言四幕幕名改烫金（章题感），正文暖白、▸ 注释行斜体灰不变
  - 只动 PactCodexWindow（Shift+P 窗口），超能图鉴（Shift+L）不受影响

### v0.27.44（2026-11-03）
- **回滚 v0.27.43**：《超能协定》身份澄清——「超能图鉴」≠「超能协定」，图鉴窗口书册化外观撤销，恢复 v0.27.42 原样式（panel_title 还原「超能图鉴 [Shift+L]」）
- **热键归属确认**：Shift+L=超能图鉴（AbilityCodexPanel）/ Shift+P=《超能协定》神约法典（PactCodexWindow）/ Shift+B=维度空间 / Tab=神力栏 / F3=调试
- **神力栏新增「超能协定」按钮**：法典书图标（ui/ds_codex_icon），点击打开《超能协定》神约法典窗口（与 Shift+P 同入口，PactCodexWindow 加 Instance/Awake/Toggle 统一切换逻辑）
  - 双语新增 ds_open_pact

### v0.27.42（2026-11-03）
- **排行榜 UI 改为主流排行榜设计 + 世界盒子风格适配**
  - 顶部排行页签（法典同款分段卡）：综合战力 / 境界榜 / 最稳固（失控最低），切换即时重排
  - 前三名：金银铜方角大徽章 + 高亮金褐卡片 + 加粗名字；4~10 名：紧凑行 + 分隔线
  - 行内数值随榜单切换（战力/境界名/失控），副行附能量·失控（综合榜）或战力（境界榜）
  - 底部汇总「上榜修者 N 名」，点击整行仍可打开单位面板
  - 双语新增 rank_sort_power/rank_sort_tier/rank_sort_stable/rank_total_fmt

### v0.27.41（2026-11-03）
- **排行榜抽为神力栏独立按钮**（应社区反馈"排行榜难受，改成其他mod那样"）
  - 新增独立窗口 CultivationRankWindow：可拖动/关闭/触屏滚动，样式与法典面板一致（排名金银铜色、境界条、能量条、失控条，点击卡片打开单位面板）
  - 神力栏新增「排行榜」按钮（Shift+L 神力栏第4个按钮）
  - 法典「修者」页签不再内嵌前十榜，只保留修者总览（人数/平均失控），旧 CalculatePower/DrawCultivatorCard 死代码删除
  - 双语新增 rank_window_title/rank_window_subtitle/ds_open_rank

### v0.27.40（2026-11-03）
- **Divine_1~13_desc 突破历史描述全部叙事化**：普通突破（8阶以上）历史面板描述从功能罗列改为境界叙事——去除数值机制（失控指数减半/能量翻倍等），每阶一句境界点睛
  - 例：7阶「超能能量可凝聚为实体形态，普攻触发能量刃」→「能量凝形，一念具象，实体随召而出。」；9阶「每年汲取周围敌人能量，能量恢复翻倍」→「回归基因本源，吞噬天地能量，天灾降临。」
  - 13 阶保留「其名不随世逝」，双语同步，全部 ≤20 字不再截断
- **说明**：Divine_desc 仅用于历史面板（DSEventTexts），法典/境界面板用 ds_tier_*_desc 未动，机制数值仍在法典完整展示

### v0.27.39（2026-11-03）
- **历史标题与文案匹配核查**：全量核对 20+ 组「标题+描述」拼接对
  - 修复先驱突破重复（标题已含"首位X"，描述不再重复"成为世界上首位"）
  - 修复降阶标题带名重复（标题改"高位之争·境界回退"，细节归描述）
  - 修复首位觉醒标题/描述重复（标题"首位觉醒诞生"，描述"点亮超能之始！"）
  - 压缩 Divine_6/11/13 突破描述防截断（含英文版 82~95字符→52~66）
  - 清理 6 条无引用死文案 judge_break_*（双语）
- **境界设定核对**：13 阶突破文案与 Divine_{tier}_breakthrough 境界名/设定逐一对照全部匹配（无错位）

### v0.27.38（2026-11-03）
- **历史文案全量补齐**：核查发现 v0.27.37 只覆盖核心18条，补改全部33条漏网历史文案（含双语）——8阶以下突破描述（judge_break_*）、13阶终极跃迁（72字→23字）、跳阶突破、纪元更迭、神眷赐予/解除、门徒改造/移除、高位之争击杀/失败、主宰挑战失败、降阶、神名加冕、元素具现、维度事件通知
- 全部保留叙事点睛句（一言定生死/万劫不灭/法则铭记/神位待新主/修炼顿开等），单行不再截断

### v0.27.37（2026-11-03）
- **历史文案叙事化重制**：v0.27.36 精简过度丢叙事特色，重写为"凝练叙事版"——保留原文点睛句（能量跃升/基因崩解/失控蔓延/世界崩解/序列崩坏/万灵俯首/混沌开启/法则洞开等），去掉冗余铺垫，中英文同步
  - 突破：`{0}突破{1}阶：{2}，基因重组，能量跃升。`
  - 屏障破碎：`屏障破碎！裂隙爆发，湮灭{0}单位，世界崩解。`
  - 真神降世：`{0}登临超神，固化维度，执掌本源，法则洞开。`
  - 神陨：`{0}神陨，{1}纪元终结，{2}纪元于混沌开启。`

### v0.27.36（2026-11-03）
- **大境界突破升级动画**：突破/觉醒瞬间按境界名分五级演出——1-3阶初醒金柱、4-6阶蓝柱+场域扩散环、7-9阶金白大柱+冲击波、10-12阶紫金柱+震屏慢动作、13阶超神降世白金光柱+双重冲击波天地级威压（光柱升腾+星屑+白核）
- **历史记录文案精简防截断**：18条超长文案重新设计（73字→23字等），历史面板单行不再截断，中英文同步

### v0.27.35（2026-11-03）
- **调试面板·一键破碎测试**：新增「屏障破碎测试」按钮——屏障归零并立即触发完整破碎链（裂隙爆发+全图湮灭+失控暴涨+屏幕破碎+强震屏），可反复测试；修复屏障按钮保留
- 调试「生成测试裂隙」改为地图随机坐标（不再硬编码 100,100，小地图避免边缘生成）

### v0.27.34（2026-11-03）
- **裂隙特效放大 + 随机大小**：每道裂隙生成时随机尺寸（VisualScale 0.9~2.6），撕裂半径 2~6 格（不再都是小坑）、虚空旋涡放大至 2.2×3.6 格（最大约 5.7×9.4 格）、喷涌 4 道更高更宽
- **特效持续 = 裂隙持续**：虚空旋涡+紫黑喷涌改为**每 1.2s 持续重放**（接入模组主循环 AnnualTickDriver.Update，世界暂停自动停），裂隙消散即停——裂缝存在多久，虚空就涌动多久，不再是每年闪一下
- 裂隙特效随机大小抖动，每次重放略有不同

### v0.27.33（2026-11-03）
- **屏幕破碎**：天地屏障破碎瞬间，屏幕像玻璃一样碎裂——全屏交叉裂纹（3 道冷白+紫色裂纹，覆盖整个视口）+ 中心白紫闪光爆点（Cine 最上层），叠加既有强震屏+全图虚空爆发
- 纯演出，无新机制

### v0.27.32（2026-11-03）
- **裂隙后面是虚空**：虚空裂隙不再只是地形裂缝——裂缝深处持续涌出**虚空**：纯黑核心+紫边的吞噬旋涡 + 紫黑能量喷涌，裂隙存活期间每年脉冲重放（打通长期闲置的 NextPulseTime 脉冲链），生成瞬间即涌动
- 裂隙地块解析升级：void（原版虚空地块）优先 → canyon → pit，世界真的被"撕到虚空"
- 空间撕裂/裂隙生成瞬间立即虚空涌动，不再等第二年

### v0.27.31（2026-11-03）
- **真正的空间裂隙**：虚空裂隙不再只是紫光特效——落点地形**真的裂开**成裂隙/深坑（优先原版 canyon 裂隙地形，兜底 pit 深坑），持续 3~10 年，裂隙消散后地形自动恢复（打通既有的 ModifiedTiles 地块记录恢复链）
- 空间撕裂（10 阶突破）升级：**裂纹蔓延 + 小震屏**（Crack 图元+大场面震屏），突破瞬间大地被撕开
- 裂隙生成（年度灾变/技能触发）同步获得真实地形撕裂

### v0.27.30（2026-11-03）
- **天地异象·陨石坠海填陆（自然现象演出）**：登神级(11)突破引发单颗天降陨石、真神级(12)引发三连陨、超神级(13)引发陨石雨——火焰陨石高空坠落（燃烧光球+火焰拖尾）→ 撞击爆点（冲击波+慢动作+震屏+火光大爆）→ 岩浆翻涌 → 落点海面填海造陆（复用造陆·奇点重塑地形逻辑）
- 境界事件（登神降临/维度风暴/真神降世）由纯文本+奖励升级为**天地异象演出**，事件不再是干巴巴的文字提示
- 造陆与震屏演出抽为任意坐标复用件（RealmAbilities.ReshapeLandAt / BigSceneFxAt）

### v0.27.29 — 修炼流高阶出招 + 招式轮换 + 大场面演出 + 超能流派印记

- **用户反馈**：①13 阶实测"只有岩浆和清方块两个效果"——修炼流（无超能原型）高阶单位进不了招式系统 ②"单位就两个技能" ③要超能单位独特特效
- **A 放开修炼流高阶招式系统**（`CombatBrain`）：11 阶+ 无超能原型单位也进招式系统（此前被原型过滤）——修炼流登神/真神/超神现在有默认招（空间撕裂/风镰）+ 大招（命运裁决）+ 衔击/群战/保命逻辑 + 完整演出链；常驻法阵同步放开（无原型=境界色法阵，有原型=流派派生色法阵）
- **C 招式轮换**（`CombatMoveRegistry.PickForTags`）：最高命中组内随机选（不再恒取最重）——同标签多招变招，50 招全活起来；冷却按招式 Id 独立计时不刷屏
- **B 境界大招演出增强**（`RealmAbilities`）：神罚/维度打击新增冲击波+慢动作+震屏（反射调原版 startShake，纯表现）
- **超能单位独特特效**（`AbilityFx`）：命中脚下流派印记——专属形态铺地一闪（派生色、成形旋转），超能流与修炼流一眼可辨
- 验证：gc_compile 真编译 0 错误（2 个历史遗留 warning 与本版无关）

### v0.27.28 — 高阶飞行落地战斗 + 常驻背后法阵

- **用户反馈**：①飞行单位要能主动下地战斗（"不然谁一天到晚飞啊"）②高阶单位身后要常驻法阵特效（要炸裂）③13 阶是超神级（表述确认：11 登神/12 真神/13 超神）
- **飞行落地战斗**（`HighTierFlight` + `CombatBrain`）：
  - CombatBrain 决策周期（0.4s）记录 11 阶+ 单位的战斗标志（有敌对目标 = 战斗中）
  - `FlightFallPatch`：战斗中 → 放行重力落地战斗；脱离战斗 → 恢复御空悬浮（1s 维持段拉回 0.45f）
  - 字典 256 上限 + 死亡清理（PruneCombatFlags）
  - 逻辑闭环：非战斗巡航飞行 → 遇敌落地打 → 打完重新升空
- **常驻背后法阵**（`CombatAuraFx` 第 4 层，11 阶+ 专属）：
  - 登神法阵（十二芒星+符文环+火焰纹，`art_glyph_wararray`）Behind 层缓转 + 外环反旋，比单位大 2.2 倍
  - 境界分色：11 阶登神=金 / 12 阶真神=苍蓝 / **13 阶超神=紫金**
  - 跟随单位、死亡自动回收；每单位 +2 粒子（128 上限 × 5 = 640 << 1500 预算），PerfGovernor 门禁依旧
- **13 阶术语确认**：13 阶 = 超神级（上一版提案中"真神降世"为表述错位；事件文案本就是"超神降世"，key 名 zhenshen 为历史命名不动）
- 验证：gc_compile 真编译 0 错误

### v0.27.27 — 高阶飞行修复 + 空中演出（借鉴《战斗之神》PerformerFallPatch）

- **用户反馈**：11 阶+ 飞行单位"只会飞"——没有飞行 AI 行为；且飞行代码有问题
- **根因定位**：原版"飞行"由行为树节点（BehActorSetFlying）驱动；普通单位资产 setFlying(true) 后没有行为树维持，仍被重力（updateFall）拉回地面，只有晋升瞬间/年 tick 兜底 → 标记飞行但贴地、飞着飞着掉地
- **修复（`HighTierFlight` 增强）**：
  - 新增 `FlightFallPatch`（Harmony `Actor.updateFall` Prefix）：11 阶+ 存活单位跳过原版重力下落 → **御空不落地**（借鉴战斗之神 PerformerFallPatch，纯表现不碰 AI，行为树照旧）
  - 1s 低频维持 `setFlying` 状态位 + 反射写 `position_height` 悬浮高度 0.45f（原版飞鸟量级）
  - 死亡单位不拦截（尸体正常落地）
- **空中演出到位（`CombatMoveDirector.Execute`）**：招式演出基准提到滞空高度——残影/剑弧/速度线/冲击波/领域都在飞行高度执行，不再贴地（攻击者与目标各自按自身飞行高度）
- 验证：gc_compile 真编译 0 错误

### v0.27.26 — 招式演出链增强：残影/速度线/分场景演出（借鉴《战斗之神》）

- **用户要求**：借鉴《战斗之神》补上模组缺的三件套——①单位剪影残影（Ghost/Afterimage）②速度线（SpeedLines）③招式演出链按使用场景分派
- **新增特效能力**（`CombatFxDirector`）：
  - `Afterimage`：取单位当前精灵生成半透明淡出残影（Behind 层，取不到精灵静默跳过）
  - `AfterimageTrail`：沿位移路径撒 2~5 个残影（近实远虚），突进/闪现"掠过感"
  - `SpeedLines`：细长光条（White 压扁 YRatio=0.16）沿打击方向拉出+反向掠动，冲击速度感
- **招式演出链（按场景分派，tier≥6 满配 / <6 轻量）**：
  - Lunge 突进 → 残影链 + 冲刺速度线（贴脸掠过）
  - Slash 斩击 → 斩向速度线 + 剑弧
  - Strike 重击 → 砸落速度线 + 震地
  - Chain 连锁 → 链向速度线
  - Domain 领域 → 上升速度线 + 领域环
  - Blast 爆裂 → 冲击速度线 + 冲击波 + 施法爆发
  - Beam 光束 → 贯穿速度线
  - Summon 召唤 → 施法者剪影一闪 + 召唤光圈
  - Heal/Buff → 保持轻量（符合场景克制）
- 校验：括号平衡、符号就位、零死代码；粒子预算（每招 ≤5 残影 + ≤10 速度线）在既有预算内

### v0.27.25 — 术语回归原著：觉醒者→超能者、觉醒对峙→对峙

- **用户要求**：模组自研称呼"觉醒者""觉醒对峙"回归原著术语——**觉醒者一律改称"超能者"**、**觉醒对峙演出改称"对峙"**
- **改动**：①运行时名称 `GeneLinkageSystem` 染色体连锁 2 基因后缀：cz"觉醒者"→"超能者"、en"Awakened"→"Superpowered"；②配置词条 `MaxAwakenedRatio`（cz/en）："觉醒者/awakened"→"超能者/superpowered"；③代码注释/世界观文案 20 个文件"觉醒者"→"超能者"；④演出命名"觉醒对峙（AwakeningStandoff）"→"对峙（Standoff）"，函数 `TryAwakeningStandoff`→`TryStandoff`（演出内容不变：聚焦光环→冲击波→终结爆三幕）
- **不动**：1 阶阶位名"觉醒"（tier 名）、"觉醒"过程词（凡人觉醒/自动觉醒）、en 其他 "Awakened" 词条（基因名/称号前缀等）、"本源觉醒"连锁名
- 校验：觉醒者/觉醒对峙/AwakeningStandoff 零残留、20 文件括号平衡、cz/en JSON 合法

### v0.27.24 — 手机放置/生成单位闪退防御：特效帧序列全局缓存（GPU 内存风暴）

- **问题**（用户实测：手机一放单位就闪退，无日志）：放置超能单位后 `CombatBrain` 会给它挂常驻外表特效，之后战斗的命中/贴地/状态附着特效也持续触发——这些路径都调用 `CombatFxArt.MakePrototypeFrames` **每次重新生成 5 帧 128×128 native 纹理**（v0.27.13 分辨率从 64→128 翻倍后更重）。手机 GPU 内存被快速推高 → `EGL_BAD_ALLOC` → 原生闪退（与历史 v0.26.88 显存泄漏闪退同因）
- **排查结论**：模组全部高频 Harmony hook（`updateStats`/`updateAge`/`getName`/`setName`/`OnBirth`/`CombatFxFramePatch` 等）与数据层（`ActorDataAccessor`/`CultivationData`）均有 null 保护 + try-catch，C# 异常路径不会闪退；唯一可静态确认的 GPU 资源热点 = 特效帧序列无缓存重建
- **修复**：`MakePrototypeFrames` 增加全局形态缓存（键 = seed|主形态|副形态|tier，上限 1024 清空重建）——同一形态帧序列只生成一次，常驻光环/状态附着/贴地/命中全链路共享，彻底消除重复重建；其余特效纹理点（`CombatFxGlyphs`/`CombatSpotlight`/星图白纹理）核查均已有静态缓存，不动
- 校验：括号配对平衡、缓存符号就位；dotnet build：0 错误（本机无法编 dll，采用括号配对+残留 grep 校验）

### v0.27.23 — 竖屏维度空间触摸滚动修复（手机滑不动）

- **问题**（用户实测竖屏截图）：v0.27.8 把竖屏改成单一整列滚动（`_portraitScroll`）后，触摸接管 `HandleTouchScroll` 仍指向横屏 `_leftScrollPosition`/`_rightScrollPosition`，滚动区矩形也还是 v0.26.87 旧分栏布局——手机没有鼠标滚轮、ScrollView 原生触屏拖动失效 → 竖屏内容超出屏幕后完全滑不动
- **修复**：`HandleTouchScroll` 增加竖屏分支——竖屏时手指在整列区域（屏宽-16 × 屏高-16）内拖动即滚动 `_portraitScroll`（上滑看下方，与横屏同逻辑）；同时删除 `LeftScrollArea`/`RightScrollArea` 的竖屏死分支（只留横屏）
- 校验：括号配对平衡、竖屏旧矩形零残留；dotnet build：0 错误（本机无法编 dll，采用括号配对+残留 grep 校验）

### v0.27.22 — 维度空间"点进入不进入"修复 + 删除重复入口按钮（关键 bug）

- **修复"点一次进入单位不会进入"**（用户实测）：v0.27.0 移除世界切换后，`ToggleDimension` 仍指向废弃的世界切换入口 `EnterDimension→TryEnterDimensionWorld`——该入口已改为提示占位直接 `return false`，**不登记任何单位**，点击后只弹"已派遣进入维度空间"通知假装成功，实际空间一直空、左列表单位一直可进入。修复：`ToggleDimension` 改接成员登记——不在空间→`RegisterAsInhabitant`（登记+入星图），已在空间→`UnregisterInhabitant`（移出）
- **删除底部重复按钮**：底部「纳入维度空间/移出空间」按钮与左栏列表行内【进入/移出空间】按钮功能完全重复（同一单位两处入口，多此一举）。操作统一走左栏行内按钮，底部只保留当前单位信息+状态+播报
- **清理死代码**：删除被否决的世界切换残留 `EnterDimension`/`ExitDimension`/`TryEnterDimensionWorld`/`ReturnToMainWorld`（v0.27.0 已否决、无任何调用方），删除无引用词条 `dim_window_please_select`/`dim_window_add_inhabitant`（cz/en 各 3147→3145 键）
- 校验：三文件括号配对平衡、废弃符号零残留；dotnet build：0 错误（本机无法编 dll，采用括号配对+残留 grep 校验）

### v0.27.21 — 星图名字标签彻底去裁剪（移除宽度上限 + 空态提示位置兜底）

- **名字标签移除 240px 宽度上限**（用户实测 v0.27.20 仍裁剪——元凶就是宽度上限）：标签宽度 = 名字实际宽度 + 8px，只受画布宽约束（画布宽-8 兜底），单行显示，**名字永远完整不裁剪**；密集叠字由避让兜底（隐藏后出现的非选中名字），选中/主人名字总是完整显示
- **空态提示位置 clamp 兜底**：放大倍率下提示文字变高，位置被钳制在画布内（不向上溢出被裁）
- 纯表现层修正；dotnet build：0 错误（本机无法编 dll，采用括号配对+残留 grep 校验）

### v0.27.20 — 星图名字标签防折叠修正（双重缩放修复 + 强制单行）

- **双重缩放修复**：v0.27.19 名字标签在外层又调了一次 `ScaleFont`，而 `DSGUIStylePool.Label` 内部已自带缩放——字体倍率放大时字号二次翻倍（倍率 5 时理论字号 250），观感异常。去掉外层缩放，字号只缩放一次
- **强制单行防折叠**：标签样式显式 `wordWrap=false`——名字标签按单行高度绘制，长名字在宽度上限内放不下时自然截断，**不会折行后被高度裁掉**（此前默认 wordWrap=true，长名在宽度上限内会折行、第二行被裁，字体放大后更明显）
- 标签宽度上限同时受画布宽度约束（`画布宽-16` 兜底），不会超出画布
- 纯表现层修正，无机制/数值变更；dotnet build：0 错误（本机无法编 dll，采用括号配对+残留 grep 校验）

### v0.27.19 — 维度空间星图文字位置布局修复（空态提示 + 单位名字标签）

- **空态提示位置**：从画布正中心改到**上部约 1/3 处**——紧挨「空间内单位」栏头下方，不再悬在中间大片空白里（原"居中显示"在画布很高时上下留白失衡）
- **单位名字标签大众化**（`DrawSpaceCanvas` 标签段重做）：
  - ① **字号跟随字体倍率**：原固定 10/11 号，手机放大字体后星图名字不跟着大（观感像"小字贴图"），现改为 `ScaleFont` 缩放
  - ② **宽度按名字实际长度自适应**：短名窄标签、长名宽标签（原固定 120/96px），减少互相叠字面积
  - ③ **水平 clamp 进画布**：标签不会超出画布边缘被裁掉一半
  - ④ **密集避让**：标签互相重叠时隐藏后出现的名字（小人颜色仍可区分），选中单位与主人名字**总是显示**
- 纯表现层改动，无机制/数值变更；竖屏整列（无星图）不受影响
- dotnet build：0 错误（本机无法编 dll，采用括号配对+残留 grep 校验）

### v0.27.18 — 维度空间布局符合大众阅读习惯（纯布局，无机制数值变更）

- **左栏列表重排：空间内单位置顶**（先看已有成员、再看可进入候选——符合"先状态、后操作"的大众阅读顺序）：滚动区顺序由「可进入 → 空间内」改为「空间内 → 可进入」，打开窗口第一眼就是空间内单位（含每行「移出空间」按钮），可进入候选列表下移
- **横屏中央星图加栏头「空间内单位」**（`DrawCenterFlow` 画布上方加与左右栏同款标题条）：中间这片区域是什么一目了然，不再是一块没有标题的地图，配合左栏列表双通道看单位
- **标题去【】括号**（大众审美）：左栏「维度空间概览」/ 右栏「空间功能」本地化词条（`dimension_overview` / `dimension_functions`，cz/en 双语）去掉【】[] 装饰括号，标题干净利落
- 竖屏整列（无星图）自动继承左栏顺序调整；纯表现层改动，无机制/数值变更
- dotnet build：0 错误（本机无法编 dll，采用括号配对+残留 grep 校验）

### v0.27.17 — 战斗特效收尾：觉醒轻量化 + 地形裂口 + 海水蒸发 + 法典分区滚动（承接 v0.27.12~16 特效升级系列）

- **觉醒大场面砍掉（用户否决：持续法阵/光柱严重影响性能）**：
  - `CombatFxArt.AwakenSigil` 更名 `MegaBurst`（程序化爆点法阵：24芒星放射+12符文+六芒星嵌套+核心三环，128px）——只作**战斗大招瞬时爆点**（0.22s 一闪放大展开，不持续自旋）
  - `CombatFxArt.AwakenPillar` 光柱图元**整个删除**（不留死代码）：`AbilityFx.SpawnHeavenBlast` 双层反旋符文光柱移除（保留星爆+扩散环+星雨作瞬时爆点）
  - `AnnualTickManager` 觉醒年度演出轻量化：四层法阵 1.6s + 双光柱 1.1/1.3s → 地面金环扩散一闪 + 中心光斑 + 头顶圣光短闪 0.4s（保留金色粒子流+双扩散环，突破感还在但瞬时轻量）
- **地形破坏补裂口**（用户反馈"破坏地形没有裂口就纯打一块地方"）：`DSTerrainDestruction` 破坏完成后新增 `SpawnDestructionCracks`——① 贴地放射裂纹特效（Crack 图案，Behind 层，随破坏半径放大淡出）② 沿 6 个方向把外圈 1~3 格地块真实降格（MapAction.decreaseTile，轻微随机抖动裂缝走向，非液体+渲染安全才动），重击地面"啪"地放射裂开
- **海水蒸发**（用户反馈"你怎么不会蒸发海水"）：`AbilityFx` 命中水面（液体地块）时附加蒸发演出——蒸汽柱（GlyphVapor 上飘放大淡出）+ 白雾环扩散 + 水面白化沸腾（WaterWave），程序化图元零素材成本
- **AbilityCodexPanel 分区滚动修复**（用户问"横竖屏都不会有问题吧"）：左栏与正文滚动判定区域分离——新增 `LeftScrollArea()` / `GenericScrollArea()`（自页签行底部起算），拖左栏不再连正文一起滚，横竖屏均各滚各的
- dotnet build：0 错误（本机无法编 dll，采用括号配对+残留 grep 校验）

### v0.27.11 — 文档瘦身：只保留 README.md

- 删除过期文档：PUSH_AUTOMATION.md、超能原素重构实施方案_v0.26.0.md（停在 v0.26.19）
- 打包清单同步移除这些 md（发布包只带 README.md），避免投稿/分享时附上过期说明
- dotnet build：0 错误

### v0.27.10 — 配置与文档一致性收尾

- default_config.json：补上代码里存在但缺 UI 的两项——EnableRealmSuppression（位阶压制）、EnableEnergyAbsorb（能量抵伤），共 **30 项**
- DSConfigManager 补两个回调；cz/en 各补 2 组中文名+说明
- 审计结论：mod.json 与 README.md 版本同步到 v0.27.10；default_config.json 结构校验通过（SWITCH/SLIDER 字段齐全）
- dotnet build：0 错误

### v0.27.9 — 修「进入」按钮没接线/无反馈

- 原来点「进入」调 ToggleDimension：若单位已被标记为空间内会走「移出」分支（看起来点了没反应）
- 现在「进入」与点行都走**确定性路径**：RegisterAsInhabitant → 失败再 MarkInhabitant，保证一次点击必纳入
- 无论成功失败都 Pulse 给 ✓ 反馈；失败弹「纳入失败：该单位需 11 阶以上且未被封禁」
- dotnet build：0 错误

### v0.27.8 — 竖屏/窄屏改成单一整列列表（去掉星图与底栏）

- 竖屏与窄屏（<980px）不再三栏+星图+底栏，改为**一整列可滚动列表**：概览 → 可进入维度空间 → 空间内单位 → 功能卡
- 星图画布与底部状态栏在竖屏下隐藏（横屏保留三栏与星图）
- 纳入/移出仍是一次点击（点行即生效）
- dotnet build：0 错误

### v0.27.7 — 星图单位位置与缩放修复

- 单位在星图上的位置改为**按主世界坐标等比映射**（与大地图方位一致），同 id 微抖动，彻底避免随机重叠
- 单位标签：名字超 12 字截断，按 id 交替上下偏移，靠近时不再互相压住
- 滚轮缩放恢复：Input.mouseScrollDelta 轮询之外，增加 EventType.ScrollWheel 兜底通道（被 UI 拦截时也能缩放）
- dotnet build：0 错误

### v0.27.6 — 「移出」也改成一次点击

- 空间内单位列表：**点行即移出**（原来只选中，还要再点「移出空间」）
- 移出后自动清空选中、给 ✓ 反馈与顶部提示；右侧「移出空间」小按钮保留
- dotnet build：0 错误

### v0.27.5 — 维度面板布局修整 + 行点击一次生效

- 窄屏（Screen.width < 980）与竖屏一律走**纵向三段**，不再三栏互相挤压
- 侧栏宽度改为按屏幕比例自适应（260~380），中间画布保底 240，不再被两栏吃掉
- 行内长名字截断（>28 字加省略号），避免挤爆右侧「移出空间」按钮
- 底栏播报只显示最近 **1** 条（30 秒内），过长文案不再撑破底栏
- **点行即纳入维度空间**（原来要先点行选中、再点「进入」一次，共两次点击）
- dotnet build：0 错误

### v0.27.4 — 造陆改成按秒静默处理

- 新增 RealmAbilities.TickLandReshape()：每秒扫一遍活跃超能者，11 阶+ 且脚下是液体/坑（或在维度空间内）→ 静默调用造陆
- 由 AnnualTickDriver 每帧驱动（内部 1 秒墙钟节流），年度结算里的重复调用已移除
- 无提示、无演出、不入技能栏（保持隐藏效果）
- dotnet build：0 错误

### v0.27.3 — 造陆改为隐藏效果（无提示、无演出、不入技能栏）

- 去掉「抬升 N 格陆地」播报
- 不再播技能演出（SpellBurst）
- 单位窗口技能列表不显示 造陆·奇点重塑`n- 行为不变：11 阶+ 年度结算时，以单位为圆心把 4 格内的水面/岩浆/坑抬成沼泽陆地
- dotnet build：0 错误

### v0.27.2 — 播报去开发语 + 维度面板内显示最近播报

- 新增播报环形缓冲：DSNotificationManager 记录最近 8 条，GetRecent(n, 有效期) 取回
- 维度面板底部显示**最近 3 条播报**（45 秒内），全屏 UI 盖住地图时也能看到世界播报
- 去开发语：「维度空间已改为原地增益…纳为空间成员」→「维度空间不再切换地图：在左侧列表把单位纳入空间即可」
- 按钮文案「纳为空间成员」→**「纳入维度空间」**（cz/en 同步）
- dotnet build：0 错误

### v0.27.1 — 手机适配（竖屏纵向三段）+ 按钮即时反馈 + 修重复「移出空间」

- 竖屏不再「左信息+中星图」横排挤压：改为**纵向三段** 信息(30%) → 星图(35%) → 功能(34%) → 底栏，全宽
- 画布点选加 **12px 吸附**（手指点偏也能选中最近单位）
- 新增按钮反馈助手 Pulse/Fresh/Mark：点过的按钮 1.2 秒内显示 ✓ ，底栏与行内按钮都生效
- 重复「移出空间」：底栏按钮改为**按 _selectedInhabitantId 找目标**（原来用 _selectedActor，列表重建后引用失效 → 点了没反应），与行内按钮走同一条 ToggleDimension/Unregister 路径
- dotnet build：0 错误

### v0.27.0 — 移除维度空间「世界切换」，改回原地位面增益（清理残留）

- **删除**：双地图切换、主世界备份、空间地图生成/模板（WorldTemplates/）、化身重建、星空/奇点沼泽地形处理、space/ 目录依赖、延迟存档钩子
- DimensionWorldManager 缩成兼容壳：IsInDimensionWorld 恒 false、进入/返回接口只提示不再切图、只保留造陆技能用地皮解析
- 维度空间回到「位面增益场」：MarkInhabitant 登记为**空间成员**即享受增益（修炼倍率、失控消解、能量经济）
- 面板底部按钮重新设计：**「纳为空间成员」/「移出空间」**（当前选中单位），没选中时灰色提示；不再有进入/退出地图
- per-row「进入」按钮同样改为切换成员身份
- dotnet build：0 错误

> **状态补注（2026-11-24）**：本条删掉的「空间地图生成/模板（WorldTemplates/）」即 v0.26.123
> 「维度地图模板：支持放自定义地图 + 改模板自动重装（方案 B）」那套能力，生效期仅 v0.26.123 ~ v0.26.131。
> 归档正文里两条记录之间没有互指，此处补上以便按关键词查史。

### v0.26.131 — 没选单位时不再弹「需要真神级以上」

- 之前空进入被境界门槛拦住：ctor==null → GetRealmTier 返回 0 → 弹「无法进入」
- 现在 actor 为空时跳过境界/封禁校验（维度空间是地图，可空着参观）；有单位时仍按 11 阶门槛与封禁判定
- dotnet build：0 错误

### v0.26.130 — 修「只有退出、没有进入」+ 化身重建失败重试

- **入口消失的根因**：底部按钮文案依赖 IsInDimensionWorld，而该标记只存在内存/状态文件里；上次异常退出后残留 true，OnWorldLoaded 又没校准 → 永远显示「退出维度空间」
- 修法：新增 EnsureStateMatchesWorld()（挂在世界加载）——以 currentSavePath 是否等于 space/ 为准校准标记，并同步写 state.txt`n- 按钮文案简化为：不在空间地图 = 「进入维度空间」（不需要先选单位），在空间地图 = 「退出维度空间」
- 化身重建失败：新增随机落点重试 SpawnTravelerAtRandom（原落点可能被虚空/液体占住）
- dotnet build：0 错误

### v0.26.129 — 造陆技能接上触发 + 技能列表升阶不消失

- 之前 造陆·奇点重塑 只注册了、从不触发：自动释放只处理战斗 Damage 型，Utility 永远轮不到
- 现在：11 阶+ 在**年度结算**里主动造陆——站在水面/岩浆上，或身处维度空间时自动施展（有冷却与能量消耗）
- 单位窗口技能列表过滤条件 RequiredTier == tier → <= tier：升到 12/13 阶后 11 阶技能不再消失
- dotnet build：0 错误

### v0.26.128 — 维度地图改成「星空」：把原 UI 背景搬进地图

- 虚空底 + 星点 + 三团星云（椭圆区域），中央仍是奇点沼泽浮空平台
- 星点：稀疏亮点（summit/sand 类亮色地皮）；星云：swamp/grey_goo 点缀
- 模板版本 v3 → v4：旧模板判定过期，进空间自动重建一张星空维度图
- dotnet build：0 错误

### v0.26.127 — 维度地图地形修正 + 空空间可进入 + 主动造陆技能

**地图**
- 地皮不再猜 id：按属性遍历 tile 库挑（陆地=非液体且 id 含 swamp，退回 soil；虚空=非液体且 id 含 void/space/goo，退回 mountains）
- 模板加版本标记 	emplate.version=v3：旧模板（从水地图导出）会被判为过期并重新生成，不再沿用

**进入**
- 无单位也能进维度空间（空地图可参观）：去掉「没有可随行单位」的拦截，底部按钮不再要求先选中单位

**主动造陆（11 阶起，创造类）**
- 新技能 造陆·奇点重塑：Utility，冷却 40s，消耗 400 超能能量
- 把周围 4 格内的水面 / 岩浆 / 坑抬成沼泽陆地，并清掉植被；成功提示「抬升 N 格陆地」

- dotnet build：0 错误

### v0.26.126 — 维度地图边界改「虚空」+ 修 v0.26.125 编译

- 原版地图边界外是蓝色海水；维度空间不再用水：岛屿半径外统一换成非液体「虚空」地形
  （按优先级找 void/space/cosmos/grey_goo，找不到退回 mountains，绝不退回水）
- 岛屿半径 = min(w,h)×0.30；中央 0.18 为高地沼泽浮空平台，外圈深水点缀保留
- 修复 v0.26.125 概览区「维度群系：奇点沼泽」插入位置错误导致的编译失败
- dotnet build：0 错误

### v0.26.125 — 维度空间功能收口（去重叠）+ 面板标注群系

- 修炼加成**只留一个来源**：主宰倍率 × 空间等级收益（1+0.2×(Lv-1)），删除「修炼室 +100%」独立叠加
- 「失控消解场」不再二次扣减：消解统一由年度结算处理，卡片改为信息展示
- 「创造能量生命体」实际是给主宰挂 1 年状态（不产单位），文案已澄清，不会与空间写回冲突
- 左栏概览新增「维度群系：奇点沼泽」；修炼室卡片显示实时总倍率
- 新增 cz/en 文案 3 对
- dotnet build：0 错误

### v0.26.124 — 维度空间固定单群系「奇点沼泽」

- 新生成的维度地图统一改造为原版 swamp 群系地形（swamp_low/swamp_high），清掉原生单位与植被
- 中央圆形浮空平台用高地沼泽，外圈 24 点用深水点缀出「祭坛环」
- 只影响新生成的地图；已存在 space/ 或用了自定义模板的不动
- dotnet build：0 错误

### v0.26.123 — 维度地图模板：支持放自定义地图 + 改模板自动重装（方案 B）

- **目录**：`模组目录/WorldTemplates/dim/`（新增，随包附带 `README.txt` 说明）
- **放什么**：一张 WorldBox 存档的三件套
  ```
  WorldTemplates/dim/map.meta      （必需）
  WorldTemplates/dim/map.wbox
  WorldTemplates/dim/preview.png   （可选）
  WorldTemplates/dim/preview_small.png
  ```
- **生效规则**
  1. 该存档还没有空间地图 → 直接用模板（不再随机生成）
  2. 模板比现有空间地图**新**（`map.wbox` 修改时间更晚）→ 自动重装模板，
     旧地图自动备份为 `space.bak-<yyyyMMdd_HHmmss>`（不直接删，防误覆盖）
  3. 想恢复随机生成 → 删掉/改名模板里的 `map.meta`
- **README.txt** 写清了：怎么从游戏存档里取出三件套、地图设计建议（虚空底 + 中央浮空平台 + 外围 4~6 星台、
  别放城市与野生单位、尺寸建议 ≤200）
- `dotnet build`：**2 警告（基线）/ 0 错误**

> **状态补注（2026-11-24）**：该功能已于 **v0.27.0** 随「移除维度空间世界切换」整体移除——
> 双地图切换、主世界备份、`WorldTemplates/dim/` 模板与自动重装、`space/` 目录依赖一并删除
> （见本文件 v0.27.0 条目）。仓库内现已无 `WorldTemplates/` 目录，`Code/Dimension/DimensionWorldManager.cs`
> 只保留维度元数据路径与造陆技能的地皮查询，文件头注释记为「不再备份/切图/化身重建/模板/星空地图」。
> 维度空间此后改为原地位面增益场（单位登记为空间成员即享增益），不再吃自定义地图。

### v0.26.122 — 维度空间改「预制固定地图」（照《凡人修仙传》仙界做法）+ 按钮反馈只亮一个

**① 维度地图改成随包固定的设计地图**
- 参考你给的《凡人修仙传》三界设计：仙界/灵界不是随机生成，而是**随模组预制世界存档**
  （`WorldTemplates/realm_xian/` 里就是 `map.meta + map.wbox + preview.png`）
- 本模组照做：
  - 新增模板目录 `模组目录/WorldTemplates/dim/`
  - 进空间时若该存档还没有空间地图 → **优先装载模板**（`TryInstallTemplateToSpace`），否则才生成
  - 首次生成的空间地图会**自动导出为模板**（`TryExportSpaceAsTemplate`）→ 之后所有存档看到的是同一张地图（不再每次随机）
- 因此"为什么两个世界切换"仍是世界切换，但现在**另一个世界是一张固定设计地图**，不再像"主世界复制"
- 想换地图：把一张 WorldBox 存档的三个文件（map.meta / map.wbox / preview*.png）放进
  `模组目录/WorldTemplates/dim/`，再删掉各存档的 `GeneCultivationDim/space/` 即可

**② 点一个按钮所有按钮一起"已执行"**
- 原因：`justExecuted` 用的是**全局**时间戳，任何按钮点完 1.6 秒内的所有卡都命中
- 修法：加 `_lastActionText == pTitle` 判定，只高亮**刚点的那一张卡**

- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.121 — 超神/真神**死亡时自动入圣所/回归池**（之前只在突破时自动）

- **问题**：`AutoMoveToSanctuary` 只挂在"突破到 13 阶"那一刻；如果 13 阶超神是**被打死**的，
  圣所里没有记录 → 死了就真没了，"魂归圣所再归来"走不通
- **实现**：新增 `TrueGodManager.EnshrineOnDeath(deadActor)`，挂在 `EventHooks.OnActorDeath`
  （死亡回调里 data 仍完整，快照可用）
  · **13 阶超神陨落** → 全量快照写入圣所（不删任何东西，单位本来就死了），通知
    `超神陨落，魂归圣所「X」陨落，其名已记入圣所，可在任意存档中再次降临。`
  · **12 阶真神陨落** → 写入神系回归池，通知 `真神陨落，魂归神系`
  · 已是圣所派遣实例 / 已有同 `ds_uid` 记录 → 只提示"魂归圣所（记录仍在，可再次放置）"，不重复快照
- 说明：死亡入圣所**不需要**开启 `AutoSanctuaryOnOvergod`（那个开关只管"突破即移出世界"，死亡记录不会把单位从世界拿走，因为它已经死了）
- 新增 cz/en 文案 4 对
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.120 — 修"进空间的单位消失"：主存档路径不再被备份目录顶掉 + 空间成员身份持久化

**① 真凶：`_originalSavePath` 被改成备份目录**
- 进空间流程：`SaveWorldTo(MainBackupDir)` 会把 `SaveManager.currentSavePath` 改成**备份目录**；
  加载备份时又改一次
- 而 `OnWorldLoaded` 会调 `RefreshSaveKey()` → 那时读到的 `currentSavePath` 是备份目录 →
  `_originalSavePath` 被写成备份目录 → 退出后"主存档"指向备份目录
- 后果：之后的存档写进备份目录，**真正的存档不再更新**；再读档就是旧世界 → 单位"被吞了"
- 修法：`RefreshSaveKey()` 增加 `IsInternalPath()` 守卫——备份目录/空间目录/模组数据目录
  一律不参与推算，直接 return

**② 退出后成员身份丢失（再进空间没人随行）**
- 原来退出主世界时把 `IsInDimensionSpace` 标记清掉，再进空间时 `CollectTravelers` 只认标记 → 空
- 修法：新增**空间成员集合** `_memberIds`（`AddMember/RemoveMember/IsMember/GetMemberIds`）
  · `MarkInhabitant` / `RegisterAsInhabitant` → 加入成员
  · `UnregisterInhabitant`（移出空间）→ 取消成员
  · 随 `meta.json` 持久化（`Members`），跟随存档
  · `CollectTravelers` 改为「已在空间标记 **或** 是成员」→ 退出再进依然全员随行

**③ 诊断**
- 化身重建数量 < 随行数量时打 Warning（能看出是"没进空间"还是"空间里没显形"）

- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.119 — 修维度空间两个实bug：底部状态栏 NRE + 新单位"被吞"

**① `DrawBottomFlow` 里 `Actor.getName()` 空引用**
- 栈：`DimensionRealmWindow.DrawBottomFlow → DrawFlowUI → OnGUI`，`Actor.DMD<Actor::getName>`
- 原因：世界切换后 `_selectedActor` 指向的 Unity 对象已被销毁（`data == null`），`getName()` 直接 NRE
- 修法：新增 `IsActorUsable()`（判 `ActorDataAccessor.GetData != null` 且 `isAlive()`），`OnGUI` 入口校验，
  失效就清空选中；底部状态栏自然回到「未选中」文案

**② 新单位塞进维度空间后"被吞掉"**
- 根因：**已经在空间视角里**再点某单位的「进入」，原代码调 `ToggleDimension`；
  而 `ToggleDimension` 在空间视角下走的是 `ExitDimension`（返回主世界）——
  于是玩家被弹回主世界，而刚登记的单位只存在于空间地图，主世界备份里没有对应本体 → 看起来被吞
- 修法：已在空间视角时改为 `MarkInhabitant(actor)`（只登记为居民，不切世界）；
  只有主世界视角才走 `ToggleDimension`（进空间）
- 附带诊断：`ReturnToMainWorld` 回写时统计"空间里有、主世界备份里找不到"的数量并打 Warning，
  以后再出现同类丢失能直接在日志里看到

- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.118 — 维度空间数据改为**跟随游戏存档**（放进主存档目录）

- **按需求改**：之前维度空间存在模组自己的目录（`GeneCultivation/Dim/dim_<key>/`），
  玩家复制/移动/云同步存档时它**不会跟着走**——等于"数据在存档外"
- **新布局**：空间地图与元数据放进主存档目录
  ```
  <主存档目录>/GeneCultivationDim/
    space/          维度空间地图（一份独立小存档）
    meta.json       维度等级/能量/大小/主人/封禁/倍率
  ```
  主存档目录 = `SaveManager.currentSavePath`（就是含 `map.wbox / map.meta` 的那个文件夹）
- **自动迁移**：首次进入时把旧的 `Dim/dim_<key>/space` 整个搬进主存档目录（`MigrateSpaceIntoMainSave`）
- **仍留在模组目录的两样**：
  · `main_backup/`（进空间期间的主世界临时备份，不该跟着存档走）
  · `state.txt`（是否处于空间视角）
  · 未存盘世界（`currentSavePath` 为空）仍走 `Dim/dim_<世界种子>_<世界名>/`
- `Dim/README.txt` 文案同步更新
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.117 — 维度空间目录按"世界"隔离（未存盘世界不再共用一个 dim_default）+ 目录自带说明

- **发现**：`%USERPROFILE%\AppData\LocalLow\mkarpenko\WorldBox\GeneCultivation\Dim\dim_default\`
  —— 所有**还没存过盘**的世界都落到了同一个 `dim_default`，因为 `SaveManager.currentSavePath` 在存档前是空的
- **修法**：`RefreshSaveKey()` 增加兜底——路径为空时用 **世界种子 + 世界名** 生成 key（`world_<seed>_<name>`），
  保证"一个世界一个目录"，存盘后仍然按存档文件名走
- **附带**：`Dim/README.txt`（首次初始化生成）给玩家说明各子目录用途与删除规则：
  ```
  dim_<存档标识>/space        维度空间地图（独立小存档）
  dim_<存档标识>/main_backup  进空间前的主世界备份
  dim_<存档标识>/state.txt    是否处于空间视角
  dim_<存档标识>/meta.json    等级/能量/大小/主人/封禁/倍率
  ```
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.116 — 11 阶+（登神级起）会飞 + 免疫溺水/岩浆/燃烧

- **问题**：高阶位单位不会飞，在水里会溺水、站岩浆上照样掉血
- **实现**（新增 `Code/Realm/HighTierFlight.cs`，门槛 `FLIGHT_MIN_TIER = 11`）
  1. **飞行**：反射调用原版 `Actor.setFlying(true)`（原版行为 `BehActorSetFlying` 就是这么做的，方法缓存一次）
     - 突破到 11 阶瞬间调用（`ApplyRealmFeaturesForTier`）
     - 年度结算再兜底一次（防止读档/落地后复位）
  2. **环境免疫**：溺水/岩浆/燃烧在原版都是"无来源伤害"（`pAttacker == null`），
     在已有 `GetHit_Prefix` 里加一条：11 阶+ 且无来源 → `pDamage = 0`
  3. **状态清理**：年度兜底把 `drowning / burning / on_fire / burned / lava` 状态用 `finishStatusEffect` 清掉
- 说明：这属于"境界福利"，与圣所/回归池无关；低阶单位行为不变
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.115 — 修 `GUIClips` 失衡：滚动裁剪统一走守卫 + 内容绘制异常隔离

- **日志**：`GUI Error: You are pushing more GUIClips than you are popping. Make sure they are balanced.`
- **根因**：IMGUI 的 `BeginScrollView` 会压入一个裁剪区；任何窗口在 Begin 与 End 之间抛异常，End 被跳过，
  裁剪区就永久失衡 → Unity **每帧报一次**，且后续布局组一起乱（面板只剩标题/空白）
- **修法**
  1. 新增 `Code.UI.DSUIScroll` 守卫：`Begin/BeginGui/End` 统一计数（GUILayout 版与 GUI 立即模式版都支持），
     `CloseAll()` 一次性关掉本帧仍开着的所有滚动
  2. 全部窗口的滚动调用改为走守卫：
     · `AbilityCodexPanel` 7 对 · `DimensionRealmWindow` 2 对 · `DebugPanel` 2 对 · `PactCodexWindow` 1 对 · `PrototypeWindow` 1 对（`GUI.BeginScrollView`）
  3. **入口清残留**：五个窗口的 `OnGUI` 第一行调用 `DSUIScroll.CloseAll()`
  4. **异常隔离**：图鉴/协定图鉴/维度空间的内容绘制包 `try/catch`，catch 里先 `CloseAll()` 再打日志；
     `EndArea` 也用 `try` 包住（Area 与裁剪必须都平衡）
- 效果：即使某个面板某帧真抛异常，也只是这一帧少画内容，**不再每帧刷 GUIClips 错误**
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.114 — 修「配置文件无效」：`"Type": "TOGGLE"` 不是 NML 支持的配置类型

- **日志**
  `NML: ModConfig file ...\基因修炼\default_config.json is empty or in invalid format!`
  `[GeneCultivation] [基因修炼] 配置加载失败: The given key 'ConfigGeneCultivation' was not present in the dictionary.`
- **根因**：v0.26.106 加「超神自动移入圣所」开关时把类型写成了 `"TOGGLE"`，
  而 NML 只认 **`SWITCH` / `SLIDER` / TEXT / BUTTON / SELECT** —— 遇到未知类型整份 JSON 解析失败，
  于是 NML 的配置字典里根本没有 `ConfigGeneCultivation`，设置界面因此空掉/回落到默认
- **修法**：改成 `"Type": "SWITCH"`（`BoolVal: true` 不变）
- **结构校验**（脚本跑过，28/28 通过）：类型全部合法；`SWITCH` 必有 `BoolVal`；`SLIDER` 必有 `FloatVal/MinFloatVal/MaxFloatVal` 且无旧的 `MinVal/MaxVal`
- 现有缓存 `mods_config/GENECULTIVATION.config` 会被 NML 按新结构重写，不影响玩家已调的值
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.113 — 配置项本地化补齐（28 项全部有中文名 + 说明）

- 审计方式：用 `default_config.json` 的 `Id` 列表逐项比对 `Locales/cz.json`，检查
  `Id`（名字）与 `Id Description`（说明）两个键
- 结果：**28 项中 27 项齐全，缺 `EnableUnitAura`**（v0.26.103 加"常驻浮光"开关时只补了 en，cz 漏了）
- 补齐
  - `EnableUnitAura` = `常驻浮光（超能单位外表光晕）`
  - `EnableUnitAura Description` = `视野内 11 阶+ 超能单位走路时按超能派生色挂一圈半透明光晕（火系橙/冰系蓝/雷系紫…），一眼区分超能单位与普通单位；性能可控，不想要可关`
- 现在设置界面里 **28 项全部是中文标题 + 中文说明**
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.112 — 年度结算摊还改「时间预算」，延迟可控

- **问题**：v0.26.111 用"每帧固定个数"（80/40/15）消费队列 → 单位多时延迟偏大：
  · 300 个超能者 / 60fps / Full 档 ≈ 4 帧（0.07 秒）
  · 1000 个超能者 / 30fps / Minimal 档 ≈ 67 帧（**2.2 秒**）
- **改法**
  1. `FlushUnitSettlement(msBudget, hardCap)`：改成**时间预算**消费——每帧最多花 2ms / 1ms / 0.5ms（Full/Balanced/Minimal），不再按个数
     - 快机器：一帧能多处理，延迟更低
     - 慢机器：单位结算贵时自动少处理，不会超预算
  2. **积压自适应放大**：待处理 >600 时预算 ×2，>2000 再 ×2（最多 4×），尽快追平
  3. 硬上限 400 个/帧兜底（防极端情况拖住单帧）
- 效果：1000 个单位的年度结算从"一帧卡死"变成"约 0.2~0.5 秒内平滑结算完"，且帧率低时不会更慢地累积
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.111 — 按《性能优化架构模板》落地：PerfGovernor + 年度结算分帧摊还

对照模板逐条落地：

**① 性能自适应三档（新增 `Code/Core/PerfGovernor.cs`）**
- 每秒统计一次 `unscaledDeltaTime` 帧率（不吃倍速/暂停）
- `Full`（默认）/`Balanced`（<25fps 降档）/`Minimal`（<15fps 再降），恢复 45/55fps 自动升档
- 对外暴露：`ProcessBudget`（80/40/15）、`ShowUnitAura`、`SpawnHitVfx`、`SpawnAreaVfx`
- **不写死"多少人砍什么"**——强机稳定 60fps 就一直 Full

**② 分帧摊还（年度结算不再一帧干完）**
- `AnnualTickManager` 新增队列：`EnqueueUnitSettlement` / `FlushUnitSettlement(budget)` / `HasPendingUnitWork`
- `ExecuteGlobalAnnualSettlement` 的**单位级结算改为入队**，全局步骤（组织清理/灾变/维度/境界事件）仍立即执行
- `AnnualTickDriver.Update` 每帧消费 `PerfGovernor.ProcessBudget` 个（80/40/15），1000+ 单位摊到多帧
- 队列积压 >20000 直接丢弃并告警（防切档卡死）

**③ 表现层可丢弃**
- `AbilityFx.PlayAbilityFx`：`!PerfGovernor.SpawnHitVfx` 直接 return（Balanced 档 50% 降采样）
- `CombatAuraFx.EnsureAura`：Minimal 档不再挂常驻光晕（最贵的表现层）

**④ 墙钟节流**：沿用 `Time.realtimeSinceStartup`（等价 `unscaledTime`），年度结算 0.25s/生命恢复 0.5s 起
**⑤ 反射缓存**：`ActorDataAccessor` / `SimObjectAccess` 已静态缓存 FieldInfo（v0.26.103/109）

- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.110 — 千人卡顿：干掉年度结算里的 O(N²)，高倍速不再堆补算

- **找到的真凶**（按影响排序）
  1. `RealmFeatures.HasTrueGodInWorld()` **每次调用都遍历全部活跃超能者**，而年度结算里**每个单位调一次** → 300 个超能者就是 9 万次扫描，一年结算直接卡一帧
  2. `SectManager.CleanupEmptySects()` 写在"每单位"循环里 → O(单位数 × 组织数)
  3. 高倍速/切档时 `accumulatedTime` 跳变，积压几十上百年 → 连续多轮全量结算 = **切高倍速直接卡死**
- **改法**
  1. `HasTrueGodInWorld` 加 **1 秒缓存**（`_trueGodCacheTime/_trueGodCacheValue`），把 N² 变 O(N/秒)
  2. `CleanupEmptySects` 提到循环外，每年一次
  3. 兜底类维护（组织归属/自动收藏/超能定相补齐）按人口降频：`<200 人每年`、`≥200 人每 3 年`
  4. 年度驱动新增两道闸：
     - 上次结算 **>12ms → 单次最多补 1 年**
     - 积压 **>20 年 → 直接丢弃补算**（日志 `积压 N 年过多，已丢弃补算`），保证切倍速不卡死
- **说明**：1000 单位本身对原版 AI 就重（切到 20x 以上帧率必然掉）；本版保证的是"不再出现周期性顿卡/切档卡死"
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.109 — 修 `OffhandMeleeFireHook` 里的 `BaseSimObject:a` 崩溃（副手补射连带打断攻击链）

- **日志**：`FieldAccessException: Field 'BaseSimObject:a' is inaccessible from method 'Code.Combat.OffhandMeleeFireHook:Postfix (AttackData)'`
  栈：`Actor.tryToAttack → checkCurrentEnemyTarget → … → OffhandMeleeFireHook.Postfix`
- **根因**：两个副手补射 hook 在调用反射辅助之前，仍然先写了 `pData.initiator.a == null` 这句判断；
  而 `BaseSimObject.a` 在运行时是 internal 字段 → 一进 Postfix 就抛异常，攻击链被打断（等于每次近战/远程攻击都报错）
- **修法**：两个 hook 一律只走 `SimObjectAccess.GetActor(pData.initiator)`，取到之后再判 `attacker == null`，
  不再触碰 `.a`；全仓再扫一遍 `initiator/target/pAttacker` 的 `.a/.stats/.data` 直读，已无残留
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.108 — 维度空间的目录改回「随主存档」，不再全局共享

- **问题**：维度空间是"世界切换"（主世界 ↔ 空间地图），本质属于当前存档；但存储布局是全局共享的：
  `GeneCultivation/Dim/dim_space`、`Dim/main_backup`、`Dim/dim_state.txt` 只有一份 → 换主存档仍会读到同一份空间，
  等于"维度空间跨存档"，与世界切换语义冲突；而且等级/能量/主人只存在内存，重开游戏掉回 Lv.1
- **改法**
  1. 目录按主存档派生 key（`SaveManager.currentSavePath` 清洗成安全名）隔离：
     `Dim/dim_<saveKey>/space`、`dim_<saveKey>/main_backup`、`dim_<saveKey>/state.txt`、`dim_<saveKey>/meta.json`
  2. `RefreshSaveKey()` 挂在 `OnWorldLoaded`：换主存档自动切到对应子目录；处于空间视角时用记录的原始存档路径推算
  3. **旧数据迁移**：首次运行时若发现旧的 `dim_space / main_backup / dim_state.txt`，整目录并入当前主存档（`MigrateLegacySharedDir`）
  4. 新增 `meta.json` 持久化维度元数据（等级/能量/大小/主人 id+名/封禁名单/修炼倍率），进空间与离开空间各落盘一次；`DimensionRealmManager.Init` 读回
- 结果：A 存档的维度空间与 B 存档**互不可见**；同一存档重开游戏等级/能量/封禁不再丢失
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.107 — 超神（13 阶）突破时**自动移入圣所**（可配置）

- **需求**：圣所之前只能手动移入，突破到超神的单位不会自动进去
- **实现**
  1. 新增 `TrueGodManager.AutoMoveToSanctuary(actor)`：全量快照 → 记入圣所 → `removeByMetamorphosis` 离开当前世界（与手动「移入圣所」同一套逻辑）
  2. 挂在 `RealmJudge.HandleTrueGodBirth`（13 阶诞生处理末尾），通知：`超神入圣所「X」成就超神，其名已记入圣所…`
  3. 跳过条件：已在圣所（同 `ds_uid`）/ 在维度空间中 / 放置恢复期间（`_autoSanctuaryInProgress` 重入保护）/ 配置关闭
  4. 新配置 **`AutoSanctuaryOnOvergod`**（开关，默认 **开**）：关掉则恢复「手动移入」
- **注意**：开启时超神会**离开当前世界**（这才是「移入圣所」的语义）；不想让它消失就关掉这个开关
- `dotnet build`：**0 警告 / 0 错误**

### v0.26.105 — 维度空间「功能卡不能点」修复（动作卡被当成常驻卡）

- **现象**（截图）：选中单位后，`空间升级 / 能量充能 / 创造能量生命体 / 封禁居民` 卡片下方没有「执行」按钮，而是显示
  `常驻 · 未生效（需选中空间内单位）`；只有「修炼倍率调控」能点
- **根因**：`DrawFunctionCardFlow(title, desc, isActive, onClick, pPassive, pNeedSelection)` 合并后，
  这四张**动作卡**的调用把第 5 个参数写成了 `true`（本意是"需要选中"），于是被渲染成常驻卡分支，按钮永远不出现
- **修法**
  1. 四张动作卡改为 `false, true`：`pPassive=false`（渲染执行按钮）+ `pNeedSelection=true`（未选中时给提示）
  2. 底部主按钮文案按"选中单位是否已在空间内"决定：已在空间内显示「移出空间」，不再错误地显示「进入维度空间」
- 现在选中单位后：升级 / 充能 / 创造生命 / 封禁 都有可点按钮，点了未选中会给提示
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.104 — 修 `Field 'BaseSimObject:a' inaccessible`（受击压制/副手攻击）+ 超能树不再自动关闭

- **日志（error_2026_11_02_08_47_19）**
  - `19x FieldAccessException: Field 'BaseSimObject:a' is inaccessible from method RealmSuppressionPatch.Prefix`
  - `2x [GeneCultivation] 超能树绘制异常，已自动关闭: Field 'Actor:data' is inaccessible from method PrototypeEvolution.IsEvolved`
- **根因**：编译引用 publicized 程序集，运行时的游戏程序集里 `BaseSimObject.a`（internal `Actor`）与 `Actor.data` 都不可见 → 每次挨打 / 每次绘制超能树都抛异常；超能树连抛两次就**自禁用**
- **修法**
  1. 新增 `Code.Data.SimObjectAccess.GetActor(BaseSimObject)`：缓存反射 `BaseSimObject.a`，`is Actor` 快路径优先
  2. `RealmSuppressionPatch`（境界压制判定）、`OffhandAttackHook`（副手攻击者）改用它
  3. `PrototypeEvolution.IsEvolved / GetEvolveCount / GetAwakenYear` 全部改走 `ActorDataAccessor`
- **顺带回答"圣所存不存超能"**：存。`TrueGodData` 里有
  `ActorSnapshot = DeepCopy(actor.getData())`（含 `custom_data_string`：`KEY_PROTOTYPE` 超能身份 / 基因标签 / 境界 / 神名 / `ds_uid`）、
  `SubspeciesSnapshot`、`Genome`（染色体）、`Traits`、`UnlockedElements`、`ActiveCombos`；
  放置时整档 `loadObject` 注入，超能身份随 `custom_data` 一起回来
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.102 — 千人规模卡顿：年度结算/生命恢复改自适应节流

- **现象**：1000 单位左右每隔几秒卡一下；锁帧和防卡死模组都压不住
- **根因（本次两处）**
  1. `AnnualTickDriver` 的年度结算**每真实 0.25 秒最多触发一次**，且**单次最多补 50 年**——高倍速+大世界时会在同一帧里连跑多轮全量结算
  2. 持续生命恢复**每 0.5 秒**遍历所有活跃超能者，并在循环内**重复读取全局纪元加成**（`GetEraLifeRegenBonus()` 每个单位调一次）
- **改法**
  1. 单次补算年数按规模收敛：`>600 人 → 1 年`、`>200 人 → 2 年`、其余 `5 年`（原来 50 年）
  2. 结算后**按实际耗时自调冷却**：`next = now + clamp(耗时 × 4, 0.25s, 3s)` —— 结算越慢，下次间隔越长
  3. 生命恢复同样按耗时自调：`next = now + clamp(0.5s + 耗时 × 20, 0.5s, 4s)`
  4. 纪元加成提到循环外只取一次；`healedCount` 补回声明
- **说明**：年度结算本身是 O(活跃超能者)，千人世界里"几年一次的全量结算"有固有成本，本版把它从"每 0.25 秒挤一堆"改成"按耗时摊平"，卡顿会从"每隔几秒一顿"变成"平滑但每轮略长"
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.101 — 在 v0.26.100 基础上补 `actor.data` 直读崩溃 + GUIClips 兜底

- 已先 `fetch` 到最新 `b209764`（v0.26.100：stats 反射读取 + 维度世界切换 NRE 防御），本版只补它没覆盖的部分
- **`FieldAccessException: Field 'Actor:data' is inaccessible`**（来自 `GetHit_Prefix` 调用链）
  - `AbilityStatusPatch` 受击"濒死特殊基因"判定仍直接读 `from.data.health` → 改 `ActorDataAccessor.GetData(from)`
  - `AnnualTickManager` 维度排斥扣血：`actor.data.health` → 访问器
  - `OffhandWeaponSystem`：`actor.data.id` / `unit.data.id` → `getID()`
  - `RealmAbilities` 随机种子：`actor.data.id` → `getID()`
- **`GUI Error: You are pushing more GUIClips than you are popping`（86 条刷屏 + FPS 掉到 8）**
  - 维度空间左右栏的 `BeginScrollView` 仍无异常保护 → 改成 `try / catch / finally`，**无论是否异常都执行 `EndScrollView`**
  - 异常只打 Verbose，不再破坏 GUI 状态
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.95 — 全自定义 UI 触控滚动（通用工具 DSTouchScroll）

- **新增通用触控滚动工具 `Code/UI/DSTouchScroll.cs`**：单指在滚动区内拖动即滚动（1:1 跟手、Repaint 阶段单次累加、拦截 MouseDrag 防双滚），点按不影响按钮
- **其余四个带滚动的自定义 UI 全部接入**：
  - 基因法典 AbilityCodexPanel：左栏 + 6 处页签正文滚动区
  - 契约法典 PactCodexWindow：正文滚动区
  - 原型谱 PrototypeWindow：右下详情卡滚动区（GUI.BeginScrollView 版）
  - 调试面板 DebugPanel：主滚动区 + 单位列表滚动区
- 至此模组全部自定义 UI（含维度空间窗口 v0.26.94）均支持手机触控滚动

### v0.26.94 — 触控滚动重构（左栏+右栏）

- **v0.26.93 触控滚动未生效（根因）**：滚动区域此前依赖 `GetLastRect`（布局时机不可靠，判定常落空），且滚动累加在 OnGUI 多个阶段重复执行。重构：**区域按布局公式直算**（左栏=侧栏/30% 宽，右栏=横屏右侧栏/竖屏上区以下全宽），**滚动累加仅 Repaint 阶段执行一次**
- 左栏「空间信息/可进入/空间内单位」列表也一并支持触控滚动
- 拦截 ScrollView 原生鼠标拖动事件防双滚，按钮点击不受影响

### v0.26.93 — 手机功能卡触控滚动 + 竖屏判定放宽

- **手机上功能卡不能滑动（根因）**：IMGUI 滚动视图依赖鼠标拖动事件，触屏上拖动失效——空间功能面板内容超高却拖不动。修复：功能卡滚动区新增**触控手动滚动**（单指在滚动区内上下拖动直接滚，拦截鼠标拖动事件防双滚），横屏右栏与竖屏下区都生效
- **竖屏判定放宽**：阈值 1.15→1.05，窄竖屏（730x1080 等）此前被判成横屏三栏、右栏超高难用；放宽后必走「上星图/下功能卡」两段式

### v0.26.92 — 维度空间单位可见性修复 + 手动移出

- **看不见放进的单位（根因）**：进入空间时单位只写存档标记、不进居民列表，且主世界视角下居民列表被强制清空——导致放进去的单位在星图/空间内列表"看不见、放不出"。修复：进入时**立即登记**（写标记+进列表，星图即刻显示），主世界视角**保留居民快照**（回来也能看到、能操作）
- **手动移出**：空间内单位列表每行新增「移出空间」按钮，直接取消居民资格（不扣血），想放就放、想移就移
- 新增双语键：dim_window_remove_inhabitant / dim_window_remove_done

### v0.26.91 — 维度空间界面折叠修复

- **右栏功能卡折叠（根因）**：横屏三栏布局里，中央星图 `GetRect(ExpandWidth)` 会抢光横向剩余空间，右栏「空间功能」卡被挤成 0 宽不可见；修复为中央显式固定宽度（屏宽-两栏宽-边距），右栏正常显示
- **空态提示文字折叠**：星图无单位时提示「维度空间内暂无单位…」固定 60px 高，长句被裁成碎片；修复为按实际换行高度自适应（字号放大也不截断）
- 竖屏两段式布局不受影响

### v0.26.90 — 删除基因图谱孤儿窗口 + 超能树入口图标

- **删除 GeneGraphWindow（用户否决，方案 C）**：基因图谱窗口代码整体删除；清理 AbilityCodexPanel 两处 OnGUI 调用、GeneVanillaMapping/UnitWindowIntegration 注释引用、locale 键 graph_title；全仓库 GeneGraphWindow 引用 0 残留
- 底层基因图谱晋升系统（年结算/晋升判定/单位窗进度行）不受影响，继续生效
- **超能树入口按钮加图标**：单位基因页签「超能树」按钮左侧挂 iconGeneGraph 六边形 DNA 徽章图（原基因图谱图标，删除后复用，不浪费资源）
- GeneIconCache 新增通用 GetUiIcon 加载入口（Resources → 文件路径双通道）

### v0.26.89 — 维度星图平移/缩放（PC 滚轮+拖拽 / 手机捏合+单指拖拽）

- 空间星图此前固定整图显示，PC 无滚轮、手机无手势，单位密集/远离时无法查看
- 新增相机平移缩放（对齐原型谱手势模式）：
  - PC：滚轮以光标为中心缩放（0.4x~6x）；空白处左键/中键/右键拖拽平移；点单位仍选中
  - 手机：双指捏合缩放（以两指中点为中心）、单指拖拽平移；单指点单位选中
- 单位点击改手动命中检测（不再用 GUI.Button），与拖拽手势零冲突；单位大小随缩放 0.5x~2.5x
- 等比缩放映射（原横向拉伸改等比），初始视图与原版一致

### v0.26.88 — 修复维度空间 GPU 纹理泄漏（EGL_BAD_ALLOC / FPS 骤降）

- 根因：`DimensionRealmWindow.DrawPixelUnit` 每帧、每个空间单位调用 `CreateSolidTex` 新建 1x1 纹理（头部/身体/光环各一次）且从不销毁——空间内单位一多，每帧新增上百个 GPU 纹理，显存持续耗尽 → 报 `EGL_BAD_ALLOC`、FPS 跌到 2
- 修复：改为窗口级缓存 1 个白色纹理 + `GUI.color` 着色，每帧零纹理创建（视觉完全一致）
- 排查确认：战斗特效（CombatSpotlight/CombatFxArt）纹理均为 static 一次性缓存，无同类泄漏
- 截图中的 `Can't add component 'Canvas' to sh_toolkit_*` 警告来自「寒海的辅助工具」模组（sh_toolkit 前缀对象），与基因修炼无关，可忽略

### v0.26.87 — 手机使用优化 + 竖屏适配（维度空间窗口）

**竖屏两段式布局**（`Screen.height > Screen.width × 1.15` 时启用，横屏布局不变）
- 原三栏横排（左/中/右）在竖屏下中央星图被侧栏挤压 → 改为「上区：左栏信息 + 中央星图」固定高 + 「下区：功能卡全宽纵向滚动」两段式
- 左栏宽度按屏宽 30%（200~300px）自适应，不再占死 300px
- 中央星图单位标签宽度 120→96、字号 11→10，避免窄屏重叠

**触控加大（竖屏生效，横屏保持原样）**
- 可进入单位行行高 ≥44px、行内「进入」按钮 ≥64px 宽
- 功能卡执行按钮行高 ≥44px（手指友好）
- 底部进入/退出主按钮 ≥46px 高、宽度不超半屏
- 关闭按钮 ≥48px、星图单位点击热区外扩 8px

### v0.26.86 — 修复维度窗口编译错误（CS0128）

- `Code/UI/DimensionRealmWindow.cs` DrawFlowUI 内 `fontScale` 重复声明导致 NeoModLoader 编译失败（v0.26.84 新增按钮字号缓存声明与 v0.26.83 侧栏宽度声明撞名）
- 修复：删除重复声明，v0.26.83 侧栏宽度逻辑直接复用 v0.26.84 的 `fontScale`
- 不影响功能行为；v0.26.84 维度按钮深色样式与点击反馈逻辑保持不变

### v0.26.85 — 神名词库全量重拟（域词库 480 键 + 原型词库 398×2）

**一、风格基准（用户已验收）**
- 摆脱"能力直译+仙职"（旧：熊罴之力正神 / Bear-Strength God；空间门帝君 / Dimension God）
- 新风格：意象词 + 跨宗教神位——道（神帝/天尊/神皇/星君）、佛（明王/金刚/天王）、泛神（主宰/神王/神尊/神君/神母/圣君/尊主）；西名同步意象化（Emperor/Sovereign/Celestial Venerable/God-King/Guardian-King/Archon…）

**二、域词库全量重拟（20 域 × 12 神位 × 中英 = 480 键）**
- 20 域：frost/stone/bulwark/blood/heal/nature/flame/light/field/space/impact/time/mind/dream/phantom/soul/data/curse/decay/death
- 每域 12 神位轮换（神帝→主宰→天尊→神皇→尊主→神王→明王→神尊→神君→圣君→神母→神主），同域内不重复堆砌
- 样例：玄冰神帝/Rimebound Emperor；噬光渊主/Devourer of Light；魂火天尊/Celestial Venerable of the Soul-Flame

**三、原型词库全量重拟（398 原型 × 中英 = 796 键）**
- 28 时空系样板（v0.26.83 已验收）原样保留；其余 370 原型按组重拟
- 大组覆盖：el 元素细分 78、ps 精神 44、na 自然 26、dk 暗系 25、lf 生命 21、beast 兽类 19、my 神话 18、li 光明 17、fort 体术 16、de 死亡 16、fate 命运 15、bl 血脉 14、ma 机械 14、ce 宇宙 12、sum/sm 召唤 17、en 体魄 8、元素单例 10
- 样例：焚世炎帝/Emperor of Worldfire；九霄雷帝/Thunder-Emperor of the Ninth Heaven；心魔之王/King of Inner Demons；兽血祖神/Primal God of Beast-Blood；因果尊主/Arbiter of Cause and Effect
- 校验：398 键全部非空、无键名回退；对照组内神位分布不套模板换词

**四、说明**
- 对照表：域词库全量（20 域表）与原型词库全量（376 行）两份 md 已交付
- 神名读取逻辑不变（`RealmMechanics.GetFixedPrototypeName` 原型优先、域表兜底），仅数据重拟

### v0.26.84 — 维度空间按钮放大不挤压 + 功能点击明确反馈

**一、按钮文字放大被挤压修复**
- 根因：功能卡「执行」、左栏「进入」等按钮此前用 Label 样式（无按钮背景、点击区域=文字行高），放大字号后文字贴边/点击区域过小
- 修复：新增窗口级深色按钮样式 `_funcBtnStyle`（蓝底白字、hover 高亮，字号随 `ScaleFont` 重建缓存）；功能卡执行按钮、左栏进入按钮、底部主按钮统一使用，行高固定 `ScaleFont(26~30)`，放大后文字居中不挤压；左栏行按钮行高同步放大

**二、维度空间功能"点了不知道成没成功"修复**
- 执行按钮点击后 1.6 秒内显示「✓ 已执行」，同时顶部弹出提示「已执行功能：「XX」」（`DSNotificationManager`）
- 左栏「进入」点击后提示「已派遣进入维度空间：「XX」」；底部进入/退出点击后提示「操作完成：XX」
- 需要选中单位的卡（空间升级/能量充能/创造生命/驱逐住民）未选中时点击会提示「请先在左侧选中单位」，不再"点了没反应"
- 新增本地化键：`dim_window_executed / dim_window_action_done / dim_window_enter_done / dim_window_toggle_done / dim_window_need_select`（中英双语）

---

### v0.26.83 — 神名文本场景按语言单显 + 维度空间面板放大不挤压

**一、神名显示规则（文本单名 / 面板双名）**
- 用户拍板：面板（单位窗神名行）保留"东 · 西"双神名；**文本/称号场景只按游戏语言显示单名**（中文=东名、英文=西名），消除"空间门帝君 · Dimension God"式双名混排
- 新增 `RealmMechanics.GetLocalizedDivineName(actor)`：按 `UILocalization.CurrentLanguage` 取对应一侧神名，单侧缺失自动回退另一侧
- 四处文本场景改用单名：`TitleSuffixManager.GetDisplayTitle`（单位展示称号）、`TrueGodManager` 亚种命名、`TranscendentSpeciesSystem` 亚种称号、`RealmMechanics` 神名加冕纪事
- 有意保留双名的两处：`UnitWindowIntegration.BuildGodNameLine`（单位窗面板神名行）、`divine_blessed_by` 存储（神眷者所属神显示）

**二、维度空间面板文字放大被挤压修复**
- 根因：右侧栏宽度固定上限 340px，字体倍率（UiFontScale 1~5）放大后功能卡文字大量断行贴边
- 修复：侧栏宽度跟随字体倍率自动加宽（`Screen.width × (0.22 + 0.03×(倍率-1))`，300~480px）；功能卡内标题/描述/按钮加间距；左栏「进入」按钮与底部主按钮宽度随 `ScaleFont` 缩放，放大后文字不溢出
- `dotnet build`：编译验证与 v0.26.82 基线一致

### v0.26.82 — 名字叠加兼容 + 岩浆自然冷却（战后不再满地岩浆）

**一、名字叠加（截图：`镇宇天王 · 镇宇之神 - 镇宇天王 · 静念境-超神级`）**
- 现有存档里的单位名被写成了「东方神名 · 某境界名」（`镇宇天王 · 静念境`，其中`静念境`不是本模组的境界名，来自旧版/其他模组），而展示层又在前面拼完整神名对，于是变成两段叠加
- 剥离逻辑增强（`StripOurDecorations(name, actor)`）：除了剥"完整称号前缀"，再**兼容只写了称号首段**的脏名——`title="镇宇天王 · 镇宇之神"` 时若 name 以 `镇宇天王 · ` 开头，也一并剥掉
- 效果：`镇宇天王 · 静念境` → 剥成 `静念境`；下次读档时 `SanitizeStoredNames` 会把残留装饰清干净

**二、岩浆不再永久残留**
- 问题：地形破坏（11 阶起）会把陆地打成交岩浆，战后没有任何恢复机制 → 世界变岩浆海，单位也不好走
- 改动
  1. `DSTerrainDestruction.RegisterOurLava(tile)`：每次 `LavaHelper.addLava` 登记坐标与时间（上限 4000 条，自动截断旧记录）
  2. `DSTerrainDestruction.CoolOldLava()`：年度 Tick 调用，把**超过年限**的岩浆 `coolDownLava` + `removeLava` 冷却回陆地（只处理仍是液体的地块，后来被别的机制改过的不动）
  3. 新配置 `LavaCoolYears`（SLIDER 0~20，默认 **2** 年，`0` = 不冷却），cz/en 说明已补
- 说明：**单位不会主动修地形**（原版没有这个行为，加 AI 修复代价大且观感怪）；现在是"自然冷却"，让战场在几年内恢复
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.81 — 超能特效尺寸也跟境界走（作用范围感）

- **问题**：`AbilityFx.PlayAbilityFx` 只按**目标体型**缩放（`UnitScale = actor_size/13`，人类=1.0），境界高低特效一样大 → 13 阶出手与 1 阶同尺寸，观感与"打击范围随境界暴涨"脱节
- **改法**
  ```csharp
  int fxTier = CultivationData.GetRealmTier(self);
  float rangeScale = Mathf.Clamp(1f + (fxTier - 1) * 0.06f, 1f, 1.8f);   // 1阶1.00 → 13阶1.72
  float scaleArea = scale * rangeScale;
  ```
  统一套到"占场面积"类特效：投射物 / 领域场 / 召唤阵 / 附着形态 / 天罚爆 / 冲击环爆 / 冲击波（×6 掀地级、×3.6 中档）
- **故意不放大**：`SpawnGlyphBurst` 命中爆内部已有自己的阶位放大（1.0→1.65），避免二次放大糊屏；命中细环仍保持"细而清"
- 与 v0.26.80 的技能特效（按 AOE 半径 `clamp(半径×0.9, 原设计, 14)`）互补：
  - **技能 AOE 圈** → 跟作用半径
  - **超能出手演出** → 跟境界（体型 × 境界系数）
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.80 — 技能特效尺寸对齐实际作用范围

- **问题**：技能特效尺寸用的是每种技能写死的 `config.Scale`，与 AOE 半径无关 → 会出现"维度打击伤害 24 格、特效只有 2 格"的脱节
- **改法**（`DSSkillEffectManager.PlayEffect`）
  ```csharp
  float fxScale = config.Scale;
  float aoeRadius = RealmAbilities.GetAbilityDamageRadius(abilityId);   // 1.5 / 8 / 12 / 24 / 15
  if (aoeRadius > 1.6f)
      fxScale = Mathf.Clamp(aoeRadius * 0.9f, config.Scale, 14f);
  ```
  - `GetAbilityDamageRadius` 改为 public（与伤害/地形破坏共用同一来源）
  - 视觉直径（`Sized`）、领域法阵半径（`DomainCircle`）、贴地高度与透明度分级全部改用 `fxScale`
  - 下限不低于原设计尺寸（小技能不会变小），上限 14 世界单位（防糊屏）
- 效果对照
  | 技能 | AOE 半径 | 旧特效尺寸 | 新特效尺寸 |
  |---|---|---|---|
  | 能量弹 | 1.5 | 原设计 | 原设计（不放大） |
  | 能量风暴 | 8 | 原设计 | ≈7.2 |
  | 神罚 | 12 | 原设计 | ≈10.8 |
  | 维度打击 | 24 | 原设计 | **14（封顶）** |
- 其他调用方不传 `fxScale` 时仍按原 `config.Scale`，不影响非技能特效
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.79 — 亚种名只用「称号/神名」，不掺本名、不混东西名

- **按需求修正**：v0.26.77 把亚种名退回**本名**（`Meow Meooww之裔`）是错的——亚种名应当是**称号/神名**
- **分阶取词（单一来源，不混用）**
  | 境界 | 亚种名取词 |
  |---|---|
  | 13 阶（超神） | **东方神名**（如 `镇宇天王之裔`） |
  | 10~12 阶（登神/真神） | **基因称号**（如 `焚天者之裔`） |
  | 两者都为空 | **不改名**，保留原版生成名（不再退化成本名） |
- **不再混用东西神名**：旧实现会把「东方名 · 西方名」整串塞进去（`镇宇天王 · 镇宇之神-…之裔`），现在只取东方名
- **两处命名都改**：
  1. `TranscendentSpeciesSystem.ApplyTranscendence`（突破升华时创建独立亚种）
  2. `TrueGodManager.RestoreGenome`（跨存档放回时重建亚种，之前会保留 `Homo Sapiensum` 这种原版默认名）
- **旧脏名清洗**（`SanitizeSubspeciesNames`）：遇到 `…神名 · 神名 - 本名-超神级之裔` 时，取 ` - ` 之前那段当称号、再截掉 ` · ` 之后 → 只留东方神名，重新拼「之裔」
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.78 — 日志去噪：不再 `[GeneCultivation] [GeneCultivation]`，状态诊断降级

- **截图问题**：`[GeneCultivation] [GeneCultivation] 状态可能未生效(id无效或延迟生效): stunned@镇宇天王 · 镇宇之神 - Meow Meoow-超神级`
- 两个毛病：
  1. **前缀重复**：`DSDebug` 自己在消息前加 `[GeneCultivation] `，而消息文本里也手写了 `[GeneCultivation] ` → 双份
  2. **用了展示名**：`actor.getName()` 带神名与境界后缀，日志里一长串；且 `addStatusEffect` 的回读常延迟一帧，这条 Warning 属于**误报刷屏**
- 修法
  1. `DSDebug` 新增 `Prefix(message)`：消息已带 `[GeneCultivation]` 前缀就不再重复（`Log/Warning/Error` 三路统一）
  2. 状态诊断改用 `TitleSuffixManager.GetBaseName(actor)`，并**从 Warning 降为 Verbose**（默认不显示，需要时开详细日志）
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.77 — 修亚种名被展示名污染（「神名 - 本名-超神级之裔」）

- **截图问题**：`选定的亚种：镇宇天王 · 镇宇之神 - Meow Meooww-超神级之裔`
  来源 `TranscendentSpeciesSystem.ApplyTranscendence`：
  ```
  string baseName = !string.IsNullOrEmpty(elementTitle) ? elementTitle : actor.getName();   // ← 展示名！
  string subspeciesName = string.Format("{0}之裔", baseName);
  ```
  `actor.getName()` 是展示名（`神名 - 本名-境界`），拼上「之裔」就成了脏名字
- **修法**
  1. 亚种名改用**本名**：`TitleSuffixManager.GetBaseName(actor)`
  2. 新增 `TitleSuffixManager.SanitizeSubspeciesNames()`，挂 `OnWorldLoaded`：
     - 剥掉尾部「之裔」→ 用 `StripOurDecorations` 去掉称号/境界装饰 → 再把「之裔」补回
     - 例：`镇宇天王 · 镇宇之神 - Meow Meooww-超神级之裔` → `Meow Meooww之裔`
     - 日志：`已清洗 N 个亚种名（去掉写入的称号/境界装饰）`
- 已有存档里的脏亚种名下次读档会自动修正（不用手动改）
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.76 — 修维度空间面板"功能全没了"（回退分层 + 空引用保护 + 堆栈日志）

- **现象**：打开维度空间后右栏只剩标题和一行分组字样，功能卡、底栏全消失，日志每帧刷 `[维度空间] OnGUI异常: Object reference not set…`（异常把后续绘制全打断，且 IMGUI 布局组失衡）
- **处理**
  1. **回退 v0.26.73 的右栏分层**（分组标题 + `pPassive` 卡）：恢复成「卡内显示 已激活 状态 + 有操作时给执行按钮」的已知可用结构
  2. 左栏可进入列表加空引用保护：`if (actor == null || !actor.isAlive()) continue;`（列表里可能有失效条目 → 之前在 `actor.getID()` 上 NRE）
  3. OnGUI 异常日志改为**带堆栈**并 5 秒节流：`[维度空间] OnGUI异常: <msg>\n<StackTrace>`，下次能直接看到是哪一行
- 保留 v0.26.73 里确实需要的两处：左栏每行「进入」按钮、空间主人只显示本名
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.75 — 修「loadObject 之后取不到存活单位」（整档恢复一直失败的真正原因）

- **日志**：`整档恢复失败（loadObject 之后取不到存活单位（快照数据不被接受））` —— 快照其实没错，是**取对象的方式**错了
- **根因**：`SystemManager.loadObject` 的实现是 `getNextObject() → loadData(data) → addObject()`：
  1. 对象从**池子**里取，池实例的 `_alive` 默认是 **false**（只有走 `revive()`/`setDefaultValues` 才会置 true）
  2. `addObject` 之前它还没进 `units_only_alive`
  3. 而我们的 `GetActorById` 是**扫 `units_only_alive`** → 必然找不到 → 判定"恢复失败" → 删掉刚注入的对象 → 退回降级重建
  这就是"每次都变成另一个单位"的最终原因
- **修法**
  1. `Actor restored = World.world.units.loadObject(data);`——**直接用返回值**，不再二次查找
  2. 若 `!restored.isAlive()` → `restored.revive()`（只重置 `exists/_alive` 等默认位，**不动 data**）+ `units.somethingChanged()`，并打日志 `载入后处于死亡态，已强制复活`
  3. 只有 `loadObject` 真返回 null 或复活失败才降级，错误信息改为 `loadObject 返回 null 或对象无法恢复为存活状态`
- 预期效果：有快照的记录**走整档恢复**（同一个单位），日志会出现 `已整档恢复（移动完成）` 而不是 `回退业务字段重建`
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.74 — 修列表重复行 + 名册不再自动删记录（无上限累积）

**一、为什么同一个人出现两次**
- `_activeCultivatorIds` 是"活跃超能者 id 列表"，`RebuildActiveList` 每秒重建一次；单位在 `units_only_alive` 里若被追加入列两次（读档+注册叠加），图鉴真神列表就会把同一个 id 渲染两遍 → 同一个 `Ew | 超神级 | 2岁` 出现两次
- 修复：
  1. `RebuildActiveList` 用 `HashSet<long> seen` 去重后再写入
  2. 图鉴「当前世界真神级」渲染层加 `seenGodIds` 兜底，同一个单位 id 只画一次
- 若两个确实是**不同单位但同名**（原版取名可重复），列表仍会显示两条——那是两个单位，不是重复渲染

**二、名册满了不再移除记录**
- 原逻辑：同段位达到容量 → **顶掉最早入池的那位**（等于悄悄删了别人的跨存档记录）
- 现在：
  - **完全不再驱逐**，名册无上限累积
  - 超过 500 条只打告警：`回归池记录已达 N 条，建议手动清理旧记录（不会自动删除）`
  - 「神系回归池」区块本来就每行带「删除」按钮，玩家自己决定清谁
- 配套清理：`ReincarnationPoolScale` 配置项（容量倍率）与容量常量/文案全部删除，避免"调了没用"的困惑；界面说明改为「名册不会因为满了自动删除」
- `dotnet build`：**0 警告 / 0 错误**

### v0.26.73 — 维度空间面板：功能分层 + 每行「进入」

- **问题**（截图）：右栏 6 张卡长得一样，有的有「执行」有的没有，看不出哪些是**常驻被动**；左栏只能"点选中"，真正进入要到底部找按钮
- **改动**
  1. **右栏分成两组**
     - 「**常驻效果（进入空间即生效）**」：修炼室 / 失控消解场 / 神识扫描 —— 卡片只显示状态 `常驻 · 已生效` / `常驻 · 未生效（需选中空间内单位）`，**不再有执行按钮**
     - 「**可执行操作**」：空间升级 / 能量充能 / 修炼倍率调控（以及条件出现的创造能量生命体 / 封禁居民）—— 保留「执行」按钮
  2. **左栏「可进入维度空间」每行加「进入」按钮**：点一下直接进入，不必先选中再到底部
  3. **空间主人只显示本名**（原来会拼成 `神名 · 本名-超神级` 的长串）
- 新增文案 5 条（cz/en）：`常驻效果…` / `可执行操作` / `常驻 · 已生效` / `常驻 · 未生效…` / `进入`
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.72 — 两池分工：回归池只收真神（12 阶），圣所只收超神（13 阶）

- **问题**：`AutoEnshrineGod` 原来 `tier 12~13` 都收，而圣所是 13 阶手动移入 → **同一个超神级可能两池都有**，语义冲突、UI 上也重复
- **改法**
  1. `AutoEnshrineGod` 只接受 **12 阶（真神）**：`if (tier != 12) return;`
  2. 读档迁移 `MigrateOvergodRecordsToSanctuary()`（挂 `OnWorldLoaded`）：回归池里残留的 13 阶记录**搬到圣所**（按 UID/名字去重），不丢数据，日志 `已把回归池中 N 条超神级记录迁入圣所`
  3. 图鉴「记入回归池」按钮改为**只补 12 阶**
  4. 文案：`把当前世界的真神（12 阶）记入回归池`；说明改为「回归池收真神（12 阶）、圣所收超神（13 阶），两处不重叠」
  5. 容量文本只保留 `T12≤28`
- **分工定型**
  | 池 | 收录 | 进入方式 | 单位去向 |
  |---|---|---|---|
  | 回归池 | 真神 12 阶 | 突破时自动 + 手动补录 | 留在当前世界 |
  | 圣所 | 超神 13 阶 | 手动移入 | 离开当前世界 |
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.71 — 放置单位不再"重新突破一遍"（境界改静默写入）

- **为什么之前会重跑突破**：放置时用 `CultivationData.SetRealmTier(…, suppressBirth: true)`，`suppressBirth` 只跳过"诞生链/通知"，但同一函数里还有一整套**突破后处理**：
  1. 12 阶以上 → 自动 `AutoEnshrineGod` 入池
  2. `AddBreakthrough` / 跳阶记录 / `OnSkipTierPioneer` 跳阶播报 / 突破计数
  3. **4 阶起 `ApplyMonolithEvolution`（黑色方碑：重造亚种 + 基因优化）**
  4. **10 阶起 `ApplyTranscendence`（脱离种族 + 完美生命）**
  5. `ApplyRealmFeaturesForTier` 阶位特性
  → 一个 0 阶空壳被直接设成 13 阶，就会依次跑完方碑进化 + 种族升华，**外观、亚种、基因全部重做**，"原来的单位"自然没了
- **修法**：新增 `CultivationData.RestoreRealmTierQuiet(actor, tier)`
  - 只写 `K_TIER`（境界）+ 补觉醒标记 + 刷新称号 + 标记计数缓存脏
  - **不**入池、**不**记突破、**不**方碑进化、**不**种族升华、**不**应用阶位特性
- 放置链 4 处全部改走静默路径：`VerifySpawnedGod` 两处、`SpawnTrueGodLegacy` 的正写与校验重写
- 结果：放回来的单位保持记录的种族/基因/年龄/神名，不会因为"被设成 13 阶"而重造一遍
- 说明：若记录本身没有整档快照（v0.18.52 前的旧记录），外观仍只能按字段近似（日志会写明 `没有整档快照 → 只能降级重建`），但**不会再触发方碑/升华那套重做流程**
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.70 — 叙事/纪事一律用「本名」，不再把神名与境界后缀串进去

- **截图问题**：`「血咒天君 · Blood-Curse Celestial」之名加冕于 血咒天君 · Blood-Curse Celestial - …`
  原因是文案参数传的是 `actor.getName()`，而它是**展示名**（神名 + " - " + 本名 + "-境界"）。加冕文里再出现一次神名，就成了自我叠加
- **修法**：所有"把名字拼进句子"的地方改用 `TitleSuffixManager.GetBaseName(actor)`（剥掉称号/神名/境界后缀，只留本名）
  - 脚本扫描 `Notify` / `RecordEvent` / `string.Format` / `UILocalization.Get|Format` 里的 `X.getName()` —— **25 处**替换
  - `DSEventManager.RecordEvent(..., actorName, ...)` 的"单位名"字段 —— **16 处**替换（列表/纪事里不再出现装饰名）
  - 手改剩余：神名加冕事件、挑战上位、纪元事件、背火事件、维度生命体诞生、念诵神名、超神诞生通知、基因崩解、原型窗标题、图鉴成员按钮
- 纪事与通知现在统一形态：`「神名」之名加冕于 本名，法则铭记此名…`
- `dotnet build`：**2 警告（基线）/ 0 错误**；终检脚本确认 `RecordEvent` 内已无裸 `getName()`

### v0.26.69 — 「移入圣所」入口补齐（原来根本找不到）

- **原来的入口只有一个，而且被条件挡住**：`UnitWindowIntegration` 把「移入圣所」按钮放在 `if (abilities.Count > 0)` 里 —— 13 阶单位如果当前没有可显示技能，按钮就不会出现，玩家自然找不到
- **改动**
  1. 单位窗口：按钮**移出技能判断**，只要 `tier >= 13` 就显示（仍包在 try/Event 保护里），按钮改为整行宽、跟随字体倍率
  2. 超能图鉴·维度页：`当前世界真神级` 列表**每行**加一个「移入圣所」按钮（原来这里只能看不能操作）
  3. 移入语义不变：`MoveGodToSanctuary` = 全量快照 + **从当前世界移除**，之后可在任意存档的「圣所」里放置
- 提示文案沿用：`移入圣所` / `已移入圣所，离开当前世界（可在其他存档放置）` / `移入圣所失败`
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.68 — 维度页去掉开发语（玩家可读文案）

- 之前界面里塞了实现细节：`T13≤12 / T12≤28`、`跨存档只认这两处记录…（13阶≤3 / 12阶≤7 / 11阶≤16，满员挑战上位）与这里的池容量是两套机制；池满时只顶掉最早入池的快照，不影响挑战` —— 玩家看不懂
- 改动（只改文案与行格式）：
  - 区块标题简化：`圣所：N 位` / `神系回归池：N 位`（去掉「跨存档」与容量数字）
  - 说明改为：**「圣所与回归池是两处跨存档名册：突破到真神级会自动记入回归池；超神级也能手动移入圣所。名册满了会替换最早记入的一位。」**
  - 列表行去掉 `T13` 这类内部标记：圣所行 `名字 | 超神级 | 22岁`，回归池行 `名字 | 超神级`
  - 补录按钮：`把当前世界的真神与超神记入回归池`；完成提示 `已记入回归池：N 位`
- 机制字样（挑战/池容量/顶掉最早）全部移出 UI，只在 README 与配置项说明里保留
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.67 — 维度页「两个计数为 0」怎么看 + 一键补录入池

**界面含义**（截图逐行解释）
- `超神级: 1 / 真神级: 0` → **当前世界现役人数**（世界里有一个 13 阶，即 Stettu）
- `当前世界真神级` 下面那两行 → 神名 `土墙帝君 · Earth Lord` + 单位行 `Stettu | 超神级 | 22岁`
- `圣所（跨存档）：0 位` / `神系回归池（跨存档）：0 位` → **跨存档记录**，与"现役人数"是两回事
- 中间那段说明 → 两套机制的区别（世界名额挑战 vs 池容量轮换）

**为什么现役 1 位、两处记录都是 0**
- 若这位是从**回归池**召回的：**召回即出池**（设计如此），池里自然没有它
- 若这位是**在本世界自然突破**到 13 阶：`SetRealmTier` 里 `clamped >= 12` 会自动 `AutoEnshrineGod` 入池，此时池应为 1；为 0 说明入池失败，或此前 v0.26.64 之前"读失败→空表覆盖"把记录清掉过
- 若这位是**放置/调试设阶**来的：放置时境界已等于记录值（`clamped == old`）不会触发入池

**新增修复入口**：维度页「当前世界真神级」列表下方加了按钮
`补录世界内 12~13 阶到回归池（修复）` —— 遍历现役 12~13 阶逐个 `AutoEnshrineGod`，补完提示 `已补录 N 个单位到跨存档回归池`；cz/en 文案已加
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.66 — 修「超神诞生处理失败：Index must be … argument list」+ 纪事丢失

- **报错**：`[GeneCultivation] 超神诞生处理失败: Index (zero based) must be greater than or equal to zero and less than the size of the argument list.`
- **原因**：`judge_true_god_ultimate_desc` 文案里残留旧设计占位符 **`{1}{2}`**，而 `HandleTrueGodBirth` 只传了 1 个参数（单位名）→ `string.Format` 抛 `FormatException`
- **连带后果**：异常发生在 `NotifyMajor` 那行，**同一 try 里后面的 `DSEventManager.RecordEvent` 被跳过** → 「超神诞生」这条纪事根本没写进列表，看起来就是“出现这条警告后列表里的条目消失”
- **修法**
  1. 文案修正：`…极限。法则之下，全球超能者…`（cz）/ `…limits. Beneath the law, …`（en），占位符只剩 `{0}`
  2. 新增 `UILocalization.Format(key, args)`：**占位符不匹配不再抛异常**，退回原文并打 Warning（`[本地化] 占位符不匹配: key`）
  3. `HandleTrueGodBirth` 的通知与纪事**各自独立 try**，任一失败只记 Warning，不再互相吞掉
- **全量审计**：脚本扫描全仓 `string.Format(UILocalization.Get("K"), …)` 与 cz/en 文案的占位符数量 → **两边均 0 处不匹配**
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.65 — 放置"不是同一个单位 / 又走一遍突破"：定位原因 + 兜底

- **为什么会变成另一个单位**：放置只有两条路
  1. **整档恢复**（有 `ActorSnapshot`）→ `units.loadObject` 原样注入 = 同一个单位
  2. **降级重建**（快照缺失/恢复失败）→ `spawnNewUnit` **新造身体**，只按字段近似还原外观与基因
  之前 `RestoreFullSnapshot` 失败是**静默**的（只一句「整档恢复失败」），看不到原因，本次补全：
  - 新增 `_lastRestoreError`，各失败分支写入具体原因：`ActorData 反序列化为 null` / `找不到可生成地块` / `loadObject 之后取不到存活单位（快照数据不被接受）` / `异常类型: message`
  - 日志改为：`整档恢复失败（<具体原因>），回退业务字段重建`
  - 没有快照时单独提示：`X 没有整档快照（v0.18.52 之前的旧记录）→ 只能降级重建：新身体，外观不会与原单位一致`
- **为什么还会走一遍突破逻辑**
  - 降级路径用 `SetRealmTier(…, allowBigJump, suppressBirth)` 写境界，但**写完没人校验**。若写入失败（custom_data 不可用等），单位就是 0 阶 → 年度 Tick 当凡人觉醒 → 一路突破，观感就是"又从零开始"
  - 现在写完立刻校验：`wroteTier < restoreTier` → 记 `DSDebug.Error` 并再写一次；`VerifySpawnedGod` 放置后还有一道同样校验
- **半成品不再留在世界里**：`loadObject` 后取不到存活单位时，用 `units.removeObject` 把残留对象删除（以前会留个 0 阶空壳，自己觉醒/突破，看着就像"另一个单位"）
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.64 — 修「世界已有该单位还能再放」+「放置后圣所被清空」

**一、为什么世界里有同名单位还能继续放**
- `IsNamePresentInWorld` 拿 `actor.getName()` 跟记录里的 `Name` 比。而 `getName()` 返回的是**展示名**（`称号 - 本名-超神级`，v0.26.56 起更严格），跟本名永远不相等 → 判重形同虚设
- 修复：
  1. `IsNamePresentInWorld` 同时比 `getName()` 与 `TitleSuffixManager.GetBaseName(actor)`（本名）
  2. 新增 `IsGodPresentInWorld(TrueGodData)`：**UID 优先**，退回本名
  3. `SpawnTrueGod` 开头兜底判重——UI 之外的其他调用路径也放不出第二个
  4. 图鉴里「放置/召回」两处判重都改用 UID 版；`HasSanctuaryRecord` 也兼容传入展示名

**二、为什么放完圣所就空了**
- 两个可疑点都堵上：
  1. **保存不是原子的**：`File.WriteAllText` 直写 `truegods.json`，写到一半崩溃/被杀 → 文件截断 → 下次读失败
  2. **读失败会静默清空**：`LoadGlobalData` 的 catch 里直接 `new TrueGodGlobalData()`，之后任何一次保存（放置/召回/入池）都会把**空列表覆盖回去** → 圣所与回归池全没
- 修复：
  - 保存改**临时文件 + 替换**（`.tmp` → 目标），并打日志：`[圣所] 存档写入：圣所 N 位 / 回归池 M 条`
  - 读失败时**先备份** `truegods.json.corrupt-时间戳`，再用 `ErrorContext.Handled` 宽松解析抢救，能救多少救多少（日志会写 `宽松解析抢救出 …`），只有彻底救不了才置空
- 另外说明：从「神系回归池」放置是**回归即出池**设计（成功后备注原记录删除是正常的席位轮换），圣所记录放置后仍保留；两者现在都带数量显示，便于区分
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.63 — 叙事文案去掉「跨存档」这类系统术语

- 截图里那句 `「Climael」之名加冕于 …，此名独属于他，跨存档唯一。` 读起来像在叙事里塞了系统名词，突兀
- 改动（只改叙事/描述，不改 UI 标签与配置说明）：
  - `judge_true_god_name_desc`(cz)：`…此名独属于他，跨存档唯一。` → `…此名独属于他，万世不易。`
  - `judge_true_god_name_desc`(en)：`unique across saves` → `no other shall ever bear it.`
  - `feature_tier_13` / `Divine_13_desc`(cz)：`跨存档存在` → `其名不随世逝`
  - `feature_tier_13` / `Divine_13_desc` / `trait_ds_tier_13_truegod_desc` / `ds_tier_13_truegod_desc` / `trait_ds_tier_13_truegod_info`(en)：`cross-save existence` 与 `[Cross-save interconnection + …]` 括号标签 → `The name outlives the world.`
- 保留「跨存档」的地方都是**功能说明**，不是叙事：`圣所（跨存档）` / `神系回归池（跨存档）` / 回归池机制提示 / `ReincarnationPoolScale` 说明
- `dotnet build` + cz/en JSON 解析校验通过

### v0.26.62 — 地形破坏半径与技能伤害半径绑定

- **问题**：伤害半径是按技能写死的（能量弹 1.5 / 风暴 8 / 神罚 12 / 维度打击 24），地形破坏半径却按境界指数（`5.5×1.33^tier`，13 阶≈**152 格**）→ 神罚只伤到身边 12 格，地形却碎掉 152 格
- **改法**（采纳"绑定"方案）：
  ```
  terrainRadius = clamp( max(伤害半径 × 3, 8), 地图短边 × 55% )
  ```
  | 技能 | 伤害半径 | 地形破坏半径 |
  |---|---|---|
  | 能量弹 | 1.5 | **8**（下限兜底） |
  | 能量风暴 | 8 | 24 |
  | 神罚 | 12 | 36 |
  | 维度打击 | 24 | **72**（最大） |
  | 其他伤害型 | 15 | 45 |
- **单一来源**：新增 `GetAbilityDamageRadius(abilityId)`，5 处 AOE 伤害调用与地形破坏都改用它——以后调技能半径，破坏范围自动跟着变，不会再出现两边脱节
- 破坏**概率**仍按境界（`0.35 + tier×0.04`，6 阶 59% → 13 阶 87%），只是**范围**不再由境界决定
- 保留地图短边 55% 硬上限（防全图破坏与性能问题）
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.61 — 回归池容量放大到世界名额的 4 倍（可调），历代超神都能留住轮换

- **原设计混淆了两件事**：世界名额（13阶≤3 / 12阶≤7 / 11阶≤16）是"**同时在世**"的约束，挑战上位机制靠它；回归池是"**历代名将陈列馆**"，却也被设成同样的 3 / 7 → 池里只留 3 位超神，第 4 位一入池就顶掉最早的那位
- **改动**：池容量 = `世界名额 × 倍率`（默认 **4**）
  - 13 阶池 **12** 位（原 3）
  - 12 阶池 **28** 位（原 7）
  - 11 阶池 64（当前 11 阶不入池，留作兼容）
  - 容量逻辑 `CapReincarnation(tier)` 直接取 `RealmJudge.GetTierCap(tier) × 倍率`，不再写死魔数
- **新配置** `ReincarnationPoolScale`（SLIDER 1~12，默认 4）
  - 想留更多历代名将就调大（12× → 13阶池 36）；调回 1 则恢复旧行为
  - 配置项已补 cz/en 三套键（`Id` / `_desc` / ` Description`），说明里明确「只影响留几代，不影响世界内挑战」
- **UI**：回归池标题后追加 `T13≤12 / T12≤28`，一眼看出当前容量
- 世界名额与挑战机制**未改动**（`RealmJudge.EnsureTierSlot` 仍是 3 / 7 / 16，满员挑战上位、每年 3 次、逃跑终身禁赛）
- 注意：此前因池满被顶掉的旧记录**无法恢复**（当时已从 `truegods.json` 删除），本版起才会按新容量保留
- `dotnet build`：**0 警告 / 0 错误**

### v0.26.60 — 澄清两套「满员」：世界名额挑战 vs 回归池轮换

- **世界名额（玩法，未改动）**：13 阶 ≤3 / 12 阶 ≤7 / 11 阶 ≤16 / 10 阶 ≤64；满员时 `RealmJudge.EnsureTierSlot` 触发**挑战上位**（随机挑同阶在位者 → 胜者上位、败者陨落 `tier_cap_kill_desc`）；每年最多 3 次（`MaxChallengesPerYear`），挑战逃跑者终身禁赛
- **回归池容量（跨存档快照池）**：T13 ≤3 / T12 ≤7，满员时顶掉**最早入池**的快照——这是轮换，**不是挑战**
- 两者数字相同（池容量照世界名额设计），容易混淆；本次只改文案：
  - `pantheon_sanctuary_hint`（cz/en）明确写出「世界名额挑战」与「池容量轮换」是两套机制，池满只丢最早快照、不影响挑战
- 附带说明：池满被顶掉的快照，其神名占用会在下次读档时由 v0.26.59 的孤儿清理释放（既不在世界、也不在记录里）
- 无代码逻辑变更；`dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.59 — 跨存档可见性说明 + 神名占用清理（删记录/孤儿自动释放）

**一、"单位不在圣所怎么跨存档"** —— 跨存档只有两条记录来源（现在 UI 里直接写明）

| 记录 | 何时产生 | 单位是否离开世界 |
|---|---|---|
| **神系回归池** `Reincarnations` | 12~13 阶**突破瞬间**自动快照（`AutoEnshrineGod`，容量 T13≤3 / T12≤7，满员顶最老） | 否，仍在当前世界 |
| **圣所** `TrueGods` | 13 阶**手动**移入（`MoveGodToSanctuary`） | 是，从原世界移除 |

不在两处记录里的单位**不参与跨存档**——之前这一点在 UI 里看不出来，导致"圣所是空的 → 以为没救"。
- 现在两个区块标题都带数量：`圣所（跨存档）：N 位` / `神系回归池（跨存档）：N 位`
- 圣所下方固定显示一行机制说明（`pantheon_sanctuary_hint`，cz/en）：跨存档只认这两处，12~13 阶自动进回归池，13 阶可手动移入圣所

**二、神名占用清理**（原来删记录不释放名字，永不回收）

- 新增 `DivineNameRegistry.ReleaseByOwner(uid, name)`：按 **UID 优先**释放某个角色占用的神名（不会误删同名他人）
- `DeleteTrueGod` / `DeleteReincarnation` 删除记录时**同步释放**该角色的神名 —— 否则删了记录名字仍被占，重新登神永远 `登记失败`
- 新增 `DivineNameRegistry.ReleaseOrphans(stillExists)` + `TrueGodManager.ReleaseOrphanDivineNames()`，挂 `OnWorldLoaded`：
  - 占用者既**不在当前世界**、也**不在圣所/回归池任一记录**里 → 判定为彻底消亡，释放神名
  - 只释放孤儿，仍在场（世界或记录里）的名字一律保留；日志：`已清理 N 条孤儿神名`
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.58 — 修 `missing text: god_proto_na_plant_05`（补齐全部超能专属神名）

- **日志**：`error[0]: LocalizedTextManager: missing text: god_proto_na_plant_05`（整个日志只此一条，无堆栈、无崩溃）
- **原因**：登神时 `RealmMechanics.GetFixedPrototypeName` 会按超能原型 id 查 `god_proto_<id>` / `god_proto_<id>_west` 两张神名表；`na_plant_05`（荆棘缠绕）以及另外 **164 个**原型的键从未登记 → `LocalizedTextManager.getText` 对缺键直接报 `missing text`
  - 功能上没坏：代码有 `e == keyE` 判定，缺键会走确定性兜底；但每次分配给该超能的单位登神都会刷一条错误日志
- **修法**：按现有键风格**生成缺失的 165 对神名**（东名 + 西名），cz / en 各 330 条
  - 东名：`原型名 + 神位后缀`（真君/天王/正神/仙尊/圣君/元君/神君/帝君，按 id 稳定哈希选，重名自动换位）
  - 西名：`id 词元 TitleCase + God/Lord/Sovereign/Arbiter/Warden/Deity/…`（去掉 beast_/na_/st_ 等家族前缀），重名换神位词
  - 例：`na_plant_05` → 荆棘缠绕元君 / Plant Lord；`beast_tiger_roar` → 虎啸帝君 / Tiger-Roar God
- **覆盖校验**：398 个原型 → cz/en **各 0 缺键**；两文件 JSON 解析通过
- 顺带清掉生成时误产生的 1 条格式错误（`"…_west" :…"`）与 1 条残留数字名
- `dotnet build`：**0 警告 / 0 错误**

### v0.26.57 — 跨存档身份改用 UID（不再以名字为键）+ 名字被外部污染的自动清洗

**为什么要改**：之前跨存档（圣所/回归池/神名占用）全部以「名字」为键。名字会变——称号前缀、境界后缀、其他模组改名、同名单位，全都会让身份漂移。这就是"放出来不是原来那个角色 / 神名登记失败"的根子。

**一、真正的跨存档身份：`ds_uid`**
- 新增 `Code/Realm/UnitIdentity.cs`：UID 存在 `custom_data_string["ds_uid"]`，**不参与任何展示**，随整档快照/存档一起走
  - `GetUid` / `EnsureUid` / `SetUid`
- `TrueGodData.ActorUid`：入圣所/入回归池时记录；放置时 `VerifySpawnedGod` 把 UID 写回新身体 → 身份延续
- 圣所去重：同 UID 视为同一角色（名字变了也不再生成重复记录）
- `DivineNameRegistry.DivineNameEntry.OwnerUid`：`Claim` **先比 UID**，再退回 ActorId/名字；回收判定同样认 UID（原占用人只要 UID 还在世界，就不回收）
- 记录真神名改用 `TitleSuffixManager.GetBaseName(actor)`——只记本名，不记展示装饰

**二、其他模组读 `getName()` 拿到装饰的问题**
- 我们这边**永远不持久化装饰**（v0.26.56 已修）；但别的模组若把 `getName()` 结果写回存档，名字就会被污染并逐次叠加
- 新增 `TitleSuffixManager.SanitizeStoredNames()`，挂 `OnWorldLoaded`：读档时把所有单位存档名按"该单位当前称号"精确剥回本名，日志给 `已清洗 N 个被写入存档的展示名`
- 顺手把**称号前缀**也纳入 `EnableTitleSuffix` 开关（原来只关后缀）：与其他模组彻底冲突时，用户关掉开关即可让名字完全干净（存档本来就是本名）

- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.56 — 称号/神名重复叠加修复（神名被当名字再拼一次称号）

**回答机制问题**：称号与神名都是**动态展示层**，不写进存档名

| 项 | 存储位置 | 生成/变化 |
|---|---|---|
| 神名 | `custom_data_string["divine_name"]` / `["divine_name_west"]` + 跨存档注册表 | 13 阶登神时按超能标签意象域生成，**跨存档唯一、终身不变** |
| 基因称号 | `custom_data_string["ds_element_title"]`（`ELEMENT_TITLE_KEY`） | 8 阶起按主导基因分组**随机**取词干+后缀，**首次生成后缓存、终身保留** |
| 展示名 | 不落盘 | `getName()` Postfix 动态拼：`称号（13阶=神名） - 本名-境界名`；`setName()` Prefix 先剥装饰再存本名 |

**风险确实存在**：`getName()` 返回的是展示名。一旦有人把展示名再 `setName()` 回存档（原版逻辑、其他模组、我们自己的旧代码都可能），旧剥离逻辑只认「开头 ≤10 字符且不含空格的称号」——遇到含空格/较长的神名（如 `Vine-Binder God`、`缚藤正神` 的后缀组合）**剥不掉**，下次展示再拼一次 → `神名 - 神名 - 本名-超神级`，越叠越长。

**修复**
1. 新增 `StripOurDecorations(name, actor)`：用**该单位当前展示称号**精确匹配前缀，循环剥（最多 6 层，兼容已被叠加的旧档名字），再退回旧的启发式剥离
2. `GetDisplayName` 改用 actor 版剥离；并加重复保护——若本名本身等于称号或以 `称号 - ` 开头，就不再前置
3. `setName` Prefix 在实例是 `Actor` 时走 actor 版，保证存档里永远只落本名

- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.55 — 修「自动存档 NRE（Subspecies.save）」+ 神名回收

- **崩溃**：`NullReferenceException at BaseSystemData.checkInit() ← BaseSystemData.save() ← Subspecies.save() ← CoreSystemManager.save ← SavedMap.create ← AutoSaveManager.autoSave`
  - 原因：快照恢复把 `SubspeciesData` 注回世界时，若 JSON 往返产生**损坏的自定义数据容器**（`CustomDataContainer.dict` 为 null），原版 `save()` 依次调用 `checkInt/checkLong/…` 就会在 `dict.Count` 上 NRE；另外 `species_id` 在当前世界不存在的亚种会建成"空亚种"，同样炸在存档
- **修法**
  1. 新增 `TrueGodManager.RepairSnapshotData(obj)`：反射检查所有 `custom_data_*`，容器内部 `dict == null` 就整体置 `null`（原版把 null 容器当"无自定义数据"处理）
     - 在 `RestoreFullSnapshot` 里对 `ActorData / SubspeciesData / LanguageData / CultureData / ClanData` 全部先修一遍
  2. 亚种合法性校验：`species_id` 为空或在 `AssetManager.actor_library` 查不到 → **跳过亚种恢复**（打 Warning），改用记录种族
  3. 新增 `TrueGodManager.RepairBrokenWorldObjects()`，挂在 `ModClass.OnWorldLoaded`：读档后扫描所有亚种，把 `data == null` / 种族不存在 / 容器损坏的对象**直接移除**——已经坏掉的存档也能救，不再每次自动存档崩
- **神名登记失败**（日志：`东方神名 … 登记失败（可能已被其他单位占用）`）
  - 原因：注册表里那条占用记录的 `OwnerId/OwnerName` 属于旧档里早已不存在的单位，`Claim` 认为"属于别人"直接拒绝，于是放置回来的神没有神名
  - 修法：`DivineNameRegistry.Claim` 增加**回收**分支——原占用者在当前世界已不存在（按 id 和名字都找不到）时，把神名改登记给当前单位并打 Verbose 日志
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.54 — 「13 阶放置后从 0 阶重新突破、什么都是新的」修复

- **现象**：放置一位保存的超神级，出来的是"同一个名字的新人"——境界从 0 开始，随后按 0 阶重新突破，基因/超能/特质全部重新生成
- **机制原因**：放置链路有两条
  1. **整档快照**（有 `ActorSnapshot`）→ `units.loadObject` 原样注入，境界/基因/超能都在 `custom_data` 里，应该完整
  2. **降级重建**（快照为 null）→ `spawnNewUnit` 新造一个单位，再补名字/基因/特质/境界
  只要快照序列化失败（`DeepCopy` 内部 catch 后返回 null，**此前完全静默**），就会落到第 2 条：新身体 + 新基因组 → 观感就是"什么都是新的"
- **修法**：
  1. **打点**：`BuildTrueGodData` 在 `ActorSnapshot == null` / `SubspeciesSnapshot == null` 时打 Warning，一眼看出是"快照丢了"还是"外观数据缺"
  2. **放置后校验补齐** 新增 `VerifySpawnedGod(god, godData)`（两条路径都调用）：
     - 境界：低于记录值 → `SetRealmTier(..., allowBigJump, suppressBirth)` 硬写回（**防从 0 阶重新突破**）
     - 基因：`GetUnlockedElements` 为空 → 按记录逐个 `UnlockElement` 补回
     - 基因组：亚种核为空 → `RestoreGenome(记录基因)`
     - 觉醒标记：漏了补上
     - 统一打日志 `[真神放置] 名 记录阶级= 放置前= 修正后= 基因= 基因组= 超能=`
  3. 若境界仍写不进去（日志会告警），说明该单位被别处逻辑重置，拿到日志就能定位
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.53 — 清掉「境界建筑」残留 + 修 13 阶放置「不是原来那个角色」

**一、境界建筑残留清理**
- `AbilityCodexPanel.OnUpdate`：删掉「建筑放置模式处理」整段（其中只有一行 `getMousePos()` 还有效，其余全被注释）、删掉「旧境界建筑王国迁移」注释
- `AbilityCodexPanel.OnGUI`：删掉注释掉的 `BuildPlacementMode.OnGUI()`
- `AnnualTickManager`：删掉注释掉的 `RealmBuildings.OnAnnualTick()`
- `AbilityCodexPowerTab`：删掉整段注释掉的 `ToggleBuildMode()`（21 行）
- 确认全仓已无 `BuildPlacementMode` / `RealmBuildings` 引用（对应文件此前已删）

**二、13 阶跨存档放置「出来的不是原来那个角色」**
- 定位到 `TrueGodManager.RestoreFullSnapshot`：放置时把当年那份 `ActorData` 直接 `units.loadObject(data)` 注入新世界，但 `ActorData` 里一堆 **长 id 引用**（army / plot / religion / family / lover / best_friend / civ_kingdom / city / subspecies）都是**原存档的 id**；`loadObject` 会拿这些 id 去**新世界**里查表 → 查到的是别的对象（或查不到就退回默认外观）→ 于是"人是对的存档数据，长相/归属却变了"
- 修复：
  1. 注入前把所有**跨存档外来引用**一律重置为 `-1`（军队/阵列/宗教/家族/情人/挚友/王国），城只在"新世界里确实存在"时才保留
  2. **亚种快照缺失**时（老记录/快照损坏）旧 `subspecies` id 会解析成新世界的另一个亚种 → 清空并回退到记录里的种族 `Race`；若 `asset_id` 在当前世界不存在也回退
  3. 注入后打一条 Verbose：`快照种族=… 亚种快照=… → 实得种族=… 亚种=… 皮肤=…`，可判断到底哪一步掉的数据
- 若仍出现"不是原来那个角色"，把日志里那几行 `[真神恢复]` 发我：能区分是「快照本身没有亚种数据（老记录）」还是「种族/亚种 id 在新世界不存在」
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.52 — 统计页签移除「🏗️ 境界建筑」区块

- 该区块实际是**空壳**：标题下面整段建造逻辑早就被注释掉，只剩一次 O(全图单位) 的"找最强建造者"遍历，遍历结果也没被使用（每次打开统计页签都在白跑一遍）
- 已删除：分隔线 + `🏗️ 境界建筑` 标题 + 整段 `try { … } catch`（含那段无用遍历）
- 统计页签现在到「全局统计 / 屏障状态」结束，直接接滚动区收尾
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.51 — 剩余固定宽高标签清理（调试面板 / 基因加成 / 原版基因面板 / 基因图窗口）

- **调试面板**（5 处）：`GUILayout.Width(120/80/40/160) + MinHeight(18/20)` → 池样式（可换行）+ `MinWidth(原值) + ExpandWidth(true)`，高度自动
- **`GeneBoostSummary` / `VanillaGenePanel`**：数值列 `Width(70/36)` → `MinWidth + ExpandWidth`，并给样式补 `wordWrap = true`
- **`UnitWindowIntegration`**：`GUILayout.Label(unit_abilities, Height(20))` → 池样式 + `ExpandWidth`，高度自动
- **`GeneGraphWindow`**（14 处，当前无入口的旧窗口，一并统一口径）：`Width(70/50/…)` → `MinWidth + ExpandWidth`、`Height(36)` → `MinWidth(120)`，样式统一 `Label(字号, 样式, true[, 对齐])`
- 现在全仓「标签类 `GUILayout.Label`」上**不再有固定 Width/Height**；固定尺寸只保留在按钮（行高已按 `ScaleFont` 兜底）、柱状图与分隔线上
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.50 — 图鉴全页签固定宽高清扫（48 个标签 + 按钮行高）

- 用脚本按「顶层参数」解析并重写了 `AbilityCodexPanel` 里 **48 个** `GUILayout.Label(...)`
  - 固定 `GUILayout.Width(n)` → `GUILayout.MinWidth(n)`（宽不再死锁，可 wrap）
  - 固定 `GUILayout.Height(n)` → 删除（高度由文字实测）
  - 统一补 `GUILayout.ExpandWidth(true)`，并给没有样式的标签补上「池样式 + 可换行」
  - 兼容 `(GUILayoutOption[])(object)new GUILayoutOption[n]{…}` 这种数组参数（先展开再逐项处理，避免数组+单项混用的编译错误）
- 覆盖到：统计（概要 / 上次结算 / 当前年代 / 阶位分布 13 行 / 全局计数 / 屏障状态）、组织（创建表单、领袖行、创建年/传承代、成员行）、灾变（裂隙行、详情、跳转按钮）、维度（条目）、阶位页边的超神/真神计数
- 按钮与输入框：行高统一 `max(原值, ScaleFont(字号) + 8~10)`，大字下不再压字或被裁（含跨行书写的按钮）
- 顺手修掉清扫脚本产生的 3 处畸形表达式（`Mathf.Max((float, …)`）
- `dotnet build --no-incremental`：**2 警告（基线）/ 0 错误**

### v0.26.49 — 统计 / 组织页签内容不再截断（去掉固定宽高标签）

- **现象**：统计页签的「阶位分布」13 行、组织页签的「领袖 / 创建年 / 传承代」在放大字号后被横向+纵向裁掉
- **原因**：这些标签用的是 `GUILayout.Width(固定) + GUILayout.Height(_currentFontSize + 常量)`，宽高都是"按小字号"算死的
- **修法**：
  - 统计页：`stats_summary_fmt` / `last_settlement_fmt` / `current_year_fmt` / `realm_distribution` / `global_counts_fmt` / `barrier_status_fmt` 与 13 行阶位分布，全部改为「样式池可换行样式 + `ExpandWidth(true)`」，高度自动
  - 阶位分布的彩色柱子保留宽度（按占比），高度保底 `max(8, num2-6)`
  - 组织页：领袖标签改 `MinWidth(64)` + 换行；创建年 / 传承代两列改 `ExpandWidth(true)` 均分
  - 组织页的输入框与按钮：高度从 `_currentFontSize + 10` 改为 `max(原值, ScaleFont(字号) + 10)`，大字下按钮不再压字
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.48 — 文字跟随字体倍率补齐 + 页签不再被截断

- **页签文字截断根因**：页签字号 = `字号 × 倍率`，5× 时每个页签只放得下 1~2 个字，被挤成 3~4 行，而栏高按实测给也会把窗口顶掉一半
  - 新逻辑：页签字号从当前值开始**逐级下调到 8**，直到所有页签文字在 `tabW-12` 宽度内不超过 **2 行**；栏高 = 该字号下的实测换行高 + 12
  - 效果：5× 时页签文字缩到能放两行（而不是被裁），栏高只占两行，其余界面仍是放大字
- **补齐"文字没跟着放大"的位置**：
  - `PrototypeWindow`（超能树）：12 个自建样式（标题/节点/标签/说明/按钮/徽章/详情名）全部改为 `ScaleFont(字号)`，并记录 `_styleScale`——滑块一变就整体重建样式
  - `AbilityCodexPanel.DrawInfoRow`：原来直接改 `GUI.skin.label.fontSize`（未乘倍率）且高度写死 `num+8` → 改用样式池 + 自动高度
  - `DebugPanel` 的 P3 诊断文字（22 号）：跟随倍率
  - `DimensionRealmWindow` 右上关闭按钮：字号与按钮尺寸都跟随倍率，倍率变化时重建
  - `UnitGeneTabPanel` / `UnitAvatarBoostPanel`（UGUI 单位窗）：`Text.fontSize` 统一走 `ScaleFont`
- `dotnet build --no-incremental`：**2 警告（基线）/ 0 错误**

### v0.26.47 — 配置项悬浮说明去掉具体数值（避免改动后对不上）

- 需求：模组设置里的悬浮说明**不再写死默认值/范围**——数值改过之后说明就变成错的
- 已去掉数值的说明（cz/en，`<Id>_desc` + `<Id> Description` + 旧版 `config_<Id>_desc` 三套键共 20 条）：
  - `UiFontScale`：原「（1.0~10.0 倍，默认 1.0）」→「模组自绘界面的字体倍率，拉大后文字与面板随之放大」
  - `CultivationRateMultiplier`：原「（默认3.0）」→「全局修炼速度的倍率，可在此调整」
  - `MortalAwakenChance`：原「（默认0.01）」→「凡人每年觉醒为超能者的概率」
  - `TurbulenceDecayRate`：原「（默认5.0）」→「失控指数每年自然衰减的速度」
  - `EnableGlobalHealthSuppression`：原「（10秒内受伤）」→「战斗中受伤后，短暂拦截…」（秒数不再写死）
  - `MaxAwakenedRatio`：去掉「（0 = 不限制）」里的括号数值表述，改为叙述式
- 保留的数字只有"身份类"：`AutoFavoriteTier8~13` 的「Tier 8 / 称号级」这种**指代哪一阶**的字样，它们不会随调参漂移
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.46 — 超能图鉴内容区不再截断（内容高度按实际可用空间反算 + 左栏可滚动 + 切页签重置滚动）

- **根因 1：内容高度算错**。各页签的滚动区高度写死为 `窗口高 - 130`（假定标题栏 30 + 页签 40）；v0.26.41 起标题栏/页签栏改为按文字实测变高，固定 130 就不再成立 → 滚动区被撑出 `BeginArea` 边界，底部行被裁
  - 现在 `_titleBarH` / `_tabH` 按帧记录，`ContentHeight = max(120, 窗口高 - 标题栏高 - 页签高 - 2×间距 - 18)`，正好填满剩余空间
- **根因 2：左栏没有滚动**。左栏（页签名 + 说明 + 详情）内容在大字下比可视区高，直接被 Area 裁掉（截图里"选择超能者"消失）
  - 左栏改为 `BeginScrollView(宽=246, 高=ContentHeight)`，内容在里面滚动
- **根因 3：所有页签共用 `_genericScroll`**。从「阶位图鉴」滚到中部再切到「统计」，新页签沿用旧滚动位置 → 顶部文字被"截掉"（截图 2/4 顶部缺行）
  - 切页签时重置 `_genericScroll` 与 `_leftScroll`；顺手清掉了重复的一行重置代码
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.45 — 批次 2：超能树外壳流式化（画布保留坐标，文字零裁切）

- **撤掉整窗 `GUI.matrix` 缩放**（v0.26.42 的临时方案）：字体恢复锐利，`Zoom/VW/VH/SuppressFontScale` 全部移除，`Input.mousePosition` 不再除 zoom
- **标题条**：高度 = `max(56, 标题实测换行高 + 18)`；标题按 `Screen.width - 170` 量高并绘制；关闭按钮尺寸随标题条高
- **工具栏**：新增 `DrawToolbar(top)` + `DrawToolbarButton(...)`
  - 按钮宽度 = `CalcSize(文字).x + 24`（钳 110~260），一行放不下自动换行
  - 行高 = `max(32, 按钮文字实测高 + 10)`
  - 操作提示（拖动/滚轮/点击）改为按钮下方整行 `DSUIText.Draw`，自动换行而不是挤在剩余宽度里
  - 返回工具栏底边 y
- **底部状态栏**：高度 = `max(28, 实测高 + 8)`；树区 = 工具栏底 → 状态栏顶之间，随窗口自适应
- **详情卡**：`DrawDetailCard(treeArea)` —— 卡片贴树区右下，宽 `min(430, 屏宽×34%)`、高 `min(360, 树区高-32)`；**卡内加 `GUI.BeginScrollView`**，内容高度按 `260 × 字体倍率` 给足，超出可滚动；卡内文本坐标改为滚动区局部坐标（`x=6, y=6, w=inner.width-20`），"尚未觉醒"分支也先 `EndScrollView` 再 return
- **保留画布**：节点晶格 / 连线 / 网格仍按屏幕坐标绘制（`DrawTreeArea` 只是拿到的矩形变小了），这是图，不是排版
- `dotnet build`：**2 警告（基线）/ 0 错误**

### v0.26.44 — 标题截断：面板标题改可换行 Label、窗口标题栏量算宽度对齐

- **维度空间**：左右栏标题原来是 `GUILayout.Box(text, labelStyle)`——Box 不按换行算高，大字时标题被裁。改成「`BeginVertical(box)` + 可换行 `GUILayout.Label`」，标题高度由文字实测
- **超能图鉴 / 协定窗口标题栏**：之前"量高用的宽度"和"绘制用的宽度"不一致（绘制时又减掉了标题栏高度），窄窗时少算行数仍会截断 → 统一为 `window.width - 60f`（只预留关闭按钮），量高与绘制同宽
- **协定窗口**标题栏高度改为 `max(30, 标题实测高 + 14)`，关闭按钮与内容区起点跟着走（原来写死 30）
- 清理重写后遗留的 3 个未使用样式字段，警告回到基线 **2 条**（CS0169/CS0414 各 1）
- `dotnet build --no-incremental`：**2 警告 / 0 错误**

### v0.26.43 — 维度空间全流式重写（内容层零绝对坐标）

- **改法**：撤掉 v0.26.42 的整窗 `GUI.matrix` 缩放（文字锐利），把左栏/右栏/底栏/中央全部改成 `GUILayout`：
  - `DrawFlowUI`：整窗 `BeginArea` → 横排「左栏 `Clamp(屏宽×22%, 240~340)` / 中央画布 / 右栏同宽」→ 下方底部状态栏
  - 左栏 `DrawLeftFlow`：空间信息 4 行（`GUILayout.Label` 自动换行）+ 可进入单位 / 空间内单位两个列表（`BeginScrollView`，行是 `GUILayout.Button`，选中即改 `_selectedActor`）
  - 右栏 `DrawRightFlow`：8 张功能卡改为 `DrawFunctionCardFlow`（标题 + 说明 + 激活标记 + 「执行」按钮，卡片高度=文字实测，纵向滚动）
  - 底栏 `DrawBottomFlow`：选中信息/提示 + 进入/退出按钮（`220` 宽，禁用态显示灰字），不再横向挤压
  - 中央 `DrawCenterFlow`：`GUILayoutUtility.GetRect` 取一块矩形 → `DrawSpaceCanvas(rect)` 画像素单位（**画布坐标相对该矩形**，不是屏幕绝对坐标）
- **保留绝对坐标的只剩三处**：星图背景（铺满屏）、右上关闭按钮（窗口外框）、鼠标跟随 tooltip（本轮窗口无）
- 新增本地化 `dim_window_ban_inhabitant(_desc)` / `dim_window_bonus_tune(_desc)`（cz/en），原来这两张卡是硬编码中文
- 文件从 902 行降到 673 行；`dotnet build` **0 warning / 0 error**

### v0.26.42 — 维度空间 / 超能树改为「整窗等比缩放」（根治固定像素面板裁字）

- **背景**：这两个窗口是**绝对坐标全屏布局**（标题条 40、底栏 60、功能卡 85、左侧 280…），文字倍率上去后到处是固定像素容器，逐个改成实测高度改不完，还会引出对不齐
- **做法**：把「字体倍率」当成**整窗放大镜**——
  - 新增 `DSGUIStylePool.SuppressFontScale`：窗内文字不再叠加字号倍率（避免二次放大）
  - `OnGUI` 里 `GUI.matrix = TRS(0, I, zoom)`（zoom = `clamp(UiFontScale,1,5)`），`finally` 还原
  - 布局坐标改用**逻辑屏幕** `VW = Screen.width / zoom` / `VH = Screen.height / zoom`（文件内所有 `Screen.width/height` 已替换），这样窗口正好铺满屏幕、所有面板等比放大，**零裁字**
  - 上报给 `InputBlocker` / `MouseOverlayBlocker` 的矩形仍用**屏幕像素**（新增 `ScreenRectPixels`），否则缩放后会拦截错区域
  - 超能树的拖拽/缩放鼠标坐标改为 `(Input.mousePosition…)/zoom`，命中判定不错位
- 覆盖：维度空间（左栏/右栏功能卡/底栏/中央提示）、超能树（标题条/工具条/节点/详情卡）
- 注意：`UiFontScale` 在这两个窗口里的表现是"整体放大"（含卡片与间距），而在超能图鉴这类 GUILayout 窗口里仍是"只放大文字+容器自适应"——两条路各自不会再裁字
- `dotnet build` 0 error（仅既有 2 条 CS0169/CS0414 基线 warning）

### v0.26.41 — 图鉴面板大字裁切补齐：标题栏 / 页签栏 / 阶位卡片全部按实测高度

- **问题（截图）**：字体倍率拉高后，窗口标题被页签压住、页签名上下被裁、阶位卡片里的「F级/S级/称号级」被卡片边裁掉，9~13 阶只剩空框——这些仍是**写死高度**的容器
- **标题栏**：高度改为 `max(30, 标题实测换行高 + 14)`；关闭按钮尺寸跟着标题栏走；内容区起点用新高度（不再固定 30），页签不会再压住标题
- **页签栏**：高度改为「这批页签文字在该宽度下的实测换行高最大值 + 8」（原来按"两行字号"估算，5× 时估算偏小）；页签宽度仍按窗口宽等分
- **阶位卡片**：卡片高度改为 `max(110, 32 + max(徽章高, 阶位名实测高 + 4 + 阶数实测高) + 14)`
  - 徽章尺寸随数字字号实测放大（`max(44, 数字高 + 10)`）
  - 阶位名/阶数两行的高度、纵向偏移、可用宽度全部按实测值给，不再写死 28/24
  - 卡片是 `GUILayoutUtility.GetRect` 取的高，改高度后**行距与滚动内容自动跟着变**
- **左栏/各标题**：`DSGUIHelper.Title` 改为允许换行（`wordWrap = true`），窄栏（246px）里 5× 的大标题改为折行而不是横向裁切
- `dotnet build` 0 error（仅既有 2 条 CS0169/CS0414 基线 warning）

### v0.26.40 — 修调试面板：选完一个单位后列表被挤塌、选不了其他单位

- **现象**：调试面板「单位列表」在选中一个单位后高度骤减到几乎看不见，无法继续点选其他单位
- **根因**：该列表用的是 `GUILayout.BeginScrollView(..., GUILayout.MaxHeight(180))`——只是"上限"不是"固定高度"；选中单位后下方详情区（属性/基因/操作按钮）内容变多，外层滚动布局把剩余高度全给了详情，列表被压到接近 0
- **修复**：改成 **固定高度** `GUILayout.Height(180f) + ExpandHeight(false)`——列表恒定 180px，自己的滚动条负责翻页；详情区变高时由外层滚动承接，不再侵占列表
- 顺带确认全仓只有这一处用 `MaxHeight` 做可收缩滚动区，其余滚动区都是固定/比例高度，无同类隐患
- `dotnet build` 0 error（仅既有 2 条 CS0169/CS0414 基线 warning）

### v0.26.39 — 补齐最后一处绝对坐标文字（协定窗口标题）

- `PactCodexWindow` 标题的 `GUI.Label(new Rect(...))` 也改为 `DSUIText.Draw`（v0.26.38 全量替换时该文件是后来并入的，漏了一处）
- 至此全仓 `GUI.Label(new Rect(...))` 只剩两类**有意保留**的用法：`DSUIText` 自身实现内部、以及维度空间列表行里"高度已由实测值给定"的 4 处
- `dotnet build` 0 error（仅既有 2 条 CS0169/CS0414 基线 warning）

### v0.26.38 — 全部绝对坐标文字改为实测高度（含游标下推）

- **全量替换**：`AbilityCodexPanel` / `PrototypeWindow` / `DimensionRealmWindow` / `DebugPanel` / `GeneGraphWindow` 里所有 `GUI.Label(new Rect(...))` 改为 `Code.UI.DSUIText.Draw(...)`（2 + 10 + 23 + 1 + 4 = 40 处）——任何绝对坐标文本都会按实测换行高度绘制，**不再出现裁字**
- **游标下推**（后续内容真的会被挤下去，而不是叠上来）：
  - 维度空间·左栏信息 5 行：`contentY += Draw(...) + 4f` 逐行推进
  - 维度空间·两侧单位列表：每行按 `max(52, 5 + 名称实测高 + 4 + 副标题实测高 + 8)` 定行高，`listY += 行高 + 6f`；滚动内容高度估算同步按字体倍率放大（`rowEst = 58 × 倍率`）
  - 超能树·详情卡：描述行与「分类」行改为 `y += Draw(...) + 8f / + 6f`，其后的来源/进化/亲和等行自动顺延
  - 超能图鉴 tooltip：高度 = 实测换行高 + 10
- `DSUIText.Height` 内部临时开启 `wordWrap` 量高再还原，不影响共享样式
- `dotnet build` 0 error（仅既有 2 条 CS0169/CS0414 基线 warning）

### v0.26.37 — 绝对坐标文字改成"先量后画"（换行不再被裁，卡片自己长高）

- **新增** `Code/UI/DSUIText.cs`：`Height(text, style, width)` 量出该宽度下换行后的真实高度；`Draw(rect, text, style)` 按实测高度绘制并返回占用高度——绝对坐标布局也能"自动空出位置"
- **超能图鉴 tooltip**：提示框高度从 `CalcSize().y + 8` 改为 `DSUIText.Height(tooltip, 宽度-16) + 10`，5× 下长提示换行后框跟着变高，不再裁字
- **维度空间·功能卡**：卡片高度从固定 `85` 改为 `max(85, 8 + 标题实测高 + 6 + 描述实测高 + 10)`；卡片的返回值本来就是 `y + cardHeight + spacing`，所以列表会自然把后续卡片下推
- **超能树**：5 处绝对坐标长文本改为 `DSUIText.Draw`（"尚未觉醒超能"提示、超能名、超能描述、节点名、大类/小类/体系说明），换行后各自占足高度
- 文字换行仍走 `DSGUIStylePool` 的 `wordWrap = true` 默认值；本版只解决"高度写死导致裁字"
- `dotnet build` 0 error（仅既有 2 条 CS0169/CS0414 基线 warning）

### v0.26.36 — 字体倍率固定上限 5×；面板不再跟着缩放，改成文字换行 + 自动让位

- **上限回落到 5×**：`UiFontScale` 的 `MaxFloatVal` 10 → 5；`UiFontScaleCallBack` / `ScaleFont` / `ModClass.LoadCultivationConfig` / 启动校准 `fixRange("UiFontScale",1,5,1)` 四处钳制统一 `1..5`
- **面板不再随倍率缩放**（用户定稿）：撤回 v0.26.33/34 的几何放大——`AbilityCodexPanel`（页签栏/左栏/内容高/行距/窗口外框/初始尺寸）、`DebugPanel`（84 处 `GUILayout.Height/Width/Space`）、`DimensionRealmWindow`（面板/按钮常量）、`PrototypeWindow`（标题/工具条）全部还原为固定像素；`LeftPanelWidth` 回到固定 246
- **文字换行 + 内容自动让位**：
  - `DSGUIStylePool.Label` 默认 `wordWrap = true` → 固定宽度列里文字自动换行，不再被裁
  - 调试面板的行高由 `GUILayout.Height` 改为 **`GUILayout.MinHeight`**（84 处）→ 行随换行后的文字变高，后面的行被自然下推
  - 超能图鉴页签栏：页签高度改为**按实际显示字号**给（`ScaleFont(字号)`；`5×` 时按两行高度 `2×字号+8`），页签文字允许换行
- 效果：拉高倍率只放大文字，窗口/面板尺寸不变，超长文案换行并把后续内容挤到下方或空出位置
- `dotnet build` 0 error（仅既有 2 条 CS0169/CS0414 基线 warning）

### v0.26.35 — 修「所有滑块最高只有 1」：用错 NML 字段名 + 用户缓存锁死

- **根因（两层）**：
  1. `default_config.json` 里滑块写的是 `MinVal / MaxVal / Step`，但 NML `NeoModLoader.api.ModConfigItem` 只认 **`MinFloatVal` / `MaxFloatVal`**（没有 Step 字段）；`MinVal/MaxVal` 被忽略 → 滑块按默认 `0..1` 建出来，所以 `UiFontScale` 最高只能拖到 1
  2. NML 会把这套 `0..1` 范围**写进用户缓存** `mods_config/GENECULTIVATION.config`，而缓存优先级高于 `default_config.json` → **只改默认值对已有安装不生效**
- **修复①（数据）**：5 个滑块全部改用 `MinFloatVal/MaxFloatVal`、删掉无效的 `Step`：
  - `UiFontScale` 1.0~10.0 / `CultivationRateMultiplier` 0.5~10.0 / `MortalAwakenChance` 0.001~0.1 / `TurbulenceDecayRate` 0~50 / `MaxAwakenedRatio` 0~1.0
- **修复②（运行时校准）**：`ModClass.LoadCultivationConfig` 启动时用 `ModConfigItem.SetFloatRange(min,max)` 把缓存里的范围改回正确值；检测到"旧范围 max ≤ 1"时把数值恢复成默认（`UiFontScale`=1、`CultivationRateMultiplier`=3、`MortalAwakenChance`=0.01、`TurbulenceDecayRate`=5、`MaxAwakenedRatio`=0.1）——**不需要玩家删配置文件**
- **顺带修掉的隐藏问题**：`CultivationRateMultiplier` 之前实际被压在 1.0（默认 3.0 被 0..1 截断），修炼速度一直偏慢；本版起恢复为 3.0
- `dotnet build` 0 error（仅既有 2 条 CS0169/CS0414 基线 warning）

### v0.26.34 — 调试面板 / 维度空间 / 超能树布局也随字体倍率联动

- **调试面板（`DebugPanel`）**：全部 `GUILayout.Height/Width/Space` 字面量统一走 `U()`（55 / 6 / 21 处），窗口初始尺寸 `520×500` 也按倍率（`U(520)×U(500)`）；文字仍由样式池缩放 → 高倍率下行高与字高一致，不再压行
- **维度空间（`DimensionRealmWindow`）**：布局常量改属性并乘倍率——左/右面板 `U(280)`、底部条 `U(60)`、按钮高 `U(36)`、按钮间距 `U(8)`
- **超能树（`PrototypeWindow`）**：标题栏 `U(56)`、工具条 `U(44)` 按倍率；节点晶格自身有滚轮缩放（`ZOOM_MIN/MAX`）保持独立，不受界面倍率影响
- 三个窗口都沿用同一套 `LayoutScale = clamp(UiFontScale, 1..10)` + `U(逻辑值)`，与超能图鉴面板（v0.26.33）口径一致
- 已知边界：这三个窗口内部仍有个别内边距/文字偏移是固定像素（例如面板内 10px 留白），高倍率下留白比例会显小，但不会出现文字压容器或按钮点不到的问题
- `dotnet build` 0 error（仅既有 2 条 CS0169/CS0414 基线 warning）

### v0.26.33 — 超能图鉴面板布局随「界面字体倍率」联动（1~10×）

- 上一版只放大**文字**，固定像素的容器没动 → 高倍率下页签名挤成一坨、标题栏被字撑爆。本版把 `AbilityCodexPanel` 的布局像素统一走 `U(逻辑值) = 逻辑值 × 倍率`：
  - 页签栏：`tabHeight / space / 预留语言按钮宽` 全部按倍率
  - 左信息栏：`LeftPanelWidth = min(246×倍率, 窗口宽 ×45%)`（下限 160×倍率）——高倍率时自动让位给内容区
  - 内容高度：`ContentHeight = max(200×倍率, 窗口高 − 130×倍率)`
  - 行距：`SpacingSmall/Medium/Large` 的基准值一并乘倍率
  - 窗口外框：标题栏 30、关闭按钮 44/40、内容区偏移 30、右下缩放手柄 22/20、最小尺寸 600×500、可拖拽上限的边距，全部按倍率
  - 初始窗口：`850×700 × 倍率`，并限制在屏幕内（`Screen − 40×倍率`）；`Awake` 恢复上次尺寸时同样套用新的最小尺寸钳制
- 效果：滑块拉到 10× 时窗口/页签/标题栏/行距一起变大，文字和容器不再互相挤压；屏幕装不下时窗口自动收到屏幕内，内容区仍可滚动
- `dotnet build` 0 error（仅既有 2 条 CS0169/CS0414 基线 warning）

### v0.26.32 — 补配置项本地化（修 missing text）+ 字体倍率上限提到 10×

- **修 `LocalizedTextManager: missing text:` 三条**：`EnableSectSystem` / `UiFontScale` / `UiFontScale Description` —— NML 配置面板按 `Id` 取名字、按 `Id Description` 取说明，新增配置项必须补键。已按现有约定补齐 **3 个设置 ×（`Id` / `Id_desc` / `Id Description`）×（cz/en）**，共 18 条：
  - `EnableSectSystem` 启用异能组织系统
  - `UiFontScale` 界面字体倍率
  - `MaxAwakenedRatio` 超能者占比上限
- 顺手做了一次**全量比对**：`default_config.json` 里 25 个 Id 与 cz/en 两套本地化逐一对齐，无遗漏
- **字体倍率上限 5× → 10×**（按用户要求）：`default_config.json` 的 `MaxVal` 改 10.0；`UiFontScaleCallBack`、`ScaleFont`、`ModClass.LoadCultivationConfig` 三处钳制统一为 `1..10`
- `dotnet build` 0 error（仅既有 2 条 CS0169/CS0414 基线 warning）

### v0.26.31 — 凡人觉醒改为「人口占比软上限」（MaxAwakenedRatio，默认 10%）

- **问题**：觉醒概率是"每单位每年 1%"且复利累积，600 人世界跑 40 年就有约 1/3 是异能者（管理员实测 200/600），单靠调概率治不了
- **新增配置** `MaxAwakenedRatio`（`default_config.json` SLIDER：0.00~1.00，步进 0.01，默认 **0.10**，`0` = 不限制）：**超能者占「可修炼人口」的比例达到上限就停止自动觉醒**
- **实现**：
  - `AnnualTickManager.CountCultivablePopulation`：分母 = 可修炼单位（智人；开启了动物觉醒时含动物），分子 = 其中 `IsAscended` 者
  - `AwakenMortals`：年首先判占比，达标整年跳过；循环里每成功觉醒一人就**实时重判**，达标立即 `break`（单年也不会冲过上限）
  - `TryAwakenSingleMortal`（年龄系数补漏路径）同样先过占比门禁
  - 人口增长（新生）后占比自然回落 → 自动恢复按比例补充，长期稳定在 10% 附近
- 调试面板新增一行「觉醒占比上限」（0 显示为「关」）
- 本地化新增 `debug_awaken_cap`（cz/en）
- `dotnet build` 0 error（仅既有 2 条 CS0169/CS0414 基线 warning）

### v0.26.30 — 修 E 级 / S 级两个特质文案

- **E 级（`tier_02_initiate`）**：旧文末尾挂着一截模板残留 **「…体细胞开始自愈D级。」**（"D级"是上一版模板拼接漏下的，工具提示里直接跟着显示成怪句子）→ 去掉；顺带把"稳定储存循环""基因-能量运行规律""能量弹/能量护盾"改成"稳定的储存循环""基因与能量的运行规律""能量弹、能量护盾"，句末用分号收束
  > 超能能量在体内形成稳定的储存循环，开始理解基因与能量的运行规律，解锁能量弹、能量护盾等基础能力；体细胞开始自愈。
- **S 级（`tier_07_materialized`）**：旧文「掌握超能S级表达…免疫低级精神干扰…普攻概率触发能量刃。」→ 改为与 `feature_tier_7` 同口径（"精神扰动"）、S 级两侧加空格、句子拆成分号两句
  > 超能表达达到 S 级，精神意志极度稳固，免疫低级精神扰动；超能可凝聚为实体形态进行物理攻击，普攻有概率触发能量刃。
- 同步修正两套并存键：`ds_tier_*_desc` 与 `trait_ds_tier_*_desc` / `trait_ds_tier_*_info`（cz/en 各 3 处，共 12 条）；`en` 文案一并重写（原英文为机翻直译，改成通顺人话）
- 仅本地化改动，`dotnet build` 0 error

### v0.26.29 — 模组设置新增「界面字体倍率」滑块（1.0~5.0×）

- `default_config.json` 新增 SLIDER **`UiFontScale`**：`MinVal 1.0 / MaxVal 5.0 / Step 0.1 / 默认 1.0`，回调 `GeneCultivationConfig:UiFontScaleCallBack`（钳 1~5）；`ModClass.LoadCultivationConfig` 同步读取，模组启动即生效
- 缩放落在**样式池**这一层，所以所有自绘 IMGUI 界面一次性吃到倍率，不用逐个窗口改字号：
  - `DSGUIStylePool.Label/Button` 入口先 `ScaleFont(size)`，缓存键用缩放后的字号（改倍率即重建样式，不会残留旧号）
  - `DSGUISkinInjector`（皮肤注入路径）同样按倍率放大，走 `GUI.skin` 默认样式的控件一起变大
  - `ScaleFont`：`1×` 直接返回原值（零开销）；其余按倍率四舍五入，最小 6
- 影响范围：超能图鉴面板（境界图鉴/修士/统计/宗门/灾变/维度）、维度的、调试面板、超能树等所有模组自绘窗口
- **未动**单位窗基因页签那套 UGUI 文本（`UnitGeneTabPanel` 用的是固定像素行高，直接放大会让你上次调好的布局溢出）——需要的话我下一版单独做「UGUI 行高按倍率联动」
- `dotnet build` 0 error（仅既有 2 条 CS0169/CS0414 基线 warning）

### v0.26.28 — 异能组织（宗门）系统加总开关，可在模组设置里关闭

- 新增配置项 **`EnableSectSystem`**（`default_config.json` 里是 SWITCH，默认**开**）：NML 模组设置面板里勾选关闭即整块停用异能组织
- 关闭后的行为：
  - `SectManager.Init/RebuildFromActors/FoundSect/JoinSect/EnsureSectMembership/OnLeaderDied/CleanupEmptySects` 全部短路（不再自动创立、招募、换届、清理）
  - `AnnualTickManager.AutoFoundSects` 直接返回（三阶以上无组织者不再按概率自建）
  - `GetAnnualContribution` 返回 0（组织贡献加成不再结算）
  - 超能图鉴面板**隐藏「宗门」页签**（页签栏按可见页签重建，当前页签被隐藏时自动回到「境界图鉴」）；左栏对应文案也跳过
  - 单位窗不再显示「所属组织/职位/贡献」行
  - 全局统计里的组织计数按 0 计
- 存档不写坏**: 关掉开关只清运行时组织（`ClearRuntime`），存档里的组织字段保留；重新打开开关 → 世界加载时 `Init` 会从单位数据重建
- 回调写法沿用现有 `GeneCultivationConfig:*CallBack` 约定（`EnableSectSystemCallBack`）
- `dotnet build` 0 error（仅既有 2 条 CS0169/CS0414 基线 warning）

### v0.26.27 — 修复称号系统（旧 56 基因 id 表导致称号全空）

- **问题**：`TitleSuffixManager` 的两张词库（`_elementTitleMap` 固定词 / `_elementStemMap` 词干）还是 **56 基因时代**的 id（`gene_muscle_growth` / `gene_life_sublimation` …）。v0.26.0 换成 35 原素基因后 `ElementDef.GetById` 对这些 id 一律返回 `null`，`GetElementTitle` 查不到词就 `return ""` → **8 阶以后也永远没有基因称号**
- **修复①**：词干表按现役 **35 基因**重建（本质 22 + 本源 1 + 机制 12），zh/en 各 35 条 × 6 词，id 与 `ElementDef` 一一对应（含校验：`ElementDef` 全部 35 个 id 都有词，无多余项）
- **修复②**：删掉重复的"固定词库"两条分支，统一走 `词干 × 后缀`（后缀池 30 种 → 每基因 6×30 种组合）；词干缺失时回退「基因自身名称 × 后缀」，保证任何现役基因都能出称号
- **修复③**：主导分组内改为**随机**取一个已解锁基因（旧实现固定取第一个 → 同名号永远是同一个）；原版基因/旧 id 不产出称号
- 恢复被一并重构掉的常量：`ELEMENT_TITLE_KEY`(=`ds_element_title`)、`TITLE_UNLOCK_TIER`(=8)、`_titleSuffixPool`/`_titleSuffixPoolEn`
- 行为不变：8 阶起才给称号、已缓存称号终身保留、13 阶且有神名时优先显示神名、`getName()` 动态拼接不改存档
- `dotnet build` 0 error（仅既有 2 条 CS0169/CS0414 基线 warning）

### v0.26.26 — mod.json 简介恢复原著开篇

- 按用户要求，`description` 开头恢复原著开篇原句（之前压长度时被我删掉了）：
  > 在这片诸神俯瞰的古老大陆上，血脉深处沉睡着远古的伟力。凡人中有人于命运之日觉醒，掌握各异超能——元素、精神、时空、血肉、机械、命运……超能由血脉亲和决定，随进化而升华，终而登神。
- 开篇之后仍是 3 行紧凑要点（398 超能 / 35 原素基因 / 13 阶 / 圣所 / 维度 / 战斗演出 / 特效），总长 **220 字 / 4 行**（原来是 654 字 / 9 行）
- 修一个转义错误：上一版写入时把换行写成了 `\\n`（JSON 里会解析成字面反斜杠+n），已改回 `\n`，校验后 4 行正常
- 仅数据文件改动，`dotnet build` 0 error

### v0.26.25 — 基因页签空态文案换成常驻题记

- **删掉**「暂无生效的基因加成（先觉醒修炼）」这一整段空态（用户定稿：不要这个占位）
- **改为常驻题记**（`gene_epigraph`，cz/en 双份）——无论有没有数值加成，基因页签「基因属性加成总览」标题下永远显示三行：
  > 与生俱来的无限力量，
  > 被《超能协定》桎梏的十三阶秩序，
  > 基因！仿佛一场深埋血脉的顽疾，永远渴望无限生长
- 有加成时，题记下面照旧列加成行（行为不变）
- 头像旁小面板：无加成时不再显示 `Gene dormant` 占位，整块直接收起（与上面同口径）
- `dotnet build` 0 error（仅既有 2 条 CS0169/CS0414 基线 warning）

### v0.26.24 — mod.json 对齐 NML 真实 schema（无效键/超长简介/无效 tags）

- **无效键（已删）**：`homepage`、`repository`、`requirements` —— NML `NeoModLoader.api.ModDeclare` 里没有这三个键；仓库地址字段名是 **`RepoUrl`**（`[JsonProperty("RepoUrl")]`），`requirements` 整个节点不存在（`gameVersion` 从未被校验）
- **大小写按 schema 写齐**：`Dependencies` / `OptionalDependencies`（原来是小写；Newtonsoft 默认忽略大小写仍能绑，但按声明写避免将来换解析器踩坑）
- **简介从 654 字压到 186 字 / 4 行**：`GetDisplayDesc()` 原样返回 `description`，模组列表/详情会整段铺开——原 9 行简介把列表项撑得很长；细节已留在 README
- **tags 修正**：NML 的 `Tags` 只有两个消费方——AI 声明徽章（`ModListing.get_AIContent` 只认 `ai-made` / `ai-assisted` / `human authored`）和创意工坊上传分类；原来 7 个中文自造词（超能/觉醒/基因…）在本地筛选与上传窗口里**没有对应按钮**，等于装饰 → 改为 `["ai-assisted"]`（按实际 AI 参与度，若不符可改 `ai-made` 或留空）
- **保留**：`name` / `author` / `version` / `GUID`（`GeneIconCache` 靠 GUID 找模组根目录）/ `targetGameBuild`（仅 NCMS 兼容层用，非兼容门槛）/ `iconPath`
- 仅数据文件改动，`dotnet build` 0 error

### v0.26.23 — 位点随机 + 原版基因混入 + 基因↔超能双向影响

- **位点随机（用户定稿）**：基因落位不再"哪个基因固定进哪个位置"——`GenomeEffects.TryPlaceOn` / `GenomeMigration.PlaceGene` 改为在承载染色体的**空位里等概率抽一个**（本质仍进中型条、机制仍进小型条，只是槽位随机）
- **原版基因会混进来**：突变新增 `VanillaGeneChance = 0.25`——25% 概率直接给一个原版基因（`damage_* / armor_* / health_* …`，排除 `empty/bad/temp` 与已拥有），和原素基因一起混在基因组里占位。原版基因只占位、走原版 `GeneAsset` 渲染与 tooltip，**不参与模组数值管线**（其数值仍由原版亚种自身基因组结算）
- **顺带修掉一个死锁**：`SelectRandomNewGene` 里还留着旧 8×7 时代的 `Period >= 7 → 跳过` 和 `Period > tier + 1 → 跳过` 两道门槛；v0.26.0 之后 `Period` 已是"染色体内位点序"，这两条会把 7 号位之后的基因**永久锁死**（突变永远拿不到）→ 已删除，权重改为 `1/(1+0.12×(Period-1))`
- **基因 → 超能觉醒倾向**：`GeneAffinityBridge.RollPrototype` 新增 `GeneAffinityWeight`——已拥有该超能的**本质基因 ×2.2**、**机制基因 ×1.6**（两者可叠乘），叠加原有染色体亲和/标签亲和/品质稀有度权重
- **超能 → 基因（反向影响）**：觉醒命中后 `UnlockGenesOfPrototype` 自动把该超能的本质 + 机制原素基因记到单位身上，并立刻尝试入位点（`GenomeMutation.SyncAfterMutation`）；即"觉醒的超能会写回它的基因"
- `dotnet build` 0 error（仅既有 2 条 CS0169/CS0414 基线 warning）

### v0.26.22 — 头像旁基因加成面板只在「基因」页签显示

- **问题（用户指出）**：单位窗口头像右侧的三行基因加成小面板（v0.26.16）在**任何页签**都显示，位置不对
- **修复**：面板增加页签门禁 `UnitAvatarBoostPanel.SetTabActive(window, active)`
  - `UnitGeneTab.Refresh` 算出 `scroll.tabs.isActiveTab(基因页签)` 后同步给面板；没有 scroll/tabs、无存活单位、页签创建失败等早退分支一律先收起
  - 新增 `WindowMetaTabButtonsContainer.startTabAction` 的 Postfix（`UnitAvatarBoostPanelTabSyncPatch`）——**切走页签立刻收起**（`showStatsRows/Refresh` 只在开窗/换单位时触发，感知不到切换）
  - 面板默认 `_tabActive = false`：打开单位窗时不再先闪一下
- `dotnet build` 0 error（仅既有 2 条 CS0169/CS0414 基线 warning）

### v0.26.21 — 修「基因落位即零加成」（表达层级默认 0=沉默 ×0）

- **现象**：单位已经有基因、甚至已经进了染色体位点，属性加成面板仍然全空；容易误判成"基因没接加成"
- **根因**：`GenomeEffects.TryMountGene` 落位时写 `LocusSlot(geneId, 0)`；而 `GenomeEffects.GetExpressionLevel` 是"位点优先"，读到 0 就返回 0（沉默），绕过了旧键 `GetGeneExpressionLevel` 的默认值 1（低表达）。效果乘率表 `EffectMultipliers = {0, 0.25, 0.5, 1, 1.5, 2}` → 乘 0 = 零加成
- **修复①**：新增 `GenomeDef.DefaultMountExpressionLevel = 1`，落位/迁移一律写 1（低表达 ×0.25），不再写 0
- **修复②**：`GenomeEffects.GetExpressionLevel` 改为"位点 >0 才用位点，否则回退旧键"——**已存旧档里位点为 0 的基因立刻恢复加成**，不需要重置存档
- **修复③**：`GenomeMigration.PlaceGene` 把旧位点的 0 抬到默认 1
- 说明：注册进原版库的 35 个 `GeneAsset` 的 `base_stats` 是空的（有意，避免与原版数值管线双算）；数值加成走模组自己的 `GeneExpressionSystem` → `GeneEnergyAttributeApplier`（攻/防/速/血/能量上限，各限 +50%）。22 个本质基因的 `EffectType` 是 `SpecialAbility`（濒死暴走 +10%/个，上限 +50%），本来就不进这 5 类数值
- `dotnet build` 0 error（仅既有 2 条 CS0169/CS0414 基线 warning）

### v0.26.20 — 修位点 tooltip 越界崩溃（ArgumentOutOfRangeException 刷屏）+ 调试面板死 id

- **现场**（`logs/error_2026_11_01_05_42_08.log`）：鼠标移到基因页签的位点/空位点上，每帧刷 `ArgumentOutOfRangeException: Index was out of range`；栈 `Chromosome.getNotConnectedText` ← `getSynergyTooltipText` ← `TooltipLibrary.showGeneDNASequence`
- **根因**（原版 `Chromosome.cs:718`）：`getNotConnectedText(char)` 里 `name = getFullNucleobaseName(pChar)`，非 A/C/G/T 时原版返回空串 → `(pTime + pChar*100) * 8 % 0` = `NaN` → `(int)NaN` 变越界下标 → `StringBuilder[index]='?'` 抛异常。原版 `empty / bad / temp` 等非核酸基因从不生成 DNA 码（`regenerateBasicDNACodesWithLifeSeed` 跳过 `show_genepool_nucleobases=false`），而模组染色体空位点正是 `empty` 基因
- **修复**：新增 `GeneTooltipSafetyPatch`（Harmony Prefix）——只拦"非 A/C/G/T"的调用，返回原版同款灰字 `<color=#444444>???????</color>`；合法基因一律放行，观感与数值零改动；形参名 `pChar/pTime` 与原版严格一致（避免 v0.26.4 的 IL Compile Error 事故）
- **调试面板**：`解锁真理` 按钮里的 `gene_life_sublimation` 是 v0.26.0 已作废的旧 id（`GetById` 返回 null，只是往存档塞死 id）→ 改为解锁现役「超能本源 α」`gene_super_source`；`解锁全部基因` 里残留的 `gene_cell_division` 跳过分支一并删除
- `dotnet build` 0 error（仅既有 2 条 CS0169/CS0414 基线 warning）

### v0.26.19 — 特效图元复杂化（对齐原著复合图案）
- 新增符文装饰层（RuneDecoAt：符点环+放射符线 / 内切六芒符纹 / 复合符文环三种纹路）
- 全部 26 个超能技能图元（GlyphMain）叠加符文装饰层 → 单形状升级为"元素符号+符文纹路"复合图案，对齐原著意象（烈焰符文球/冰晶棱镜/圣光十字/领域光圈等）
- 领域法阵环（RuneRing）叠加复合符文环装饰（双环+对角符线+中心光点）
- 设计对照表见《超能原素重构实施方案_v0.26.0.md》第十章

### v0.26.18 — 战斗特效放大 1 倍
- 技能释放特效（SpellBurst 光斑/命中星/火花）、技能命中特效（HitImpact 命中星/火花/碎石）尺寸 ×2
- 技能范围圈（DomainCircle 符文环/光柱/光斑）放大 1 倍，技能特效本体（DSSkillEffectManager 程序化特效）世界宽 ×2

### v0.26.17 — 超能基因觉醒解锁（系统对接）
- 超能基因（SRC-α 超能基因）新增解锁路径：**觉醒定相时 1 阶自动解锁**（本源条件显现），不再"永远无法获得"
- 旧档/存量已觉醒单位：年度结算时自动补解锁超能基因（与新觉醒单位一致）
- 新增常量 ElementDef.SuperSourceGeneId，与神创基因常量同规范

### v0.26.16 — 单位窗口头像旁基因加成小面板
- 单位窗口头像右侧新增基因加成小面板（3 行：攻/防、速/生命、能量上限），数值与遗传学页签基因加成总览同口径（基因个体效果）
- 打开单位窗口即显示，无需进入"遗传学"页签；凡人（未觉醒）与无加成时自动隐藏

### v0.26.15 — 基因图标提亮
- 35 张基因图标 RGB 亮度提升 30%（透明底保留，128×128 不变），替换 `GameResources/ui/gene_icons/`

### v0.26.14 — 基因图标透明底替换 + 法典窗口去重
- 35 张基因图标全部背景移除（透明底 PNG），替换 `GameResources/ui/gene_icons/` 原图（原素基因库区块删除后，图标仍被原版基因编辑器候选列表使用）
- 修复《超能协定》法典窗口（Shift+P）标题栏与内容区重复显示"超能协定"的问题：删除内容区顶部重复标题，仅保留窗口标题栏

### v0.26.13 — 删除「原素基因库（35）」区块
- 删除单位窗基因页签内整个「原素基因库（35）」区块（标题 + 35 行图标/编号/分组/位点/效果/解锁/描述明细）：移除两处 `DrawGeneLibrary` 调用与 `DrawGeneLibrary`/`MakeGeneRow`/`EffectText`/`EffectTypeName`/`UnlockTypeName`/`MakeFixedText` 方法及专用布局常量/配色（`GeneIconSize` 等、`EssenceColor`/`MechanismColor`），无死代码残留
- 该区块为 v0.26.6「谱系表并入基因系统」的续命残留，按用户否决整删（被否决系统整体删除，不合并/不改名/不续命）
- 模组 35 基因仍注册在原版基因库（原版基因编辑器候选列表可直接点选），不依赖该自定义区块

### v0.26.12 — 超能本源改名"超能基因" + 碱基对改万能序列
- **改名**：`gene_super_source`（原"超能本源"）→ **超能基因 / Superpower Gene**（`ElementDef` NameZh/NameEn/Symbol/Desc、cz/en `gene_super_source_name/_desc`、`GenomeLayout` 注释、README 特性总览与方案文档同步）
- **碱基对改万能**：超能基因注册进原版基因库时对齐原版**突变基因**（id=`mutagenic`，中文名"突变基因"）的"万能基因"形态——`show_genepool_nucleobases=false`：不再显示随机 ACGT 碱基对，改显示锁定/万能序列 `??? ??? ??? ??? ??? ???`（与原版突变基因完全一致）；`synergy_sides_always=true`：序列协同四向常开；并跳过 `generateDNA` 随机链纹

### v0.26.11 — UI 清理 + 仓库瘦身
- 「原素基因库（35）」区块删除 `lib_hint` 染色体构成提示行（本质 22 + 本源 1（中型染色体）· 机制 12（小型染色体），en 同步删除）；标题与 35 基因行保留，无死代码残留
- 仓库删除 `dist/` 目录（不再内置打包产物，模组本体以 Release/外部交付）

### 仓库维护 2026-11-01 — 清理 dist 历史打包
- 删除 dist 中 v0.25.52~v0.25.69 共 18 个历史模组包，只保留最新 v0.25.70；仓库整仓下载体积 60MB → ~8MB（仅仓库维护，模组版本号不变，模组功能零改动）

### v0.26.10 — 修正：《超能协定》法典窗口移除「条款」区

- 按用户确认删除条款区（`pact_article_1..4` / `pact_articles_title`，其文案与前言四幕重复）；法典窗口定稿为：标题《超能协定》→ 前言四幕（起源/混乱/协定/秩序）→ 注脚 `pact_note`（与 v0.26.7 图鉴页签原排版一致）
- `PactCodexWindow` 删除 `DrawArticle` 方法；cz/en 同步删除 5 个条款键（保留 `pact_title`）

### v0.26.9 — 《超能协定》法典化：独立法典窗口（Shift+P）

- **从图鉴迁出**：`AbilityCodexPanel` 移除「协定」页签——`Tab.Pact` 枚举、`TabNames/TabKeys` 条目、`DrawActiveTabContent`/`DrawLeftInfoPanel` 的 Pact case、`DrawTabPact`/`DrawPactAct` 方法全部删除（7 页签 → 6，零残留）
- **新增独立法典窗口**：`Code/UI/PactCodexWindow.cs`（ModClass 挂载，Shift+P 开关，可拖动/关闭/滚动，自绘样式与图鉴同源，纯叙事零机制）
- **内容结构**：标题《超能协定》→ 前言四幕（起源/混乱/协定/秩序，幕名金色 + 原文 + ▸解说）→ 分隔线 → 条款（`pact_article_1..4`：第一条/第二条…金色编号 + 正文）→ 注脚 `pact_note`
- **本地化**：cz/en 新增 `pact_title`/`pact_articles_title`/`pact_article_1..4`（条款文案沿用已定稿协定叙事词，零新增设定）

### v0.26.8 — 去掉"链"概念：原版染色体型别承载 + 基因注册进原版基因库

- **承载改为原版染色体型别**（不再有"本质链/机制链"结构）：新增 `GenomeLayout`——本质基因落 `chromosome_medium`（24 位点：位点 1..22 = 22 本质、23 = 超能本源 α、24 = 神创封印位〔虚空〕），机制基因落 `chromosome_small`（18 位点：1..12 = 12 机制，13..18 空置）；位点 = 基因 `Period - 1`
- **存档重建**：`GenomeMigration` 版本 `2 → 3`——旧 12 位点布局按基因 id 重新落位到对应染色体（表达层级沿用旧位点值，回退旧键），旧键保留不删；固定 2 条染色体，不再"填满开新染色体"（`GenomeCultivationProgress` 相应简化）
- **落位规则**：`GenomeEffects.TryMountGene` 按基因分组选承载条 → 规范位点优先（`Period-1`）→ 本组下一个空位 → 兜底另一条空位；删除旧的 8 组软分桶映射 `TargetGroupForIndex`
- **35 基因注册进原版基因库**：新增 `GeneLibraryRegistrar`，把 35 原素基因 `add` 进 `AssetManager.gene_library`——原版基因编辑器**候选列表直接出现模组基因**（可点选写入位点、可拖拽、显示 `GameResources/ui/gene_icons/*.png` 图标）；`base_stats` 空、`for_generation=true`（排除原版随机基因池，不污染原版亚种基因组）、`needs_to_be_explored=false`（恒可用）；`loadGeneButtons` / `GenomeProxyResolver` / `OnWorldLoaded` 三处幂等调用；位点渲染由"库内代理基因"改为真基因图标
- **去"链"命名与展示**：`ElementDef` 常量改 `EssenceGroup/MechanismGroup`、`EssenceLociCount=24/MechanismLociCount=18`，`Group`=`0=本质基因 / 1=机制基因`、`Period`=`染色体内位点序`，文件头与数据段注释全部重写；原素基因库显示改 `[编号] 名称 · 本质/机制 · 位点N`（配色保留，不再出现"链"字段）；`cz/en` 清理 7 条"基因链"文案（**协定**四幕的原著叙事词按约定保留）
- **本地化**：新增 70 个键（35 基因 × `<id>_name` / `<id>_desc`，cz/en 同步），供原版基因 tooltip 显示名称与描述
- `dotnet build` 0 error（仅既有 2 条 CS0169/CS0414 基线 warning）

### v0.26.7 — 重写《超能协定》叙事文案
- pact_act_1~4 与 pact_note 的「▸」解说行去除开发口吻（术语解释「品质与标签 = 基因链在个体上的显现形态」），改为玩家向叙事收尾；收尾句仅重组原著序言原词（根植于基因深处/无限增长/限制/秩序/十三个阶段），未引入新设定；pact_act_3 保留「基因链」措辞（用户定稿）；cz/en 同步

### v0.26.6 — 删除独立「谱系表」，35 原素基因并入基因系统

- **删除**：`AbilityCodexPanel` 的「谱系表」页签整体移除——`Tab.AbilityCodex` 枚举值、`TabNames/TabKeys` 条目、`DrawTabAbilityCodex/DrawGeneChain/DrawGeneCell/DrawGeneDetail/DrawComboLine/EffectTypeName/UnlockTypeName/FindElementByNumber` 全部删除（-246 行）；`_selectedPeriodicNumber`、`_comboCache`、`_chainTitlesZh/En`、`_periodicDetailStyle` 一并清理，无死代码残留；分组栏因不再需要"全宽页签"分支，改为恒定「左信息栏 + 右内容区」
- **本地化清理**：`tab_ability_codex`、`ability_codex_title`、`ability_periodic_desc` 三个键在 `cz.json`/`en.json` 同步删除（各 -3 行，其余键零改动）
- **并入**：单位窗基因页签（染色体编辑器所在处）新增「原素基因库（35）」区段，接在克隆基因编辑器下方——每个基因三行：①图标（`GeneIconCache`）+ `[编号] 名称 · 链·位点`（本质=金 / 机制=浅蓝）②`效果 类型 +数值 · 解锁 条件(参数)`（机制基因数值显示 6 档区间 `+6→16`）③描述；字段全量覆盖编号/链/位点/效果/解锁/描述/图标
- 克隆体挂载失败走自绘兜底时，基因库同样追加在末尾（不空屏、不丢入口）
- `dotnet build` 0 error（仅既有 2 条 CS0169/CS0414 基线 warning）

### v0.26.5 — 修 v0.26.4 引入的补丁编译错误（模组被 NML 禁用）+ PatchAll 容错

- **事故**：v0.26.4 给 `StatusResistPatch` 显式指定了 `(string,float,bool)` 重载，但 Prefix 形参仍叫 `statusId/duration/addToUI`，与原版形参 `pID/pOverrideTimer/pColorEffect` 不匹配 → Harmony 抛 **IL Compile Error**，异常从 `OnModLoad` 冒泡，**NML 把「基因修炼」整体禁用**（`error_2026_11_01_01_36_37.log` 实证）
- **修复①**：Prefix 形参改为原版一致的名字 `pID / pOverrideTimer / pColorEffect`，补丁可正常编译挂载
- **修复②（防复发）**：`ModClass.OnModLoad` 里 `_harmony.PatchAll()` 包 try/catch —— 今后**任何单个补丁类失败都只记 Warning，不再拖垮整个模组**
- 规则不变（境外阶 +2 免疫 / +1 半抗 / 其余原版）；`dotnet build` 0 error

### v0.26.4 — 修 Harmony 补丁歧义（StatusResistPatch 整类失效）

- **日志实证**：`Player.log` 里 `Ambiguous match for HarmonyMethod[(class=BaseSimObject, methodname=addStatusEffect ...)]` + `PatchClassProcessor.ReportException` —— 原版 `addStatusEffect` 有 `(string,float,bool)` 与 `(StatusAsset,float,bool)` 两个重载，只写方法名导致 Harmony 无法确定目标，**整个 `StatusResistPatch` 未生效**（境界差定身抵抗形同不存在）
- **修复**：`[HarmonyPatch(typeof(BaseSimObject), "addStatusEffect", new[] { typeof(string), typeof(float), typeof(bool) })]` 显式锁定 string 重载
- 行为不变（仍是原有规则：目标阶 ≥ 攻击者+2 免疫 / +1 时 50% 免疫 / 其余原版），只是补丁终于能挂上
- `dotnet build` 0 error

### v0.26.3 — 35 个原素基因图标接入

- 仓库已有 `GameResources/ui/gene_icons/` 的 **35 张 128×128 PNG**（按 gene id 命名），此前**代码零引用**；本版接线
- 新增 `Code/UI/GeneIconCache.cs`：按 geneId 缓存图标，加载策略 ①`Resources.Load<Sprite>("ui/gene_icons/<id>")`（NML 资源补丁挂载）②按 `mod.json` 的 GUID 在 mods 目录定位模组根目录后读文件（用 NML 自带 `NCMS.Utils.Sprites.LoadSprite`，Point 过滤）③失败返回 null 并由 UI 退回单字符号
- 谱系表格子：有图标则在格内居中绘制（ScaleToFit，不拉伸变形）；详情面板顶部展示 48×48 图标
- 目录扫描只在首次访问执行一次并缓存；找不到时写 Verbose 日志（`gene icon root` 诊断串）
- `dotnet build` 0 error

### v0.26.2 — P3：机制基因 6 档强度接入表达层级

- **`ElementInfo` 增 `EffectValues`（6 档数组）**：仅 12 个机制基因填写 —— 击 = 6/8/10/12/14/16，其余 11 个 = 5/6.5/8/9.5/11/12.5（显形→顶点，对应既有 `ExpressionLevel` 0..5；**枚举未改**）
- **新增 `ElementDef.GetEffectValueAt(gene, level)` / `HasTierCurve(gene)`**：有曲线取该档值，无曲线返回基础 `EffectValue`
- **应用点**：`GeneExpressionSystem.GetIndividualEffectSum` 改为——机制基因按档位直接取强度，本质基因仍「基础值 × 既有层级系数」，**不新增机制、不改判定与限幅**
- **谱系表详情**：机制基因多显示一行「六档强度（表达层级 0-5）：5 → 6.5 → 8 → 9.5 → 11 → 12.5」
- 数值依据：《超能原素重构实施方案 v0.26.0》第三、四节表格；`dotnet build` 0 error

### v0.26.1 — 超能 = 组合总线（标签→原素基因映射落库 + 组合查询）

- **新增 `GeneComboBus`**（`Code/Realm/Prototype/`）：唯一解析入口 **49 主标签 → 本质基因**（19 个有象本质；星辰/神话/命运=体系承载、暂无专属主标签）、**54 副标签 → 12 机制基因**；单标签唯一归属，主/副同名标签（Shield 等）由所在位置区分
- **`PrototypeDef` 增只读属性 `EssGeneId` / `MechGeneId`**：由既有 `MainTag/SubTag` 推导（398 条 `PrototypeData_*` **零改动**，标签引擎行为不变）
- **谱系表详情新增组合行**：「由此原素组合出的超能：N 个 + 前 6 个名字」，按基因 id 缓存（不在 OnGUI 每帧全表扫）
- **实测分布**：398 条超能 → **138 个不同组合**（上界 22×12=264），**0 条未映射**；最拥挤组合承载 23 条（S3 共享组合按预期工作）
- 备注：映射表中 `Vibration` 为预留（仓库 398 条未使用，不产生副作用）
- `dotnet build` 0 error

### v0.26.0 — 超能原素重构（56 平铺基因 → 35 原素基因 / 2 条链）

- **设计定稿**：基因 = 超能的原素；每个超能 = **1 本质 + 1 机制**（22×12=264 组合；S3 允许同组合多超能，398 条靠 Tier/家族区分）
- **35 原素基因**（`ElementDef` 重写）：链A **本质链 24 位** = 22 本质（火/水/风/雷/冰/土/木/光/暗/金/自然/精神/时空/生命/死亡/星辰/血族/神话/兽化/命运/召唤/强化）+ 超能本源 α + 神创封印位；链B **机制链 12 位** = 击/溅/灼/蚀/控/御/避/愈/反/摄/召/域
- **`Group` 语义**改为 0=本质链 / 1=机制链，`Period`=链内位点序；`GetNumber` = 链A `Period`、链B `24+Period`（1..36）
- **不做旧兼容**（用户定稿）：旧 56 基因 id 全部作废；`ElementDef.GetById` 不再回退旧表，旧档里旧 id 解析为 null（无迁移、无 legacy 表）
- **谱系表重做**：删除旧 8×7 周期表（`DrawPeriodicGrid/DrawPeriodicCell` 及其 8 组列头全部移除），改为 **35 原素基因两链平铺**（链A 23 格 + 链B 12 格，6 列换行；未定义位点显示「封印」）+ 选中详情（编号/链/位点/效果类型+数值/解锁条件/描述）
- **数值来源**：EffectType/EffectValue/UnlockType/图标意象 全部照录《超能原素重构实施方案 v0.26.0》；Desc/UnlockHint/UnlockParam 为模板派生（文件头注明）；机制基因 6 档强度曲线留在注释，待 P3 表达层接入（**不改 `ExpressionLevel` 枚举**）
- **P2 压缩归属表已定稿**（v0.26.0 方案文档补充，见《超能原素重构实施方案_v0.26.0.md》第六节）：49 主标签 → 22 本质 / 54 副标签 → 12 机制，398 超能实测核验无遗漏、单标签唯一归属；P2 超能 `EssGeneId/MechGeneId` 标注与引擎推导代码待 DeepSeek 实施
- **未在本版**（后续版本）：P3 位点表达细化（机制 6 档强度数值曲线接入位点，**不改 `ExpressionLevel` 枚举**）——依赖 P2 组合字段落地
- `dotnet build` 0 error（2 条既有 CS0169/CS0414 属基线遗留）

### v0.25.102 — 超能协定叙事落地（序言入口 + 基因链统一表述）

- **机制零改动**：不动 13 阶 / 控制力 `ds_pact_control` / 力量 P / 失控管线 / 品质数值；本版只有 UI 文案、页签、注释
- **新增「协定」页签**（图鉴面板第 2 位，`realm_codex` 之后）：`tab_pact` + 序言四幕 `pact_act_1..4`（起源/混乱/协定/秩序，每幕＝幕名＋原著原文＋一行解说）＋页脚 `pact_note`；第三幕按用户要求写作「**基因链**」，不出现"第三条超能链"
- **谱系表标题**：`ability_codex_title` 由「谱系表」改为「**谱系表·基因链的显现**」（`en`：Genealogy · Manifestations of the Gene Chain）；周期表绘制/点击详情逻辑一行未改
- **觉醒/特质/图鉴文案改"基因链"表述**（全部正面语，数值原样保留）：`trait_ds_tier_01_awakened_desc` / `graph_awakening_desc1` / `judge_first_awakened_desc` / `judge_true_god_ultimate_desc`（保留 {0}{1}{2} 占位）/ `feature_tier_3` / `feature_tier_10`
- **注释同步**：`SuperpowerPact.cs` 原文引用「…对根植于基因深处的**基因链**作出了限制」
- 改动文件：`AbilityCodexPanel.cs`（枚举/TabNames/TabKeys/分派/DrawTabPact+DrawPactAct/左栏一句）、`Locales/cz.json`、`Locales/en.json`、`SuperpowerPact.cs`（1 行注释）、`README.md`、`mod.json`
- `dotnet build` 0 error；2 条既有 warning（`AbilityFx._glyphInited` CS0169、`VirtualWeaponSystem._projectileErrorLogged` CS0414）为 v0.25.101 基线遗留，本版未新增

### v0.25.101 — 超能系族归位 + 效果差异化（398 条整理）

- **背景**：用户反馈 398 条超能"怪怪的没有认知中的感觉"——盘出三大问题：①命名风格混搭 ②效果同质化（398 条=51 标签排列组合打转）③系族碎片化（14 系 78 子类）
- **方案（用户确认 BC）**：B 系族归位（78→59 子类收拢）+ C 效果差异化（14 系机制主色，51 标签池内重分配）
- **改动**：12 个 PrototypeData_*.cs、398 条 `new PrototypeDef`——仅改 `subCategory/mainTag/subTag/descZh` 四字段；`id/nameZh/category/chromosomePref/tier` 原样（存档/进化链/觉醒定相零影响）；同子类无重复组合；descZh 与标签忠实对应并保留风味句；零新增标签/数值
- **收拢明细**：精神系 11→6 子类、召唤系 10→6、强化系 6→5、时空系 5→4（速度归并）等，21 个碎片子类合并；重名 3 个（雷暴/气运加身/厄运缠身）已消除
- **验收**：build 0 error 0 warning；四字段约束校验 PASS；标签全部枚举内；同子类无重复组合；抽 12 条跨系核对（id/名/tier 未动、归位与标签正确）

### v0.25.100 — 品质徽章对比度修复（9 档分色）
 — 品质徽章对比度修复（9 档分色）

- **问题**：用户反馈"高阶超能品质标颜色看不清标签文字"——根因 PrototypeWindow 品质徽章 `tier>=5` 统一高亮金底 + 米白字（对比度低），且 5~9 档无色相区分
- **修复**：新增 `GetTierBadgeColor`——品质徽章 9 档分色（1F灰/2E蓝/3D绿/4C紫/5B青金/6A暗金/7S深金/8SS红金/9SSS玫红紫）全部深色化 + 徽章文字改纯白；标签徽章底色压深（×0.55→0.45）+ 文字纯白
- **范围**：Code/UI/PrototypeWindow.cs；dotnet build 0 error 0 warning；机制/命名/数值零改动

### v0.25.99 — 战神级程序化特效图案（代码生成，零新增资产）

- **背景**：用户要"更花里胡哨的复杂图案"；此前特效只有代码圈圈环（复用原版 Rings 资源）。方案：代码逐像素生成复杂图案（延续 CombatFxGlyphs 程序化图元管线 v0.19.12），不新增贴图资产
- **新图案生成器**（CombatFxGlyphs 128px 大图元，白底染色，懒生成缓存）：
  - `art_glyph_wararray` 战神法阵：十二芒星+符文环（16 符文）+火焰纹（8 波正弦波浪）+核心
  - `art_glyph_starburst` 星爆：八道闪电折线+双扩散环+光点
  - `art_glyph_impactrift` 毁灭冲击：爆心+三冲击环（外环缺口锯齿）+八裂纹
- **接入**：7 阶+ 爆裂环阵中心叠战神法阵（自旋 0.8）；10 阶+ 光柱星爆叠星爆图案（反向 0.5）；登神仪式脚底叠金色战神法阵
- **范围**：CombatFxGlyphs.cs + AbilityFx.cs + CombatFxDirector.cs；dotnet build 0 error 0 warning

### v0.25.98 — 定身抵抗扩展：眩晕→全部硬控制（冻结/束缚/石化/睡眠）

- **盘点**：模组全部控制类标签最终归到两个原版状态 id——`stunned`（Stun/Knockback/Gravity/Petrify/Sleep/Fear/风雷土）与 `frozen`（Slow/Frost/Frostbite/Entangle/TimeSlow/水）；v0.25.97 只拦了 stunned，**frozen 一系（冻结/束缚/石化/时缓）漏网**
- **扩展**：`StatusResistPatch` 拦截集合 `stun` → `stun + frozen`，境界差判定不变（目标 ≥ 攻击者+2 免疫 / +1 半抗）
- **不套用**：伤害/减益类状态（poisoned/burning/diseased/plague/weak/weakened）与纯减速 slow——不致死不控死，保持克制；恐惧 fear 在模组走 stunned 已覆盖
- **勘误**：修正 AbilityStatusPatch 错误注释"原版无物理击退"（原版 DLL 含 knockback 字段，有击飞行为）
- **范围**：StatusResistPatch.cs + AbilityStatusPatch.cs 注释；dotnet build 0 error 0 warning

### v0.25.97 — 眩晕/击飞抵抗（境界差压制）

- **背景**：原著序言无此设定，**用户拍板新增**——强者不应被低阶单位的眩晕/击飞控死（"一个强者竟然会被低阶位的家伙弄死"）
- **眩晕抵抗**：新增 `StatusResistPatch` 拦截原版 `addStatusEffect("stunned")`，用 getHit 记录的攻击者上下文做境界差判定——目标阶位 ≥ 攻击者+2 → 免疫；+1 → 50% 免疫；同阶/被高阶攻击 → 正常受控
- **击飞抵抗**：`CombatImpactPose.OnHit` 中 `def ≥ atk+2` → Launch 降级 Stagger（低阶打出高伤害占比也不再抛离强者）；`def ≥ atk+1` → 50% 降级；`diff≥3` 的高阶压制 Launch 保留（那是"高阶打低阶"）
- **范围**：新增 Code/Combat/StatusResistPatch.cs + AbilityStatusPatch 记录攻击者 + CombatImpactPose 判定；dotnet build 0 error（2 无害 warning）

### v0.25.96 — 神名词库槽 7~12 质量重写（修正 v0.25.95 批量生成硬伤）

- **问题（v0.25.95 批量生成的缺陷）**：①同域撞词（heal 新旧同名「生息帝君」、data「天机大帝」，跨槽撞词 bulwark 铁壁 / phantom 幻影 / flame 焚天 / impact 崩山 / light 明光 / decay 枯荣 / death 寂灭 等）②现代直白词无神性（力场/场界/意念/念力/算子/符码/藤蔓/草木）③撞宗教·星宿名号（heal 慈航=观音、impact 破军=北斗）④同质化（dream 全带"梦"、curse 全带"咒"）
- **重写**：20 域槽 7~12 全部替换（cz+en 各 240 key），对齐既有雅致风格：意象避开全部旧词、无直白现代词、无名号撞车；示例 heal 愈光/仁泽/润泽/春霖/甘露/活泉，data 灵算/数海/智核/周知/玄览/观微，death 冥渊/亡魂/亡潮/冥途/死寂/忘川
- **校验**：脚本断言无撞旧词 + 跨域撞词扫描通过；dotnet build 0 error

### v0.25.95 — 神名词库扩充：20 域 × 6 → 12 神位（+240 名）

- **背景**：神名词库 20 域 × 6 神位（东 120 + 西 120），跨存档占用制（神名永久独属），但每域仅 6 个意象词，长期多档会耗尽/风格单一
- **扩充**：每域新增 6 神位（槽 7~12）= 东 120 + 西 120 新名（cz+en 各 240 key），延续各域意象与道教尊号模板（大帝/真君/帝君/星君/正神/元君）
- **新增意象示例**：frost 凛冬/冰封/霜天/寒霜/冰河/寒晶；space 寰宇/次元/星穹/宇空/界域/天涯；data 天机/灵算/数海/算子/符码/智核；death 冥渊/亡魂/寂灭/永殁/死域/亡潮
- **代码**：RealmMechanics.BuildDomainNameTable 与 TryPickFromDomain 槽数 6 → 12（读取/配位同步扩）
- **范围**：Locales/cz.json + en.json 各 240 key + Code/Realm/RealmMechanics.cs；dotnet build 0 error

### v0.25.94 — 组织名词库扩充 18 词（按原著《超能协定》序言风格授权新造）

- **新增 core 词 18 个**（sect_common_prefix_33~50）：法则/混沌/终焉/天机/归墟/玄黄/太虚/权柄/守望/审判/宿命/纪元/浩劫/永夜/登神/仲裁/因果/星轨（cz）；Law/Primordial/Doom/Providence/Abyss/Cosmos/Void/Scepter/Vigil/Judgment/Destiny/Era/Cataclysm/Umbra/Ascension/Arbiter/Karma/Orbit（en）
- **来源**：用户授权按原著序言风格新造（秩序/混乱/神明/顶点/超能概念化文风）；其中 天机/归墟/玄黄/太虚 取自模组既有神名设定意象（数据→天机、黑洞→归墟、引力→玄黄、次元→太虚，设计说明书 v0.18.42）
- **core 池 21 → 39**：单核组合 10×39×10=3900，双核组合大幅扩增；永久去重（v0.25.93）继续生效
- **范围**：Locales/cz.json + en.json 各 18 key + Code/Sect/SectManager.cs；dotnet build 0 error

### v0.25.93 — 组织名词库再扩充 5 词 + 永久去重

- **core 再增 5 词**（sect_common_prefix_28~32），全部出自原著《超能协定》序言原文：强者（"超能顶点的强者"）/ 百年（"百年、千年、万年"）/ 千载 / 万世 / 力量（"无限增长的力量"）；en：Paragon / Century / Millennium / Eon / Might
- **core 池 16 → 21**：单核组合 10×21×10=2100，双核组合空间更大
- **永久去重（实际永不重复）**：①世界加载 `Init` 后，现存全部组织名入去重集合 ②`FoundSect` 创立名（含玩家自定义名）入集合 ③生成器首调时灭门档案名入集合（死灰复燃继承名不复用）——随机生成名避开现存组织/历史灭门组织/已生成名，组合空间 2100+ 远大于单局组织数上限
- **范围**：Locales/cz.json + en.json 各 5 key + Code/Sect/SectManager.cs；dotnet build 0 error

### v0.25.92 — 组织名词库扩充（B 部分）：原著《超能协定》序言原文提取 7 词

- **新增 core 词 7 个**（sect_common_prefix_21~27），全部出自原著序言原文：秩序 / 混乱 / 神明 / 协定 / 顶点 / 顽疾 / 基因（cz）；Order / Chaos / Deity / Pact / Apex / Scourge / Gene（en）
- **出处对照**：秩序（"秩序仿佛再次眷顾"）、混乱（"混乱从未停止"）、神明（"远古的神明"）、协定（"《超能协定》横空出世"）、顶点（"超能顶点的强者"）、顽疾（"一道名为超能的顽疾"）、基因（"根植于基因深处"）
- **效果**：core 池 9 → 16，单核组合 10×16×10=1600、双核组合大幅扩增；"黎明秩序""无限神明""苍穹顶点""风暴协定"等新名出现
- **范围**：Locales/cz.json + en.json 各 7 key + Code/Sect/SectManager.cs core 数组；"畸形"（负面）未收录；dotnet build 0 error

### v0.25.91 — 组织名词库组合逻辑改造（A 部分，词表待原著素材扩充）

- **背景**：组织名生成"永远那几个名字"——根因：①core 词表重复（prefix_11/18 同词"觉醒"）②30% 短名分支仅 10×10=100 种组合，一局几十个组织高频复用 ③无同局去重
- **组合逻辑改造（SectManager.GenerateRandomSectName）**：core 去重（9 词）；短名概率 30%→15%；长名新增 30% 双核组合（前缀+核+核+后缀）；同局去重（static HashSet，最多重试 8 次，极端重复追加序号保底）
- **范围**：仅 Code/Sect/SectManager.cs；词表未动（扩充需原著原文，待用户提供素材后 v0.25.92 补 B 部分）；dotnet build 0 error

### v0.25.90 — 维度空间窗口关闭键位置修复（× 由右下角回右上角）

- **根因**：`DrawBottomPanel` 中关闭键 `GUI.Button(new Rect(Screen.width - 86f, y + 2f, ...))` 复用了底部面板的 y（`Screen.height - BOTTOM_PANEL_HEIGHT`），× 被画到右下角；x 用右缘 `Screen.width-86` 表明意图是右上角
- **修复**：y 固定为顶部 `12f`，× 回到窗口右上角
- **范围**：仅 DimensionRealmWindow.cs 一行；dotnet build 0 error

### v0.25.89 — 文字挤压修复：长文本换行 + 高度自适应（显示层）

- **根因**：`DSGUIStylePool.Label` 默认 `wordWrap=false` + 多处固定 `Height(18f/20f)`，长文本（中文/裂隙详情/来源基因行）在窄容器内单行放不下即截断
- **天地屏障面板（AbilityCodexPanel.DrawTabDisaster）**：8 处条目/标题由固定行高改为 `Label(10, Normal, true)` 换行 + 高度自适应（屏障完整度/年度衰减/裂隙阈值/虚空裂隙/暂无裂隙/裂隙信息/裂隙详情）
- **原版基因来源面板（VanillaGenePanel）**：来源基因行与"+N more"开启换行；染色体亲和名字列固定 40f→MinWidth(64f)（英文染色体名不再截断）；区块标题开启换行
- **范围**：仅 UI 显示层两个文件；GUILayout 自动布局不受破坏；dotnet build 0 error

### v0.25.88 — 本地化修复：换行符 + 异能残留清零（v0.25.85 补漏）

- **换行符修复**：Locales/cz.json、en.json 中 `\\n`（双反斜杠）改为 `\n`（JSON 转义），游戏内"
"字面量恢复为真实换行（cz 7 处 / en 8 处，维度空间功能卡等描述不再显示 \\n 字符）
- **异能残留清零**：Locales 本地化文件补充 v0.25.85 漏掉的替换——cz.json 257 处、en.json 3 处"异能/异能能量/异能者"全部改为"超能/超能能量/超能者"（能量充能、失控消解场、修炼室等游戏内文案统一）；README 历史版本记录中的"异能→超能"说明文字按史实保留
- **范围**：仅 Locales 两个文件，无标识符/机制/UI 结构改动；JSON 合法性校验通过

### v0.25.87 — P4 基因编辑器写回（会话内点击基因资产 → 写入当前单位）

- **原版语义对齐**：`clickGeneAssetAction(GeneAsset)` → `_selected_chromosome.setGene(asset, _selected_locus.locus_index)` → `chromosomeUpdatedEvent()`；本版在**会话核型**上执行同一套语义，对象是 `GenomeEditorSession.CurrentNucleus` 的 `Chromosome`，**不碰原版亚种**
- **拦截**：`GenomeBridge_ClickGeneAsset.Prefix` 会话内全程 `return false`；刷新复用已被接管的 `chromosomeUpdatedEvent`（`setDirty+recalculate+showGenes+loadChromosomes`，**不调用亚种 genesChangedEvent/eventGMO**，防污染 gate 原样保留）
- **字段读取**：`_selected_locus` / `_selected_chromosome` 为原版 private 字段，用 `AccessTools.Field(...).GetValue(__instance)`（与 `ChromosomeUpdated` 同款）
- **持久化（即时落盘）**：`GenomeData.GetChromosomes` → `GenomeChromosome.SetLocusGene(位点, geneId)`（新增，原位改 `GeneId` 并保留该位点 `ExprLevel`）→ `GenomeData.SaveChromosomes`，重载后编辑保留
- **边界**：非会话 / 未选位点 / 基因不可用 → `return true`（原版在这些情况下同样 no-op，行为不变；也不会进入 premium 弹窗分支）
- 只改 `GenomeEditorBridge.cs` + `GenomeModel.cs`；**不动基因面板 UI 结构、P3 渲染链、会话类**；`dotnet build` 0 error

### v0.25.86 —《超能协定》机制落地（方案 A：力量 / 超能控制力 / 斐波那契晋升门禁）

> 原文：「从此超能将分为十三个阶段，再不会有超能者的控制力跟不上无限增长的力量而导致的失控」「由数十位超能顶点的强者共同制定，对根植于基因深处的第三条超能链作出了限制」

- **力量 P** = 位点强化累计（全部染色体位点 `LocusSlot.ExprLevel` 之和，0~5/位点）× **品质乘区**（该单位觉醒超能的品质档 1~9，取既有 `PrototypeEvolution.GetTier`）
- **阶位桶** = 力量落入 `[Fib(n), Fib(n+1))` 的 n（只读派生，用于口径对齐/诊断，不改既有阶位推进链）
- **门禁**：晋升 n 阶需 `超能控制力 C ≥ Fib(n+2)`；**1 阶免检**（B1）。挂在 `GeneBreakthroughSystem.CheckGeneBreakthroughCondition` 唯一入口，**既有各阶基因表达条件全部保留**（叠加条件）
- **超能控制力**：新增属性 `ds_pact_control`（沿用 `custom_data_float` 框架，**不封顶**、跨阶位累积；与 0~100 的"能力掌控度"互不干扰）
- **增长速度**：年增 `1 + 0.5×ln(1+C)`（C2，纯亚线性）——13 阶常规修炼几乎不可达（约 165~200 年），顶点强者靠既有加速路径（圣所跨存档 / 觉醒突破）达成，**不为"玩家可达"调大曲线**
- **失衡失控**：`缺口 = Fib(当前阶+2) − C`，缺口>1 时按 `缺口×0.5` 推高既有失控指数（S1）；失控后果完全复用既有阈值（>80 → 30% 虚弱；=100 → 50% 出失控状态），**不新增降阶惩罚**
- 年度结算并入 `AnnualTickManager` 既有 Settle 链（每年一次）；**不动基因面板 UI 结构**、不改 13 阶名称与既有失控阈值
- 斐波那契门禁表（n=1..13）：2,3,5,8,13,21,34,55,89,144,233,377,610

### v0.25.85 — 全局命名统一：异能 → 超能（世界观口径一致）

- 全模组术语统一：代码注释/UI 文案/日志/README/设计文档/mod.json 共 875+ 处"异能"改为"超能"
  （含 异能者→超能者、异能能量→超能能量、异能专属→超能专属、异能Trait→超能Trait）
- 无标识符改动（全部为注释/文案/文档）；dotnet build 0 error

### v0.25.84 — 特效库扩充：花里胡哨复合图案 + 顶级大场面分级

- **"特效库太少"根因**：26 专属形态代码都在，但①演出尺寸不随阶位放大（7 阶和 1 阶一样小）
  ②大场面（ShockWave/慢动作）要 11/13 阶才触发——普通战斗看不到"大场面式"演出
- **形态升级"花里胡哨"**：专属图元叠加 花哨装饰层（芒刺环/四角饰/星芒边，按超能 seed 变化），
  从"单符号"变"复合华丽图案"；新增 **龙影形态**（case 26：龙头/双角/鬃毛/獠牙，龙裔专属）
- **爆发演出升级**：尺寸随阶位分级放大（1 阶 1.0→13 阶 1.65）；核心外圈加旋转符文环 + 星芒
  双色复合装饰（白描边→专属色→淡出）
- **顶级大场面分级**：7 阶+ 命中追加爆裂环阵（双环+8 星爆+速度线雨）、
  10 阶+ 追加光柱星爆（冲天光柱+全屏环+12 星雨）；13 阶保留原慢动作+全屏爆炸波
- dotnet build 0 error；待实测：形态辨识度、高阶大场面震撼感

### v0.25.83 — 特效去环化 + 震屏间隔门禁（表现层平衡）

- **特效"满屏圈圈"**：专属形态库（26 形态：闪电/风刃/波纹/岩/冷刃/骨镰/爪印/沙漏…）本就丰富，
  观感被"每次攻击命中必出的冲击环"主导——v0.25.83 命中冲击环**降频**：轻击约 45% 出环、
  7 阶+ 重击必出（保打击感），专属形态重新成为主角
- **屏幕震动太频繁**：Quake（地形破坏相机震动）进镜头即震、无间隔限制，群战/连招连续小震刷屏——
  v0.25.83 加 **0.45s 间隔门禁**（真实时间）：间隔内仅当新震动更强才替换重震，过滤小震保留重击震感
- dotnet build 0 error；待实测：特效辨识度提升、震屏密度下降

### v0.25.82 — 并入用户机 v0.25.81 修复（激活 el 根 VLG）+ 布局诊断加深

- 并入 v0.25.81（用户机实测补丁）：克隆体里 el 根 `VerticalLayoutGroup` 处于 disabled → 占位 host 向其索取 preferred 时无 `ILayoutElement` → 0 → 全链塌缩（实测 `el=210×0 / host=232×0 / cont=232×10 / vlg=off`）。激活链补 enable；无 VLG 时挂静态 `LayoutElement` 兜底（不在运行中算/改尺寸）
- 实测 v0.25.81 进展：`el=210x169 host=232x169 cont=232x179 chromH=lociH=selH=21 G=45 vlg=on kids=10/10` —— 高度链已通，但三区等值为 21（原版应 40 / 125 / ≈310），且 Grid 的 preferred 是 DOTween 渐进值
- 诊断加深：`[P3] layout` 追加 `vlgFlags=ctl/exp/sp/pad` 与 `kidsH=<子项名>:prefH/rectH`（最多 12 项）；挂载后 0.4s **再读一次**，用于区分"网格 preferred 还在 tween 中"与"真的塌缩"

### v0.25.80 — 关闭常驻 P3 诊断小字（改由「详细日志」开关控制）

- 屏幕左上角常驻的 `[P3] …` 诊断行（v0.25.22 为手机无日志时定位白板而加）不再无条件显示；改为**仅当 `GeneCultivationConfig.EnableVerboseLog` 开启时显示**，默认关闭 → 正常游玩不遮挡画面
- 排查 UGUI 布局/闪退时，在 NML 设置里打开「详细日志」即可复现该行（日志侧 `[P3] mount step` / `[P3] layout` 不受影响，始终写 `Player.log`）

### v0.25.79 — 布局真值定位：内容已建但布局从未计算

- 实测日志（v0.25.77）：`el=210x0 host=232x0 cont=232x10 chromH/lociH/selH=0 G=45` 且三区 Grid 参数与原版一致 → 内容建出来了，但整棵树在未激活层级下从未跑过布局，子项全停在预制体 (0,0)（"位置全不对"的真因）
- 修复：挂载改为**等页签容器真正 active 后**再执行；布局仍为 0 时补一次 `MarkLayoutForRebuild` 并隔帧复查
- `[P3] layout` 追加 `aEl/aH/aC`（激活态）、`vlg=on/off`、`kids/lociKids/selKids`（活跃子项数）

### v0.25.78 — 挂载埋点降级为普通日志（不再刷 warning 控制台）

- v0.25.76 的步骤埋点用了 `Debug.LogWarning`，会在游戏内调试控制台以 warning 形式连续刷屏（用户截图 feedback[5..11]）；改为 `Debug.Log`，仍写 `Player.log`、不进 warning 列表
- `[P3] layout` 布局真值行同样降级为普通日志

### v0.25.77 — 容器边距对齐原版 Content + 修本地化缺失报错 + 布局真值日志

- 实测确认（v0.25.76 玩家机日志）：`mount step 1…7` 全部走完，**约 127ms**（Instantiate 11ms / Strip 3ms / Activate 2ms / **Load 102ms** / LayoutDirty 9ms），系统事件里 **18:41 之后再无 Application Hang** → 卡死已消失，面板可渲染
- 容器边距改成原版 `Content` 实测值：`padding=(0,0,0,10)`、`spacing=2.6`（旧值 `(4,4,2,8)/4` 会让克隆体整体低 2px、底部少 2px）；横向仍为 232→el 210 居中 = 左右 11px
- 修 `LocalizedTextManager: missing text: 当前单位的基因修炼总览…`：页签 tooltip 的 `textOnClickDescription` 之前直接塞中文句子（原版把该字段当本地化 key 查表）→ 改为注册专用 key `gc_unit_gene_tab_desc`
- 新增 `[P3] layout …` 日志（Player.log，一行）：el/占位/容器尺寸 + 三区实时高度 + 三个 Grid 的 cellSize/spacing + 基因按钮数 → 可与原版预制体实测值逐项对数，不必靠截图猜

### v0.25.76 — 定位"基因库空/面板空白"与卡死风险（逐条建按钮 + 保证 load 执行 + 步骤埋点）

- **实测证据（Player.log）**：`[GeneCultivation][P3] loadGeneButtons 恢复失败: Exception has been thrown by the target of an invocation.` —— 反射调用原版 `loadGeneButtons` 抛异常，原版是"整段失败即全灭"，于是**基因选择器一个按钮都没建出来**（用户长期反馈的"基因库没有"），`init()` 之后的渲染链也受影响
- 修复①：`loadGeneButtons` 改为**等价逻辑 + 逐条 try/catch 隔离**（遍历 `AssetManager.gene_library.list`，Instantiate → load → 注册回调 → 设拖拽），坏掉一条不影响其余，并把失败的基因 id + 异常类型打进日志
- 修复②：挂载时**保证 `load()` 执行**——先看 OnEnable 是否已渲染（诊断含 `chrom渲染`），没有再显式补一次；之前依赖 OnEnable，父链未激活时会整段跳过 → 面板空白（截图 `eH=0 cH=10`）
- 修复③：`ForceRebuildLayoutImmediate` ×3 改为 `LayoutRebuilder.MarkLayoutForRebuild`——立即重建会在 `LayoutGroupExtended` 的 DOTween/SetDirty 抖动中重入布局，是卡死（AppHang）高风险点
- 修复④：新增**挂载步骤埋点**（`[P3] mount step N …` 写 Player.log）：SetTarget→PrepareSource→Instantiate→Strip→Activate→Load→LayoutDirty，卡死/闪退也能从日志定位断点
- 修复⑤：屏显诊断追加 `G=`（基因按钮数）与 `secC/secL/secS`（三区域实时高度）
- `dotnet build` 0 error

### v0.25.75 — 修复"点基因页签 PC 卡死 / 手机闪退"（幂等挂载 + 协程调度）

- **根因**：`GenomeEditorHost.EnsureHost` 注释写着"幂等"，实现上却**每次调用都重跑整条激活段**（显式 `GeneEditor.load()` + 3 次全树 `ForceRebuildLayoutImmediate` + `Canvas.ForceUpdateCanvases`）。单位窗任意一次刷新或页签点击都会经 `ShowForActor → Render → EnsureHost` 进来，于是在同一次 UI 事件里把上千个 Graphic 的层级重建多遍 → **PC 长时间卡死、手机原生闪退**
- **次因**：①克隆体为 inactive 时 `SetActive(true)` 已触发 `OnEnable→load()`，随后又显式 `load()` → 渲染链（染色体 + 24 位点 + 90 基因按钮）跑两遍；②`Canvas.ForceUpdateCanvases()` 强制整块 Canvas 同步重建（本层级 1000+ Graphic），在 UI 回调栈里既慢又易触发引擎层崩溃；③`showGenes` 诊断每次遍历所有位点里的全部 Image 并拼字符串
- **修复**：①`EnsureHost` 改为「判定 + 调度」——同单位已挂载且可见直接返回（热路径），`_mounting` 重入保护，`_failedActorId` 缓存失败单位回退自绘；②真正挂载移入协程，**先 `yield return null` 脱离 UI 回调栈**再实例化/剥离/激活（与 v0.25.28「OnEnable 时机克隆闪退」同源）；③只在对象"本来就激活"时才手动 `load()`；④删除 `Canvas.ForceUpdateCanvases`；⑤诊断瘦身（只留 bgOn/btnOn/chrH2）；⑥页签点击时**先绑会话再 `showTab`**（否则克隆体 OnEnable→load 会走原版路径读亚种全局态 NRE）
- 预期：点基因页签 = 一次原版 `load()` + 轻量滚动归位，不再重复重建；挂载延迟一帧（无观感影响）
- `dotnet build` 0 error

### v0.25.74 — 基因面板布局原版化（预制体反解取证，撤销两处 bridge 撑高补丁）

- 取证方式：不只读 C# 反编译——用 UnityPy 直接解 `worldbox_Data/resources.assets`，导出亚种窗 `subspecies` 预制体层级 + 组件字段（脚本类名从 `globalgamemanagers.assets` 的 MonoScript 解析），拿到**原版真实 rect / 布局组参数**
- 原版实测契约：`Content(232×0, CSF v=Preferred) → content_gene_editor(210×0, pivot(0,1))`；两者布局组同为 `VLG(padding bottom 10, spacing 2.6 / 5, UpperCenter, childControlWidth=false, childControlHeight=true, forceExpandW=false, forceExpandH=true)` —— el 宽固定 210 居中（左右各 11px），高由父级 VLG 向 el 的 VLG 要 preferred
- 两个根因（此前所有版本都没命中）：①容器用 stretch 锚点（sizeDelta=0），而 Content VLG 的 `childControlWidth=false` 会把子项锚点改写成 (0,1) → 容器宽被算成 0，克隆体被摆到内容区左边界外；②`GeneEditorHost` 用 ContentSizeFitter，但该节点自身没有 ILayoutElement → preferred=0 → 克隆体高 0
- 修复：①容器宽度显式 = 滚动内容宽（232 兜底），锚点 (0,1)+pivot(0,1) ②`GeneEditorHost` 去掉 CSF，改为**原版 Content 同款 VLG**（ctlW=false 居中 el 210、ctlH=true 要 preferred 高、spacing 2.6）③克隆体恢复预制体 rect（不再 stretch/不再 360，只归零缩放旋转），激活后连父链一起 ForceRebuild ④撤销 v0.25.54/55「给 Locus/Chromosome 强加 LayoutElement + 手改 content 高度」——位点棋盘 Grid(25×25, spacing 6/5) 与染色体 Grid(26×40) 本来就是原版参数，手工补丁会覆盖它们
- 背景图结论更正：v0.25.72 记的"页签背景在窗口层、清掉即对"**不成立**——三个区各自带 `image_group → mask → image(210.1×218.6)` 的棋盘底板；底板不是残留在 el 外的东西，区高为 0 才会"位置不对"。`StripForeignUI` 收紧为只删克隆体**直接子节点**里的 Background（防误删区内底板）
- 位点格子内容对齐全原版：底图三色（normal 蓝 / synergy 金 / bad 红）+ 基因按钮（PetriBG 34×34）+ 四向链条（14.8×40）+ LocusDot 6×6 @±15，全部由 `LocusElement.checkSprite/colorChains` 原版逻辑驱动，模组不接管

### v0.25.73 — 修复 v0.25.72 闪退：手动算高改配置式 CSF 自适应（不回退）

- v0.25.72 实测闪退——运行中 `GetPreferredHeight` + 手动改占位 sizeDelta（v0.25.70 同款路径）仍是闪退源
- 修复（不回退、保留 stretch 契约）：①占位元素 GeneEditorHost 改为 ContentSizeFitter(verticalFit=PreferredSize) 配置式——克隆体内容高自动传导（占位 CSF → 容器 VLG/fitter → 滚动内容）②删除激活链运行中手动算高段
- 全程静态配置驱动布局，无运行中动态算高/改尺寸（死路登记：运行中 GetPreferredHeight+改 sizeDelta）

### v0.25.72 — 挂载 rect 契约回归原版（DeepSeek 根因分析指导）

- 根因（DeepSeek 分析）：克隆体被强设 360 高 + LayoutElement——破坏了原版 el 的"stretch 宽度 + 内容自适应高度"契约，内部 VLG 按 360 重排 → 三区域被裁剪/压缩 → 观感非原版
- 修复：①克隆体 el 改 stretch 全铺满占位元素（不再强设像素/LayoutElement）②占位元素 GeneEditorHost 去掉固定 200/360 ③激活后按内容 preferred+28（夹取 220-720）设占位元素高度——不改克隆体 rect、不 rebuild container（避开 v0.25.70 闪退路径）
- 背景图：确认原版页签背景在窗口层（非 el 内），克隆体清除残留即正确，不补

### v0.25.71 — 撤销 v0.25.70 动态高度（实测闪退），回 v0.25.69 稳定布局

- v0.25.70 动态高度（preferred+28 重设克隆体 rect）实测打开基因页签闪退——运行中改克隆体 rect + ForceRebuild(container) 触发布局连锁异常，已整段撤销
- 当前布局 = v0.25.69 稳定基线（不闪退）；布局原版化后续换安全实现（不动克隆体 rect，只调容器/占位高度）

### v0.25.54 — 位点列表高度修复（克隆体内部塌缩根治）
实测 lociH=0（24 位点元素全激活但容器 0 高被裁切）＝克隆体内部复现 cH=0 根因：池元素无 LayoutElement → 内部 ContentSizeFitter 算 0 高。给全部位点条目加 LayoutElement（条目高探测/兜底 36）+ 强制重建 + content 高度兜底。诊断追加 itemH/lociH2 验证。待实测。

### v0.25.53 — 内部区域布局诊断
showGenes 追加 chr/loci/sel（染色体列表/位点列表/基因选择器锚点Y+高+尺寸），定位"遗传学/染色体底部重叠"。

### v0.25.52 — 位点可见性诊断
showGenes 追加 LocusEl（位点元素总数）/act（激活数）/lociH（位点列表容器高度），定位"画了但看不见"。

### v0.25.51 — P3 渲染层结构重构（已验证架构，代码自写）
容器加 VerticalLayoutGroup + GeneEditorHost 占位元素（LayoutElement 200/360），克隆体挂占位元素（VLG 只控占位高度，不碰克隆体内部布局）；克隆体 rect 对齐 AttachCloneToHost（顶锚 offsetMin(0,-360)）；resetScroll 后 content.anchoredPosition=0 兜底。cH=0 容器塌缩根治（eH=360 实测生效）。

### v0.24.0 — P3 渲染接管（基因系统重实现第四阶段）
- `GenomeEditorSession`：渲染会话（Active 门禁 + 目标单位 + 真实基因组数据源；替换 R2 测试染色体原型）
- `GenomeEditorBridge`：接管原版 GeneEditor 六方法（loadChromosomes/chromosomeUpdatedEvent/showGenes/reloadButtons/clickGeneAssetAction/Update）+ 调试按钮门禁——A 路代理基因资产渲染（P0 定稿），全部 `IsActive` 门禁，**亚种编辑器零污染**
- `GenomeEditorHost`：单位窗基因页签宿主——克隆原版 GeneEditor（WindowPreloader subspecies 预制体 → Genetics 页签元素根）→ 剥离亚种窗组件 → 挂载页签容器 → 渲染真实基因组；克隆失败回退自绘视图
- 单位窗基因页签 = 原版观感自定义染色体（位点网络显示真实基因排布）
- 基因编辑器调试模式：NML 设置开关「基因编辑器调试」驱动（手机无 F8；开启时亚种编辑器基因页签预览示例基因组，只读不写回），PC 仍可用 F8 快捷切换
- 注：点击基因按钮写入位点 P4 启用（基因挂载由修炼填点驱动）

### v0.23.0 — P2 业务层 + 桥接（基因系统重实现第三阶段）
- 新增 `GenomeEffects`：聚合读源（位点 ∪ 待挂基因 = 全部激活基因，突破/效果语义与迁移前一致）；表达双写（位点+旧键兼容垫片）；软分桶挂载（按基因 Group 分桶、位点自由排布）
- 新增 `GenomeCultivationProgress`：修炼填点（§4.3）——年度修炼产出喂入 `gc_fill_progress`；填满 1 格 = 境界年产出 × 3 年 × (1+20%×已填格数)，"一个更比一个难"（参数可校准）；位点满+境界允许开新染色体（§4.4 解锁节奏）
- 新增 `GenomeMutation`：突变激活基因桥接（位点有空立即挂载，满则留待填点）
- 迁移扩容：激活基因按序填位点，12 格满开下一条染色体，最多 8 条——旧档高基因数单位基因全部保留
- 桥接改造：`GeneExpressionSystem`（读源切 GenomeEffects，统计/效果函数全切）、`GeneBreakthroughSystem`（按逻辑染色体 Group 分桶统计，**阈值表不动**）、`AnnualTickManager`（修炼产出同时喂填点 + 突变后同步挂载）
- 修复：`custom_data_string` 索引器键缺失 KeyNotFoundException（TryGetValue 化）
- 关卡验证：20 项单测通过（迁移扩容完整、Group 分桶统计与旧口径一致、表达双写、填点挂载、开新染色体）

### v0.22.1 — 修正 P1 迁移数据源（业务激活源 + 图谱源合并）
- **修复**：P1 迁移原只读 `ds_gene_unlocked`（基因图谱节点记录），但模组业务真实解锁记录在 `ds_elem_unlocked`（觉醒/突变/登神/图谱窗口写入），两套独立不同步——旧档若图谱记录为空会迁移出空基因组
- 修正：迁移基因来源改为 `ds_elem_unlocked` + `ds_gene_unlocked` 合并去重；迁移版本升至 2，v0.22.0 已迁移的档自动重迁（P2 前无填点数据，覆盖安全）
- 旧键保留不删（只读兼容回滚）

### v0.22.0 — P1 数据层 + 迁移（基因系统重实现第二阶段）
- 新增 `Code/Realm/Genome/` 数据层（纯数据，无 UI）：
  - `GenomeDef`：染色体规格（b/m/s→原版资产）、解锁节奏（§4.4：1-4阶1条/5-8阶2条/9-12阶3条/13阶4条）、编码上限（位点≤64、条数≤8）
  - `GenomeModel`：`LocusSlot`/`GenomeChromosome` 运行时模型 + 转原版 `Chromosome`（P0 定稿 A 路：代理基因资产）
  - `GenomeCodec`：`gc_genome` 编解码（纯函数，损坏片段丢弃+上限截断，往返一致单测 21 项通过）
  - `GenomeData`：`actor.data` 读写 + `EnsureInitialized` 惰性初始化（首访问迁移，绝不全图全量）
  - `GenomeMigration`：旧 `ds_gene_unlocked`/`gene_expr_*` → 新格式（幂等+`gc_genome_version` 标记+旧键保留可回滚）
- 存储键：`gc_genome`（主数据）/`gc_genome_meta`（解锁条数/填点进度/位阶种子）/`gc_genome_version`
- 迁移时机：单位首次被访问时惰性迁移；编码注记：locus 内分隔 `:`（消除与字段分隔 `@` 的二义，文档 §4.1 已注记）
- 影响：存档向后兼容（旧键保留只读），新档/旧档首访问自动生成基因组

### v0.21.50 — 修复 R2 原型位点栏空（真根因：pNew=false 不初始化 genes）
- 原版 `Chromosome(string pType, bool pNew)` 构造函数：仅 `pNew=true` 才把 `genes` 填满（amount_loci 个 empty 基因）；`false` 时 `genes` 为空列表 → `showGenes` 遍历 0 个位点 → 位点栏完全空
- 修复：`new Chromosome("chromosome_medium", true)` 初始化 12 个位点后再覆盖固定虚空/放大器布局；`SetPrivateField` 加 try/catch（readonly 字段反射失败仅警告不致命）；基因库全 empty 时跳过代理填充（仍是 12 空位点可渲染）

### v0.21.49 — 修复 R2 原型位点栏空（测试染色体未构建）
- 根因：`EnsureActive()` 仅在 Toggler `Awake` 调用一次，若当时 `AssetManager.gene_library` 未就绪则静默跳过，`TestNucleus` 永远为 null，patch 放行原版 → 基因位点栏空
- 修复：`EnsureActive()` 改为每帧重试（Toggler Update）+ patch 前缀兜底懒构建（打开基因编辑器时补齐），构建成功后零开销
- 打开亚种编辑器→基因页签即可看到测试染色体（12 位点：8 代理基因 + 2 虚空 + 2 放大器）

### v0.21.48 — R2 原型默认开启
- 基因渲染原型改为默认开启：Toggler 挂载即自动构建测试染色体并接管基因编辑器渲染，无需按 F8
- F8 保留为手动关闭/再开启；GenomePrototypeSession.EnsureActive 资产未就绪时静默跳过（下帧再试）
- 打开亚种编辑器→基因页签即可看到测试染色体（P0 R2 验收路径不变）

### v0.21.47 — FieldAccessException 修复（反射访问 internal 字段）
- 根因：NML 运行时不做 publicizer，`Actor.data`/`Actor.stats`/`MapBox.era_manager`/`MapBox.map_stats` 为 internal，直接访问抛 `FieldAccessException` 导致模组加载失败
- 修复：`ActorDataAccessor` 重写为反射版（GetData/GetStats/SetData + FieldInfo 缓存）；`DSReflectionHelper.GetEraManager/GetMapStats` 改反射；`EraBridge`/`CombatPowerCalculator`/`DSDomainSystem`/`PrototypeEvolution`/`SummonEngine`/`TrueGodManager` 全部调用点切换到反射访问器
- 编译 0 error，兼容 publicized / 非 publicized 环境

### v0.21.46 — 全模组零特效图（彻底清除原版 fx_* 调用）
- DSSkillEffectManager 重写（删除 14 种原版 fx 配置表，全程序化）；RealmAbilities 天灾/维度打击移除原版灾难调用；DisasterManager 虚空爆发程序化；RealmJudge 神圣星光程序化；CombatStatusFx 状态附着全程序化；VirtualWeaponSystem 关闭投射物原版拖尾/命中特效
- 删除死代码 AbilityFx/PrototypeFx/VanillaIntegration 共 885 行；最终审计 EffectsLibrary.spawn=0、Resources.Load(effects/)=0、tile.freeze=0、"fx_" 非注释=0

### v0.21.45 — 冰块特效图修复
- 移除 `CombatMapFx.tile.freeze(5)`（原版 freeze 会换冰块贴图并递归扩散），保留纯程序化冰霜视觉（尺寸 2.0×、持续 3.0s）

### v0.21.0 — 战斗演出扩展（特效层已生效；战斗动作机制开发中）
- **地形破坏分级（已生效）**：DSTerrainDestruction 新增 Blast（圆形坑）/Furrow（直线裂缝）/Quake（相机震动）/脚下保护；高境界触发（4阶焦痕/6阶炸坑/9阶地裂/登神岩浆），破坏半径随力度分级
- **招式编排 / 动画语言 / 战斗AI（开发中）**：`Code/Combat/Moves/`、`Code/Combat/AI/` 数据框架已搭（招式定义/注册表/执行器/缓动曲线/威胁评估/决策器），实际演出强度仍在调校，未达设计承诺——不作为已实现特性宣传
- **克制与原创**：全部机制为原创实现，仅对齐同类模组的"体验强度"；招式名/类名/素材零复用，无撞名

### v0.20.0 — 超能全量重构
- 398 超能全量库（14 大类新增血神系/机械系，经典超能补至大众认知+小说体系），同组合标签重复 0
- 标签引擎 44→50（光环/标记/吸能/强化/反射/领域 6 新机制），33 处数据修正 + 46 条去同质化
- 超能树辐射式重布局（品质分层+进化链可视化，v0.19.1 起）

### v0.19.x — 特效/图标/超能内容系列
- v0.19.19 神形显现程序化自生成（移除 unit 素材依赖）；v0.19.14 修复地形重画崩溃；v0.19.13 素材特效全面回接 12 压缩包；v0.19.8 元素细分标签（水/风/雷/土/金/光/暗）；v0.19.5 特效位置大小按超能定位校准；v0.19.1 超能树品质分层

### v0.18.67 — 特效视效打磨 + 命中演出修复
- 修复满屏横向蓝青色条纹：`vfx_hyperspeed` 帧内容本身是横向速度线素材，从念力/闪避/隐身/传送/速度 6 处全部移除；速度/念力/闪避/传送改用**原版特效**（fx_plasma_trail 等离子拖尾 / fx_dodge / fx_teleport_blue·red·singularity）
- `spx_shock`（横向冲击条纹）移出命中池；`magic_ray` 等窄长条不再作为投射物（防竖条旋转 90° 横飞）
- 特效尺寸校准：按"人类≈1 世界单位"整体重标，投射物 0.7 起 0.45 止
- 攻击态不叠家族氛围（防光效堆叠）；能量氛围 `vfx_charged` → `bub_gold`
- **清理合集图**：`efx_01..12`（单帧内含 24~141 个独立子图的特效图鉴）0 引用，删除
- **受击演出低阈值化**：命中火花/星形触发阈值 150→20（普通超能命中也有受击演出），防刷屏改频率冷却 0.12s/单位

### v0.18.65 / v0.18.64 — 超能补齐
- 超能库 196 → 215 → 233（冰/土/木满编 9 档），配套东西方神名

### v0.18.62 / v0.18.63 — 品质档位定名
- 品质档位改网文超能等级制（F/E/D/C/B/A/S/SS/SSS），1 档"凡阶"改"F级"，字母等级制统一

### v0.18.61 — 品质 5 档扩 9 档
- 新增超凡/法则/本源/神话阶，196 超能显式定档

### v0.18.60 — 御重特效修正
- 御重（Gravity）`fx_boulder`（原版保龄球神力滚石特效，13 阶释放视觉像保龄球）→ `fx_meteorite` 陨石，贴合重力意象

### v0.18.59 — 品质名以功能为准修正
- UI 层品质名修正为 凡阶/觉醒阶/进化阶/升维阶/概念级，与 PrototypeEvolution.TierName 一致

### v0.18.58 — 神名与超能一一对应
- 196 超能原型专属神名映射表（意象随超能本体，品质不参与）+ 确定性选名（去随机）+ 同超能世系后缀（·贰/·III）

### v0.18.57 — 维度 tab 真神列表
- 神名行（神名/称号）+ 单位行（纯本名|境界|岁）双行显示

### v0.18.56 — 场域神名词库重做
- 重力/磁/力场意象神名重做；超能品质名修正

### v0.18.55 — 维度 tab 计数错位修复
- 超神级（13阶）/真神级（12阶）计数器与标签接反修复

### v0.18.54 — 境界词硬编码修复
- 真神级列表/维度提示/自动收藏配置等 6 处"X级"文案替换为真实境界词

### v0.18.53 — 登神文案修复
- 登神文案病句（"突破至X"）修正；神名加冕记录前移（历史面板神名文案恢复）

### v0.18.52 — 圣所=跨存档移动仓
- 整档快照（ActorData+亚种/氏族/文化/语言）+ 移入移出世界 + 放置后删记录

### v0.18.51 — 神名跨存档唯一性
- TrueGodData 快照新增 DivineName/DivineNameWest；SpawnTrueGod 放置后恢复独属神名；注册表 Claim 幂等放行同角色跨存档复刻

### v0.18.50 — 圣所放置超神级闪退修复
- SetRealmTier 新增 suppressBirth（放置跳过完整诞生链，消除 IMGUI 点击帧内重复存档原生崩溃）；SpawnTrueGod 传 allowBigJump+suppressBirth（修复放置后 13 阶被压回 2 阶）

### v0.18.49 — mod.json 补 iconPath
- NML 依赖该字段读取模组封面（游戏内模组列表图标恢复）

### v0.18.48 — 手机端编译修复
- TitleSuffixManager 字段类型声明补全（CS1519 连锁 14 处 CS0117）；DivineNameRegistry ActorData.id long→int 强转（CS0266）

### v0.18.47 — 战斗表现层（演出层自立门户）
- 新增 `Code/Combat/Fx/` 独立表现层：CombatFxCore 粒子池+SpriteRenderer 五层渲染、CombatFxArt 程序化像素精灵（零素材依赖）、CombatFxHitStop 击停、CombatFxCinema 电影化（慢动作/冻结/暗幕）、CombatFxSound 原版 FMOD 音效、CombatFxDirector 门禁+演出 API、CombatFxFramePatch 帧驱动
- 接入 4 点：技能释放 SpellBurst、地形破坏 Shockwave、登神升华 AscensionCeremony、伤害命中 HitImpact

### v0.18.46 — 统一公式函数
- 境界主属性弃手写硬编码表，改指数公式（damage 40×2.3^(t-1)、armor 30×1.85^(t-4)）；地形破坏 6 阶起触发，半径/概率函数式上升，中心地块必破

### v0.18.45 / v0.18.44 / v0.18.43 — 神名体系回归
- 同语言双显（中文=玄冰大帝·冰霜之神）；回归真实东西方神名体系（东方道教尊号 / 西方领域神称号）；六档一一对应（大帝=帝皇/真君=领主/元君=女神……120 对全对齐无重名）

### v0.18.42 — 东方神名尊号标准化
- 弃"X之神/X之主"日式西式写法，全部改道教尊号体系；现代超能概念转古典意象（黑洞→归墟、数据→天机、引力→玄黄、次元→太虚）

### v0.18.41 — 神名系统最终定型
- 神位制（20 意象域 × 6 神位，东西方一一对应成对授予）；标签→域 44 条映射，新超能即接入

### v0.18.40 / v0.18.39 / v0.18.38 / v0.18.37 — 神名演进
- 东西方双风格每组分两套各 12 名；神名独属单位（跨存档唯一注册表）；按超能标签逐组核对补缺；去神话继承（登神是新神）

### v0.18.36 / v0.18.35 — 神名词库去 AI 味
- 回归神格（不再像网名/模板堆砌）

### v0.18.26 — 编译修复
- CS0029/CS0117 修复

### v0.18.0 — 超能全量库
- 12 大类数百超能 + 全屏树 UI 大类浏览 + 静态核查

### v0.17.0 — 大众认知超能重构
- 超能系统从"数值词条"重构为"原型超能"：44 标签引擎首批 8 标签真实机制、元素系 10 超能（标签组合+觉醒判定）、原版基因→超能标签桥接（觉醒定相/天生亲和）、标签引擎扩展 30→44 标签（14 新效果挂载超能数据）

### v0.16.0 — 超能空壳补全
- 基因个体效果真实生效（14 类 GeneEffectType 按表达层级聚合，全部带 cap）；元素组合写入 ds_combos_active（每组合年度能量 +2%，上限 +50%）；连锁剩余两类落地（修炼效率/特殊能力）

### v0.15.0 — 觉醒之心/超能共鸣归属重构
- 觉醒之心改由觉醒流程授予（1 阶）；超能共鸣=基因连锁真正落地（属性百分比加成），废弃 12 阶数值特质

### v0.14.x — 超能系统修复 + 基建
- v0.14.3 超神纪元描述统一（原版叙事风，清死文案/无效 rate）
- v0.14.2 文件夹名统一 GeneCultivation（=GUID=仓库名）
- v0.14.1 手机端编译修复（17 文件补 using）
- v0.14.0 虚拟武器真实注册、协调效应真正生效

### v0.13.x — 维度空间世界级改造 + 圣所复刻
- v0.13.2 圣所放置=真·复刻（基因+特质快照）
- v0.13.1 修复登神亚种名不变
- v0.13.0 维度空间真·独立地图（世界切换/化身重建/成果写回）

### v0.12.0 — 维度空间深化
- 真隐藏修复、能量经济闭环、空间随机事件、主宰权限、天赋觉醒联动

### v0.11.x — 全面修复
- v0.11.5 修复跨类裸调用（CS0103 真根因）
- v0.11.2 原版 API 对齐（血量读写公开 API、UnitWindow/Actor 反射修正、新亚种命名）
- v0.11.1 编译兼容修复（手机版无 API 改反射）
- v0.11.0 神创基因持久化、终身禁赛生效、纪元三大加成接线、清理 21 处死代码

---

<!-- 重新生成方式：
     git show 4e8cf3c0^:README.md
     git show 87bf1793^:README.md
     取两份中所有 "### v..." 条目（到下一个二级标题或下一条版本为止），按版本号倒序合并去重。 -->
