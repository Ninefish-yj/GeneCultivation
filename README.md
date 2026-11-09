### v0.43.0（2026-11-09）— 基因数值放大 + 元素伤害联动

**玩家反馈回应**：之前基因只是被动小补丁，玩家吐槽"原来是标签啊，我还以为有特殊联动技能"。这次把基因从"小补丁"升级成"build核心"。

**数值权重放大 3~5 倍**
- 单个基因属性加成大幅提升：攻击 +12/级、生命 +120/级、速度 +8/级、护甲 +10/级
- 总上限同步提高：攻击 30→150、护甲 20→80、生命 400→2000、速度 12→50、智力 15→60
- 等级差距拉开：Ⅰ级 = 基础值 50%，Ⅳ级 = 基础值 250%（一个Ⅳ级顶 5 个Ⅰ级）

**新增：基因元素伤害联动**
- 攻击者的主元素系 = 他身上最强的本质基因系（和命中特效用同一套判定）
- 这个系的基因等级越高，所有攻击伤害越高：
  - Ⅰ级基因 → 伤害 +10%
  - Ⅱ级基因 → 伤害 +25%
  - Ⅲ级基因 → 伤害 +45%
  - Ⅳ级基因 → 伤害 +80%
- **玩法意义**：玩火系 build 就全堆火基因，伤害拉满；玩治疗就全堆水+愈基因——基因选择开始真正影响战斗体验，不再是随便挂几个凑数的标签

**代码重构**
- GeneStatBonus.BaseOf 从 138 个硬编码 case 重构成「类型分组 × 等级倍率」，后续加新基因不用再写一堆 case

---

### v0.42.0（2026-11-09）— 全量基因分级重构（34种×4级=138个基因）

**基因分级体系（参考原版基因编辑器）**
- 原来 34 种基因（火/水/风/雷/冰/土/木/光/暗/金/自然/精神/时空/生命/死亡/星辰/血族/神话/兽化/命运/召唤/强化/击/溅/灼/蚀/控/御/避/愈/反/摄/召/域），每种各分 **Ⅰ/Ⅱ/Ⅲ/Ⅳ 四级**
- 总基因数：**34 × 4 + 2 特殊 = 138 个**
- 等级效果倍率：Ⅰ级 50%、Ⅱ级 100%、Ⅲ级 160%、Ⅳ级 250%
- **原版风格**：全部 `GeneUnlockType.None`，基因编辑器里直接选，没有解锁条件

**基因联动数值互转系统**
- 基础属性按 **15% 转化率** 循环互转：
  血量 → 蓝量 → 盾量 → 攻击 → 血量
- 改任何一个属性，其他三个会自动联动转换

**同步修复**
- 所有引用旧基因 id 的地方（GeneStatBonus / GeneLibraryRegistrar / GeneComboBus / TitleSuffixManager）全部改成新分级版本
- 清理死代码：ActiveSkillBarHud.cs、空的 DimensionRealmManager.cs
- 修复战斗状态字典内存泄漏（CombatMoveDirector._lastMove、AnnualTickDriver._lastDamagedTime/_lastKnownHealth）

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

## 一、玩法概览 / Feature Overview

### 1. 超能体系
- **398 个超能**，分 14 大系（元素 / 自然 / 精神 / 时空 / 光明 / 黑暗 / 生命 / 死亡 / 强化 / 星辰 / 血族 / 神话 等）
- 觉醒时按**基因亲和**加权抽取，品质 F~SSS 共 9 档
- 每个超能终身锁定，随境界进化

### 2. 原素基因
- **35 个原素基因**（22 本质 × 13 机制），挂在**原版染色体**上，随原版基因一起遗传
- 主导原素决定该单位的战斗演出配色与形态

### 3. 境界（1~13 阶）
| 阶 | 阶段 | 解锁 |
|---|---|---|
| 1-3 | 初醒 → 成式 | 基础能力、原素基因表达 |
| 4-5 | 觉醒 → 驭场 | 强调记号、地面纹章（5 阶起） |
| 6-7 | 驭场 → 固形 | **场域法阵（6 阶解锁）** |
| 8-10 | 固形 → 破界 | 碎裂层、冲击波环 |
| 11 | **登神** | 常驻法阵、可越水/岩浆、免疫溺水/灼烧 |
| 12 | 真神 | **可摧毁建筑**、大型冲击波 |
| 13 | 超神 | 压暗 + 轻震 + 可召唤天灾（仅敌对目标） |

- 境界压制、能量抗伤、神名（每个超能对应固定神名）
- 11 阶起自动把脚下的水/岩浆静默抬成陆地

### 4. 战斗演出（全程序化，零外部素材）
- **13 阶 × 7 形态**编排（轻击 / 重击 / 突进 / 斩击 / 远程 / 领域 / 终极）
- **12 大类 × 13 阶 = 156 条本命技**：AI 按敌对目标施放；操控单位时可用底部技能栏（1~7 键）手动施展
- **超能 × 阶位专属签名** + **16 小类第二层图元**
- **13 种场域纹章**（m1~m13），按阶位轮换（6~8 → m3，9 → m5，10 → m10，11 → m11，12 → m12，13 → m13）
- 命中天灾（11 阶以上终极技）：火/土/金 → 原版陨石；雷/光 → 原版闪电（仅对敌对目标）
- 地形破坏：**按特效纹理 alpha 遮罩**、连通化、默认保护建筑（12/13 阶例外）

### 5. 常驻表现（被动，静默不闪）
- **环绕光点**：3 个光点绕身旋转（半径 0.52~0.62 格），常驻
- 脚下细环 + 背后常驻法阵（11 十二芒星 / 12 双环符文带 / 13 十六芒三环）
- 身体泛光、自愈式补挂（1.5 秒内自动恢复）

> 被动 / 主动 / 受击是三条独立通道：
> 被动=常驻环绕与法阵；主动=施法组合（纹章+焦点+收束环+光柱）；受击=地面裂纹+焦点+一圈冲击波+少量碎屑。
> 三者**不共用同一套特效**，也不再使用白闪、放射白线、网点底纹。

### 6. 其他系统
- 跨存档**圣所**、神系回归池（超神陨落自动归位）
- 维度增益空间（纳入即生效，不切地图）
- 天劫、异象、失控指数、能量潮汐
- **RankKing 排行榜**：1~11 阶战力年度结算，每阶第一获得「X级之王」称号
- 虫族模组兼容：四条进化支线、换种族保留名字、虫母不换种族；
  对「重构版」虫族用**资产池兜底**（按血量分 10 档），不依赖固定 id

---

## 二、安装 / Installation

1. 安装 **WorldBox 0.51** 与 **NeoModLoader**
2. 把 `GeneCultivation` 文件夹放进 `worldbox/mods/`
3. 启动游戏，在「模组」中启用；配置在 **设置 → 模组配置**

无需额外依赖；**不含第三方 DLL / 素材**。

---

## 三、配置 / Configuration

游戏内：设置 → 模组配置（34 项）

| 分组 | 配置项 | 默认 |
|---|---|---|
| 显示 | `EnableTitleSuffix` 称号与境界装饰 | 开 |
| 显示 | `EnableUnitAura` 常驻浮光 | 开 |
| 显示 | `EnableRichFx` 丰富特效模式 | 开 |
| 显示 | `MagicCircleStrength` 法阵强度 | 1.0 |
| 显示 | `UiFontScale` 界面字号 | 1.0 |
| 修炼 | `DifficultyScale` 难度倍率（0.5~3.0） | 1.0 |
| 修炼 | `CultivationRateMultiplier` 修炼速度倍率 | 3.0 |
| 修炼 | `MortalAwakenChance` 凡人觉醒概率 | 0.01 |
| 修炼 | `MaxAwakenedRatio` 觉醒者占比上限 | 0.1 |
| 修炼 | `EnableAutoCultivation / Awakening / Breakthrough` | 开 |
| 修炼 | `EnableAnimalAwakening` 动物可觉醒 | 开 |
| 修炼 | `EnableZergAwakening` 虫族可觉醒 | 开 |
| 战斗 | `EnableRealmSuppression` 境界压制 | 开 |
| 战斗 | `EnableEnergyAbsorb` 能量抗伤 | 开 |
| 战斗 | `EnableGlobalHealthSuppression` 战斗中压制外部治疗 | 开 |
| 灾变 | `EnableDisasterSystem` | 开 |
| 灾变 | `EnableVoidRifts` 虚空裂隙 | 开 |
| 灾变 | `LavaCoolYears` 岩浆冷却年数 | 2.0 |
| 灾变 | `TurbulenceDecayRate` 能量湍流衰减 | 5.0 |
| 宗门 | `EnableSectSystem` | 开 |
| 圣所 | `AutoSanctuaryOnOvergod` 超神自动入圣所 | 开 |
| 收藏 | `AutoFavoriteTier8~13` | 10 阶起开 |
| 调试 | `EnableVerboseLog` / `EnableGeneEditorDebug` | 关 |

---

## 四、开发者 / For Developers

### 构建
```bash
dotnet build GeneCultivation.csproj -c Debug      # 期望 0 error
```
运行时依赖 Harmony / Newtonsoft.Json / UnityEngine，由 WorldBox 与 NML 提供。

### 结构
```
Code/
  Combat/        战斗编排、FX、地形破坏（CombatBalance 为统一数值表）
  Compat/        外部模组兼容（Zerg / Worldfall / AssetLibrary 空键守卫）
  Data/          存档字段、基因、境界数据
  Realm/         境界判定、技能表、突破演出、飞行
  UI/            面板与本地化
  Patches/       特质同步等 Harmony 补丁
GameResources/   贴图（图标/面板/法阵可替换图）
Locales/         cz.json / en.json
```

### 发布脚本（SSH，无 token）
```bash
./release.sh patch            # 0.31.0 → 0.31.1
./release.sh minor            # 0.31.0 → 0.32.0
./release.sh major            # 0.31.0 → 1.0.0
./release.sh patch notes.md   # 附带更新条目
```
- 自动改 `README.md` / `mod.json` 版本 → 提交 → 推送（最多 3 次，被拒先 rebase）→ 打包
- `push.ps1` 为 Windows 等价脚本
- 凭据走 `~/.ssh`，脚本内**不含任何 token**

### 版本号规则
| 段 | 含义 | 例 |
|---|---|---|
| 主版本 | 存档/接口不兼容 | 0.31.0 → 1.0.0 |
| 次版本 | 一批新功能 | 0.31.0 → 0.32.0 |
| 修复号 | 只修 bug / 调数值 | 0.31.0 → 0.31.1 |

---

## 五、近期更新 / Recent Changelog

> 完整历史见 `git log`（v0.1.0 起 400+ 条）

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

### v0.31.0 — release.sh 语义化版本自增
`patch / minor / major` 或显式 `x.y.z`，自动写入 README 与 mod.json。

### v0.30.9 — 移除贴图抬升通道
不再写 `move_jump_offset` / `position_height`，修复"贴图与实体偏移"。

### v0.30.7 — 去掉网点底纹
满屏圆点底纹停用，集中线收短。

### v0.30.5 — 突破演出按阶位给含义
1-2 火花 / 3-4 双环 / 5-6 纹章 / 7-8 碎裂 / 9-10 集中线 / 11 光柱 / 12 风暴 / 13 天灾；同时修 12/13 阶法阵空白。

### v0.30.2 — 天灾不再打自己
天灾与本命技必须存在**敌对目标**才释放，落点为目标而非自身。

---

## 六、版权与素材 / License & Credits

- 代码以 **MIT** 协议发布（见 `LICENSE`）
- **复用原版 UI 组件与游戏素材**（如 `KeyValueFieldStats` 属性行 prefab），未直接复制第三方模组的代码或素材
- 战斗演出设计思路参考了公开的模组实践，均为自行重写实现
- 新增贴图见 `GameResources/`（自制 / AI 生成后手工修正）
- 特效全部运行时程序化生成（`CombatFxArt` / `CombatFxGlyphs` / `ElementTraceFx` / `PrototypeVariantArt`）
- 文本为原创撰写；引用《诗经》《周易》等公有领域典故不受限
- 不包含其它模组的文本、数值或配置

### 反馈与支持
- QQ 群：259800725
- 邮箱：faith202400@outlook.com

《超能协定》封底页展示的赞赏码为作者本人收款码，纯自愿支持，与模组功能无关。