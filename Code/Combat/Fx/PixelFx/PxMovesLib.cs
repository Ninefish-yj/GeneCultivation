using System;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 招式（move）合成器：对应上游 core/chain.js。一条 cue 记录用哪个子特效、何时开始、到何时截止、
    /// 以及随招式时间变化的本地 x/y（弹道只是一条位置随时间变化的特效）。子特效到点才惰性创建，
    /// 创建当帧不推进，之后每帧各自走自己的局部时钟；画前把外层定位平移到 cue 位置，画完还原。
    /// </summary>
    public sealed class PxCue
    {
        /// <summary>开始时刻（招式本地秒）。</summary>
        public readonly float T;
        /// <summary>截止时刻；超过即不再创建/推进/绘制。</summary>
        public readonly float Until;
        /// <summary>子特效工厂：cue 到点时才惰性实例化。</summary>
        public readonly Func<IPxEffect> Factory;
        /// <summary>本地 x：常数或招式时间的函数。</summary>
        public readonly Func<float, float> X;
        /// <summary>本地 y：常数或招式时间的函数。</summary>
        public readonly Func<float, float> Y;

        public IPxEffect Inst;
        public bool Over;

        public PxCue(float t, float until, Func<IPxEffect> factory,
            Func<float, float> x, Func<float, float> y)
        {
            T = t;
            Until = until;
            Factory = factory;
            X = x;
            Y = y;
        }
    }

    /// <summary>招式合成的通用推进与绘制流程，供各 move 类复用。</summary>
    public static class PxMovesLib
    {
        /// <summary>不截止：cue 一直活到招式结束。</summary>
        public const float Forever = float.PositiveInfinity;

        /// <summary>推进一条 cue：到点惰性创建（创建当帧不更新），之后逐帧更新；超过截止即标记结束。</summary>
        public static void Update(PxCue cue, float moveT, float dt)
        {
            if (cue.Over || moveT < cue.T) return;
            if (cue.Inst == null)
            {
                cue.Inst = cue.Factory();
            }
            else
            {
                cue.Inst.Update(dt);
            }
            if (moveT >= cue.Until) cue.Over = true;
        }

        /// <summary>在 cue 位置画子特效的背层，画完还原外层定位。</summary>
        public static void DrawBack(PxPainter p, PxCue cue, float moveT)
        {
            if (cue.Inst == null || cue.Over) return;
            float bx = p.Tx, by = p.Ty;
            p.Place(bx + cue.X(moveT), by + cue.Y(moveT));
            cue.Inst.DrawBack(p);
            p.Place(bx, by);
        }

        /// <summary>在 cue 位置画子特效的前层，画完还原外层定位。</summary>
        public static void Draw(PxPainter p, PxCue cue, float moveT)
        {
            if (cue.Inst == null || cue.Over) return;
            float bx = p.Tx, by = p.Ty;
            p.Place(bx + cue.X(moveT), by + cue.Y(moveT));
            cue.Inst.Draw(p);
            p.Place(bx, by);
        }
    }
}
