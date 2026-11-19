// ============================================================
// 文件: Code/Combat/Fx/Particles/ParticleFieldProfile.cs
// 归属: CombatFx（通用持续粒子场）
// 职责: 一个持续粒子场的不可变参数描述——生成节奏、粒子寿命/尺寸/速度、
//       渲染层、场内上限、出生散布半径，以及场自身的淡入淡出与寿命。
// 说明: 这里只承载参数；图元取自 CombatFxArt 既有工厂，不引入外部素材。
// ============================================================
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>持续粒子场参数（按形态取默认值，外部可用 With* 覆盖）。</summary>
    public sealed class ParticleFieldProfile
    {
        public ParticleFieldKind Kind;

        /// <summary>生成间隔（秒/个）。</summary>
        public float Interval = 0.4f;

        /// <summary>单个粒子寿命（秒）。</summary>
        public float Life = 0.8f;

        /// <summary>粒子世界直径：出生 / 死亡（格）。</summary>
        public float Size0 = 0.15f, Size1 = 0.15f;

        /// <summary>速度基准（世界格/秒），方向由形态决定。</summary>
        public float Speed = 1.2f;

        /// <summary>渲染层。</summary>
        public FxLayer Layer = FxLayer.Ground;

        /// <summary>同层排序次序。</summary>
        public int Order;

        /// <summary>场内同时存活粒子上限（节奏上限；总量仍受 CombatFxCore 预算约束）。</summary>
        public int MaxParticles = 12;

        /// <summary>锚点周围出生散布半径（格）。</summary>
        public float AnchorRadius = 1.5f;

        /// <summary>场寿命（秒）；-1 = 持续到显式移除。</summary>
        public float FieldLife = -1f;

        /// <summary>场整体淡入 / 淡出时间（秒）。</summary>
        public float FadeIn = 0.3f, FadeOut = 0.5f;

        private ParticleFieldProfile() { }

        /// <summary>按形态取一套默认参数。</summary>
        public static ParticleFieldProfile For(ParticleFieldKind kind)
        {
            var p = new ParticleFieldProfile { Kind = kind };
            switch (kind)
            {
                case ParticleFieldKind.RiseMote:
                    p.Interval = 0.4f; p.Life = 0.9f;
                    p.Size0 = 0.12f; p.Size1 = 0.1f; p.Speed = 1.1f;
                    p.Layer = FxLayer.Ground; p.MaxParticles = 10; p.AnchorRadius = 1.5f;
                    break;
                case ParticleFieldKind.FallingAsh:
                    p.Interval = 0.35f; p.Life = 1.4f;
                    p.Size0 = 0.12f; p.Size1 = 0.08f; p.Speed = 0.8f;
                    p.Layer = FxLayer.Over; p.MaxParticles = 12; p.AnchorRadius = 2.5f;
                    break;
                case ParticleFieldKind.RisingSpark:
                    p.Interval = 0.18f; p.Life = 0.55f;
                    p.Size0 = 0.1f; p.Size1 = 0.06f; p.Speed = 2.4f;
                    p.Layer = FxLayer.Top; p.MaxParticles = 14; p.AnchorRadius = 1.2f;
                    break;
                case ParticleFieldKind.OrbitRune:
                    p.Interval = 0.5f; p.Life = 1.6f;
                    p.Size0 = 0.16f; p.Size1 = 0.16f; p.Speed = 1.0f;
                    p.Layer = FxLayer.Over; p.MaxParticles = 8; p.AnchorRadius = 1.8f;
                    break;
                case ParticleFieldKind.DriftWisp:
                    p.Interval = 0.6f; p.Life = 1.6f;
                    p.Size0 = 0.14f; p.Size1 = 0.1f; p.Speed = 0.5f;
                    p.Layer = FxLayer.Over; p.MaxParticles = 8; p.AnchorRadius = 2.5f;
                    break;
                case ParticleFieldKind.FlowMist:
                    p.Interval = 0.8f; p.Life = 2.6f;
                    p.Size0 = 1.6f; p.Size1 = 2.2f; p.Speed = 0.4f;
                    p.Layer = FxLayer.Behind; p.MaxParticles = 6; p.AnchorRadius = 3f;
                    break;
            }
            return p;
        }

        public ParticleFieldProfile WithInterval(float v) { Interval = v; return this; }
        public ParticleFieldProfile WithLife(float v) { Life = v; return this; }
        public ParticleFieldProfile WithSize(float from, float to) { Size0 = from; Size1 = to; return this; }
        public ParticleFieldProfile WithSpeed(float v) { Speed = v; return this; }
        public ParticleFieldProfile WithLayer(FxLayer layer, int order = 0) { Layer = layer; Order = order; return this; }
        public ParticleFieldProfile WithMax(int n) { MaxParticles = n; return this; }
        public ParticleFieldProfile WithRadius(float r) { AnchorRadius = r; return this; }
        public ParticleFieldProfile WithFieldLife(float seconds) { FieldLife = seconds; return this; }
        public ParticleFieldProfile WithFade(float fadeIn, float fadeOut) { FadeIn = fadeIn; FadeOut = fadeOut; return this; }
    }
}
