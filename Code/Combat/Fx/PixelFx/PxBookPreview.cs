using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>离线预览用火柴人剪影（仅 PreviewDummies=true 时绘制；实机由真实 Actor 站在这两个锚点上）。</summary>
    internal static class PxBookPreview
    {
        private static readonly uint Ink = PxColor.Hex("#17110F");
        private static readonly uint Warm = PxColor.Hex("#FF8A2A");

        /// <summary>kind: 0=挥剑劈斩 1=推掌 2=跺脚下踏。</summary>
        public static void Caster(PxPainter p, float t, float windEnd, float launchT, float hitT, int kind)
        {
            float wind = PxMath.Smooth(0.02f, windEnd, t) * (1f - PxMath.Smooth(windEnd, launchT, t));
            float act = PxMath.Smooth(windEnd, launchT, t) * (1f - PxMath.Smooth(launchT + 0.24f, launchT + 0.60f, t));
            float lean = 8f * wind + 24f * act;
            float cx = kind == 2 ? 0f : 0f;
            float footLift = kind == 2 ? 15f * PxMath.Smooth(0.02f, windEnd, t) * (1f - PxMath.Smooth(windEnd, launchT, t)) : 0f;
            float squash = kind == 2 ? 1f - 0.18f * act : 1f;
            p.Circle(cx - 2f + lean * 0.25f, -47f * squash + footLift * 0.4f, 5.2f, Ink, 1f);
            p.Line(cx + lean * 0.10f, -41f * squash, cx, -22f * squash, Ink, 0.96f);
            p.Line(cx + lean * 0.14f, -40f * squash, cx + 0.5f, -22f * squash, Ink, 0.96f);
            p.Line(cx, -22f * squash, cx - 9f - 3f * wind, -1f, Ink, 0.96f);
            p.Line(cx, -22f * squash, cx + 10f + 5f * act, -1f - (kind == 2 ? 0f : 0f), Ink, 0.96f);
            p.Line(cx - 1f, -22f * squash, cx - 10f - 3f * wind, -1f, Ink, 0.96f);
            p.Line(cx + 1f, -22f * squash, cx + 11f + 5f * act, -1f, Ink, 0.96f);
            if (kind == 1)
            {
                // 推掌：一掌收胸前蓄焰 → 0.16s 向前推出
                float px = cx + 5f - 6f * wind + 22f * act;
                float py = -35f - 4f * act;
                p.Line(cx + lean * 0.15f, -37f, px, py, Ink, 0.96f);
                p.Line(cx + lean * 0.15f, -36f, px, py + 1f, Ink, 0.96f);
                p.Circle(px + 2f, py, 2.6f, t >= windEnd ? Warm : Ink, 0.95f);
            }
            else if (kind == 2)
            {
                // 跺脚：抬膝 → 发力帧砸回地面
                p.Line(cx + 2f, -20f * squash, cx + 8f + 2f * act, -4f - footLift, Ink, 0.96f);
                p.Line(cx + 2f, -20f * squash, cx + 7f + 2f * act, -4f - footLift, Ink, 0.96f);
            }
            else
            {
                float hx = cx + 10f + 16f * act - 12f * wind;
                float hy = -34f - 12f * wind - 12f * act;
                p.Line(cx + lean * 0.15f, -37f, hx, hy, Ink, 0.96f);
                p.Line(cx + lean * 0.15f - 1f, -36f, hx, hy, Ink, 0.96f);
                float sa = PxMath.Lerp(-2.35f, 0.65f, PxMath.Smooth(windEnd, launchT, t));
                float sx2 = hx + (float)Math.Cos(sa) * 26f, sy2 = hy + (float)Math.Sin(sa) * 26f;
                p.Line(hx, hy, sx2, sy2, Warm, 0.92f);
                if (t >= windEnd && t < hitT + 0.1f)
                    p.Line(hx, hy, hx + (float)Math.Cos(sa) * 17f, hy + (float)Math.Sin(sa) * 17f, PxColor.Hex("#FFD93A"), 0.85f);
            }
        }

        public static void Target(PxPainter p, float x, float y, float t, float hitT, bool recoil)
        {
            float age = t - hitT;
            float push = recoil && age > 0f ? 14f * PxMath.OutCubic(PxMath.Seg(age, 0f, 0.24f)) : 0f;
            float tx = x + push, ty = y;
            p.Circle(tx + 1f, ty - 45f, 5.2f, Ink, 1f);
            p.Line(tx, ty - 40f, tx, ty - 21f, Ink, 0.96f);
            p.Line(tx + 1f, ty - 40f, tx + 1f, ty - 21f, Ink, 0.96f);
            p.Line(tx, ty - 21f, tx - 6f, ty - 1f, Ink, 0.96f);
            p.Line(tx, ty - 21f, tx + 7f, ty - 1f, Ink, 0.96f);
            p.Line(tx - 1f, ty - 21f, tx - 7f, ty - 1f, Ink, 0.96f);
            p.Line(tx + 1f, ty - 21f, tx + 8f, ty - 1f, Ink, 0.96f);
            p.Line(tx - 5f, ty - 35f, tx - 13f, ty - 29f, Ink, 0.96f);
            p.Line(tx + 5f, ty - 35f, tx + 12f, ty - 30f, Ink, 0.96f);
            if (recoil && age > 0f && age < 0.16f)
            {
                float hk = 1f - age / 0.16f;
                p.Line(tx - 4f, ty - 47f, tx + 6f, ty - 3f, PxColor.Hex("#FFFBE6"), 0.70f * hk);
                p.Line(tx + 5f, ty - 44f, tx - 8f, ty - 6f, PxColor.Hex("#FFD93A"), 0.55f * hk);
            }
        }
    }
}