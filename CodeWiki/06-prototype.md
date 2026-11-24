# 06 超能系统（图鉴）

> 超能是单位觉醒后终身锁定的「异能」。v0.50.0 起，旧的 398 原型体系已整体移除，超能身份直接就是图鉴条目 `sprite_XXX`，效果、代价、图元、演出全部来自同一条数据。

## 1. 身份与存档

- 存档键：`custom_data_string["ds_codex_ability"]`，值为图鉴 Id（`sprite_001` ~ `sprite_396`）；
- 附加键：`ds_codex_origin`（awakened/evolved）、`ds_codex_evolve_count`、`ds_codex_awaken_year`；
- 读写入口：[AbilityCodexIdentity.cs](../Code/Realm/AbilityCodex/AbilityCodexIdentity.cs)；
- **不再兼容旧存档**：旧的 `ds_prototype` 值不会被读取，旧单位在图鉴 HUD 中显示“未绑定”，年度补定相时重新抽取。

## 2. 数据结构

文件：[AbilityCodexTypes.cs](../Code/Realm/AbilityCodex/AbilityCodexTypes.cs)

```csharp
public sealed class AbilityCodexEntry {
    string Id;                 // sprite_001
    string Name;               // 中文名
    AbilitySeries Series;      // 12 系：Element/Beast/Body/Perception/Mind/Space/Time/Life/Death/Fate/Machine/Concept
    int Tier;                  // 1~9
    AbilityCostKind CostKind;  // 真实代价类型
    float CostValue;
    AbilityEffectKind EffectKind; // Damage/Dot/Heal/Shield/Buff/Debuff/Control/Summon/Move/Terrain/Utility
    AbilityFxPattern Pattern;  // Burst/Projectile/Field/Beam/Chain/Slash/Wave/Summon/Attach/Buff
    string Art, SecondaryArt;  // 主/副图元
    uint Rgb;                  // 颜色
    float Power, Radius, Duration;
    string StatusId;           // 附带状态
    string Mechanism, Scene;   // 机制与适用场景（详情窗展示）
}
```

数据规模：12 个 `AbilityCodexData.<Series>.cs`，每系 33 条，共 **396 条**，每系 1~9 阶：F~A 各 4 条，S/SS/SSS 各 3 条。

## 3. 查询与索引

```csharp
AbilityCodexDb.All;                       // 396 条
AbilityCodexDb.Count;
AbilityCodexDb.Get("sprite_012");         // 按 Id
AbilityCodexDb.BySeries(AbilitySeries.Fire);// 按系别
```

## 4. 结算管线

- 唯一施法入口：[PrototypeSkillTable.CastSpecific](../Code/Realm/PrototypeSkillTable.cs) → [AbilityCodexEffect.Cast](../Code/Realm/AbilityCodex/AbilityCodexEffect.cs)；
- 顺序：`AbilityCostEngine.Pay` → `AbilityCodexFx.Play` → `Execute`；
- `CastSpecific` 校验技能 Id 必须等于单位当前 `ds_codex_ability`，跨系/别人的超能无法施放；
- 玩家 HUD、AI、Worldfall 魔法面板共用这条管线。

### 4.1 代价账本与反噬（v0.59.38，《万物有价》落地）

文件：[AbilityCostLedger.Core.cs](../Code/Realm/AbilityCodex/AbilityCostLedger.Core.cs)（纯逻辑核）· [AbilityCostLedger.cs](../Code/Realm/AbilityCodex/AbilityCostLedger.cs)（Actor 侧）

- `Pay` 在即时代价（扣血/状态）落地后调用 `AbilityCostLedger.Charge` 记账；
- 14 种代价折进三个账户：**血肉**（Health/Blood/Soul/Lifespan/Time）、**心灵**（Memory/Emotion/Sanity/Freedom/Identity）、**感官**（Sense/BodyHeat/Environment/Fate）；
- 欠账档位：≥0.5 轻度反噬（浅层状态 45s）→ ≥1.5 深度反噬（深层状态 240s）→ ≥3.0 深度反噬 + 致命回索（血肉扣 5% 上限血 / 心灵 confused+cursed / 感官 cursed）；封顶 6.0；
- 衰减惰性结算：血肉 0.012/s、感官 0.016/s、**心灵永不衰减**（反噬律：不可逆——滥用心灵系超能的深档会被持续刷新，近似永久）；
- 反噬状态资产在 `DSStatusRegistry.EnsureRegistered` 注册（`ds_cost_flesh(_deep)` / `ds_cost_mind(_deep)` / `ds_cost_sense(_deep)`，浅层 modifier、深层叠双 modifier）；
- 生命周期：世界销毁 `CombatFxDirector.ClearAll` 清账；死单位由 `StaticDictionaryCleaner` 分片清走；无常驻 Update。

## 5. 觉醒定相

文件：[AbilityCodexAffinity.cs](../Code/Realm/AbilityCodex/AbilityCodexAffinity.cs)、[RealmJudge.Awakening.cs](../Code/Realm/RealmJudge.Awakening.cs)

```mermaid
flowchart TD
    A[AwakenMortal] --> B[AbilityCodexAffinity.RollForActor]
    B --> C[按阶位稀有度 × 基因亲和加权抽取]
    C --> D[写入 ds_codex_ability]
    D --> E[写 ds_codex_origin=awakened]
    E --> F[解锁本质/机制基因]
    F --> G[刷新基因连锁缓存]
```

- 一次定相，终身锁定；
- 稀有度：1 阶最常见，6 阶权重 0.005；
- 基因亲和：已解锁的本质/机制基因分别给候选超能 ×2.2 / ×1.6 权重；
- 本质/机制基因映射见 [AbilityCodexGenes.cs](../Code/Realm/AbilityCodex/AbilityCodexGenes.cs)：优先读设计表 [AbilityCodexGenes.Design.cs](../Code/Realm/AbilityCodex/AbilityCodexGenes.Design.cs)（396 条逐条精配，数据源 `AbilitySystemDesign/机制基因映射表.json`），未命中编号再走原启发式。

## 6. 进化

文件：[AbilityCodexEvolution.cs](../Code/Realm/AbilityCodex/AbilityCodexEvolution.cs)

- 同系内 1→9 阶（F~SSS）逐级晋升，目标 = 同系第一条阶位 +1 的条目；
- 条件：境界达标（3/5/7/9/11/12/13）、觉醒年限（2/5/10/20/30/45/65/90）、年度低概率；
- 成功写回 `ds_codex_ability` 并累计 `ds_codex_evolve_count`；
- 年度管线 `StepProtoEvo` 调用 `AbilityCodexEvolution.AnnualSweep()`。

### 6.1 多技能表（v0.50.2）

文件：[AbilityCodexSkills.cs](../Code/Realm/AbilityCodex/AbilityCodexSkills.cs)、[AbilityCodexSkillData.*.cs](../Code/Realm/AbilityCodex/AbilityCodexSkillData.Element.cs)

- **独立于 `AbilityCodexEntry`**：以 `sprite_001..396` 为键，一条超能对应 `CodexSkillSet`；
- 每组固定 3 段（`CodexSkillStage.Order` 1~3），含名称、描述、进化偏移、目标阶、境界/年限门槛与封顶标记；
- 另存七维度：被动、触发条件、连携对象/说明、机制读数；
- 数据由 `AbilitySystemDesign/机制基因映射表.json` 生成，12 系各 33 条，共 396 组；
- 查询 API：`Of(entry)` / `TryGet(id)` / `NameOf(entry, order)` / `StageAt(order)` / `StageForTier(tier)`；
- 三段表不只是图鉴文案：段位经 `AbilityCastContext.Stage` 参与战斗系数（伤害/时长/范围），并作为三段特效演出（`AbilityCodexFxSpecs.Of(id, stage)`）的取表键。

### 6.2 当前段位（v0.54.0 起统一到当前条目）

文件：[AbilityCodexStages.cs](../Code/Realm/AbilityCodex/AbilityCodexStages.cs)

- **锚点 = 当前持有的图鉴条目**（`ds_codex_ability`），不再回溯 `ds_codex_base`：进化换条目后，段名随条目一起换代，单位窗 / 超能树 / 技能栏 / 战斗 / 演出同一口径，不再出现“显示上一代超能段名”的错位；
- 段位 = 当前条目内「境界 ≥ `RealmMin` 且 觉醒年数 ≥ `YearsMin`」的最高段（1~3），门槛严格递增，遇不满足即停，避免跳段；
- `ds_codex_base`（`KeyBase`）保留写入，仅用于追溯觉醒初始超能与快照恢复，不参与段位/段名计算；
- API：`BaseId`（仅追溯）/ `SetOf` / `StageOf` / `Current` / `NameOf(actor[, order])`；
- 进化换条目瞬间段位按新条目重算（通常从一段起），属预期行为：进化买到的是更高 `Tier` 的品质乘区，三段则在新条目内重新推进。

## 7. 召唤

文件：[SummonEngine.cs](../Code/Realm/Prototype/SummonEngine.cs)

- 图鉴条目 `EffectKind == Summon` → `AbilityCodexEffect` → `SummonEngine.TrySummon`；**注意**：条目被专属系统 `Override` 后只走 `system.OnCast`，不再进通用 `ExecuteDefault`，实体随从必须由专属系统主动调 `TrySummon`，通用兜底对已 Override 条目不生效。
- 召唤物外形按系别选择原版生物：兽→wolf/bear，躯→bear，精神/时空/命运/概念→ghost/bee，生命→bee/crab，机械→crab；
- 同时存活 4 只、存活 8 秒，召唤物不写模组数据。

**已接实体随从（专属系统内调 TrySummon）**：047 狼群契约、066 兽王降临、093 血影分身（覆写 ghost）、163 人格分裂（覆写 ghost，人形替身待 L2 骨架）、264 造物、285 亡者军团、294 亡灵天灾。

**data 标 Summon 但专属系统尚未出实体随从（领域/状态化表现，待复核设计意图后再定）**：

| 编号 | 名称 | 初步候选 asset | 备注 |
| --- | --- | --- | --- |
| 036 | 壁虎断尾 | — | 偏断尾再生/自身机制，可不召实体 |
| 040 | 乌鸦衔信 | 待选 | 原版无鸟类野生单位，需另找贴合外形 |
| 044 | 蜂群 | bee | 语义即蜂群围蜇 |
| 188 | 双身 | ghost | 分身错位，与 163 同类 |
| 241 | 种子库 | — | 植物系，可能走地形/造物而非动物随从 |
| 246 | 护花 | — | 植物系守护，待判 |
| 260 | 世界树 | — | 植物系领域，待判 |
| 275 | 尸变 | skeleton | 尸体化骷髅/丧尸 |
| 281 | 还魂 | — | 偏自我回血复活，可不召实体 |
| 282 | 怨灵 | ghost | 怨念成形扑敌 |

候选 asset 均为库内已验证野生单位；人形 civ（human）野生生成链路未验证，本轮未采用。

### 7.1 自定义单位（L2 骨架）与图集规格

文件：[CustomUnitRegistry.cs](../Code/Realm/Prototype/CustomUnitRegistry.cs)、[TemporaryMorph.cs](../Code/Realm/Prototype/TemporaryMorph.cs)

- `CustomUnitRegistry.RegisterClone(newId, fromId)`：以原版单位为基底 `actor_library.clone` 克隆注册；贴图子资产独立 `Clone()`，避免与基底共享 `dict_mains` 污染原版单位；`AttachMainFrames(asset, Sprite[])` 把外部帧挂到主贴图路径字典。
- **链路边界（反编译 719 核实）**：`dict_mains` 只是预加载检查与副本——`preloadSpritePath` 见 `ContainsKey(path)` 即跳过 Resources 预加载；但运行时 `AnimationContainerUnit` 构造时用 `SpriteTextureLoader.getSpriteList(path)`（私有全局 `_cached_sprite_list`，未命中走 `Resources.LoadAll<Sprite>(path)`）收帧，**并不读 `dict_mains`**。因此仅把 Sprite[] 塞进 `dict_mains` 不足以让外部帧显示，还需让全局缓存/Resources 在该路径命中外部帧（接入点见待办）。
- `TemporaryMorph`：自身临时变身（留存原 asset 弱引用，`Morph`/`Revert`/`ClearAll`），到期还原；021 三段借原版 `fire_elemental` 走此链路。
- `SummonEngine.TrySummon` 支持 `overrideAssetId`：库内存在则绕过系别随机映射，缺失回退原映射。

**帧契约（反编译 719 核实）**

- 运行时 `ActorAnimationLoader` 把路径下 `Sprite[]` 收进 `Dictionary(name → Sprite)`；`createAnim` 按 `animation_idle/walk/swim` 帧名数组用 **Sprite.name** 查字典组帧，播放再按帧序下标取帧——**Sprite.name 是权威取帧键**，单帧数组顺序无关。
- 帧名序列：`idle_0..3`（≤4）、`walk_0..5`、`swim_0..5`；同名后缀 `_head`/`_item` 为附加部件。
- 动态兜底 `Sprite.Create`：pivot `(0.5,0.5)`、PPU `1`；单位实体贴图 `filterMode=Point` 硬边像素（区别于特效帧书 Bilinear）。
- 取帧源：`AnimationContainerUnit` 构造按 `pTexturePath` 调 `getSpriteList` 收帧进 `sprites` 字典；`getSpriteList` 先查私有全局 `_cached_sprite_list`，未命中 `Resources.LoadAll<Sprite>(path)`。`SpriteTextureLoader.addSprite` 只写单帧 `_cached_sprites`，无公开的 `Sprite[]` 列表注入入口。

**实测图集规格（提取 PNG + 反编译）**

- 人形文明单位：4 列，主体行 + 阴影行（57×34，格约 14×17，本体 8-9 宽 × 9-13 高）；`shadow=false` 单位（如火元素）无阴影行。
- 兽形：4 帧横排，格约 8×10，本体矮横。
- 出图要求：帧间留透明间隔，避免相邻帧粘连；连续横身帧用 `--trim` 裁 bbox 后居中贴回统一画布。
- 切片工具：`tools/unit_atlas_slice.py`，等格切帧 + 出 `unit_sprites.json`（pivot/PPU/格尺寸/动画帧名序/明细 bbox）；产物默认 `GameResources/units/<id>/`。

**待办**

- 运行时单位帧加载器（接入点待专题定夺，勿只注入 `dict_mains`）：磁盘 PNG → Sprite（Point 过滤、按 `unit_sprites.json` 清单赋 Sprite.name=`idle_N/walk_N/swim_N`），再让全局取帧命中。候选路径：① 反射/Harmony 写 `SpriteTextureLoader._cached_sprite_list[path]=Sprite[]`；② 复用已缓存原版路径 + `has_override_sprite`/`get_override_sprite` 逐帧替换；③ 外部 PNG 放 `GameResources/units/<id>/` 走 Resources 兜底（同特效帧书双路），需确认 NML 打包把单位目录挂入 Resources 且多帧 Sprite.name 正确。三选一待首件素材落地后实机对照验证。
- 首件实体 PPU / pivotY 需实机对照原版单位校准（现默认 PPU=1、pivot 中心，站立脚落地可改 pivotY≈0.15）。
- 首批原创外形选型与配色待定。

## 8. 与基因/战斗的关系

| 系统 | 关系 |
| --- | --- |
| 基因 | 图鉴系别/图元/效果类型映射本质与机制基因；不再依赖 58 个旧标签 |
| 战斗 | AI 站位、招式选择、光环、元素色都读当前图鉴条目 |
| 战力 | `SuperpowerPact` 品质乘区直接取 `entry.Tier`（1~9） |
| UI | 图鉴面板、单位窗行均读 `ds_codex_ability` |

## 9. 扩展指南（摘要）

新增一条超能：

1. 在对应 `AbilityCodexData.<Series>.cs` 的数组末尾新增 `new AbilityCodexEntry(...)`；
2. `Id` 使用 `sprite_NNN` 且全局唯一；
3. 填全 `Series/Tier/CostKind/EffectKind/Pattern/Art/Rgb`；
4. 如引入新图元名，在 `AbilityCodexArt` 中登记回退；
5. 同步更新本地化与图鉴排序；
6. 回归：觉醒可抽到、HUD 可施放、AI 会使用、详情窗字段完整。

详细步骤见 [12-extension-guide.md](./12-extension-guide.md)。
