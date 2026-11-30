# 交接文档 · GeneCultivation 超能机制深化 + 程序化特效分化

> 版本：v1.0.9　|　分支：`trae/agent-LuPkRZ`（v1.0.9 已提交 `4b04ddb4` 并推送 main，本地 main / origin/main / HEAD 三方同步）
> 状态：**v1.0.9 已推送**；`dist/` 产物被 `.gitignore` 忽略，不入库
> 沙箱限制：**无 dotnet / 无 refs/**，无法本地编译，所有校验为静态；真实编译依赖 GitHub CI / 用户本地构建

---

## 1. 本次目标

参考《超能设定》设计文档，完善两块：

1. **超能机制**：补上此前缺失的「受击方反应」派发链路，让设计中描述的格挡 / 反弹 / 免死能力真正能触发。
2. **程序化特效**：让 1188 个 stage 特效规格用上全部 14 个高级通道，告别 91% 规格喂默认数据导致的视觉雷同。

---

## 2. 已完成工作清单

### 2.1 机制：新增 `OnStruck` 受击方派发（与 `OnHit` 正交）

此前 `AbilitySystemManager.NotifyHit` 只解析**攻方**条目 → 所有 victim-side 反应（受击触发 / 格挡 / 反弹 / 免死）即使 override 了 `OnHit` 也永远不会被调到。

| 文件 | 变更 |
|---|---|
| [AbilitySystem.cs](file:///workspace/Code/Realm/AbilityCodex/Runtime/AbilitySystem.cs) | 新增虚方法 `OnStruck(ctx, attacker, incoming) -> 伤害倍率` |
| [AbilitySystemManager.cs](file:///workspace/Code/Realm/AbilityCodex/Runtime/AbilitySystemManager.cs) | 新增 `NotifyStruck(victim, attacker, damage)` + `_struckDepth` 递归守卫（防反弹乒乓） |
| [AbilityStatusPatch.cs](file:///workspace/Code/Combat/AbilityStatusPatch.cs) | 在最终 `pDamage = damage` 写回前调用，倍率乘进最终伤害；**不被 `cosmetic` 门控**，高速模拟也生效 |
| [AbilityStruckKit.cs](file:///workspace/Code/Realm/AbilityCodex/Runtime/AbilityStruckKit.cs)（新建） | 封装 `Reflect` / `NegateLethal` / 节流特效，仅用已编译验证的安全 API |
| [AbilityRuntimeState.cs](file:///workspace/Code/Realm/AbilityCodex/Runtime/AbilityRuntimeState.cs) | 新增 `LastFxAt` / `LastNegateAt` 节流字段 |

**落地 16 个条目**（数值保守：反弹 5%~45%、减伤 5%~35%、免死冷却 18~30s）：

- 反弹 / 偏转 11：冥镜 287、镜面反射 347、报应 310、荆棘甲 249、沸血护体 087、骨刺 072、障壁 170、力场 353、次元壁 182、绝对防御 194、**能量护盾 335**（v1.0.9 补，reduceMul 0.92 / reflect 0.25）
- 致命豁免 5：猫九命 052、替死符 319、天命护体 313、回光 209、换心 090

> 087 / 170 / 182 已有 `OnTick`（持续场结算），与受击瞬时反应正交，确认不叠盾、不冲突。

### 2.2 特效：1188 个 stage 全量高级通道派生

| 文件 | 变更 |
|---|---|
| [fx_enrich_extra.py](file:///workspace/AbilitySystemDesign/fx_enrich_extra.py)（新建） | 由 `pattern/effect/mgene/ess/series/tier/stage/num` 稳定哈希派生全部 14 个 `particle.extra` 通道；幂等、保留原 json 缩进 |
| `AbilitySystemDesign/特效规格.json` | 仅新增 `particle.extra`，1188/1188 stage 非默认（此前约 9% 手写） |
| `Code/Combat/Fx/StageSpec/AbilityCodexFxSpecData.*.cs`（12 个） | 重新生成，含新通道数据 |

纯数据改动，运行时全 clamp，零逻辑风险。

### 2.3 版本与文档同步

- `mod.json`：1.0.7 → 1.0.8 → **1.0.9**
- [README.md](file:///workspace/README.md)：新增 v1.0.8 / v1.0.9 改动记录
- [CodeWiki/README.md](file:///workspace/CodeWiki/README.md)：版本号同步
- [CodeWiki/07-combat.md](file:///workspace/CodeWiki/07-combat.md)：新增「2.2 受击方反应 OnStruck」一节

### 2.4 产物

- `dist/GeneCultivation_v1.0.9.zip`（按 `tools/pack.ps1` 同款规则打包，外层 `GeneCultivation/`）—— **未入库**，在用户本地 / CI 构建后生成。

---

## 3. 验证情况（静态，沙箱无编译器）

| 检查 | 命令 | 结果 |
|---|---|---|
| 文件行数 | `python3 tools/check-file-size.py` | ✅ 0 超限（最大 666 行） |
| 模块边界 | `python3 tools/check-boundaries.py --strict` | ✅ 0 跨模块违规 |
| 文档链接 | `python3 tools/check-wiki-links.py` | ✅ 0 坏链 |
| OnStruck 落地数 | grep `override float OnStruck` | ✅ 16/16 |
| 特效通道覆盖 | python 校验 `特效规格.json` | ✅ 1188/1188 非默认 |
| 打包泄漏 | unzip -l 检查 | ✅ 无 .py / .csproj / .csv / .txt 泄漏 |

**编译未验证**：沙箱无 `dotnet`、`refs/` 为空。所有 C# 改动只使用仓库中已存在、已编译过的 API（`AbilityKit.*`、`AbilityCodexFx.Play`、`pAttacker.getHit(...)` 等），但仍需 GitHub CI 或本地构建做真实编译确认。

---

## 4. 已知 / 遗留

1. **既有数据错误（非本次引入）**：`data/s02_therian.txt` 第 31 行 `nameEn` 含非法字符，`ai_fx.py check` 会提示（exit 0，仅提醒）。`data/` 本次未触碰，留给用户处理。
2. **剩余 Shield 条目反弹风味（已决策，缺口=0）**：权威统计（`AbilityCodexData.*.cs` 共 396 条）`effect=Shield` 共 24 个；机制基因映射表中 `mgene=reflect` 全表仅 4 个——冥镜 287 / 能量护盾 335 / 镜面反射 347 / 力场 353，**4/4 已落地 OnStruck**，反弹设计线闭合。剩余 10 个（铁布衫 067 / 兽皮 075 / 巨盾 080 / 合金皮肤 337 / 合金骨 344 / 撑天柱 094 / 静水镜 005 / 镇定 142 / 心智护壁 145 / 钢铁之躯 332）**全部为 `mgene=guard`（纯减伤）**；经三重核对确认均无反弹风味需求：(a) 自带 5 段文案反弹关键词 0 命中，(b)《超能机制与技能体系设计.md》11559 行中反弹关键词与这 10 条同名邻近共现=0，(c) 设定推导「击中者是否被反伤」全部为否——005 是水面回溯占卜、080 箭被钉住（吸收非弹回）、142 物理照常穿、145「蛊惑撞得粉碎」是消解非回传。按「不臆造」原则保持原生 `shield` 不动，不再扩展。
3. **数值区间**：反弹 5~45%、免死冷却 18~30s 为保守初值，建议实机观察后微调。
4. **可选引擎级升级（高风险，需用户点头才动）**：整合 WorldBoxVFX 的 6 种混合模式 / Verlet 链、CombatGods 的受击形态匹配——本地无编译器，只能靠本地构建验证。

---

## 5. 阻塞 / 环境陷阱

- **无法本地编译**：`which dotnet` 不存在，`refs/` 为空。所有 C# 正确性靠「只复用已存在 API + 静态检查」兜底，真实编译在 CI / 本地。
- **浅层克隆坑**：此前 `git merge-base` 为空被误判为远端历史被改写，实际是 `.git/shallow` 所致；已 `git fetch --unshallow` 解决。若再遇 merge-base 为空，先查 `git rev-parse --is-shallow-repository`。
- **`dist/` 被 `.gitignore` 忽略**：zip 不会进库，属预期；用户本地 / CI 自行 `tools/pack.ps1` 或 `release.sh` 重新打包。
- **远端协议**：`origin` 为 HTTPS（`https://github.com/Ninefish-yj/GeneCultivation`），`gh` 已用 `GH_TOKEN` 登录为 `Ninefish-yj`。沙箱出口经代理，直连 443 可能失败，需走代理重试。

---

## 6. 下一步

1. ✅ 推送 `trae/agent-LuPkRZ` → `main`（干净快进）。
2. 用户本地构建 + 实机测试：观察 16 个反应能力是否触发、数值是否合适、1188 stage 特效是否视觉分化。
3. 根据反馈决定是否调数值、是否上引擎级 VFX 升级（剩余 Shield 条目已确认无反弹设计依据，不再扩展）。
4. 测试通过后按 `release.sh` 流程发版。
