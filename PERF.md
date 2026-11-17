# 性能设计说明（v0.47.x）

> 目标：高倍速（100x~10000x）下不卡死、不越跑越卡，并且"卡了能归因"。
> 本文写给后续维护者：**改任何热路径代码前先读第 1、2 节**。

## 1. 为什么高倍速会卡（机制）

原版 `MapBox.checkMainSimulationUpdate()` **每帧只调一次**，倍速是靠它内部的
`for (i < Config.time_scale_asset.ticks) updateSimulation(...)` 放大。
所以：

- **每帧调用的代码**（MonoBehaviour.Update / OnGUI）成本不变；
- **每个单位每次调用的代码**（Harmony patch）成本 = 单位数 × 每帧 tick 数 × 倍速系数。

结论：高倍速卡死的元凶几乎总是「每单位热路径 patch 的常数开销」，而不是"帧循环写得多"。
第二元凶是「队列/池只进不出」的隐性泄漏（越打越卡）。

## 2. 热路径规则（强制）

任何会在「每单位 × 每 tick」被调用的方法（尤其 Harmony Prefix/Postfix）必须满足：

1. **第一行是 O(1) 早退**：用计数/集合判断，禁止一上来就 `CultivationData.GetRealmTier()`、
   `ActorDataAccessor.GetData()`、字符串比较、字典链。
   - 范例：`HighTierFlight.FlightFallPatch` / `ActorHoverPatch` —— 先 `HighTierCount == 0` 再 `IsHighTier()`。
2. **零分配**：不得 `new` 容器、不得字符串插值/拼接、不得装箱、不得 LINQ、不得闭包。
3. **登记表而不是实时查询**：阶位/阵营等状态变化是低频事件，用 `SyncActor/Unregister` 增量维护，
   热路径只查集合（`SetRealmTier / ForceRealmTier / RestoreRealmTierQuiet` 都已接登记）。
4. **高倍速闸门**：纯表现层在 `AnnualTickManager.IsHighSpeed`（>50x）时直接返回。
   当前已闸：`HitImpact`、`ApplyTerrain`、`PrototypeFx.PlayAttackFx`、`AbilityFx.PlayAbilityFx`、
   `CombatFxDirector.Schedule`、`CombatFxHitStop.Request`、`getHit` 内的演出块。

## 3. 分层调度

| 层 | 位置 | 规则 |
|---|---|---|
| 帧层（S） | `AnnualTickDriver.Update` | 只做时间累计 + 预算消费 + 特效队列；不做全图扫描 |
| 结算层（A/B/C） | 同上 | A≈2 帧、B=0.5s、C=1s；高倍速自动拉长到 0.033/2s/4s |
| 单位结算 | `AnnualTickManager.Enqueue/FlushUnitSettlement` | 入队去重、超容量丢最老一半、**每帧按时间预算消费**、单单位超预算立刻收手 |
| 年度管线 | `AnnualTickManager.Begin/DrainAnnualSteps` | 触发时只做节流+去重；一年 7 步（挂钩→觉醒→岩浆→进阶→入队→灾变→收尾）由驱动每帧做一步，单帧几毫秒 |
| 年龄事件 | `Actor.updateAge` Postfix → `QueueAgeTick` | Postfix 只做 O(1) 去重入队；`DrainAgeQueue` 每帧按 0.25~0.8ms 预算判定（10000x 下每秒几十万次钩子不再同步执行） |
| 维护层 | `StaticDictionaryCleaner` / `PruneCombatStates` / `TerrainCooldown` | 一律 30~60 秒节流，禁止每帧全表遍历 |

年度全局结算的频率由两道闸控制：真实时间（高倍速 5 秒）+ `_globalSettledYear` 去重。
`RealmFeatures` 里三处"扫描全图"的境界被动（2 阶感应 / 9 阶汲取 / 12 阶奇点）另有 2~3 秒限流，
把 O(N × 该阶人数) 压成每 2~3 秒一次 O(N)。

## 4. 缓存与失效点

| 缓存 | 位置 | 失效方式 |
|---|---|---|
| 展示名 | `TitleSuffixManager._displayNameCache` | 阶位/称号/改名/死亡/换档；语言或开关变化自动全清 |
| 高阶位登记表 | `HighTierFlight._highTier` | `SetRealmTier` 增量同步、死亡移除、世界加载重建 |
| 有效基因集 / 表达层级 | `GenomeEffects`（2 秒 TTL） | 解锁基因、表达变化、死亡、换世界 |
| 基因连锁加成 | `CultivationData` 的 `ds_link_*` 字段 | 解锁串引用或阶位变化时重算；技能伤害也走缓存 |
| 首个 id 查基因 | `ElementDef.ById` | 静态表，进程内不变 |
| 已解锁基因集合 | `CultivationData._geneSetCache` | 以存储串为键，串变自动失效 |
| 榜单快照 | `CultivationRankWindow._snapshot` | 1 Hz 重建（不随 GUI 事件重算） |

## 5. 测量（卡了看哪里）

**游戏内**：F3 → 系统页底部「性能归因」。每行是某子系统「最近 1 秒累计耗时 × 调用次数 + 峰值」，
另有结算队列待办/丢弃、存活粒子数、帧时与档位。

**日志**：`enablePerfProbe` 打开后写 `Application.persistentDataPath/perf_log.txt`，每 10 秒一段：

```
归因 · 年度全局结算  峰值窗口=12.34ms  单次最差=12.34ms  最近窗口calls=1
归因 · 年度·凡人觉醒 峰值窗口=6.10ms   单次最差=6.10ms
归因 · 单位结算消费  峰值窗口=8.10ms   单次最差=0.42ms   最近窗口calls=45   ← calls=实际结算的单位数
归因 · 年龄钩子(次数) 最近窗口calls=1834                                      ← 入队次数（每单位每年）
归因 · 年龄事件消费   峰值窗口=1.20ms   单次最差=0.01ms
状态 · 单位数=1834  活跃超能者=612  结算队列=0  队列丢弃累计=0  存活粒子=87  档位=Full  帧时=9.2ms
最贵 · 年度·凡人觉醒 14.9ms  |  单位结算消费 8.1ms  |  结算·突破判定 12.2ms
```

判读顺序：
0. 先看 `最贵 ·` 这一行（本窗口峰值最高的三个子系统），它就是下一步要查的方向；
1. `年度管线` 长时间停在同一个 step（日志的状态行 / F3 面板）→ 那一步有全图扫描或异常，
   看对应的 `年度·…` 单次最差；
1. `结算队列` 持续 >600 或 `队列丢弃累计` 在涨 → 单位结算太贵或生产太快，先看「单位结算消费」的**单次最差**
   （单个单位 >1ms 说明它内部有全图/大循环）；
2. 「年度全局结算」峰值高 → 看四个子段：`年度·挂钩/失控`（CheckAndHookNewActors/EventHooks）、
   `年度·凡人觉醒`（AwakenMortals/超能进阶）、`年度·灾变+维度`、`年度·称号/组织/信仰`，直接定位；
3. 「IMGUI 绘制」高 → 有面板开着，检查是否又在 OnGUI 里做数据查询；
4. 「死亡回调链」高 → 大规模死亡，检查是否有新增的每死一次全表操作；
5. 帧时高但所有归因都低 → 成本在原版模拟本身或本模组**未被计量的新代码**，需补 `PerfMeter` 埋点。

## 6. 已知上限（后续可继续做）

- `CombatFxArt.MakePrototypeFrames` 首次生成仍是主线程 5×128² 像素运算（已按形态缓存、种子量化到 2 种、
  品质只分两档；5 帧打包进单张 128×640 纹理，缓存按 64 MB 字节预算回收无粒子引用的条目，
  但换形态首帧仍可能顿一下）；
- 静态图元已并入 1024² 图集（Bilinear / Point 分页，2px 内边距），draw call 由"每图元一纹理"降为按页合批；
  图元数量继续增长时单页会自动开新页，超过 2 页说明需要重新规划图元尺寸；
- `AwakenMortals` 在高倍速下取消了抽样上限，每次结算 O(N)（N 为单位数，5 秒一次）；
- 原版模拟本身在 10000x 下的开销无法从模组侧消除，只能靠闸掉演出让路。

## 7. 复测步骤

1. 配置里打开 `enablePerfProbe`；
2. 100x 跑到原先卡死的年份，卡住/掉帧时按 F3 截图归因段；
3. 或取 `perf_log.txt` 最后 3~4 段；
4. 按第 5 节判读，把峰值最高的 2~3 行发回来即可定位。

## 8. 补丁热路径自查表（新增/修改补丁时对照）

| 补丁目标 | 触发频率 | 当前开销 | 结论 |
|---|---|---|---|
| `Actor.updateAge` | 每单位每年（10000x 下每秒可达数十万次） | O(1) 入队（HashSet 去重 + List 追加） | ✅ 已入队化 |
| `Actor.isHovering` / `Actor.updateFall` | 每单位每 tick（`isInAir` 内部调用） | 计数为 0 早退 + 1 次 HashSet | ✅ 登记表 |
| `Actor.getName` | 每单位每帧多次（AI/UI/日志） | 1 次字典命中 | ✅ 展示名缓存 |
| `Actor.getHit` | 每次命中 | 无反射；高倍速跳过演出块 | ✅ |
| `Actor.updateStats` | 每次 stats 重建 | dirty 门禁；加成读缓存 | ✅ |
| `BaseSimObject.addStatusEffect` | 每次加状态 | 字符串早退；攻击者上下文 struct | ✅ |
| `Actor.restoreHealth*` | 每次回血 | 两个 bool 门禁 + 一次字典查 | ✅ |
| `CombatActionLibrary.attack*Action` | 每次攻击 | 副手 key 字符串缓存 | ✅ |
| `Actor.addTrait/removeTrait`、`checkTraitMutation*` | 事件级 | 低频，未加额外缓存 | ✅ |
| `AssetLibrary<ActorAsset>.get` | 每次资产查询 | 空 key 早退 | ✅ |
| `MapBox.checkMainSimulationUpdate` | 每帧 | 高倍速不跳帧；粒子 4 帧步进；计时归因 | ✅ |
| `UnitWindow.*` / `Chromosome.*` | 开窗/刷新 | 事件级，非每帧 | ✅ |

**新增补丁前先回答**：它是每帧/每 tick/每单位调用吗？第一行能不能用计数或集合早退？会不会分配？
如果答案不确定，就在 `PerfMeter` 加一段再上线。
