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
            { "dark", PxColor.Rgb(21, 19, 29) }
        };

        public static int Main(string[] args)
        {
            string effect = "fire-ring";
            string outDir = "out";
            string bgName = null;
            int fps = 0;
            float duration = 0f;

            for (int i = 0; i < args.Length; i++)
            {
                switch (args[i])
                {
                    case "--effect": effect = args[++i]; break;
                    case "--out": outDir = args[++i]; break;
                    case "--fps": fps = int.Parse(args[++i], CultureInfo.InvariantCulture); break;
                    case "--duration": duration = float.Parse(args[++i], CultureInfo.InvariantCulture); break;
                    case "--bg": bgName = args[++i]; break;
                    case "--list":
                        foreach (var m in PxEffects.All)
                            Console.WriteLine(m.Id + "\t" + m.Name + "\t" + m.W + "x" + m.H + "\t" + m.Duration.ToString("0.00", CultureInfo.InvariantCulture) + "s\t" + m.Bg);
                        return 0;
                    case "--dump":
                        // 给总装审计用：把目录里每条特效的完整契约打成一行的 JSON 数组
                        {
                            var all = new List<string>();
                            foreach (var m in PxEffects.All)
                                all.Add("{\"id\":\"" + m.Id + "\",\"name\":\"" + m.Name + "\",\"w\":" + m.W + ",\"h\":" + m.H
                                        + ",\"ox\":" + m.Ox + ",\"oy\":" + m.Oy + ",\"dur\":" + m.Duration.ToString("0.###", CultureInfo.InvariantCulture)
                                        + ",\"fps\":" + m.Fps + ",\"bg\":\"" + m.Bg + "\"}");
                            Console.WriteLine("[" + string.Join(",", all) + "]");
                        }
                        return 0;
                }
            }

            var meta = PxEffects.MetaOf(effect);
            if (meta == null)
            {
                Console.Error.WriteLine("unknown effect: " + effect);
                return 2;
            }

            if (fps <= 0) fps = meta.Fps;
            if (duration <= 0f) duration = meta.Duration;
            string bgKey = bgName ?? meta.Bg;
            uint bg;
            if (!Backgrounds.TryGetValue(bgKey, out bg)) bg = bgKey == "sky" ? PxColor.None : PxColor.Hex(bgKey);

            Directory.CreateDirectory(outDir);
            int frames = (int)Math.Round(duration * fps);
            var frame = new PxFrame(meta.W, meta.H);
            var painter = new PxPainter(frame);
            var fx = PxEffects.Create(effect);
            var rgba = new byte[meta.W * meta.H * 4];
            float dt = 1f / fps;

            for (int i = 0; i < frames; i++)
            {
                // 模拟按 120Hz 细分步进，和上游 createFx 一致，换帧率不改手感
                int sub = Math.Max(1, (int)Math.Ceiling(dt * 120f - 1e-6f));
                for (int k = 0; k < sub; k++) fx.Update(dt / sub);
                frame.Clear();
                painter.Reset();
                painter.Place(meta.Ox, meta.Oy);
                fx.DrawBack(painter);
                fx.Draw(painter);
                int nz = 0, nl = 0;
                for (int q = 0; q < frame.Color.Length; q++) { if (frame.Color[q] != 0u) nz++; if (frame.Light[q] != 0u) nl++; }
                if (i % 10 == 0) Console.WriteLine("f" + i + " color=" + nz + " light=" + nl);
                if (bgKey == "sky")
                {
                    var fxBuf = new byte[meta.W * meta.H * 4];
                    frame.Composite(fxBuf, PxColor.None);
                    PxBackdrop.Sky(rgba, meta.W, meta.H);
                    PxBackdrop.Blend(rgba, fxBuf, meta.W, meta.H);
                }
                else { frame.EdgeFade(); frame.Composite(rgba, bg); }
                WritePpm(Path.Combine(outDir, "f" + i.ToString("D4", CultureInfo.InvariantCulture) + ".ppm"), meta.W, meta.H, rgba);
            }

            Console.WriteLine("rendered " + effect + " " + frames + " frames -> " + outDir);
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
