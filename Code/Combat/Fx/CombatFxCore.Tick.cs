using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxCore
    {

        public static void Update(float dt, float cineDt)
        {
            for (int i = _live.Count - 1; i >= 0; i--)
            {
                CombatFxParticle p = _live[i];
                float step = (p.Cine || p.ForceRealtime) ? cineDt : dt;
                if (p.Delay > 0f)
                {
                    p.Delay -= step;
                    if (p.Delay > 0f)
                    {
                        if (p.Go != null && p.Go.activeSelf) p.Go.SetActive(false);
                        continue;
                    }
                    if (p.Go != null && !p.Go.activeSelf) p.Go.SetActive(true);
                }
                p.Age += step;
                if (!p.Held && (p.Life <= 0f || p.Age >= p.Life))
                {
                    Recycle(p, i);
                    continue;
                }
                if (step > 0f)
                {
                    p.Vel += p.Accel * step;
                    p.Pos += p.Vel * step;
                    p.Z += p.VZ * step;
                    p.VZ -= p.Gravity * step;
                    if (p.Drag > 0f)
                    {
                        float d = Mathf.Exp(-p.Drag * step);
                        p.Vel *= d;
                        p.VZ *= d;
                    }
                    if (p.Bounce >= 0f && p.Z <= 0f)
                    {
                        p.Z = 0f;
                        p.VZ = -p.VZ * p.Bounce;
                        if (p.Bounces > 0)
                        {
                            p.Bounces--;
                            if (p.Bounces == 0) p.VZ = 0f;
                        }
                    }
                }
                float k = p.K;
                BallisticIntegrator.Step(p, step, k);
                if (p.FollowActor != null)
                {
                    if (!p.FollowActor.isAlive())
                    {
                        Recycle(p, i);
                        continue;
                    }
                    Vector2 want = FxAnchors.Of(p.FollowActor, p.FollowActor.current_position) + p.FollowOffset;
                    want += AnchorOffset(p.AnchorBone);
                    if (p.FollowLag > 0f)
                    {
                        float f = step > 0f ? 1f - Mathf.Exp(-step / p.FollowLag) : 0f;
                        p.Pos = Vector2.Lerp(p.Pos, want, Mathf.Clamp01(f));
                        p.FollowAnchor = p.Pos;
                    }
                    else if (p.FollowStep > 0f)
                    {
                        if ((want - p.FollowAnchor).sqrMagnitude > p.FollowStep * p.FollowStep)
                        {
                            GhostDecal(p);
                            p.FollowAnchor = want;
                        }
                        p.Pos = p.FollowAnchor;
                    }
                    else p.Pos = want;
                }
                if (p.Step != null)
                {
                    try { p.Step.Invoke(p, step); }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[CombatFxCore] Step: " + e.Message); }
                }
                Vector2 bendOffset = Vector2.zero;
                if (p.Curve != 0f)
                {
                    float bend = p.Curve * Mathf.Sin(Mathf.PI * k);
                    Vector2 dir = p.Vel;
                    if (dir.sqrMagnitude > 1e-6f)
                    {
                        dir.Normalize();
                        bendOffset = new Vector2(-dir.y, dir.x) * bend;
                    }
                    else
                    {
                        bendOffset = new Vector2(bend, 0f);
                    }
                }
                Vector3 pos = new Vector3(p.Pos.x + bendOffset.x, p.Pos.y + bendOffset.y + p.Z, 0f);
                if (p.Snap)
                {
                    pos.x = Mathf.Round(pos.x / p.Px) * p.Px;
                    pos.y = Mathf.Round(pos.y / p.Px) * p.Px;
                }
                p.Tr.position = pos;
                if (p.Frames != null && p.Frames.Length > 0)
                {
                    Sprite spr;
                    if (p.Frames.Length > 1)
                    {
                        if (p.Fps > 0f)
                        {
                            int f = (int)(p.Age * p.Fps + p.FramePhase * p.Frames.Length);
                            spr = p.Loop ? p.Frames[f % p.Frames.Length] : p.Frames[Mathf.Min(f, p.Frames.Length - 1)];
                        }
                        else
                        {
                            int f = Mathf.Min((int)(k * p.Frames.Length), p.Frames.Length - 1);
                            spr = p.Frames[f];
                        }
                    }
                    else spr = p.Frames[0];
                    p.R.sprite = spr;
                }
                if (p.Grad != null && p.Grad.Length > 0)
                {
                    if (p.Grad.Length == 1) p.R.color = p.Grad[0];
                    else
                    {
                        float t = k * (p.Grad.Length - 1);
                        int i0 = Mathf.Min((int)t, p.Grad.Length - 2);
                        int i1 = i0 + 1;
                        p.R.color = Color.Lerp(p.Grad[i0], p.Grad[i1], t - i0);
                    }
                }
                {
                    Color col = p.R.color;
                    float shade = Mathf.Clamp(p.Brightness * p.Intensity, 0f, 2f);
                    float wave = p.PulseFreq > 0f ? Mathf.Sin(2f * Mathf.PI * p.PulseFreq * p.Age) : 0f;
                    float alphaMod = p.WaveAmp > 0f ? 1f - p.WaveAmp * 0.25f * (1f - wave) : 1f;
                    p.R.color = new Color(col.r * shade, col.g * shade, col.b * shade,
                        col.a * Mathf.Clamp01(alphaMod));
                }
                if (!p.LockTransform)
                {
                float size = p.SizeKeys != null && p.SizeKeys.Length > 0
                    ? SampleKeys(p.SizeKeys, k) * Mathf.Max(0.0001f, p.Size1)
                    : Mathf.Lerp(p.Size0, p.Size1, k);
                if (p.WaveAmp > 0f)
                {
                    float waveSize = Mathf.Sin(2f * Mathf.PI * (p.PulseFreq > 0f ? p.PulseFreq * p.Age : k));
                    size *= 1f + p.WaveAmp * 0.15f * waveSize;
                }
                float sx = p.Px * 100f * size;
                float texW = 100f, ppu = 100f;
                if (p.Frames != null && p.Frames.Length > 0 && p.Frames[0] != null)
                {
                    texW = Mathf.Max(1f, p.Frames[0].rect.width);
                    ppu = Mathf.Max(1f, p.Frames[0].pixelsPerUnit);
                }
                float cap = p.MaxTiles > 0f ? p.MaxTiles : MaxWorldTiles;
                float maxSx = (cap * ppu) / texW;
                if (sx > maxSx) sx = maxSx;
                sx *= p.WidthScale;
                float sy = sx * (p.YRatio / Mathf.Max(0.0001f, p.Aspect)) * p.LengthScale;
                p.Tr.localScale = new Vector3(sx, sy, 1f);
                if (p.FaceVel && p.Vel.sqrMagnitude > 0.0001f)
                {
                    p.Rot = Mathf.Atan2(p.Vel.y, p.Vel.x) * Mathf.Rad2Deg - 90f;
                }
                p.Spin += p.AngularAccel * step;
                float spin = p.Spin;
                if (p.Life < float.PositiveInfinity && p.Spin != 0f)
                {
                    spin *= k * (1f - k) * 4f;
                }
                p.Rot += spin * step;
                float twist = p.Twist > 0f ? p.Twist * Mathf.Sin(2f * Mathf.PI * 2f * k) : 0f;
                p.Tr.localRotation = Quaternion.Euler(0f, 0f, p.Rot + twist);
                }
                p.R.enabled = true;
            }
        }

        private static void Recycle(CombatFxParticle p, int index)
        {
            int last = _live.Count - 1;
            if (index != last) _live[index] = _live[last];
            _live.RemoveAt(last);
            p.Go.SetActive(false);
            p.Alive = false;
            p.Frames = null;
            p.Grad = null;
            p.FollowActor = null;
            _free.Push(p);
        }
    }
}
