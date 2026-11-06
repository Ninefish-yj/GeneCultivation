# GeneCultivation 开发指南

> 本文档用于给 AI 助手划定参考文件白名单，避免"许愿模式"式无边界读文件烧 Token。

---

## 项目结构

```
Code/
├── Core/           # 核心：数据结构、日志、工具类
├── Data/           # 数据：基因/异能/境界定义
├── Realm/          # 境界系统（核心模块）
│   ├── Genome/     # 基因系统
│   └── Prototype/  # 原型定义
├── Traits/        # 特质系统
├── Combat/        # 战斗系统
│   ├── AI/        # 战斗 AI
│   ├── Fx/        # 特效演出
│   └── Moves/     # 招式动作
├── Dimension/     # 维度空间（多世界）
├── Events/        # 事件系统
├── Disaster/      # 灾难系统
├── Sect/          # 宗门系统
├── UI/            # 界面
├── Patches/       # 原版补丁
└── Compat/        # 第三方模组兼容（虫族等）
```

---

## 核心模块速查（按开发需求选参考文件）

### 1. 加新特质（Trait）
**必读参考文件：**
- `Code/Traits/` 目录下任意一个已有特质的实现（参考写法）
- `Code/Realm/RealmFeatures.cs` — 特质注册相关

**不要读：** 战斗特效、UI、维度空间

---

### 2. 加新境界/突破逻辑
**必读参考文件：**
- `Code/Realm/RealmJudge.cs` — 突破判定核心
- `Code/Realm/CultivationData.cs` — 境界数据存取

**不要读：** 战斗特效、宗门、维度空间

---

### 3. 加新基因/异能
**必读参考文件：**
- `Code/Realm/Genome/` 目录下的基因定义
- `Code/Data/` 目录下的异能数据

**不要读：** UI、维度空间、灾难

---

### 4. 加新战斗招式/特效
**必读参考文件：**
- `Code/Combat/Moves/CombatMoveRegistry.cs` — 招式注册
- `Code/Combat/Fx/CombatFxDirector.cs` — 特效驱动

**不要读：** 境界突破、基因系统、维度空间

---

### 5. 改 UI
**必读参考文件：**
- `Code/UI/` 目录下对应页面的文件

**不要读：** 战斗、基因、维度

---

## 代码风格规范

1. **命名：** 类名大驼峰，方法名大驼峰，私有字段小驼峰开头
2. **分层：** 业务逻辑 → 数据存取 → 原版补丁，不要混在一起
3. **注释：** 中文注释，说明"为什么这么做"，不要复述代码
4. **新文件：** 大功能拆成多个小文件，不要写 1000 行的超大类

---

## 给 AI 下任务的正确姿势

✅ **正确（限定范围）：**
> 任务：新建一个【超能链桎梏】Trait 类
> 参考文件：
> 1. Code/Traits/ 下任意一个已有特质（参考写法）
> 2. Code/Realm/RealmFeatures.cs（特质注册）
> 允许你自主规划实现步骤，只读上面两个文件。

❌ **错误（放开范围）：**
> 帮我写个新特质，你自己看项目代码实现

---

## 关键 API 注意事项

- `multiplier_*` 属性是**加法值**（0.3 = +30%），不是倍率
- `attack_speed` 是**攻击间隔加法值**，攻速倍率要用 `multiplier_attack_speed`
- 写代码前先查反编译源码确认 API 语义，不要臆造

---

## AI 开发提问模板（直接复制用）

### 模板 1：新建模块/新类（标准模式）

```
任务：新建一个【XXX】类，实现效果：XXX

参考文件：
1. Code/XXX/XXX.cs（参考写法）
2. Code/XXX/XXX.cs（注册逻辑）

允许你自主规划实现步骤，只读上面这些文件，禁止读取其他文件。
输出：先简短实现思路，再输出完整新增代码 + 注册 patch。
不要额外增加功能。
```

---

### 模板 2：兼容其他模组

```
任务：实现和【WorldFall】模组的兼容：XXX效果

参考文件：
1. Code/Compat/ZergEvolution.cs（已有兼容写法参考）
2. WorldFall 反编译源码：E:\...\FirstPerson\（只看 FirstPersonController.cs）

只读上面这些文件，不要读其他。
```

**更省 Token 的做法：** 直接把对方模组的关键代码片段贴在 prompt 里，不让它自己去读文件。

---

### 模板 3：小修改/修 bug（极简模式）

```
任务：修复 XXX 问题
文件：Code/XXX/XXX.cs 第 XXX 行左右
问题描述：XXX

直接给 patch，不需要读其他文件。
```

---

### Harness 参数配置

```
auto_planning: true
reasoning_effort: low
max_turn_history: 8
auto_compaction: true
auto_compaction_threshold: 6000

file_reader:
  max_read_once_lines: 200
  default_chunk_lines: 120
tool_return_max_chars: 8000
```

---

### 系统提示词（直接用）

```
你是 WorldBox NML C# 模组开发助手。

规则：
1. 权威基准：所有 API、属性、行为以项目反编译源码为准；multiplier 系列为加法增量，不是倍率，禁止臆造 API。
2. 文件读取范围严格限制在用户指定的文件清单；没有用户允许，禁止主动读取清单以外任何文件。
3. 单次读取最多 200 行，分块读取大文件。
4. 先输出简短实现思路，再输出完整代码或 patch。
5. 新增代码遵循项目现有代码风格、类结构。
6. 不需要额外扩展功能，用户没提的特性一律不做。
7. 完成当前模块实现后自动停止，不要自主延伸。
8. 信息不足时，只提问：需要哪一段源码参考，不自行猜测。
9. 同一个文件不要重复多次读取；参考信息足够之后，停止继续调用 file_reader，直接开始编码。
```
