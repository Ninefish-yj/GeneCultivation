using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Code.Combat.Fx.PixelFx;

namespace PxfxRender
{
    /// <summary>
    /// 离线渲染工具：不开 Unity，直接把 PixelFx 特效逐帧烘成 PPM（P6），交给外部脚本拼 GIF / 雪碧图。
    /// 用途只有一个——验收移植是否忠实，以及给模组打包预烘帧。
    /// 与实机共用 PxRenderPipeline / PxPlacement / PxWorldComposer / PxStageClock / PxTint，不再各写一套口径。
    /// </summary>
    public static class Program
    {
        private static readonly Dictionary<string, uint> Backgrounds = new Dictionary<string, uint>
        {
            { "ground", PxColor.Rgb(18, 16, 15) },
            { "black", PxColor.Rgb(0, 0, 0) },
            { "white", PxColor.White },
            { "none", PxColor.None },
            { "dark", PxColor.Rgb(21, 19, 29) },
            { "light", PxColor.Hex("#ebe8f0") }
        };

        public static int Main(string[] args)
        {
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                Console.Error.WriteLine("[crash] " + e.ExceptionObject);
                Console.Error.Flush();
            };
            string effect = "fire-ring";
            string outDir = "out";
            string bgName = null;
            int fps = 0;
            float duration = 0f;
            bool dummies = false;
            bool bench = false;
            float aim = PxTechYanlongjiangLongkou.DefaultAimPx;
            float scale = 1f;
            float hue = 0f;
            float alpha = 1f;
            float fitRadius = 0f;
            float atTime = -1f;
            int worldW = 0, worldH = 0;
            bool mirror = false;
            string mode = "preview";
            string anchor = "self";
            string scenePath = null;
            int seed = 7;

            for (int i = 0; i < args.Length; i++)
            {
                switch (args[i])
                {
                    case "--effect": effect = args[++i]; break;
                    case "--out": outDir = args[++i]; break;
                    case "--fps": fps = int.Parse(args[++i], CultureInfo.InvariantCulture); break;
                    case "--duration": duration = float.Parse(args[++i], CultureInfo.InvariantCulture); break;
                    case "--bg": bgName = args[++i]; break;
                    case "--dummies": dummies = true; break;
                    case "--bench": bench = true; break;
                    case "--aim": aim = float.Parse(args[++i], CultureInfo.InvariantCulture); break;
                    case "--aim-tiles": aim = float.Parse(args[++i], CultureInfo.InvariantCulture) * PxPlacement.PixelsPerTile; break;
                    case "--scale": scale = float.Parse(args[++i], CultureInfo.InvariantCulture); break;
                    case "--hue": hue = float.Parse(args[++i], CultureInfo.InvariantCulture); break;
                    case "--alpha": alpha = float.Parse(args[++i], CultureInfo.InvariantCulture); break;
                    case "--fit-radius": fitRadius = float.Parse(args[++i], CultureInfo.InvariantCulture); break;
                    case "--at": atTime = float.Parse(args[++i], CultureInfo.InvariantCulture); break;
                    case "--mirror": mirror = true; break;
                    case "--scene": scenePath = args[++i]; break;
                    case "--mode": mode = args[++i].ToLowerInvariant(); break;
                    case "--seed": seed = int.Parse(args[++i], CultureInfo.InvariantCulture); break;
                    case "--anchor": anchor = args[++i].ToLowerInvariant(); break;
                    case "--world":
                    {
                        string[] wh = args[++i].ToLowerInvariant().Split('x');
                        if (wh.Length != 2) { Console.Error.WriteLine("bad --world, want WxH"); return 2; }
                        worldW = int.Parse(wh[0], CultureInfo.InvariantCulture);
                        worldH = int.Parse(wh[1], CultureInfo.InvariantCulture);
                        break;
                    }
                    case "--list":
                        foreach (var m in PxEffects.All)
                            Console.WriteLine(m.Id + "\t" + m.Name + "\t" + m.W + "x" + m.H + "\t" + m.Duration.ToString("0.00", CultureInfo.InvariantCulture) + "s\t" + m.Bg);
                        return 0;
                    case "--help":
                        Console.WriteLine("pxfx-render --effect ID --out DIR [--fps N] [--duration S] [--bg NAME] [--aim PX|--aim-tiles T]");
                        Console.WriteLine("  [--scale F] [--hue DEG] [--alpha 0..1] [--mirror] [--fit-radius TILES] [--anchor self|target|ground|hand]");
                        Console.WriteLine("  [--at SEC] 只出该时刻一帧（f0000.ppm）；[--world WxH] 按实机 1格=32px 世界取景并叠 32px 格网/锚点/单位剪影；");
                        Console.WriteLine("  [--mode preview|runtime] runtime=无头实机管线对照（需 --world）");
                        Console.WriteLine("  [--scene FILE.json] 多图层时间轴场景渲染：按 JSON 里 layers 的 fx/t/scale/alpha/anchor 叠播逐帧出 PPM");
                        Console.WriteLine("  [--mode trail|wave|terrain] 整屏演出离线烘帧；[--seed N] 可选");
                        Console.WriteLine("  [--mode chain] 目标连锁逐跳接通（5 节点雷链）；[--mode scorch] 纯火 Circle 焦土改写+还原；[--mode waterland] 纯水 Arc 水面改写 水→陆");
                        return 0;
                }
            }

            if (scenePath != null)
                return SceneRunner.Run(scenePath, outDir, bgName, fps, duration);

            if (mode == "trail" || mode == "wave" || mode == "terrain"
                || mode == "chain" || mode == "scorch" || mode == "waterland")
                return BigFxRunner.Run(mode, outDir, fps, duration, seed, bgName);

            var meta = PxEffects.MetaOf(effect);
            if (meta == null)
            {
                Console.Error.WriteLine("unknown effect: " + effect);
                return 2;
            }

            if (bench) return RunBench(effect, meta, aim);
            if (mode != "preview" && mode != "runtime")
            {
                Console.Error.WriteLine("unknown --mode: " + mode);
                return 2;
            }
            if (mode == "runtime" && (worldW <= 0 || worldH <= 0))
            {
                Console.Error.WriteLine("--mode runtime requires --world WxH");
                return 2;
            }
            if (fps <= 0) fps = meta.Fps;
            if (duration <= 0f) duration = meta.Duration;
            string bgKey = bgName ?? meta.Bg;
            uint bg;
            if (!Backgrounds.TryGetValue(bgKey, out bg)) bg = bgKey == "sky" ? PxColor.None : PxColor.Hex(bgKey);
            if (alpha < 0f) alpha = 0f;
            if (alpha > 1f) alpha = 1f;

            Directory.CreateDirectory(outDir);
            bool hasWorld = worldW > 0 && worldH > 0;
            int renderFrames = atTime >= 0f ? 1 : (int)Math.Round(duration * fps);
            float dt = 1f / fps;
            int preSteps = atTime >= 0f ? Math.Max(0, (int)Math.Round(atTime * fps)) : 0;

            try
            {
                if (mode == "runtime")
                    return RunRuntime(effect, meta, outDir, bgKey, bg, worldW, worldH, scale, hue, alpha, mirror,
                        fitRadius, anchor, renderFrames, dt, preSteps, aim);
                return RunPreview(effect, meta, outDir, bgKey, bg, worldW, worldH, scale, hue, alpha, mirror,
                    fitRadius, anchor, renderFrames, dt, preSteps, aim, dummies);
            }
            catch (Exception ex)
            {
                File.WriteAllText(Path.Combine(outDir, "crash.txt"), ex.ToString());
                Console.Error.WriteLine("[crash] " + ex.GetType().Name + ": " + ex.Message);
                return 3;
            }
        }

        private static int RunPreview(string effect, PxEffectMeta meta, string outDir, string bgKey, uint bg,
            int worldW, int worldH, float scale, float hue, float alpha, bool mirror, float fitRadius,
            string anchor, int renderFrames, float dt, int preSteps, float aim, bool dummies)
        {
            var frame = new PxFrame(meta.W, meta.H);
            var painter = new PxPainter(frame);
            IPxEffect fx;
            try { fx = PxEffects.Create(effect); }
            catch (Exception ex)
            {
                File.WriteAllText(Path.Combine(outDir, "crash_create.txt"), ex.ToString());
                Console.Error.WriteLine("[crash] create: " + ex.GetType().Name);
                return 3;
            }
            PxTechYanlongjiangLongkou.PreviewDummies = dummies;
            var aimFx = fx as IPxAimEffect;
            if (aimFx != null) aimFx.SetAim(aim, 0f, true);

            var rgba = new byte[meta.W * meta.H * 4];
            var flatOut = new byte[meta.W * meta.H * 4];
            byte[] lightBuf = null;
            bool hasWorld = worldW > 0 && worldH > 0;
            PxWorldView view = default(PxWorldView);
            byte[] backdrop = null;
            byte[] worldBuf = null;
            float layerScale = 0f;
            if (hasWorld)
            {
                view = MakeWorldView(worldW, worldH, anchor, mirror);
                backdrop = BuildWorldBackdrop(view, bgKey, bg, meta, anchor);
                worldBuf = new byte[worldW * worldH * 4];
                float diskRadius = 0f;
                var fieldFx = fx as IPxDomainFieldEffect;
                if (fieldFx != null) diskRadius = fieldFx.DiskRadiusPx;
                float worldTiles = PxPlacement.ResolveWorldTiles(meta.W, PxPlacement.WorldTilesOf(meta.W, scale), fitRadius, diskRadius);
                layerScale = PxPlacement.LayerScale(meta.W, worldTiles);
            }

            if (preSteps > 0)
            {
                for (int s = 0; s < preSteps; s++) PxStageClock.Advance(fx, dt);
            }

            for (int i = 0; i < renderFrames; i++)
            {
                if (preSteps <= 0)
                {
                    // 模拟按 120Hz 细分步进，和上游 createFx / 实机 PxStageClock 同一口径
                    PxStageClock.Advance(fx, dt);
                }
                try
                {
                    bool hasLight = PxRenderPipeline.RenderFrame(frame, painter, fx, meta, rgba, ref lightBuf, hue, alpha);
                    if (hasWorld)
                    {
                        Array.Copy(backdrop, worldBuf, backdrop.Length);
                        PxWorldView v = view;
                        PxWorldComposer.Composite(worldBuf, v, meta, layerScale, rgba, hasLight ? lightBuf : null);
                        WritePpm(Path.Combine(outDir, "f" + i.ToString("D4", CultureInfo.InvariantCulture) + ".ppm"), worldW, worldH, worldBuf);
                    }
                    else
                    {
                        if (bgKey == "none")
                        {
                            frame.Composite(rgba, PxColor.None);
                            if (hue != 0f || alpha < 1f) PxTint.Apply(rgba, hue, alpha);
                        }
                        else
                        {
                            // rgba 是拆出的底色层；必须先铺到独立输出缓冲，不能与底色层同址（会互相覆盖成纯底图）。
                            FillNativeBackdrop(flatOut, meta, bgKey, bg);
                            PxRenderPipeline.CompositeOver(flatOut, rgba, hasLight ? lightBuf : null);
                        }
                        byte[] flatSrc = bgKey == "none" ? rgba : flatOut;
                        WritePpm(Path.Combine(outDir, "f" + i.ToString("D4", CultureInfo.InvariantCulture) + ".ppm"), meta.W, meta.H, flatSrc);
                    }
                }
                catch (Exception ex)
                {
                    File.WriteAllText(Path.Combine(outDir, "crash.txt"), "frame " + i + "\n" + ex);
                    Console.Error.WriteLine("[crash] frame " + i + ": " + ex.Message);
                    return 3;
                }
            }

            Console.WriteLine("rendered " + effect + " " + renderFrames + " frames -> " + outDir);
            return 0;
        }

        private static int RunRuntime(string effect, PxEffectMeta meta, string outDir, string bgKey, uint bg,
            int worldW, int worldH, float scale, float hue, float alpha, bool mirror, float fitRadius,
            string anchor, int renderFrames, float dt, int preSteps, float aim)
        {
            float diskRadius = 0f;
            var probe = PxEffects.Create(effect) as IPxDomainFieldEffect;
            if (probe != null) diskRadius = probe.DiskRadiusPx;
            var layer = new RuntimeHeadlessLayer(effect, scale, fitRadius, diskRadius, hue, alpha, mirror,
                default(PxSealText));
            var aimFx = layer.Effect as IPxAimEffect;
            if (aimFx != null) aimFx.SetAim(aim, 0f, true);

            PxWorldView view = MakeWorldView(worldW, worldH, anchor, mirror);
            byte[] backdrop = BuildWorldBackdrop(view, bgKey, bg, meta, anchor);
            byte[] dst = new byte[worldW * worldH * 4];
            if (preSteps > 0)
            {
                for (int s = 0; s < preSteps; s++) layer.Advance(dt);
            }
            for (int i = 0; i < renderFrames; i++)
            {
                if (preSteps <= 0) layer.Advance(dt);
                try
                {
                    layer.Render();
                    Array.Copy(backdrop, dst, backdrop.Length);
                    layer.PresentTo(dst, view);
                    WritePpm(Path.Combine(outDir, "f" + i.ToString("D4", CultureInfo.InvariantCulture) + ".ppm"), worldW, worldH, dst);
                }
                catch (Exception ex)
                {
                    File.WriteAllText(Path.Combine(outDir, "crash.txt"), "frame " + i + "\n" + ex);
                    Console.Error.WriteLine("[crash] frame " + i + ": " + ex.Message);
                    return 3;
                }
            }
            Console.WriteLine("rendered(runtime) " + effect + " " + renderFrames + " frames -> " + outDir);
            return 0;
        }

        private static PxWorldView MakeWorldView(int w, int h, string anchor, bool mirror)
        {
            float footX = w * 0.5f;
            float footY = h * 0.5f;
            float ax = footX;
            float ay = footY;
            if (anchor == "hand")
            {
                // 与 PxTechniqueFx 的 Hand 锚点偏移一致（世界 y 向上 0.35 格 = 画面 y 向下 -0.35 格）。
                ax += 0.15f * PxPlacement.PixelsPerTile;
                ay -= 0.35f * PxPlacement.PixelsPerTile;
            }
            return new PxWorldView
            {
                Width = w,
                Height = h,
                PixelsPerTile = PxPlacement.PixelsPerTile,
                AnchorX = ax,
                AnchorY = ay,
                MirrorX = mirror
            };
        }

        private static byte[] BuildWorldBackdrop(PxWorldView view, string bgKey, uint bg, PxEffectMeta meta, string anchor)
        {
            int w = view.Width, h = view.Height;
            var buf = new byte[w * h * 4];
            float footX = w * 0.5f;
            float footY = h * 0.5f;
            if (bgKey == "sky") PxBackdrop.Sky(buf, w, h);
            else if (bgKey == "ground") PxBackdrop.Ground(buf, w, h, (int)Math.Round(footY));
            else
            {
                uint fill = bgKey == "none" ? PxColor.Rgb(0, 0, 0) : bg;
                PxRenderPipeline.FillBackground(buf, w, h, fill);
            }
            for (int i = 3; i < buf.Length; i += 4) buf[i] = 255;

            // 游戏像素格尺寸参照：1 格 = 32px，以脚下地面为基准向四周铺虚线感实线网格
            int gx0 = (int)Math.Round(footX);
            int gy0 = (int)Math.Round(footY);
            for (int x = gx0 % 32; x < w; x += 32) DrawLine(buf, w, h, x, 0, x, h - 1, (66, 72, 86), 1);
            for (int y = gy0 % 32; y < h; y += 32) DrawLine(buf, w, h, 0, y, w - 1, y, (66, 72, 86), 1);
            // 地面基线 + 1 格高(32px)单位剪影（脚踩锚点基线）
            DrawLine(buf, w, h, 0, gy0, w - 1, gy0, (70, 110, 160), 1);
            int headW = 8, bodyW = 12;
            FillRectMix(buf, w, h, gx0 - headW / 2, gy0 - 32, headW, 8, (80, 130, 200), 0.75f);
            FillRectMix(buf, w, h, gx0 - bodyW / 2, gy0 - 24, bodyW, 16, (80, 130, 200), 0.75f);
            FillRectMix(buf, w, h, gx0 - bodyW / 2, gy0 - 8, 4, 8, (80, 130, 200), 0.75f);
            FillRectMix(buf, w, h, gx0 + bodyW / 2 - 4, gy0 - 8, 4, 8, (80, 130, 200), 0.75f);

            // 锚点十字（效果原点；hand 时偏移，其余与脚点重合）
            int ax = (int)Math.Round(view.AnchorX), ay = (int)Math.Round(view.AnchorY);
            DrawLine(buf, w, h, ax - 10, ay, ax + 10, ay, (255, 170, 60), 1);
            DrawLine(buf, w, h, ax, ay - 10, ax, ay + 10, (255, 170, 60), 1);
            return buf;
        }

        private static void DrawLine(byte[] pBuf, int w, int h, int x0, int y0, int x1, int y1, (byte r, byte g, byte b) color, float k)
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

        private static void FillRectMix(byte[] pBuf, int w, int h, int x, int y, int rw, int rh, (byte r, byte g, byte b) color, float k)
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

        private static void FillNativeBackdrop(byte[] pDst, PxEffectMeta meta, string bgKey, uint bg)
        {
            if (bgKey == "sky") { PxBackdrop.Sky(pDst, meta.W, meta.H); return; }
            if (bgKey == "ground") { PxBackdrop.Ground(pDst, meta.W, meta.H, meta.Oy); return; }
            PxRenderPipeline.FillBackground(pDst, meta.W, meta.H, bg);
        }

        private static int RunBench(string effect, PxEffectMeta meta, float aim)
        {
            float dt = 1f / meta.Fps;
            int frames = (int)Math.Round(meta.Duration * meta.Fps);
            var frame = new PxFrame(meta.W, meta.H);
            var painter = new PxPainter(frame);
            PxFrameBook.ResetCache();
            long mem0 = GC.GetTotalMemory(true);
            var fx = PxEffects.Create(effect);
            var aimFx = fx as IPxAimEffect;
            if (aimFx != null) aimFx.SetAim(aim, 0f, true);
            var sw = System.Diagnostics.Stopwatch.StartNew();
            fx.Update(dt); frame.Clear(); painter.Reset(); painter.Place(meta.Ox, meta.Oy); fx.DrawBack(painter); fx.Draw(painter);
            sw.Stop();
            double coldMs = sw.Elapsed.TotalMilliseconds;
            long mem1 = GC.GetTotalMemory(true);
            const int rounds = 5;
            var samples = new List<double>(rounds * frames);
            for (int r = 0; r < rounds; r++)
            {
                fx = PxEffects.Create(effect);
                aimFx = fx as IPxAimEffect;
                if (aimFx != null) aimFx.SetAim(aim, 0f, true);
                for (int i = 0; i < frames; i++)
                {
                    sw.Restart();
                    fx.Update(dt); frame.Clear(); painter.Reset(); painter.Place(meta.Ox, meta.Oy); fx.DrawBack(painter); fx.Draw(painter);
                    sw.Stop();
                    samples.Add(sw.Elapsed.TotalMilliseconds);
                }
            }
            samples.Sort();
            double sum = 0; for (int i = 0; i < samples.Count; i++) sum += samples[i];
            double avg = sum / samples.Count;
            double p95 = samples[(int)(samples.Count * 0.95)];
            double max = samples[samples.Count - 1];
            long mem2 = GC.GetTotalMemory(true);
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture,
                "{{\"effect\":\"{0}\",\"canvas\":\"{1}x{2}\",\"fps\":{3},\"frames\":{4},\"cold_first_ms\":{5:0.00},\"avg_ms\":{6:0.000},\"p95_ms\":{7:0.000},\"max_ms\":{8:0.000},\"budget60_avg_pct\":{9:0.0},\"mem_books_kb\":{10:0},\"mem_after_rounds_kb\":{11:0}}}",
                effect, meta.W, meta.H, meta.Fps, frames, coldMs, avg, p95, max, avg / 16.67 * 100.0, (mem1 - mem0) / 1024.0, (mem2 - mem0) / 1024.0));
            return 0;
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