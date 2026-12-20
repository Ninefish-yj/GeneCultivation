using System;

namespace Code.Combat.Moves
{
    /// <summary>姿态段缓动。写在「到达该键」上：这一段从上一个键走到这个键用这条曲线。</summary>
    public enum PostureEase
    {
        Linear = 0,
        InQuad = 1,
        OutQuad = 2,
        InOut = 3,
        OutCubic = 4,
        OutBack = 5,
        Hold = 6
    }

    /// <summary>
    /// 一帧姿态的纯数值描述（不依赖 UnityEngine，可在单测里直接跑）：
    /// 真实单位的渲染字段由 <see cref="PostureRuntime"/> 按这个结构写回，逻辑坐标一概不动。
    /// </summary>
    public struct PosturePose
    {
        /// <summary>俯仰角（度）：正 = 朝朝向侧前倾（前倾），负 = 后仰。运行时按施法方向换成 world z。</summary>
        public float Rot;
        /// <summary>横向挤压/拉伸倍数（1 = 原样；蓄势压扁 &gt;1，发力拉长 &lt;1）。</summary>
        public float Sx;
        /// <summary>纵向拉伸/挤压倍数（1 = 原样；蓄势压扁 &lt;1，发力拉长 &gt;1）。</summary>
        public float Sy;
        /// <summary>沿施法方向的前探位移（格）。</summary>
        public float Fwd;
        /// <summary>垂直施法方向的侧移（格；正 = 施法方向逆时针转 90° 的一侧）。</summary>
        public float Side;
        /// <summary>腾空高度（格；正 = 向上）。</summary>
        public float Up;
        /// <summary>倾斜补偿枢轴高度（格，按 1 倍体型计）：绕脚底转会把身体甩偏，用它把身体中心拽回原位。</summary>
        public float Pivot;
        /// <summary>此项为真时本帧隐藏脚下影子（腾空/翻滚帧）。</summary>
        public bool HideShadow;

        public const float DefaultPivot = 0.22f;

        public static PosturePose Neutral
        {
            get
            {
                PosturePose p;
                p.Rot = 0f; p.Sx = 1f; p.Sy = 1f; p.Fwd = 0f; p.Side = 0f; p.Up = 0f;
                p.Pivot = DefaultPivot; p.HideShadow = false;
                return p;
            }
        }
    }

    /// <summary>姿态关键键：绝对时间 T（秒），到达本键时用 Ease 缓动。</summary>
    public struct PostureKey
    {
        public float T;
        public PosturePose Pose;
        public PostureEase Ease;
    }

    /// <summary>
    /// 一条招式的姿态轨道：按秒对齐的关键姿态序列（Wind 蓄势 → Act 爆发 → Impact 定帧 → Recover 回弹）。
    /// 纯数据 + 纯数学求值，和世界/引擎无关。
    /// </summary>
    public sealed class PostureTrack
    {
        public readonly string Id;
        public readonly float Duration;
        public readonly PostureKey[] Keys;

        public PostureTrack(string pId, float pDuration, params PostureKey[] pKeys)
        {
            Id = pId ?? string.Empty;
            Duration = pDuration > 0f ? pDuration : 0.5f;
            Keys = pKeys ?? new PostureKey[0];
        }

        public int KeyCount { get { return Keys != null ? Keys.Length : 0; } }

        /// <summary>求 t 秒时的姿态；t 在首键之前取首键、末键之后取末键。</summary>
        public PosturePose Evaluate(float pT)
        {
            PostureKey[] ks = Keys;
            if (ks == null || ks.Length == 0) return PosturePose.Neutral;
            if (float.IsNaN(pT) || pT <= ks[0].T) return ks[0].Pose;
            int last = ks.Length - 1;
            if (pT >= ks[last].T) return ks[last].Pose;

            for (int i = 1; i <= last; i++)
            {
                if (pT <= ks[i].T)
                {
                    PostureKey a = ks[i - 1];
                    PostureKey b = ks[i];
                    float span = b.T - a.T;
                    float s = span > 1e-5f ? (pT - a.T) / span : 1f;
                    float e = ApplyEase(b.Ease, s);
                    return Lerp(a.Pose, b.Pose, e);
                }
            }
            return ks[last].Pose;
        }

        /// <summary>缓动求值。s 先钳到 [0,1]；OutBack 会短暂冲过 1 再回落（回弹）。</summary>
        public static float ApplyEase(PostureEase pEase, float pS)
        {
            float s = pS < 0f ? 0f : (pS > 1f ? 1f : pS);
            switch (pEase)
            {
                case PostureEase.InQuad: return s * s;
                case PostureEase.OutQuad: return 1f - (1f - s) * (1f - s);
                case PostureEase.InOut: return s * s * (3f - 2f * s);
                case PostureEase.OutCubic:
                {
                    float inv = 1f - s;
                    return 1f - inv * inv * inv;
                }
                case PostureEase.OutBack:
                {
                    const float c1 = 1.70158f;
                    const float c3 = c1 + 1f;
                    float inv = s - 1f;
                    return 1f + c3 * inv * inv * inv + c1 * inv * inv;
                }
                case PostureEase.Hold: return s > 0f ? 1f : 0f;
                default: return s;
            }
        }

        public static PosturePose Lerp(PosturePose a, PosturePose b, float e)
        {
            PosturePose r;
            r.Rot = a.Rot + (b.Rot - a.Rot) * e;
            r.Sx = a.Sx + (b.Sx - a.Sx) * e;
            r.Sy = a.Sy + (b.Sy - a.Sy) * e;
            r.Fwd = a.Fwd + (b.Fwd - a.Fwd) * e;
            r.Side = a.Side + (b.Side - a.Side) * e;
            r.Up = a.Up + (b.Up - a.Up) * e;
            r.Pivot = a.Pivot + (b.Pivot - a.Pivot) * e;
            r.HideShadow = e >= 0.5f ? b.HideShadow : a.HideShadow;
            return r;
        }

        // ---------- 建表用的紧凑写法 ----------
        // 形参顺序：时间(秒), 前倾角, Sx, Sy, 前探, 腾空, 缓动；侧移/藏影走 KS 重载。

        public static PostureKey K(float pT, float pRot, float pSx, float pSy, float pFwd, float pUp = 0f,
            PostureEase pEase = PostureEase.OutQuad)
        {
            return KS(pT, pRot, pSx, pSy, pFwd, 0f, pUp, pEase, false);
        }

        public static PostureKey KS(float pT, float pRot, float pSx, float pSy, float pFwd, float pSide, float pUp,
            PostureEase pEase = PostureEase.OutQuad, bool pHideShadow = false)
        {
            PostureKey k = new PostureKey();
            k.T = pT;
            k.Ease = pEase;
            PosturePose p = PosturePose.Neutral;
            p.Rot = pRot; p.Sx = pSx; p.Sy = pSy; p.Fwd = pFwd; p.Side = pSide; p.Up = pUp;
            p.HideShadow = pHideShadow;
            k.Pose = p;
            return k;
        }

        /// <summary>复位键：回到完全静止的中性姿态。</summary>
        public static PostureKey Rest(float pT, PostureEase pEase = PostureEase.InOut)
        {
            return KS(pT, 0f, 1f, 1f, 0f, 0f, 0f, pEase, false);
        }
    }
}