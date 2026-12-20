#if UNIT_TESTS
using System.Collections.Generic;
using Code.Combat.Moves;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Combat
{
    /// <summary>假宿主：只记字段，验证姿态运行时的写回 / 复位 / 死亡 / 池化换人保护。</summary>
    internal sealed class FakePostureHost : IPostureHost
    {
        public long Sid = 1001L;
        public bool AliveFlag = true;
        public float ScaleVal = 1f;
        public bool ShadowWasFlag = true;

        public float JumpX, JumpY;
        public float RotZ;
        public float Sx = 1f, Sy = 1f;
        public bool Shadow = true;
        public int Writes;
        public int Restores;

        public long SidProp { get { return Sid; } }
        long IPostureHost.Sid { get { return Sid; } }
        bool IPostureHost.Alive { get { return AliveFlag; } }
        float IPostureHost.Scale { get { return ScaleVal; } }
        bool IPostureHost.ShadowWas { get { return ShadowWasFlag; } }

        public void AddJump(float pDx, float pDy) { JumpX += pDx; JumpY += pDy; Writes++; }
        public void SetRotationZ(float pDeg) { RotZ = pDeg; Writes++; }
        public void SetScaleXY(float pSx, float pSy) { Sx = pSx; Sy = pSy; Writes++; }
        public void SetShadow(bool pShow) { Shadow = pShow; Writes++; }
        public void RestoreAll(bool pShadowWas)
        {
            RotZ = 0f; Sx = 1f; Sy = 1f; Shadow = pShadowWas; Restores++; Writes++;
        }
    }

    public class PostureRuntimeTests
    {
        private const float Eps = 1e-4f;

        // 蓄势后仰压扁 → 发力前倾拉长前探 → 定帧 → 回弹复位
        private static PostureTrack SampleTrack()
        {
            return new PostureTrack("tq_test", 0.60f,
                PostureTrack.Rest(0f, PostureEase.Linear),
                PostureTrack.K(0.10f, -12f, 1.12f, 0.88f, -0.10f, 0f, PostureEase.OutQuad),
                PostureTrack.K(0.20f, 30f, 0.90f, 1.15f, 0.40f, 0.10f, PostureEase.InQuad),
                PostureTrack.K(0.30f, 26f, 0.93f, 1.10f, 0.36f, 0.08f, PostureEase.Linear),
                PostureTrack.K(0.45f, 0f, 1f, 1f, 0f, 0f, PostureEase.OutBack),
                PostureTrack.Rest(0.60f, PostureEase.InOut));
        }

        private static void Step(PostureRuntime pRt, float pTotal, float pDt = 0.01f)
        {
            float t = 0f;
            while (t < pTotal - 1e-6f)
            {
                pRt.Tick(pDt);
                t += pDt;
            }
        }

        [Fact]
        public void Evaluate_HitsKeyPoses_AndOvershootsOnOutBack()
        {
            PostureTrack tr = SampleTrack();
            PosturePose wind = tr.Evaluate(0.10f);
            Assert.Equal(-12f, wind.Rot, 3);
            Assert.True(wind.Sx > 1f && wind.Sy < 1f, "蓄势应压扁 Sx>1,Sy<1");
            Assert.True(wind.Fwd < 0f, "蓄势应后拉");
            PosturePose act = tr.Evaluate(0.20f);
            Assert.Equal(30f, act.Rot, 3);
            Assert.True(act.Sx < 1f && act.Sy > 1f, "发力应拉长 Sx<1,Sy>1");
            Assert.True(act.Fwd > 0f && act.Up > 0f, "发力应前探+腾空");
            // OutBack 段中途会冲过中性（回弹过冲：Rot 越过 0 变正）
            bool overshoot = false;
            for (float t = 0.32f; t < 0.45f; t += 0.005f)
            {
                if (tr.Evaluate(t).Rot > 0.5f) { overshoot = true; break; }
            }
            Assert.True(overshoot, "OutBack 回弹应有过冲");
            Assert.Equal(0f, tr.Evaluate(0.60f).Rot, 4);
        }

        [Fact]
        public void Play_WritesRealFields_ForFacingRight_AndLeft()
        {
            const float deg2rad = 0.017453292f;
            // 朝 +x 施法：前倾 → z 为负（顺时针）
            FakePostureHost right = new FakePostureHost();
            PostureRuntime rt = new PostureRuntime();
            rt.Play(right, SampleTrack(), 1f, 0f);
            Step(rt, 0.20f);
            Assert.True(right.RotZ < -20f, "朝右前倾 z 应为负: " + right.RotZ);
            Assert.True(right.Sx < 1f && right.Sy > 1f, "拉长");
            Assert.True(right.JumpX > 0.20f, "前探应向 +x（含倾斜枢轴补偿后净前移）: " + right.JumpX);
            Assert.True(right.JumpY > 0.05f, "腾空/枢轴补偿应抬高: " + right.JumpY);

            // 朝 -x 施法：前倾 → z 为正（逆时针），前探向 -x
            FakePostureHost left = new FakePostureHost();
            PostureRuntime rt2 = new PostureRuntime();
            rt2.Play(left, SampleTrack(), -1f, 0f);
            Step(rt2, 0.20f);
            Assert.True(left.RotZ > 20f, "朝左前倾 z 应为正: " + left.RotZ);
            Assert.True(left.JumpX < -0.20f, "前探应向 -x: " + left.JumpX);
            Assert.InRange(left.JumpY, 0.05f, 1.0f);
            // 枢轴补偿不应把身体甩到地上
            Assert.True(left.JumpY >= 0f);
            _ = deg2rad;
        }

        [Fact]
        public void Finish_RestoresEveryField_AndKeepsForeignJumpOffset()
        {
            FakePostureHost h = new FakePostureHost();
            h.JumpX = 0.3f; h.JumpY = -0.05f;      // 别的通道（ActorMotion / CombatImpactPose）先写的偏移
            h.ScaleVal = 1.25f; h.ShadowWasFlag = false; h.Shadow = false;
            PostureRuntime rt = new PostureRuntime();
            rt.Play(h, SampleTrack(), 1f, 0f);
            Assert.True(rt.IsPlaying(h));
            Assert.Equal(1, rt.Count);

            Step(rt, 0.30f);
            Assert.True(h.Writes > 0);
            Step(rt, 0.35f);                        // 越过 0.60s 时长
            Assert.False(rt.IsPlaying(h));
            Assert.Equal(0, rt.Count);
            Assert.Equal(0f, h.RotZ, 4);
            Assert.Equal(1f, h.Sx, 4);
            Assert.Equal(1f, h.Sy, 4);
            Assert.False(h.Shadow, "show_shadow 应还回原值 false");
            Assert.Equal(0.3f, h.JumpX, 4);
            Assert.Equal(-0.05f, h.JumpY, 4);
            Assert.True(h.Restores >= 1);
        }

        [Fact]
        public void Restore_UsesActorScaleAsBase_AndRestoresShadowTrue()
        {
            FakePostureHost h = new FakePostureHost();
            h.ScaleVal = 1.4f;
            PostureRuntime rt = new PostureRuntime();
            rt.Play(h, SampleTrack(), 1f, 0f);
            Step(rt, 0.20f);
            // 姿态写的是倍数（Sx/Sy），基准 actor_scale 由宿主乘
            Assert.True(h.Sx < 1f && h.Sy > 1f);
            Step(rt, 0.50f);
            Assert.Equal(1f, h.Sx, 4);
            Assert.Equal(1f, h.Sy, 4);
            Assert.True(h.Shadow, "show_shadow 应还回原值 true");
        }

        [Fact]
        public void Cancel_RestoresImmediately()
        {
            FakePostureHost h = new FakePostureHost();
            PostureRuntime rt = new PostureRuntime();
            rt.Play(h, SampleTrack(), 1f, 0f);
            Step(rt, 0.22f);
            Assert.NotEqual(0f, h.RotZ);
            rt.Cancel(h);
            Assert.False(rt.IsPlaying(h));
            Assert.Equal(0f, h.RotZ, 4);
            Assert.Equal(1f, h.Sx, 4);
            Assert.Equal(1f, h.Sy, 4);
            Assert.Equal(0f, h.JumpX, 4);
            Assert.Equal(0f, h.JumpY, 4);
        }

        [Fact]
        public void Death_MidPlay_RestoresFields_ThenNeverTouchesAgain()
        {
            FakePostureHost h = new FakePostureHost();
            PostureRuntime rt = new PostureRuntime();
            rt.Play(h, SampleTrack(), 1f, 0f);
            Step(rt, 0.20f);
            Assert.NotEqual(0f, h.RotZ);

            h.AliveFlag = false;                    // 同一单位死亡（Sid 不变）
            rt.Tick(0.01f);
            Assert.False(rt.IsPlaying(h));
            Assert.Equal(0f, h.RotZ, 4);
            Assert.Equal(1f, h.Sx, 4);
            Assert.Equal(1f, h.Sy, 4);
            Assert.Equal(0f, h.JumpX, 4);
            Assert.Equal(0f, h.JumpY, 4);
            Assert.True(h.Shadow);

            int writesAfterDeath = h.Writes;
            rt.Tick(0.01f);
            rt.ApplyNow();
            Assert.Equal(writesAfterDeath, h.Writes);
        }

        [Fact]
        public void PooledReuse_IdentityChanged_DoesNotTouchNewOwner()
        {
            FakePostureHost h = new FakePostureHost();
            PostureRuntime rt = new PostureRuntime();
            rt.Play(h, SampleTrack(), 1f, 0f);
            Step(rt, 0.20f);
            Assert.NotEqual(0f, h.RotZ);

            // 对象池复用：同一个宿主对象换了人（data.id 变了），字段被人为重置成新单位的原样
            h.Sid = 2002L;
            h.RotZ = 0f; h.Sx = 1f; h.Sy = 1f; h.JumpX = 0f; h.JumpY = 0f; h.Shadow = true;
            int writesBefore = h.Writes;

            rt.Tick(0.01f);
            Assert.False(rt.IsPlaying(h));
            Assert.Equal(writesBefore, h.Writes);        // 既不复位也不写姿态
            Assert.Equal(0f, h.RotZ, 4);
            Assert.Equal(1f, h.Sx, 4);
            Assert.Equal(0, h.Restores);                 // 未对新单位调用复位

            rt.ApplyNow();
            rt.Tick(0.01f);
            Assert.Equal(writesBefore, h.Writes);
        }

        [Fact]
        public void ApplyNow_RestampsPoseWithoutAdvancingTime()
        {
            FakePostureHost h = new FakePostureHost();
            PostureRuntime rt = new PostureRuntime();
            rt.Play(h, SampleTrack(), 1f, 0f);
            Step(rt, 0.20f);
            float rot = h.RotZ;
            PostureSlot slot = rt.SlotOf(h);
            float t0 = slot.T;

            // 模拟原版 updateRotations 在帧内把 target_angle.z 往 0 拉回
            h.RotZ = 0f;
            rt.ApplyNow();
            Assert.Equal(rot, h.RotZ, 4);                // 渲染前盖章写回姿态值
            Assert.Equal(t0, slot.T, 5);                 // 不推进时间
        }

        [Fact]
        public void Replay_OnSameHost_RestoresOldFirst_NoOffsetLeak()
        {
            FakePostureHost h = new FakePostureHost();
            PostureRuntime rt = new PostureRuntime();
            rt.Play(h, SampleTrack(), 1f, 0f);
            Step(rt, 0.20f);
            float peak = h.JumpX;
            Assert.True(peak > 0.2f);

            rt.Play(h, SampleTrack(), 1f, 0f);           // 同单位再起一条
            Assert.Equal(1, rt.Count);
            Assert.True(h.JumpX < 0.05f, "旧轨增量应先退回: " + h.JumpX);
            Assert.Equal(0f, h.RotZ, 4);

            Step(rt, 0.7f);
            Assert.Equal(0f, h.JumpX, 4);
            Assert.Equal(0f, h.JumpY, 4);
            Assert.False(rt.IsPlaying(h));
        }

        [Fact]
        public void CancelAll_WorldReset_RestoresEverySlot()
        {
            FakePostureHost a = new FakePostureHost();
            FakePostureHost b = new FakePostureHost();
            b.Sid = 1002L;
            PostureRuntime rt = new PostureRuntime();
            rt.Play(a, SampleTrack(), 1f, 0f);
            rt.Play(b, SampleTrack(), 0f, 1f);
            Step(rt, 0.20f);
            Assert.Equal(2, rt.Count);
            rt.CancelAll();
            Assert.Equal(0, rt.Count);
            Assert.Equal(0f, a.RotZ, 4);
            Assert.Equal(0f, b.RotZ, 4);
            Assert.Equal(0f, a.JumpX, 4);
            Assert.Equal(0f, a.JumpY, 4);
            Assert.Equal(0f, b.JumpX, 4);
            Assert.Equal(0f, b.JumpY, 4);
        }

        [Fact]
        public void ZeroDirection_FallsBackToForward_AndInvalidInputsAreSafe()
        {
            FakePostureHost h = new FakePostureHost();
            PostureRuntime rt = new PostureRuntime();
            Assert.Null(rt.Play(null, SampleTrack(), 1f, 0f));
            Assert.Null(rt.Play(h, null, 1f, 0f));
            PostureSlot slot = rt.Play(h, SampleTrack(), 0f, 0f);
            Assert.NotNull(slot);
            Assert.Equal(1f, slot.DirX, 4);
            rt.Tick(float.NaN);
            rt.Tick(-1f);
            rt.ApplyNow();
            Assert.True(rt.IsPlaying(h));
        }
    }

    public class PostureTracksTests
    {
        // 九律 47 条（排除 9 条 PxTechDomain 六阶场域薄壳：留温/续薪/焦风/熔窟/原火/心炉/天焚/不熄/归位）
        public static readonly string[] NineDomainExcluded =
        {
            "tq_liuwen", "tq_xuxin", "tq_jiaofeng", "tq_rongku", "tq_yuanhuo",
            "tq_xinlu", "tq_tianfen", "tq_buxi", "tq_guiwei"
        };

        private static IEnumerable<KeyValuePair<string, PostureTrack>> AllTracks()
        {
            foreach (KeyValuePair<string, PostureTrack> kv in PostureTracks.All) yield return kv;
        }

        [Fact]
        public void Table_CoversExactly47_NineLawTechniques()
        {
            Assert.Equal(47, PostureTracks.Count);
            foreach (KeyValuePair<string, PostureTrack> kv in AllTracks())
            {
                Assert.Equal(kv.Key, kv.Value.Id);
                Assert.False(System.Array.IndexOf(NineDomainExcluded, kv.Key) >= 0, "不应包含六阶场域薄壳: " + kv.Key);
                Assert.NotNull(TechniqueRoster.Find(kv.Key).Id);
            }
            // 反查：九律 56 条里除去 9 条六阶场域薄壳，其余 47 条每条都必须有姿态轨
            // （其余 126 条超能的技巧走自绘 px-tech 特效，不在九律姿态轨表范围）
            foreach (Code.Realm.AbilityCodex.TechniqueRow row in TechniqueRoster.All)
            {
                if (row.RequireEntryId == null || !row.RequireEntryId.StartsWith("sprite_00")) continue;
                if (System.Array.IndexOf(NineDomainExcluded, row.Id) >= 0) continue;
                Assert.True(PostureTracks.TryGet(row.Id, out PostureTrack t), "缺姿态轨: " + row.Id);
                Assert.NotNull(t);
            }
        }

        [Fact]
        public void EveryTrack_HasValidKeyShape_AndEndsNeutral()
        {
            foreach (KeyValuePair<string, PostureTrack> kv in AllTracks())
            {
                PostureTrack tr = kv.Value;
                Assert.True(tr.Duration >= 0.5f && tr.Duration <= 6f, tr.Id + " 时长不合理: " + tr.Duration);
                Assert.True(tr.KeyCount >= 5, tr.Id + " 关键键太少: " + tr.KeyCount);
                Assert.Equal(0f, tr.Keys[0].T, 4);
                for (int i = 0; i < tr.Keys.Length; i++)
                {
                    PostureKey k = tr.Keys[i];
                    Assert.False(float.IsNaN(k.T) || float.IsNaN(k.Pose.Rot) || float.IsNaN(k.Pose.Sx) || float.IsNaN(k.Pose.Sy)
                        || float.IsNaN(k.Pose.Fwd) || float.IsNaN(k.Pose.Side) || float.IsNaN(k.Pose.Up), tr.Id + " 键含 NaN");
                    Assert.InRange(k.Pose.Rot, -45f, 45f);
                    Assert.InRange(k.Pose.Sx, 0.6f, 1.5f);
                    Assert.InRange(k.Pose.Sy, 0.6f, 1.5f);
                    Assert.InRange(k.Pose.Fwd, -0.5f, 1.0f);
                    Assert.InRange(k.Pose.Side, -1.0f, 1.0f);
                    Assert.InRange(k.Pose.Up, 0f, 0.8f);
                    if (i > 0) Assert.True(k.T > tr.Keys[i - 1].T, tr.Id + " 键时间必须严格递增 @" + i);
                }
                Assert.True(tr.Keys[tr.Keys.Length - 1].T <= tr.Duration + 1e-4f, tr.Id + " 末键超出时长");
                PosturePose end = tr.Evaluate(tr.Duration);
                Assert.Equal(0f, end.Rot, 3);
                Assert.Equal(1f, end.Sx, 3);
                Assert.Equal(1f, end.Sy, 3);
                Assert.Equal(0f, end.Fwd, 3);
                Assert.Equal(0f, end.Side, 3);
                Assert.Equal(0f, end.Up, 3);
            }
        }

        [Fact]
        public void EveryTrack_ActuallyMovesTheUnit_And47TracksAreDistinct()
        {
            HashSet<string> signatures = new HashSet<string>();
            foreach (KeyValuePair<string, PostureTrack> kv in AllTracks())
            {
                PostureTrack tr = kv.Value;
                float maxAbsRot = 0f, maxFwd = 0f, maxAbsSide = 0f, maxUp = 0f;
                float minSx = 9f, maxSx = 0f, minSy = 9f, maxSy = 0f;
                for (float t = 0f; t <= tr.Duration + 1e-4f; t += 0.01f)
                {
                    PosturePose p = tr.Evaluate(t);
                    if (p.Rot < 0f ? -p.Rot > maxAbsRot : p.Rot > maxAbsRot) maxAbsRot = p.Rot < 0f ? -p.Rot : p.Rot;
                    if (p.Fwd > maxFwd) maxFwd = p.Fwd;
                    if (p.Side < 0f ? -p.Side > maxAbsSide : p.Side > maxAbsSide) maxAbsSide = p.Side < 0f ? -p.Side : p.Side;
                    if (p.Up > maxUp) maxUp = p.Up;
                    if (p.Sx < minSx) minSx = p.Sx;
                    if (p.Sx > maxSx) maxSx = p.Sx;
                    if (p.Sy < minSy) minSy = p.Sy;
                    if (p.Sy > maxSy) maxSy = p.Sy;
                }
                float body = maxAbsRot + maxFwd * 40f + maxAbsSide * 40f + maxUp * 60f
                    + (maxSx - minSx) * 60f + (maxSy - minSy) * 60f;
                Assert.True(body > 18f, tr.Id + " 姿态幅度过小，真实单位几乎不动: " + body);
                // 收尾必须回正：末段（最后 15%）贴中性
                PosturePose settled = tr.Evaluate(tr.Duration);
                Assert.Equal(1f, settled.Sx, 3);
                Assert.Equal(1f, settled.Sy, 3);

                System.Text.StringBuilder sig = new System.Text.StringBuilder();
                foreach (PostureKey k in tr.Keys)
                {
                    sig.Append((int)System.Math.Round(k.T * 100f)).Append(':')
                       .Append((int)System.Math.Round(k.Pose.Rot)).Append(',')
                       .Append((int)System.Math.Round(k.Pose.Sx * 100f)).Append(',')
                       .Append((int)System.Math.Round(k.Pose.Sy * 100f)).Append(',')
                       .Append((int)System.Math.Round(k.Pose.Fwd * 100f)).Append(',')
                       .Append((int)System.Math.Round(k.Pose.Side * 100f)).Append(',')
                       .Append((int)System.Math.Round(k.Pose.Up * 100f)).Append('|');
                }
                Assert.True(signatures.Add(sig.ToString()), tr.Id + " 与其他技巧姿态完全相同（不允许 47 条一个动作）");
            }
            Assert.Equal(47, signatures.Count);
        }

        [Fact]
        public void KnownSemantics_SmashLeansForward_StompSquashesThenHops_ThrustStretches()
        {
            // 燎刃（劈斩）：前倾角必须落在 25~40° 且带前探
            PostureTrack slash = PostureTracks.Get("tq_liaoren");
            float maxRot = 0f, maxFwd = 0f;
            for (float t = 0f; t <= slash.Duration; t += 0.01f)
            {
                PosturePose p = slash.Evaluate(t);
                if (p.Rot > maxRot) maxRot = p.Rot;
                if (p.Fwd > maxFwd) maxFwd = p.Fwd;
            }
            Assert.InRange(maxRot, 25f, 40f);
            Assert.True(maxFwd >= 0.3f);

            // 熔骨穿（直刺）：发力帧拉长（Sy>1）且前探
            PostureTrack pierce = PostureTracks.Get("tq_ronggu");
            bool stretched = false;
            for (float t = 0f; t <= pierce.Duration; t += 0.005f)
            {
                PosturePose p = pierce.Evaluate(t);
                if (p.Sy >= 1.08f && p.Fwd >= 0.3f) stretched = true;
            }
            Assert.True(stretched, "突刺应有拉长+前探帧");

            // 灼环（跺地）：先压扁（Sx>1,Sy<1）再弹起（Up>0）
            PostureTrack stomp = PostureTracks.Get("tq_zhuohuan");
            bool squashed = false, hopped = false;
            for (float t = 0f; t <= stomp.Duration; t += 0.005f)
            {
                PosturePose p = stomp.Evaluate(t);
                if (p.Sx >= 1.1f && p.Sy <= 0.9f) squashed = true;
                if (p.Up >= 0.1f) hopped = true;
            }
            Assert.True(squashed, "跺地应先压低压扁");
            Assert.True(hopped, "跺地应弹起");
        }
    }
}
#endif