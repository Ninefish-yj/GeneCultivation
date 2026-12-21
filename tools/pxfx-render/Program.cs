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
                    case "--nosheet": PxSheetAtlas.Enabled = false; break;
                    case "--bench-atlas": return RunAtlasBench();
                    case "--aim": aim = float.Parse(args[++i], CultureInfo.InvariantCulture); break;
                    case "--list":
                        foreach (var m in PxEffects.All)
                            Console.WriteLine(m.Id + "\t" + m.Name + "\t" + m.W + "x" + m.H + "\t" + m.Duration.ToString("0.00", CultureInfo.InvariantCulture) + "s\t" + m.Bg);
                        return 0;
                }
            }

            var meta = PxEffects.MetaOf(effect);
            if (meta == null)
            {
                Console.Error.WriteLine("unknown effect: " + effect);
                return 2;
            }

            if (bench) return RunBench(effect, meta, aim);
            if (fps <= 0) fps = meta.Fps;
            if (duration <= 0f) duration = meta.Duration;
            string bgKey = bgName ?? meta.Bg;
            uint bg;
            if (!Backgrounds.TryGetValue(bgKey, out bg)) bg = bgKey == "sky" ? PxColor.None : PxColor.Hex(bgKey);

            Directory.CreateDirectory(outDir);
            int frames = (int)Math.Round(duration * fps);
            var frame = new PxFrame(meta.W, meta.H);
            var painter = new PxPainter(frame);
            IPxEffect fx;
            try
            {
                fx = PxEffects.Create(effect);
            }
            catch (Exception ex)
            {
                File.WriteAllText(Path.Combine(outDir, "crash_create.txt"), ex.ToString());
                Console.Error.WriteLine("[crash] create: " + ex.GetType().Name);
                return 3;
            }
            PxTechYanlongjiangLongkou.PreviewDummies = dummies;
            PxTechChuyanKuaishi.PreviewDummies = dummies;
            PxTechTanbaoCai.PreviewDummies = dummies;
            var aimFx = fx as IPxAimEffect;
            if (aimFx != null) aimFx.SetAim(aim, 0f, true);
            var rgba = new byte[meta.W * meta.H * 4];
            float dt = 1f / fps;

            for (int i = 0; i < frames; i++)
            {
                try
                {
                    // 模拟按 120Hz 细分步进，和上游 createFx 一致，换帧率不改手感
                    int sub = Math.Max(1, (int)Math.Ceiling(dt * 120f - 1e-6f));
                    for (int k = 0; k < sub; k++) fx.Update(dt / sub);
                    frame.Clear();
                    painter.Reset();
                    painter.Place(meta.Ox, meta.Oy);
                    fx.DrawBack(painter);
                    fx.Draw(painter);
                }
                catch (Exception ex)
                {
                    File.WriteAllText(Path.Combine(outDir, "crash.txt"), "frame " + i + "\n" + ex);
                    Console.Error.WriteLine("[crash] frame " + i + ": " + ex);
                    return 3;
                }
                int nz = 0, nl = 0;
                for (int q = 0; q < frame.Color.Length; q++) { if (frame.Color[q] != 0u) nz++; if (frame.Light[q] != 0u) nl++; }
                if (i % 10 == 0) Console.WriteLine("f" + i + " color=" + nz + " light=" + nl);
                if (bgKey == "sky" || bgKey == "ground")
                {
                    var fxBuf = new byte[meta.W * meta.H * 4];
                    frame.Composite(fxBuf, PxColor.None);
                    if (bgKey == "sky") PxBackdrop.Sky(rgba, meta.W, meta.H);
                    else PxBackdrop.Ground(rgba, meta.W, meta.H, meta.Oy);
                    PxBackdrop.Blend(rgba, fxBuf, meta.W, meta.H);
                }
                else { frame.EdgeFade(); frame.Composite(rgba, bg); }
                WritePpm(Path.Combine(outDir, "f" + i.ToString("D4", CultureInfo.InvariantCulture) + ".ppm"), meta.W, meta.H, rgba);
            }

            Console.WriteLine("rendered " + effect + " " + frames + " frames -> " + outDir);
            return 0;
        }


        /// <summary>性能实测：冷启动首帧（含帧书首次解码+JIT）+ 5 轮整段 24fps 的 Update/DrawBack/Draw 单帧耗时与内存占用。</summary>
        /// <summary>
        /// 图集后端基准：.pxb 逐帧 RLE 解码 vs spritesheet 一次性解码。
        /// 报：解码耗时（冷）、常驻像素缓冲、以及"取一帧"的平均耗时。
        /// </summary>
        private static int RunAtlasBench()
        {
            var units = PxFireAtlas.All;
            PxSheetAtlas.ResetCache();
            PxFrameBook.ResetCache();
            long m0 = GC.GetTotalMemory(true);
            var sw = System.Diagnostics.Stopwatch.StartNew();
            int pxbFrames = 0;
            for (int k = 0; k < units.Length; k++)
            {
                PxFrameBook b = PxFrameBook.Get(units[k]);
                if (b == null || !b.Ready) continue;
                pxbFrames += b.Count;
            }
            sw.Stop();
            long m1 = GC.GetTotalMemory(true);
            double pxbLoadMs = sw.Elapsed.TotalMilliseconds;

            // .pxb：逐帧解码（每次成功解码一帧）
            sw.Restart();
            var frame = new PxFrame(480, 270);
            var painter = new PxPainter(frame);
            uint[] pal = { 0xFF0000FFu, 0xFF00A5FFu, 0xFF1E5AE8u, 0xFF0C1F6Eu, 0xFF00062Bu };
            int decoded = 0;
            for (int k = 0; k < units.Length; k++)
            {
                PxFrameBook b = PxFrameBook.Get(units[k]);
                if (b == null || !b.Ready) continue;
                for (int f = 0; f < b.Count; f++)
                {
                    b.Blit(painter, f, 0f, 0f, 300f, 200f, 0.6f, 0.6f, 0.3f);
                    decoded++;
                }
            }
            sw.Stop();
            double pxbAllFramesMs = sw.Elapsed.TotalMilliseconds;

            PxSheetAtlas.ResetCache();
            long m2 = GC.GetTotalMemory(true);
            sw.Restart();
            long dummy = PxSheetAtlas.ResidentBytes;
            sw.Stop();
            double sheetLoadMs = sw.Elapsed.TotalMilliseconds;
            long m3 = GC.GetTotalMemory(true);

            sw.Restart();
            int sheetFrames = 0;
            for (int k = 0; k < units.Length; k++)
            {
                int n = PxSheetAtlas.FrameCount(units[k]);
                for (int f = 0; f < n; f++)
                {
                    PxSheetAtlas.BlitIndexed(painter, units[k], f, PxFireAtlas.AnchorX(units[k]), PxFireAtlas.AnchorY(units[k]),
                                             300f, 200f, 0.6f, 0.6f, pal, 0.3f);
                    sheetFrames++;
                }
            }
            sw.Stop();
            double sheetAllFramesMs = sw.Elapsed.TotalMilliseconds;
            long m4 = GC.GetTotalMemory(true);

            Console.WriteLine(string.Format(CultureInfo.InvariantCulture,
                "{{\"pxb_units\":{0},\"pxb_frames\":{1},\"pxb_load_ms\":{2:0.00},\"pxb_all_frames_ms\":{3:0.00},\"pxb_mem_kb\":{4:0},\"sheet_files\":{5},\"sheet_load_ms\":{6:0.00},\"sheet_resident_kb\":{7:0},\"sheet_all_frames_ms\":{8:0.00},\"sheet_mem_kb\":{9:0},\"same_frames\":{10}}}",
                units.Length, pxbFrames, pxbLoadMs, pxbAllFramesMs, (m1 - m0) / 1024,
                PxSheetAtlas.SheetCount, sheetLoadMs, dummy / 1024, sheetAllFramesMs, (m4 - m2) / 1024,
                decoded == sheetFrames));
            return 0;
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
