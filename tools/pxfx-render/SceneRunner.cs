using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using Code.Combat.Fx.PixelFx;

namespace PxfxRender
{
    /// <summary>
    /// 场景图层规格（scene JSON 单条 layer）。
    /// fx: 现役 PxEffects 注册 id；t: 起始秒；scale/alpha: 层缩放与透明度；
    /// anchor: self|target|ground|hand；mirror: 水平镜像；offsetY: 锚点 Y 偏移（格，向上为负）。
    /// </summary>
    internal sealed class SceneLayerSpec
    {
        public string fx { get; set; }
        public double t { get; set; }
        public double scale { get; set; }
        public double alpha { get; set; }
        public string anchor { get; set; }
        public bool mirror { get; set; }
        public double offsetY { get; set; }
        /// <summary>>0：按格拟合（对应 PxStage.Play 的 pFitRadiusTiles，要求 fx 实现 IPxDomainFieldEffect）。</summary>
        public double fitRadiusTiles { get; set; }
        /// <summary>律名落印文本（law-seal，2 字）/ 是否水律冷青色板。</summary>
        public string sealText { get; set; }
        public bool sealWater { get; set; }
    }

    /// <summary>scene JSON 顶层结构；anchors 为可选像素锚点覆盖表。</summary>
    internal sealed class SceneSpec
    {
        public string world { get; set; }
        public string bg { get; set; }
        public int fps { get; set; }
        public double duration { get; set; }
        public Dictionary<string, JsonElement> anchors { get; set; }
        public List<string> dummies { get; set; }
        public List<SceneLayerSpec> layers { get; set; }
    }

    /// <summary>一条在跑场景层：包装无头实机管线层，带起始时刻与存活状态。</summary>
    internal sealed class SceneLayer
    {
        public SceneLayerSpec Spec;
        public PxEffectMeta Meta;
        public RuntimeHeadlessLayer Layer;
        public double Age;
        public bool Started;
        public bool Alive;
    }

    /// <summary>
    /// 多图层时间轴场景渲染：读一份 scene JSON，把若干现役像素特效按各自起始时刻叠到同一世界缓冲，
    /// 逐帧出 PPM（P6）。复用 <see cref="RuntimeHeadlessLayer"/>（实机管线同款 clock / placement / composite），
    /// 不另写一套渲染算法；场景装配只负责排时刻、选锚点、铺背景与剪影。
    /// </summary>
    internal static class SceneRunner
    {
        public static int Run(string scenePath, string outDir, string bgOverride, int fpsOverride, float durationOverride)
        {
            string json;
            try { json = File.ReadAllText(scenePath); }
            catch (Exception ex)
            {
                Console.Error.WriteLine("[scene] read: " + ex.Message);
                return 2;
            }

            SceneSpec spec;
            try
            {
                spec = JsonSerializer.Deserialize<SceneSpec>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("[scene] json: " + ex.Message);
                return 2;
            }
            if (spec == null || spec.layers == null)
            {
                Console.Error.WriteLine("[scene] empty spec");
                return 2;
            }

            int worldW = 224, worldH = 160;
            if (!string.IsNullOrEmpty(spec.world))
            {
                string[] wh = spec.world.ToLowerInvariant().Split('x');
                if (wh.Length != 2) { Console.Error.WriteLine("[scene] bad world"); return 2; }
                worldW = int.Parse(wh[0], CultureInfo.InvariantCulture);
                worldH = int.Parse(wh[1], CultureInfo.InvariantCulture);
            }
            int fps = fpsOverride > 0 ? fpsOverride : (spec.fps > 0 ? spec.fps : 20);
            float duration = durationOverride > 0f
                ? durationOverride
                : (spec.duration > 0f ? (float)spec.duration : 1.8f);
            float dt = 1f / fps;
            int frames = (int)Math.Round(duration * fps);

            int groundY = (int)Math.Round(worldH * 0.8f);
            var anchorPts = ResolveAnchors(spec, worldW, worldH, groundY);
            string bg = bgOverride ?? spec.bg ?? "ground";
            var backdrop = BuildBackdrop(anchorPts, spec, worldW, worldH, groundY, bg);
            var dst = new byte[worldW * worldH * 4];

            var layers = new List<SceneLayer>(spec.layers.Count);
            foreach (SceneLayerSpec ls in spec.layers)
            {
                PxEffectMeta meta = PxEffects.MetaOf(ls.fx);
                if (meta == null)
                {
                    Console.Error.WriteLine("[scene] unknown fx: " + ls.fx);
                    return 2;
                }
                layers.Add(new SceneLayer { Spec = ls, Meta = meta });
            }

            Directory.CreateDirectory(outDir);
            for (int i = 0; i < frames; i++)
            {
                float now = i * dt;
                Array.Copy(backdrop, dst, backdrop.Length);
                foreach (SceneLayer layer in layers)
                {
                    TryStart(layer, now);
                    if (!layer.Alive) continue;
                    Advance(layer, dt);
                    layer.Layer.Render();
                    layer.Layer.PresentTo(dst, MakeView(anchorPts, layer, worldW, worldH));
                }
                WritePpm(Path.Combine(outDir, "f" + i.ToString("D4", CultureInfo.InvariantCulture) + ".ppm"),
                    worldW, worldH, dst);
            }

            Console.WriteLine("scene rendered " + layers.Count + " layers, " + frames + " frames -> " + outDir);
            return 0;
        }

        private static Dictionary<string, (int x, int y)> ResolveAnchors(SceneSpec spec, int w, int h, int groundY)
        {
            var pts = new Dictionary<string, (int x, int y)>(StringComparer.Ordinal);
            int sx = (int)Math.Round(w * 0.25f);
            int tx = (int)Math.Round(w * 0.75f);
            pts["self"] = (sx, groundY);
            pts["target"] = (tx, groundY);
            pts["ground"] = (tx, groundY);
            pts["hand"] = (sx + 5, groundY - 11);
            if (spec.anchors != null)
            {
                foreach (KeyValuePair<string, JsonElement> kv in spec.anchors)
                {
                    if (kv.Value.ValueKind != JsonValueKind.Object) continue;
                    if (kv.Value.TryGetProperty("x", out JsonElement x) && kv.Value.TryGetProperty("y", out JsonElement y))
                        pts[kv.Key] = (x.GetInt32(), y.GetInt32());
                }
            }
            return pts;
        }

        private static void TryStart(SceneLayer l, float now)
        {
            if (l.Started) return;
            if (now + 1e-6 < (float)l.Spec.t) return;

            float diskRadius = 0f;
            var probe = PxEffects.Create(l.Meta.Id) as IPxDomainFieldEffect;
            if (probe != null) diskRadius = probe.DiskRadiusPx;
            var seal = new PxSealText { Text = l.Spec.sealText, Water = l.Spec.sealWater };
            l.Layer = new RuntimeHeadlessLayer(l.Meta.Id, (float)l.Spec.scale, (float)l.Spec.fitRadiusTiles, diskRadius, 0f,
                (float)l.Spec.alpha, l.Spec.mirror, seal);
            var aim = l.Layer.Effect as IPxAimEffect;
            if (aim != null) aim.SetAim(PxTechYanlongjiangLongkou.DefaultAimPx, 0f, true);
            l.Started = true;
            l.Alive = true;
            l.Age = 0;
        }

        private static void Advance(SceneLayer l, float dt)
        {
            l.Age += dt;
            l.Layer.Advance(dt);
            if (!PxEffects.IsPersistent(l.Meta.Id) && l.Age >= l.Meta.Duration) l.Alive = false;
        }

        private static PxWorldView MakeView(Dictionary<string, (int x, int y)> pts, SceneLayer l, int w, int h)
        {
            string anchor = string.IsNullOrEmpty(l.Spec.anchor) ? "target" : l.Spec.anchor.ToLowerInvariant();
            (int x, int y) p;
            if (!pts.TryGetValue(anchor, out p)) pts.TryGetValue("target", out p);
            p.y -= (int)Math.Round(l.Spec.offsetY * PxPlacement.PixelsPerTile);
            int x = p.x, y = p.y;
            return new PxWorldView
            {
                Width = w,
                Height = h,
                PixelsPerTile = PxPlacement.PixelsPerTile,
                AnchorX = x,
                AnchorY = y,
                MirrorX = l.Spec.mirror
            };
        }

        private static byte[] BuildBackdrop(Dictionary<string, (int x, int y)> pts, SceneSpec spec,
            int w, int h, int groundY, string bg)
        {
            var buf = new byte[w * h * 4];
            if (bg == "sky") PxBackdrop.Sky(buf, w, h);
            else if (bg == "black") PxBackdrop.Flat(buf, w, h, PxColor.Rgb(0, 0, 0));
            else PxBackdrop.Ground(buf, w, h, groundY);

            // 32px 参考网格 + 地面基线
            for (int x = 0; x < w; x += 32) DrawLine(buf, w, h, x, 0, x, h - 1, (46, 52, 66), 0.5f);
            for (int y = groundY % 32; y < h; y += 32) DrawLine(buf, w, h, 0, y, w - 1, y, (46, 52, 66), 0.5f);
            DrawLine(buf, w, h, 0, groundY, w - 1, groundY, (70, 110, 160), 1f);

            var dummies = spec.dummies ?? new List<string> { "self", "target" };
            if (dummies.Contains("self"))
            {
                DrawDummy(buf, w, h, pts["self"], (80, 130, 200));
                DrawCross(buf, w, h, pts["self"], (120, 180, 255));
            }
            if (dummies.Contains("target"))
            {
                DrawDummy(buf, w, h, pts["target"], (200, 110, 80));
                DrawCross(buf, w, h, pts["target"], (255, 170, 60));
            }
            return buf;
        }

        private static void DrawDummy(byte[] pBuf, int w, int h, (int x, int y) foot,
            (byte r, byte g, byte b) color)
        {
            int headW = 8, bodyW = 12;
            FillRectMix(pBuf, w, h, foot.x - headW / 2, foot.y - 32, headW, 8, color, 0.75f);
            FillRectMix(pBuf, w, h, foot.x - bodyW / 2, foot.y - 24, bodyW, 16, color, 0.75f);
            FillRectMix(pBuf, w, h, foot.x - bodyW / 2, foot.y - 8, 4, 8, color, 0.75f);
            FillRectMix(pBuf, w, h, foot.x + bodyW / 2 - 4, foot.y - 8, 4, 8, color, 0.75f);
        }

        private static void DrawCross(byte[] pBuf, int w, int h, (int x, int y) p,
            (byte r, byte g, byte b) color)
        {
            DrawLine(pBuf, w, h, p.x - 10, p.y, p.x + 10, p.y, color, 1f);
            DrawLine(pBuf, w, h, p.x, p.y - 10, p.x, p.y + 10, color, 1f);
        }

        private static void DrawLine(byte[] pBuf, int w, int h, int x0, int y0, int x1, int y1,
            (byte r, byte g, byte b) color, float k)
        {
            int dx = Math.Abs(x1 - x0), sx = x0 < x1 ? 1 : -1;
            int dy = -Math.Abs(y1 - y0), sy = y0 < y1 ? 1 : -1;
            int err = dx + dy;
            while (true)
            {
                if (x0 >= 0 && y0 >= 0 && x0 < w && y0 < h)
                {
                    int i = (y0 * w + x0) * 4;
                    pBuf[i] = (byte)(pBuf[i] * (1f - k) + color.r * k);
                    pBuf[i + 1] = (byte)(pBuf[i + 1] * (1f - k) + color.g * k);
                    pBuf[i + 2] = (byte)(pBuf[i + 2] * (1f - k) + color.b * k);
                    pBuf[i + 3] = 255;
                }
                if (x0 == x1 && y0 == y1) break;
                int e2 = 2 * err;
                if (e2 >= dy) { err += dy; x0 += sx; }
                if (e2 <= dx) { err += dx; y0 += sy; }
            }
        }

        private static void FillRectMix(byte[] pBuf, int w, int h, int x, int y, int rw, int rh,
            (byte r, byte g, byte b) color, float k)
        {
            for (int yy = y; yy < y + rh; yy++)
            {
                if (yy < 0 || yy >= h) continue;
                for (int xx = x; xx < x + rw; xx++)
                {
                    if (xx < 0 || xx >= w) continue;
                    int i = (yy * w + xx) * 4;
                    pBuf[i] = (byte)(pBuf[i] * (1f - k) + color.r * k);
                    pBuf[i + 1] = (byte)(pBuf[i + 1] * (1f - k) + color.g * k);
                    pBuf[i + 2] = (byte)(pBuf[i + 2] * (1f - k) + color.b * k);
                    pBuf[i + 3] = 255;
                }
            }
        }

        private static void WritePpm(string path, int w, int h, byte[] rgba)
        {
            using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write))
            {
                var head = System.Text.Encoding.ASCII.GetBytes("P6\n" + w + " " + h + "\n255\n");
                fs.Write(head, 0, head.Length);
                var rgb = new byte[w * h * 3];
                for (int i = 0, j = 0; i < rgba.Length; i += 4, j += 3)
                {
                    rgb[j] = rgba[i];
                    rgb[j + 1] = rgba[i + 1];
                    rgb[j + 2] = rgba[i + 2];
                }
                fs.Write(rgb, 0, rgb.Length);
            }
        }
    }
}
