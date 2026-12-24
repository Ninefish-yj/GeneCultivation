# 37 条技巧特效 · 施工契约

> 本文件是并行分片的唯一口径。先读完再动手。凡是本文件没写的，按仓库既有 19 条（`Code/Combat/Fx/PixelFx/PxTech*.cs`）的写法办。

## 一、铁律（违反即返工）

1. **现象不是字谜（第一硬原则）**：一条技巧先写一句「战场现象」，现象是唯一造型来源。**禁止**把技巧名画成图标、闭合符号、标志物或字形（心火不是心形，销骨不是骨头图标，抽薪不是箭头）。判据：**遮住名字，让人看 8 格对照板，他能说出发生了什么。**
2. **一律自绘**：造型只用本仓已有的通用手法（像素画的宽度收敛、逐行抖动、暗到亮内堆叠、1px 描边、热噪崩边）。**禁止**借用上游 pixelfx 的几何、时序、帧书，禁止逐帧复刻任何库内特效。
3. **不碰别人的文件**：只写你自己的 `PxTech<Cls>.cs`、你自己的测试文件、你自己的 `verification/tech37/...` 目录，以及你自己新建的 `PxBrush<Law>.cs`（只有你一个人用）。**不许改** `PxTechniqueTable.cs`、`TechniqueDb.cs`、`PxPainter.cs`、`PxMath.cs`、`PxColor.cs`、`PxEffect.cs`、`PxFlameBrush.cs`、`PxEmberBrush.cs`、`PxCharBrush.cs`、任何既有 `PxTech*.cs`、任何测试基类。
4. **不碰 git**：不许 add/commit/push/branch/checkout。提交由主对话统一做。
5. **不新增枚举、不新增 API 依赖**：特效层只 `using System;`，不引 UnityEngine（渲染器与单测要在无 Unity 环境跑）。
6. **存疑上交**：口径冲突、造型拿不准、需要的原语不存在、自检不过又查不出原因——不要自己糊过去，写进报告「存疑」节，主对话裁决。

## 二、事实源

`verification/ability/tech_roster37.json` —— 37 条的全部字段（id/suffix/cls/name/nameEn/law/tier/kind/effect/pattern/power/radius/status/statusDur/cost/cd/archetype/duration/phenomenon/domain）。色板在 `laws[].palette`（hot-first 七档）与 `laws[].sparks`（四档火星）。archetype 的画布区间也在里面。

读自己那几条：

```bash
cd /home/user/Doubao/chats/38440491378911746/mod_source/GeneCultivation-git
python3 - <<'PY'
import json
d=json.load(open('verification/ability/tech_roster37.json'))
for t in d['techniques']:
    if t['law'] in ('001','007') and not t.get('domain'):
        print(t['id'], t['name'], t['nameEn'], t['archetype'], t['duration'], '|', t['phenomenon'])
PY
```

## 三、代码骨架

文件：`Code/Combat/Fx/PixelFx/PxTech<Cls>.cs`（一条一文件）。类名 = cls 字段，fx id = `px-tech-<suffix>`，显示名 = `中文·English`。**注册靠反射**：只要 `public static readonly PxEffectMeta Meta` 与 `IPxEffect` 实现，`PxEffects` 会自动收录，不用改注册表。

```csharp
using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火种·Ember Seed（px-tech-huozhong）：Ranged·Projectile。
    /// 现象：一点火种离手划一道短弧落地，落地处先亮一下，再腾起一小簇火。
    /// 四拍：起手（手位收成一点）→ 主体（短弧抛物飞行、尾端冷却）→ 命中（落地闪光）→ 余韵（小火簇塌成余烬）。
    /// 造型全自绘：只用 PxFlameBrush / PxEmberBrush / PxCharBrush 与 PxPainter 的通用手法。
    /// 画布 176×88、原点 (24,72)、1.2s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechHuozhong : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huozhong", "火种·Ember Seed", 176, 88, 24, 72, 1.2f, 30, "ground");

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private float _t;

        public PxTechHuozhong(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFFFFF"), PxColor.Hex("#FFE8C0"), PxColor.Hex("#FFB05A"),
                PxColor.Hex("#FF7A2A"), PxColor.Hex("#C83E12"), PxColor.Hex("#8F2B10"),
                PxColor.Hex("#3A1008")
            };
            _hot = PxColor.Fit(pal, 7);          // hot-first：_hot[0] 最亮
            _spark = new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#F2561D")
            };
            var r = new PxMath.Rng(seed * 17 + 3); // 落位/散布在构造里定好，运行时不再随机
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>背层：贴地焦痕、影子、被压暗的地皮。</summary>
        public void DrawBack(PxPainter p) { }

        /// <summary>前层：火体、火花、亮核。</summary>
        public void Draw(PxPainter p) { }
    }
}
```

要点：
- **构造函数签名固定 `(uint[] palette = null, int seed = 7)`**：反射工厂认不出「无参」，靠参数默认值补齐；只有可选参数的构造必须与实际一致。
- 随机量在构造函数里用 `new PxMath.Rng(seed*17+3)` 一次性铺好，`Update/Draw` 里只做确定性推进（用 `PxMath.Noise`/`PxMath.Rand` 做抖动，不用 `Random`）。
- 时间轴：用 `_t` 和常量节点（如 `const float Ignite = 0.06f;`）+ `PxMath.Smooth/Bump/OutQuad` 做包络；不要写逐帧 if 链。
- 坐标系：原点 `(Ox, Oy)` 是脚底/落点，**y 向上为负**（`p.Dot(x, -3f, ...)` 在原点上方 3px）。画布只画原点附近，别把主体画到边角外。
- 注释里必须写：现象句、四拍、画布/时长、自绘声明。注释与实现不一致时以实现为准（改注释）。

## 四、可用原语（只用这些）

`PxPainter p`：
| 方法 | 用途 |
|---|---|
| `p.Px(x,y,c)` | 硬像素，无混合（像素画的骨架线） |
| `p.Dot(x,y,c,a=1)` / `p.Light(x,y,c,k=1)` | 软点 / 加法光 |
| `p.Glow(x,y,r,c,k=0.5)` | 径向光晕 |
| `p.Line(x0,y0,x1,y1,c,a=1)` / `(...,Func<float,uint> cFn, ...)` | 直线 / 沿程变色线 |
| `p.Rect(x,y,w,h,c,a=1)` | 实心矩形 |
| `p.Disc(cx,cy,r,c,a)` / `p.Circle` / `p.Ellipse(cx,cy,rx,ry,c,a)` | 盘 / 环 / 椭圆 |
| `p.Ellipse(cx,cy,rx,ry,cFn,a)`、`p.Disc(cx,cy,r,Func<float,float> aFn)` | 沿半径/角度取色或取透明度 |
| `p.Poly(float[][] pts,c,a)` | 多边形填充（甲片、碎块、石板） |
| `p.GlowLine` / `p.GlowRing(x,y,radius,r,c,k)` | 发光线 / 发光环 |
| `p.Solid(x,y,r,c)` | 实心球（带明暗烘焙） |
| `p.Each(x0,y0,x1,y1, fn)`、`p.Shade(...)` | 逐格遍历 / 逐格取明暗 |
| `p.ToX/ToY` | 局部坐标转屏幕坐标（换算用） |

`PxMath`：`Clamp Lerp Fract Wrap Seg Smooth Bump InQuad OutQuad OutCubic InCubic OutQuart InOutQuad InSine OutSine OutExpo InBack OutBack OutBounce Hash Rand Noise Noise2 Fbm Pnoise`。`PxColor`：`Rgb Hex Mix Scale Luma Fit HotFirst`。

火系既有原语（**可以调用，不许改**）：
- `PxFlameBrush.Tongue(p, x, y, h, w, lean, seed, t, hot, fork=1f)` —— 一簇火舌：根部 (x,y)，高 h，根半宽 w，尖端倾角 lean，fork 控制分叉数。
- `PxEmberBrush.Ember(p, x, y, k, size, cols, wind=0)` —— 一颗烬屑，k 剩余寿命，size 半径档（≥1.7 带暗尾）。
- `PxEmberBrush.Spark(p, x, y, vx, vy, k, cols)` —— 一颗火星，沿速度方向带短拖线。
- `PxEmberBrush.Fly(x0,y0,vx0,vy0,age,wind,gy,out x,out y)` —— 带上浮阻力的抛体位置。
- `PxCharBrush.Patch(p, cx, cy, rx, ry, seed, soot, charCol, ember, heat=1)` —— 一摊炭痕：边缘按噪声抖动、内部余热斑。
- `PxCharBrush.Cracks(p, cx, cy, rx, ry, seed, ember, count=4, k=1)` —— 放射裂纹。

需要烟、灰、甲片、液面这类本律专有原语时，**自己新建** `PxBrush<Law>.cs`（如 `PxBrushAsh.cs`），放在 `Code/Combat/Fx/PixelFx/`，文件头声明「本律专用、仅供 PxTech<...> 使用」。

## 五、口径

- **色板**：`_hot = PxColor.Fit(law.palette, 7)`，hot-first；火星用 `law.sparks`。**整段色相必须落在该律色板内**，不许出现别的律的色（例如引火的条目里不许出现青白、蓝灰）。**青色/蓝色一律不用**：烟用暖灰（如 `#6B5A50`/`#4A3B33`），绝不能让任何像素出现 `b > r + 8`。
- **画布/时长**：按事实源 `archetype` 区间与 `duration` 取值；原点放在主体起手侧或脚下（贴地单发优先 `Oy = H - 24` 上下）。1s = 帧数 `duration*30`，最后一帧允许 0–3 帧空尾。
- **四拍节奏**：起手（聚/立形，短）→ 主体（现象的主形态，占 40–55% 时长）→ 命中/定帧（一击最亮，1–3 帧）→ 余韵（痕迹冷却、余烬散，占 25–35%）。定帧不是停顿，是同一段的峰值。
- **自检过的中间态**：抬密度靠"多而小"，不靠"大而亮"；峰值覆盖率超过 0.35 就是糊。
- **人物本体**：现象主体就是施法者身体本身时（化灰、焚身、血沸、被火包住），可以画贴体的小人——既有已验收的 `tq_tuihuo`、`tq_xinhuo` 都这么画。禁止的是：画五官/左右对称的双眼亮斑、靠人形轮廓线撑起整个画面（会读成"生物"而不是"现象"）。护壳/覆灰/贴体增益类只画壳层、灰层、光边。
- **不许用"淡"表达克制**：dens_med 低于 0.012 就等于没做（实机是战场小尺寸叠加）。`self` 类建议 0.020–0.050，其余类按 archetype 取值但仍须 ≥0.012。淡是靠"低透明度 + 成片宽度"做出来的，不是靠只点亮几十个像素。
- **六阶域技（v1.5.24 口径：真领域 17 条 / 全 136 超能领域）**：v1.5.7 起改为 WorldBox 像素画风纯领域场（`PxTechDomainField.cs` + `.Rim/.Motif/.Weather` 分册）。2026-12-24 复核：名册 34 条「六阶 Pattern=Field」经 `TechniqueDomainScope` 重审为真领域 17 条（gate 6~9）/ 大范围 AoE 10 条 / Hex 控制阵 7 条，后两类回落一次性 `px-tech-*` 特效；全 136 超能条目各配专属纯领域场（17 条沿用真域技行 + 119 条合成领域 `dm_sprite_XXX` / `px-tech-dm_sprite_XXX`，384×288 / 4.2s 名义 / 96×72 逻辑格 / 14 色族每域 14 色 / 14 色全用到 / 同族主题组合唯一）。领域技为战斗主动释放，存续由 `DomainSustain` 运行时收域，不按名义时长定时截断；详见 `verification/domain_field/全超能领域场设计.md`。

## 六、自检与素材（每条都要）

```bash
cd /home/user/Doubao/chats/38440491378911746/mod_source/GeneCultivation-git
D=/home/user/dotnet8/dotnet
L=/tmp/gc_build.lock          # 全班共用一个构建锁，必须用 flock，否则并行构建互踩

# 1) 编主工程（编译错误可能来自别人正在写的文件：不是你的文件就等 60s 重试，别去改别人的）
flock -w 1800 $L $D build GeneCultivation.csproj -c Debug -v q --nologo | tail -3

# 2) 编渲染器（它编译整个 PixelFx 目录）
flock -w 1800 $L $D build tools/pxfx-render/pxfx-render.csproj -c Release -v q --nologo | tail -3

# 3) 渲一条（锁内跑，避免别人同时重建 dll）
flock -w 1800 $L verification/scripts/render_tech37.sh px-tech-huozhong verification/tech37/001/huozhong

# 4) 单测（跑你自己那几个测试类即可，别跑全量：全量 1 分多钟且受别人影响）
flock -w 1800 $L $D test tests/GeneCultivation.Tests.csproj -c Debug --nologo --filter "FullyQualifiedName~PixelFxTech37"
```

**阈值（`check_tech37.py` 会自己判，`ok:true` 才算过）**：`interior_gaps` 必须为空；`blue_px` 必须为 0；`dens_med` 落在 0.004–0.12；`dens_max` ≤ 0.35；`px_max/px_min` ≥ 1.2。不过就改造型，别改阈值。

**测试**：分片**不要**新建测试文件（37 条的单测薄类由主对话最后统一追加到 `tests/PixelFxTech37Tests.cs`，避免并行撞文件）。分片的验收以 `render_tech37.sh` 产出的 JSON（`ok:true`）为准——它量的就是单测基类那三条（有像素、无夹空帧、无偏蓝）。

## 七、交付物与报告

每条产物：
- `Code/Combat/Fx/PixelFx/PxTech<Cls>.cs`（一条一文件）
- 需要本律专用原语时：`Code/Combat/Fx/PixelFx/PxBrush<Law>.cs`
- `verification/tech37/<law>/<suffix>/`：`frames/`、`_plain/`、`px-tech-<suffix>.gif`、`px-tech-<suffix>_board.png`、`px-tech-<suffix>.json`
- 分片报告 `verification/tech37/report_<分片键>.md`：每条一节

```markdown
## 火种 px-tech-huozhong
- 现象：一点火种离手划一道短弧落地，落地处先亮一下，再腾起一小簇火。
- 四拍：起手 0–0.12s 手位收核 / 主体 0.12–0.62s 短弧飞行 / 命中 0.62–0.76s 落地闪光 / 余韵 0.76–1.2s 火簇塌灰
- 画布/时长：176×88 原点(24,72) 1.2s 30fps36帧
- 自检：gaps 0 · blue 0 · dens_med 0.021 · dens_max 0.086 · ok true
- 盲读：遮名字看 8 格板，读作「一点火飞出去砸地，地上烧起一小簇」——与现象句一致/偏差点：...
- 与同律其它条最大相似度：0.xx（与 xx 比，差异在 ...）
- 存疑：无 / ...
```

最后**一条**消息回报：完成条数、`ok` 全绿与否、每条一行摘要（id + 现象 + dens_med + 相似度）、存疑清单、产物绝对路径。不要中途碎报。