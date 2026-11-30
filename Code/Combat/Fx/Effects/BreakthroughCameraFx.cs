using System.Reflection;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class BreakthroughCameraFx
    {
        private enum Phase { Idle, Push, Hold }

        private const float PushDurLow = 0.55f;
        private const float PushDurHigh = 0.80f;
        private const float HoldLow = 1.50f;
        private const float HoldHigh = 2.60f;

        private const float RatioLow = 0.62f;
        private const float RatioHigh = 0.46f;

        private const float MinSize = 5.5f;

        private const float ProbeAt = 0.15f;

        private static Phase _phase = Phase.Idle;
        private static float _t;
        private static float _pushDur;
        private static float _holdDur;
        private static Actor _actor;

        private static Vector2 _posFrom, _posTo;
        private static float _ratio;
        private static float _sizeFrom;
        private static bool _dirChecked;
        private static bool _dirFlipped;
        private static float _reholdAcc;

        private static Component _camCtrl;
        private static FieldInfo _fldZoom;
        private static FieldInfo _fldPos;
        private static bool _probed;
        private static float _zoomFrom;

        public static bool Active => _phase != Phase.Idle;

        public static bool LocksInput => _phase != Phase.Idle;

        public static string Driver = "n/a";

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

        public static void Tick()
        {
            if (_phase == Phase.Idle) return;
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

            if (_t >= _holdDur)
            {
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

        public static void Cancel()
        {
            Reset();
        }


        private static void Reset()
        {
            _phase = Phase.Idle;
            _actor = null;
            _t = 0f;
        }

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
                cam.orthographicSize = Mathf.Lerp(_sizeFrom, _sizeFrom * _ratio, e);
            }
        }

        private static float EaseOutCubic(float k)
        {
            float inv = 1f - k;
            return 1f - inv * inv * inv;
        }

        private static void ProbeCamCtrl(Camera cam)
        {
            if (_probed && _camCtrl != null && _camCtrl.gameObject == cam.gameObject) return;
            _probed = true;
            _camCtrl = null;
            _fldZoom = null;
            _fldPos = null;

            try
            {
                _camCtrl = cam.GetComponent("MoveCamera");
                if (_camCtrl == null) return;

                System.Type t = _camCtrl.GetType();
                const BindingFlags F = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

                string[] zoomNames = { "zoomTarget", "targetZoom", "target_zoom", "zoomVal", "zoom" };
                for (int i = 0; i < zoomNames.Length && _fldZoom == null; i++)
                {
                    FieldInfo f = t.GetField(zoomNames[i], F);
                    if (f != null && f.FieldType == typeof(float)) _fldZoom = f;
                }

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
