// ============================================================
// 文件: Effects/BreakthroughCameraFx.cs
// 归属: 表现层（Combat/Fx/Effects），由 CombatFxDirector.Tick 每帧驱动。
// 职责: 高境界突破（10 阶+）的镜头推近演出——单程推进，不拉回。
//
// 为什么是"推近"而不是"环绕/拉远"：
//   突破是全屏异象的起点，镜头的作用是把观众的注意力从战场压到这一个点上。
//   推近一次就够，回拉会让"登神"变成"看一眼又走开"，所以到位后原地停住，
//   演出结束也不还原机位——玩家自己滚轮/拖拽离开即可。
//
// 机位控制的现实约束：
//   WorldBox 的相机由 MoveCamera 组件持有（目标点 + 缩放），并非只有 Camera.transform。
//   只写 Camera.transform 会被它下一帧覆盖，所以这里做两级：
//     1) 首选：反射写 MoveCamera 的 target_position / zoom 字段，让它自己走过去；
//     2) 兜底：找不到字段时直接写 Camera.transform 与 orthographicSize（每帧维持）。
//   字段名跨版本有差异，故用候选名单探测；方向（zoom 变大是更近还是更远）
//   靠开始后 0.15s 比较一次 orthographicSize 自校正，反了就翻过来。
// ============================================================
using System.Reflection;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class BreakthroughCameraFx
    {
        /// <summary>演出相位。Idle 即"未占用镜头"；结束时直接回 Idle，不做回拉。</summary>
        private enum Phase { Idle, Push, Hold }

        // 推近时长 / 停留时长：13 阶最慢最久，10-12 阶短促
        private const float PushDurLow = 0.55f;
        private const float PushDurHigh = 0.80f;
        private const float HoldLow = 1.50f;
        private const float HoldHigh = 2.60f;

        // 视野收窄比例（越小越近）
        private const float RatioLow = 0.62f;
        private const float RatioHigh = 0.46f;

        /// <summary>直写兜底的绝对下限：再近就只剩几个像素，没有信息量。</summary>
        private const float MinSize = 5.5f;

        /// <summary>方向自校正的采样时刻（秒）。太早 MoveCamera 还没动，读不到变化。</summary>
        private const float ProbeAt = 0.15f;

        private static Phase _phase = Phase.Idle;
        private static float _t;
        private static float _pushDur;
        private static float _holdDur;
        private static Actor _actor;

        private static Vector2 _posFrom, _posTo;
        private static float _ratio;             // 视野收窄比例（已按 MinSize 夹过）
        private static float _sizeFrom;          // 推近前 orthographicSize
        private static bool _dirChecked;
        private static bool _dirFlipped;
        private static float _reholdAcc;

        // 反射缓存：MoveCamera 组件与两个字段（可能为 null → 走直写路径）
        private static Component _camCtrl;
        private static FieldInfo _fldZoom;
        private static FieldInfo _fldPos;
        private static bool _probed;
        private static float _zoomFrom;

        /// <summary>演出是否正在占用镜头（推近中或停留中）。</summary>
        public static bool Active => _phase != Phase.Idle;

        /// <summary>是否应屏蔽玩家的镜头操作（滚轮缩放、拖拽平移）。</summary>
        public static bool LocksInput => _phase != Phase.Idle;

        /// <summary>诊断：本次演出的驱动方式（"field:zoomTarget+target_position" / "direct"）。</summary>
        public static string Driver = "n/a";

        /// <summary>
        /// 播放一次推近。只对 10 阶以上生效；单位不在屏幕内时直接跳过
        /// （屏外推近等于把镜头推到一个黑框上）。
        /// </summary>
        public static void Play(Actor actor, int tier)
        {
            try
            {
                if (actor == null || !actor.isAlive()) return;
                if (tier < 10) return;
                if (!Code.Core.GeneCultivationConfig.EnableBreakthroughCamera) return;
                if (Code.Core.AnnualTickManager.IsHighSpeed) return;
                if (World.world == null || !MapBox.isRenderGameplay()) return;

                Camera cam = Camera.main;
                if (cam == null || !cam.orthographic) return;

                Vector2 pos = FxAnchors.Of(actor, actor.current_position) + new Vector2(0f, FxAnchors.BodyCenterOffset);
                if (!CombatFxCore.OnScreen(pos, 0f)) return;

                bool high = tier >= 13;
                _pushDur = high ? PushDurHigh : PushDurLow;
                _holdDur = high ? HoldHigh : HoldLow;

                // 视野比例：按阶位取，再按绝对下限夹一次（连续突破时不会一路推到贴脸）
                float wanted = Mathf.Clamp(high ? RatioHigh : RatioLow, 0.25f, 1f);
                _sizeFrom = Mathf.Max(0.1f, cam.orthographicSize);
                float sizeTo = Mathf.Max(MinSize, _sizeFrom * wanted);
                _ratio = Mathf.Clamp(sizeTo / _sizeFrom, 0.25f, 1f);

                _posFrom = new Vector2(cam.transform.position.x, cam.transform.position.y);
                _posTo = pos;
                _t = 0f;
                _dirChecked = false;
                _dirFlipped = false;
                _reholdAcc = 0f;
                _actor = actor;

                ProbeCamCtrl(cam);
                if (_fldZoom != null && TryReadFloat(_fldZoom, out float z) && z > 0.0001f)
                {
                    _zoomFrom = z;
                    // 这里只"钉住"当前值，不预写终点：MoveCamera 每帧会朝目标插值，
                    // 一开始就写终点会让它在第一帧冲出计划轨迹（开局瞬跳）。
                    // 真正的推进由 Tick 逐帧写入中间值完成。
                    WriteFloat(_fldZoom, _zoomFrom);
                    Driver = "field:" + _fldZoom.Name + (_fldPos != null ? "+" + _fldPos.Name : "");
                }
                else
                {
                    Driver = "direct";
                    cam.orthographicSize = _sizeFrom;
                }

                if (_fldPos != null) WriteVector2(_fldPos, _posFrom);
                else cam.transform.position = new Vector3(_posFrom.x, _posFrom.y, cam.transform.position.z);

                _phase = Phase.Push;
                Code.Core.BootTrace.Write("[突破镜头] 推近开始 tier=" + tier + " ratio=" + _ratio.ToString("F2")
                    + " driver=" + Driver);
            }
            catch (System.Exception e)
            {
                _phase = Phase.Idle;
                Code.Core.DSDebug.Verbose("[异常] BreakthroughCameraFx.Play: " + e.Message);
            }
        }

        /// <summary>每帧驱动（CombatFxDirector.Tick）：推进、纠正方向、到时释放。绝不回拉。</summary>
        public static void Tick()
        {
            if (_phase == Phase.Idle) return;
            // 用户在设置里关掉开关：立即交还镜头（不写任何回位值，停在当前机位）。
            if (!Code.Core.GeneCultivationConfig.EnableBreakthroughCamera)
            {
                Reset();
                return;
            }
            if (World.world == null)
            {
                Reset();
                return;
            }
            if (World.world.isPaused()) return;

            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            _t += dt;

            if (_phase == Phase.Push)
            {
                Camera cam = Camera.main;
                if (cam == null)
                {
                    Reset();
                    return;
                }

                // 方向自校正：MoveCamera 的 zoom 语义（越大越近 / 越大越远）跨版本不一致，
                // 采样一次实际 orthographicSize，变远了就说明方向反了。
                if (!_dirChecked && _t >= ProbeAt && _fldZoom != null)
                {
                    _dirChecked = true;
                    float s = cam.orthographicSize;
                    if (s > _sizeFrom * 1.03f)
                    {
                        _dirFlipped = true;
                        _zoomFrom = _zoomFrom > 0.0001f ? _zoomFrom : 1f;
                        WriteFloat(_fldZoom, _zoomFrom / _ratio);
                        Code.Core.BootTrace.Write("[突破镜头] zoom 方向反向，已翻转（实测 size 变大）");
                    }
                }

                float k = _pushDur <= 0f ? 1f : Mathf.Clamp01(_t / _pushDur);
                float e = EaseOutCubic(k);
                Apply(cam, e);

                if (k >= 1f)
                {
                    _phase = Phase.Hold;
                    _t = 0f;
                }
                return;
            }

            // Hold：原地停住。只在被外力（玩家滚轮/原版自动回中）推回去时补一次，不主动回拉。
            if (_t >= _holdDur)
            {
                // 演出结束：直接交还镜头控制权，机位与缩放保持推近后的状态。
                Reset();
                return;
            }
            _reholdAcc += dt;
            if (_reholdAcc >= 0.25f)
            {
                _reholdAcc = 0f;
                Camera cam = Camera.main;
                if (cam != null) Apply(cam, 1f);
            }
        }

        /// <summary>中止（世界销毁/换档）：不再写任何机位，镜头停在哪里就留在哪里。</summary>
        public static void Cancel()
        {
            Reset();
        }

        // ------------------------------------------------------ 内部 --

        private static void Reset()
        {
            _phase = Phase.Idle;
            _actor = null;
            _t = 0f;
        }

        /// <summary>把进度 e（0..1）落到机位上。</summary>
        private static void Apply(Camera cam, float e)
        {
            Vector2 p = new Vector2(Mathf.Lerp(_posFrom.x, _posTo.x, e), Mathf.Lerp(_posFrom.y, _posTo.y, e));

            if (_fldPos != null)
            {
                WriteVector2(_fldPos, p);
            }
            else
            {
                cam.transform.position = new Vector3(p.x, p.y, cam.transform.position.z);
            }

            if (_fldZoom != null)
            {
                float z = _dirFlipped ? _zoomFrom / Mathf.Lerp(1f, _ratio, e) : _zoomFrom * Mathf.Lerp(1f, _ratio, e);
                WriteFloat(_fldZoom, z);
            }
            else
            {
                // 直写：没有 MoveCamera 目标可依靠，只能每帧自己维持。
                cam.orthographicSize = Mathf.Lerp(_sizeFrom, _sizeFrom * _ratio, e);
            }
        }

        private static float EaseOutCubic(float k)
        {
            float inv = 1f - k;
            return 1f - inv * inv * inv;
        }

        /// <summary>探测 MoveCamera 组件与其字段（只做一次；相机换了会重新探测）。</summary>
        private static void ProbeCamCtrl(Camera cam)
        {
            if (_probed && _camCtrl != null && _camCtrl.gameObject == cam.gameObject) return;
            _probed = true;
            _camCtrl = null;
            _fldZoom = null;
            _fldPos = null;

            try
            {
                // MoveCamera 挂在主相机上，按类型名取组件即可，不必解析程序集。
                _camCtrl = cam.GetComponent("MoveCamera");
                if (_camCtrl == null) return;

                System.Type t = _camCtrl.GetType();
                const BindingFlags F = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

                // 缩放：优先"目标"字段，其次当前值字段
                string[] zoomNames = { "zoomTarget", "targetZoom", "target_zoom", "zoomVal", "zoom" };
                for (int i = 0; i < zoomNames.Length && _fldZoom == null; i++)
                {
                    FieldInfo f = t.GetField(zoomNames[i], F);
                    if (f != null && f.FieldType == typeof(float)) _fldZoom = f;
                }

                // 机位目标：Vector2 字段
                string[] posNames = { "target_position", "targetPosition", "targetPos", "posTarget" };
                for (int i = 0; i < posNames.Length && _fldPos == null; i++)
                {
                    FieldInfo f = t.GetField(posNames[i], F);
                    if (f != null && f.FieldType == typeof(Vector2)) _fldPos = f;
                }
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[异常] 相机字段探测: " + e.Message);
            }
        }

        private static bool TryReadFloat(FieldInfo f, out float v)
        {
            v = 0f;
            try
            {
                object o = f.GetValue(_camCtrl);
                if (o is float) { v = (float)o; return true; }
            }
            catch (System.Exception) { }
            return false;
        }

        private static void WriteFloat(FieldInfo f, float v)
        {
            try { f.SetValue(_camCtrl, v); } catch (System.Exception) { }
        }

        private static void WriteVector2(FieldInfo f, Vector2 v)
        {
            try { f.SetValue(_camCtrl, v); } catch (System.Exception) { }
        }
    }
}
