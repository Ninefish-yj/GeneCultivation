#if UNIT_TESTS
using System.Collections.Generic;
using Code.Combat.Moves;
using Xunit;

namespace GeneCultivation.Tests.Combat
{
    /// <summary>假宿主：只记录演出层回调了什么，验证时间轴触发的顺序 / 次数 / 参数。</summary>
    internal sealed class FakeShowHost : IActionShowHost
    {
        public long SidVal = 2001L;
        public bool AliveFlag = true;

        public readonly List<ActionGhost> Ghosts = new List<ActionGhost>();
        public readonly List<float> GhostDirX = new List<float>();
        public readonly List<int> GhostTint = new List<int>();
        public int HitStops;
        public float HitStopSeconds = -1f;
        public readonly List<float> HitStopAt = new List<float>();
        public int Dims;
        public float DimAlpha = -1f, DimHold = -1f, DimFade = -1f;

        public long Sid { get { return SidVal; } }
        public bool Alive { get { return AliveFlag; } }

        public void OnGhost(ActionGhost pGhost, float pDirX, float pDirY, int pTintRgb)
        {
            Ghosts.Add(pGhost);
            GhostDirX.Add(pDirX);
            GhostTint.Add(pTintRgb);
        }

        public void OnHitStop(float pSeconds)
        {
            HitStops++;
            HitStopSeconds = pSeconds;
        }

        public void OnDim(float pAlpha, float pHold, float pFadeOut)
        {
            Dims++;
            DimAlpha = pAlpha;
            DimHold = pHold;
            DimFade = pFadeOut;
        }
    }

    public class ActionShowTests
    {
        private const float Step = 0.01f;

        /// <summary>按 Step 推进 pSeconds，返回每步时刻的槽（槽被回收则返回 null）。</summary>
        private static void Advance(ActionShowRuntime pRt, FakeShowHost pHost, float pSeconds, List<float> pGhostAt = null, List<float> pHitAt = null)
        {
            int n = (int)System.Math.Round(pSeconds / Step);
            for (int i = 0; i < n; i++)
            {
                int g0 = pHost.Ghosts.Count, h0 = pHost.HitStops;
                pRt.Tick(Step);
                float t = (i + 1) * Step;
                if (pGhostAt != null && pHost.Ghosts.Count > g0) pGhostAt.Add(t);
                if (pHitAt != null && pHost.HitStops > h0) pHitAt.Add(t);
            }
        }

        [Fact]
        public void YaxinClip_Registered_AndShapeSane()
        {
            ActionClip clip;
            Assert.True(ActionClips.TryGet("tq_yaxin", out clip));
            Assert.NotNull(clip);
            Assert.Equal(1, ActionClips.Count);
            Assert.Equal(0.90f, clip.Duration, 3);
            Assert.Equal(0.30f, clip.HitT, 3);
            Assert.True(clip.HitStop > 0f && clip.HitStop <= 0.1f);
            Assert.True(clip.Dim);
            Assert.True(clip.DimAlpha > 0f && clip.DimAlpha < 0.5f);
            Assert.Equal(3, clip.Ghosts.Length);
            float prev = -1f;
            for (int i = 0; i < clip.Ghosts.Length; i++)
            {
                ActionGhost g = clip.Ghosts[i];
                Assert.True(g.T > prev, "残影时间点必须严格升序");
                Assert.True(g.T < clip.HitT, "残影只落在命中之前");
                Assert.True(g.Alpha > 0f && g.Alpha < 1f);
                Assert.True(g.Life > 0f);
                Assert.True(g.Scale > 0.5f && g.Scale <= 1.0f);
                prev = g.T;
            }
        }

        [Fact]
        public void UnknownTechnique_NotRegistered()
        {
            ActionClip clip;
            Assert.False(ActionClips.TryGet("tq_not_exist", out clip));
            Assert.False(ActionClips.TryGet(null, out clip));
            Assert.False(ActionClips.TryGet("", out clip));
        }

        [Fact]
        public void Timeline_FiresGhostsInOrder_ThenHitOnce()
        {
            var rt = new ActionShowRuntime();
            var host = new FakeShowHost();
            ActionClip clip;
            ActionClips.TryGet("tq_yaxin", out clip);

            Assert.NotNull(rt.Play(host, clip, 1f, 0f));
            Assert.Equal(1, rt.Count);

            var ghostAt = new List<float>();
            var hitAt = new List<float>();
            Advance(rt, host, 1.20f, ghostAt, hitAt);

            Assert.Equal(3, host.Ghosts.Count);
            Assert.Equal(3, ghostAt.Count);
            for (int i = 0; i < 3; i++)
            {
                // 累加步长有浮点误差，允许落在 [T, T + 一步] 内
                Assert.InRange(ghostAt[i], clip.Ghosts[i].T - Step - 1e-4f, clip.Ghosts[i].T + Step + 1e-4f);
                Assert.Equal(clip.Ghosts[i].T, host.Ghosts[i].T, 3);
                Assert.Equal(1f, host.GhostDirX[i], 3);
                Assert.Equal(clip.TintRgb, host.GhostTint[i]);
            }
            Assert.Equal(1, host.HitStops);
            Assert.Single(hitAt);
            Assert.InRange(hitAt[0], 0.29f, 0.31f + 1e-4f);
            Assert.Equal(clip.HitStop, host.HitStopSeconds, 3);
            Assert.Equal(1, host.Dims);
            Assert.Equal(clip.DimAlpha, host.DimAlpha, 3);
            Assert.Equal(clip.DimHold, host.DimHold, 3);
            Assert.Equal(clip.DimFade, host.DimFade, 3);

            // 走完即回收，之后不再发任何事件
            Assert.Equal(0, rt.Count);
            Advance(rt, host, 0.50f);
            Assert.Equal(3, host.Ghosts.Count);
            Assert.Equal(1, host.HitStops);
            Assert.Equal(1, host.Dims);
        }

        [Fact]
        public void ZeroStep_FiresNothing_AndLargeStepIsClamped()
        {
            var rt = new ActionShowRuntime();
            var host = new FakeShowHost();
            ActionClip clip;
            ActionClips.TryGet("tq_yaxin", out clip);
            rt.Play(host, clip, 1f, 0f);

            rt.Tick(0f);
            Assert.Equal(0, host.Ghosts.Count);

            // 单帧 5 秒只按 MaxStep 记，不能一帧跳过整条演出
            rt.Tick(5f);
            Assert.Equal(ActionShowRuntime.MaxStep, rt.SlotOf(host).T, 3);
            Assert.Equal(0, host.Ghosts.Count);
            Assert.Equal(0, host.HitStops);
        }

        [Fact]
        public void Death_DropsSlot_WithoutRest()
        {
            var rt = new ActionShowRuntime();
            var host = new FakeShowHost();
            ActionClip clip;
            ActionClips.TryGet("tq_yaxin", out clip);
            rt.Play(host, clip, 1f, 0f);
            Advance(rt, host, 0.15f);          // 第一枚残影已发，命中未到
            Assert.Equal(1, host.Ghosts.Count);
            Assert.Equal(0, host.HitStops);

            host.AliveFlag = false;
            rt.Tick(Step);
            Assert.Equal(0, rt.Count);
            Advance(rt, host, 0.60f);
            Assert.Equal(1, host.Ghosts.Count);
            Assert.Equal(0, host.HitStops);
        }

        [Fact]
        public void PoolReuse_SidChange_DropsSlot_NoCuesOnNewUnit()
        {
            var rt = new ActionShowRuntime();
            var host = new FakeShowHost();
            ActionClip clip;
            ActionClips.TryGet("tq_yaxin", out clip);
            rt.Play(host, clip, 1f, 0f);
            Advance(rt, host, 0.05f);

            host.SidVal = 9999L;               // 原单位被回收，槽位换成了另一个单位
            rt.Tick(Step);
            Assert.Equal(0, rt.Count);
            Advance(rt, host, 0.60f);
            Assert.Equal(0, host.Ghosts.Count);
            Assert.Equal(0, host.HitStops);
            Assert.Equal(0, host.Dims);
        }

        [Fact]
        public void Play_DeadOrAnonymousHost_Rejected()
        {
            var rt = new ActionShowRuntime();
            var host = new FakeShowHost { AliveFlag = false };
            ActionClip clip;
            ActionClips.TryGet("tq_yaxin", out clip);
            Assert.Null(rt.Play(host, clip, 1f, 0f));

            host.AliveFlag = true;
            host.SidVal = 0L;
            Assert.Null(rt.Play(host, clip, 1f, 0f));
            Assert.Equal(0, rt.Count);
        }

        [Fact]
        public void Cancel_And_CancelAll_StopAllCues()
        {
            var rt = new ActionShowRuntime();
            var host = new FakeShowHost();
            ActionClip clip;
            ActionClips.TryGet("tq_yaxin", out clip);
            rt.Play(host, clip, 1f, 0f);
            Advance(rt, host, 0.05f);
            rt.Cancel(host);
            Assert.Equal(0, rt.Count);
            Advance(rt, host, 0.60f);
            Assert.Equal(0, host.Ghosts.Count);
            Assert.Equal(0, host.HitStops);

            var h2 = new FakeShowHost();
            rt.Play(h2, clip, 1f, 0f);
            rt.CancelAll();
            Assert.Equal(0, rt.Count);
            Advance(rt, h2, 0.60f);
            Assert.Equal(0, h2.Ghosts.Count);
        }

        [Fact]
        public void Replay_SameHost_RestartsCleanly()
        {
            var rt = new ActionShowRuntime();
            var host = new FakeShowHost();
            ActionClip clip;
            ActionClips.TryGet("tq_yaxin", out clip);
            rt.Play(host, clip, 1f, 0f);
            Advance(rt, host, 0.40f);          // 残影 3 + 命中 1 次
            Assert.Equal(3, host.Ghosts.Count);
            Assert.Equal(1, host.HitStops);

            // 同单位立刻再放一次：旧槽原地重置，不叠加两条
            Assert.NotNull(rt.Play(host, clip, -1f, 0f));
            Assert.Equal(1, rt.Count);
            var ghostAt = new List<float>();
            Advance(rt, host, 0.40f, ghostAt);
            Assert.Equal(6, host.Ghosts.Count);
            Assert.Equal(2, host.HitStops);
            Assert.Equal(-1f, host.GhostDirX[3], 3);
        }

        [Fact]
        public void CueAtTimeZero_OrWithoutGhosts_IsTolerated()
        {
            var rt = new ActionShowRuntime();
            var host = new FakeShowHost();
            var clip = new ActionClip("tq_edge", 0.20f, 0f, 0f, false, 0f, 0f, 0f, 0xFFFFFF, null);
            Assert.NotNull(rt.Play(host, clip, 0f, 1f));
            Advance(rt, host, 0.25f);
            Assert.Equal(0, host.Ghosts.Count);
            Assert.Equal(0, host.HitStops);
            Assert.Equal(0, host.Dims);
            Assert.Equal(0, rt.Count);
        }
    }
}
#endif