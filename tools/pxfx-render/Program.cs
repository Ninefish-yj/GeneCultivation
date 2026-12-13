using System;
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
        public static int Main(string[] args)
        {
            string effect = "fire-ring";
            string outDir = "out";
            int fps = PxFireRing.Fps;
            float duration = PxFireRing.Duration;
            uint bg = PxColor.Rgb(18, 16, 15);

            for (int i = 0; i < args.Length; i++)
            {
                switch (args[i])
                {
                    case "--effect": effect = args[++i]; break;
                    case "--out": outDir = args[++i]; break;
                    case "--fps": fps = int.Parse(args[++i], CultureInfo.InvariantCulture); break;
                    case "--duration": duration = float.Parse(args[++i], CultureInfo.InvariantCulture); break;
                    case "--bg": bg = PxColor.Hex(args[++i]); break;
                }
            }

            if (effect != "fire-ring")
            {
                Console.Error.WriteLine("unknown effect: " + effect);
                return 2;
            }

            Directory.CreateDirectory(outDir);
            int frames = (int)Math.Round(duration * fps);
            var frame = new PxFrame(PxFireRing.FrameW, PxFireRing.FrameH);
            var painter = new PxPainter(frame);
            var fx = new PxFireRing();
            var rgba = new byte[PxFireRing.FrameW * PxFireRing.FrameH * 4];
            float dt = 1f / fps;

            for (int i = 0; i < frames; i++)
            {
                // 模拟按 120Hz 细分步进，和上游 createFx 一致，换帧率不改手感
                int sub = Math.Max(1, (int)Math.Ceiling(dt * 120f - 1e-6f));
                for (int k = 0; k < sub; k++) fx.Update(dt / sub);
                frame.Clear();
                painter.Reset();
                painter.Place(PxFireRing.FrameOx, PxFireRing.FrameOy);
                fx.DrawBack(painter);
                fx.Draw(painter);
                int nz = 0, nl = 0;
                for (int q = 0; q < frame.Color.Length; q++) { if (frame.Color[q] != 0u) nz++; if (frame.Light[q] != 0u) nl++; }
                if (i % 10 == 0) Console.WriteLine("f" + i + " color=" + nz + " light=" + nl + " t=" + fx.T.ToString("0.00"));
                frame.Composite(rgba, bg);
                WritePpm(Path.Combine(outDir, "f" + i.ToString("D4", CultureInfo.InvariantCulture) + ".ppm"),
                    PxFireRing.FrameW, PxFireRing.FrameH, rgba);
            }

            Console.WriteLine("rendered " + frames + " frames -> " + outDir);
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
