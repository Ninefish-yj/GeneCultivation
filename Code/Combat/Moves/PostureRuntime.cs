using System;
using System.Collections.Generic;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 姿态写回的宿主抽象：只暴露真实单位需要被写的那几个渲染字段。
    /// 运行时（<see cref="PostureRuntime"/>）只认这组方法，不引用 UnityEngine ——
    /// 单元测试用假宿主即可验证写回、复位、死亡与非死亡保护。
    /// 主工程实现见 ActorPostureHost（Actor 适配）。
    /// </summary>
    public interface IPostureHost
    {
        /// <summary>单位身份（Actor.data.id）；对象池复用后变人，身份会变。</summary>
        long Sid { get; }
        /// <summary>单位非空且存活。</summary>
        bool Alive { get; }
        /// <summary>体型基准（actor_scale），current_scale 以它为底再乘姿态的 Sx/Sy。</summary>
        float Scale { get; }
        /// <summary>绑定时缓存的 show_shadow 原值（复位时还回去）。</summary>
        bool ShadowWas { get; }

        /// <summary>增量改 move_jump_offset（只加不覆盖，与其他写这通道的系统共存）。</summary>
        void AddJump(float pDx, float pDy);
        /// <summary>写俯仰（target_angle / current_rotation 的 z，y 保持 flip_angle）。</summary>
        void SetRotationZ(float pDeg);
        /// <summary>写挤压/拉伸后的 current_scale = (Scale*Sx, Scale*Sy, 1)。</summary>
        void SetScaleXY(float pSx, float pSy);
        /// <summary>写 show_shadow。</summary>
        void SetShadow(bool pShow);
        /// <summary>复位俯仰/缩放/影子（并标 dirty_current_tile）。不含 move_jump_offset 的归还。</summary>
        void RestoreAll(bool pShadowWas);
    }

    /// <summary>一个正在跑的姿态槽位：记录时间、方向与本槽已写进宿主的增量，收尾时逐项退回。</summary>
    public sealed class PostureSlot
    {
        public IPostureHost Host;
        public PostureTrack Track;
        public long Sid;
        public float T;
        public float DirX, DirY;
        /// <summary>前倾角 → world z 的符号：朝 +x 施法时前倾为负 z（顺时针），朝 -x 为正 z。</summary>
        public float Facing = -1f;
        public float AppliedJumpX, AppliedJumpY;
        public float AppliedRot;
        public float AppliedSx = 1f, AppliedSy = 1f;
        public bool AppliedShadow = true;
    }

    /// <summary>
    /// 真实单位姿态轨运行时：按关键姿态轨道逐帧把姿态写进宿主的渲染字段。
    /// 约束：
    ///  · 位移一律走 move_jump_offset 的增量（先算「这次要写 - 上次已写」的差再补），与 ActorMotion / CombatImpactPose 互不覆盖；
    ///  · 不改 current_position / 寻路 / 碰撞 / 伤害结算；
    ///  · 结束、取消、死亡、清场都要把俯仰/缩放/影子复位并退回 move_jump_offset 增量；
    ///  · 对象池复用（Sid 变了）后只丢弃槽位，绝不对新单位写或复位任何字段。
    /// </summary>
    public sealed class PostureRuntime
    {
        private const float Deg2Rad = 0.017453292f;
        private const float MaxStep = 0.05f;

        private readonly Dictionary<IPostureHost, PostureSlot> _slots = new Dictionary<IPostureHost, PostureSlot>(16);
        private readonly List<IPostureHost> _finished = new List<IPostureHost>(8);

        public int Count { get { return _slots.Count; } }

        public PostureSlot SlotOf(IPostureHost pHost)
        {
            PostureSlot s;
            return pHost != null && _slots.TryGetValue(pHost, out s) ? s : null;
        }

        public bool IsPlaying(IPostureHost pHost)
        {
            return pHost != null && _slots.ContainsKey(pHost);
        }

        /// <summary>起一条姿态轨（同一宿主上一条未收完会先复位再起新的）。返回新槽位；参数无效返回 null。</summary>
        public PostureSlot Play(IPostureHost pHost, PostureTrack pTrack, float pDirX, float pDirY)
        {
            if (pHost == null || pTrack == null) return null;
            PostureSlot old;
            if (_slots.TryGetValue(pHost, out old))
            {
                Restore(old);
                _slots.Remove(pHost);
            }
            float len = (float)Math.Sqrt(pDirX * pDirX + pDirY * pDirY);
            float dx, dy;
            if (len < 1e-4f || float.IsNaN(len) || float.IsInfinity(len)) { dx = 1f; dy = 0f; }
            else { dx = pDirX / len; dy = pDirY / len; }

            PostureSlot s = new PostureSlot();
            s.Host = pHost;
            s.Track = pTrack;
            s.Sid = pHost.Sid;
            s.T = 0f;
            s.DirX = dx; s.DirY = dy;
            s.Facing = dx < -0.05f ? 1f : -1f;
            s.AppliedJumpX = 0f; s.AppliedJumpY = 0f;
            s.AppliedRot = 0f;
            s.AppliedSx = 1f; s.AppliedSy = 1f;
            s.AppliedShadow = pHost.ShadowWas;
            _slots[pHost] = s;
            WritePose(s, pTrack.Evaluate(0f), false);
            return s;
        }

        /// <summary>取消某宿主的姿态轨并复位（池化换人时不碰新单位）。</summary>
        public void Cancel(IPostureHost pHost)
        {
            if (pHost == null) return;
            PostureSlot s;
            if (!_slots.TryGetValue(pHost, out s)) return;
            Restore(s);
            _slots.Remove(pHost);
        }

        /// <summary>清场（世界重置等）：逐个复位后清空，池化换人的槽位只丢不复位。</summary>
        public void CancelAll()
        {
            foreach (KeyValuePair<IPostureHost, PostureSlot> kv in _slots)
            {
                if (kv.Value != null) Restore(kv.Value);
            }
            _slots.Clear();
            _finished.Clear();
        }

        /// <summary>推进时间并写回姿态；到时长/死亡/换人时收尾。</summary>
        public void Tick(float pDt)
        {
            if (_slots.Count == 0) return;
            float step = pDt;
            if (float.IsNaN(step) || step < 0f) step = 0f;
            if (step > MaxStep) step = MaxStep;

            _finished.Clear();
            foreach (KeyValuePair<IPostureHost, PostureSlot> kv in _slots)
            {
                IPostureHost host = kv.Key;
                PostureSlot s = kv.Value;
                if (host == null || s == null) { _finished.Add(host); continue; }
                if (!SameUnit(host, s)) { _finished.Add(host); continue; }   // 池化换人：只丢不复位
                if (!host.Alive)
                {
                    Restore(s);                                               // 死亡：同一单位，复位后收槽
                    _finished.Add(host);
                    continue;
                }

                s.T += step;
                PosturePose pose = s.Track.Evaluate(s.T);
                WritePose(s, pose, false);
                if (s.T >= s.Track.Duration)
                {
                    Restore(s);
                    _finished.Add(host);
                }
            }
            for (int i = 0; i < _finished.Count; i++)
            {
                if (_finished[i] != null) _slots.Remove(_finished[i]);
            }
            _finished.Clear();
        }

        /// <summary>
        /// 渲染前再盖一次章：不推进时间，只把当前时刻的姿态字段重写一遍
        /// （原版 updateRotations 会逐帧把 target_angle.z 往 0 拉，渲染前必须按当前姿态再写）。
        /// 已死亡/换人/无宿主的槽位跳过，交给 Tick 收尾。
        /// </summary>
        public void ApplyNow()
        {
            if (_slots.Count == 0) return;
            foreach (KeyValuePair<IPostureHost, PostureSlot> kv in _slots)
            {
                IPostureHost host = kv.Key;
                PostureSlot s = kv.Value;
                if (host == null || s == null) continue;
                if (!SameUnit(host, s) || !host.Alive) continue;
                WritePose(s, s.Track.Evaluate(s.T), true);   // 强制重写旋转/缩放/影子：原版帧内可能已把字段改回
            }
        }

        private static bool SameUnit(IPostureHost pHost, PostureSlot pSlot)
        {
            return pHost != null && pSlot != null && pHost.Sid == pSlot.Sid && pSlot.Sid != 0L;
        }

        private static void WritePose(PostureSlot pSlot, PosturePose pPose, bool pForce)
        {
            IPostureHost host = pSlot.Host;
            float sx = pPose.Sx > 0.05f ? pPose.Sx : 1f;
            float sy = pPose.Sy > 0.05f ? pPose.Sy : 1f;

            // 以脚底为枢轴转 z：身体中心 (0, hc) 转到 (-sin z * hc, cos z * hc)，
            // 把身体中心拽回原位的补偿是 (+sin z * hc, (1 - cos z) * hc)。
            float z = pPose.Rot * pSlot.Facing;
            float phi = z * Deg2Rad;
            float scale = host.Scale;
            if (float.IsNaN(scale) || scale <= 0.01f) scale = 1f;
            float hc = pPose.Pivot * scale * sy;
            float offX = pPose.Fwd * pSlot.DirX + pPose.Side * (-pSlot.DirY) + (float)Math.Sin(phi) * hc;
            float offY = pPose.Fwd * pSlot.DirY + pPose.Side * pSlot.DirX + pPose.Up + hc * (1f - (float)Math.Cos(phi));
            if (float.IsNaN(offX) || float.IsNaN(offY)) { offX = 0f; offY = 0f; }

            float dx = offX - pSlot.AppliedJumpX;
            float dy = offY - pSlot.AppliedJumpY;
            if (dx != 0f || dy != 0f)
            {
                host.AddJump(dx, dy);
                pSlot.AppliedJumpX = offX;
                pSlot.AppliedJumpY = offY;
            }

            if (pForce || z != pSlot.AppliedRot)
            {
                host.SetRotationZ(z);
                pSlot.AppliedRot = z;
            }

            if (pForce || sx != pSlot.AppliedSx || sy != pSlot.AppliedSy)
            {
                host.SetScaleXY(sx, sy);
                pSlot.AppliedSx = sx;
                pSlot.AppliedSy = sy;
            }

            bool wantShadow = host.ShadowWas && !pPose.HideShadow;
            if (pForce || wantShadow != pSlot.AppliedShadow)
            {
                host.SetShadow(wantShadow);
                pSlot.AppliedShadow = wantShadow;
            }
        }

        private static void Restore(PostureSlot pSlot)
        {
            if (pSlot == null) return;
            IPostureHost host = pSlot.Host;
            if (host == null) return;
            if (!SameUnit(host, pSlot)) return;   // 池化换人：新单位不归这条轨道管

            if (pSlot.AppliedJumpX != 0f || pSlot.AppliedJumpY != 0f)
            {
                host.AddJump(-pSlot.AppliedJumpX, -pSlot.AppliedJumpY);
                pSlot.AppliedJumpX = 0f;
                pSlot.AppliedJumpY = 0f;
            }
            host.RestoreAll(host.ShadowWas);
            pSlot.AppliedRot = 0f;
            pSlot.AppliedSx = 1f;
            pSlot.AppliedSy = 1f;
            pSlot.AppliedShadow = host.ShadowWas;
        }
    }
}