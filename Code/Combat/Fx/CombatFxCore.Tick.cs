// ============================================================
// 战斗表现层·逐帧驱动（v1.0.3 从 CombatFxCore.cs 拆出）
//
// 把「模拟一步」的全部规则收在一处：延迟显隐、生命、差分积分、弹道、
// 跟随三模式、曲线/扭曲、帧动画、颜色/亮度/尺寸包络。
// 池的增删（Take/Recycle）与图元构造仍在 CombatFxCore.cs。
// ============================================================
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxCore
    {
        // ------------------------------------------------------------- 更新 --

        /// <summary>
        /// 每帧驱动：dt 为模拟时间步（击停/冻结时为 0），cineDt 为电影实时步（冻结时继续）。
        /// </summary>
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
                        // v0.59.21：延迟期间必须隐藏。
                        // 旧实现只在计时上跳过（continue），SpriteRenderer 仍是 SetActive(true)，
                        // 于是"错峰"的粒子其实同帧全画出来了——环层错峰/火星错峰/扫掠全部形同虚设。
                        if (p.Go != null && p.Go.activeSelf) p.Go.SetActive(false);
                        continue;
                    }
                    if (p.Go != null && !p.Go.activeSelf) p.Go.SetActive(true);
                }
                p.Age += step;
                if (p.Life <= 0f || p.Age >= p.Life)
                {
                    Recycle(p, i);
                    continue;
                }
                // 物理积分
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
                // 弹道模型：Homing 转向追踪 / Arc 抛物线高度（Curve 法线偏移由定位段 Curve 通道承担）
                BallisticIntegrator.Step(p, step, k);
                // 绑定单位跟随（护盾/光环/神形环绕：位置每帧贴合单位，单位死亡即结束）
                // v0.59.31：三种跟随模式——严格贴合（默认）/ 迟滞（FollowLag）/ 死区留地（FollowStep）
                if (p.FollowActor != null)
                {
                    if (!p.FollowActor.isAlive())
                    {
                        Recycle(p, i);
                        continue;
                    }
                    // 与单位本体渲染位置同源（含招式位移/真实飞行高度），
                    // 避免突进/腾空时护盾、光环、附着特效被甩在原地。
                    Vector2 want = FxAnchors.Of(p.FollowActor, p.FollowActor.current_position) + p.FollowOffset;
                    want += AnchorOffset(p.AnchorBone);
                    if (p.FollowLag > 0f)
                    {
                        // 迟滞：帧率无关的指数逼近。起步被甩开、随后追平，读起来是绕体飞行而非贴图。
                        float f = step > 0f ? 1f - Mathf.Exp(-step / p.FollowLag) : 0f;
                        p.Pos = Vector2.Lerp(p.Pos, want, Mathf.Clamp01(f));
                        p.FollowAnchor = p.Pos;
                    }
                    else if (p.FollowStep > 0f)
                    {
                        // 死区：走出一格才重锚；旧位置留一枚渐隐残环，读起来是"踩过去"而不是"贴上去"。
                        if ((want - p.FollowAnchor).sqrMagnitude > p.FollowStep * p.FollowStep)
                        {
                            GhostDecal(p);
                            p.FollowAnchor = want;
                        }
                        p.Pos = p.FollowAnchor;
                    }
                    else p.Pos = want;
                }
                // 曲线弯曲：沿垂直于当前推进方向的法线正弦摆动；速度丢失（跟随/静止图元）回退固定 x 偏移。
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
                // 帧动画
                if (p.Frames != null && p.Frames.Length > 0)
                {
                    Sprite spr;
                    if (p.Frames.Length > 1)
                    {
                        if (p.Fps > 0f)
                        {
                            // FramePhase：循环帧书按相位错开起点；非循环帧书相位为 0，必须从第 0 帧起播。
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
                // 颜色渐变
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
                // 亮度/强度乘子 + 波动透明度调制（默认 Brightness=Intensity=1、WaveAmp=0 → 不变）
                {
                    Color col = p.R.color;
                    float shade = Mathf.Clamp(p.Brightness * p.Intensity, 0f, 2f);
                    float wave = p.PulseFreq > 0f ? Mathf.Sin(2f * Mathf.PI * p.PulseFreq * p.Age) : 0f;
                    float alphaMod = p.WaveAmp > 0f ? 1f - p.WaveAmp * 0.25f * (1f - wave) : 1f;
                    p.R.color = new Color(col.r * shade, col.g * shade, col.b * shade,
                        col.a * Mathf.Clamp01(alphaMod));
                }
                // 尺寸（Px 语义=每像素世界单位；精灵 PPU 已按 DesignPpu 补偿 → 缩放 = px*100）
                // v0.18.72：Y 按目标高宽比缩放——默认 YRatio=Aspect（=素材原始比，行为不变）；
                // 护盾等竖素材可单独压扁（96x128 护盾原高=1.33×宽会显大，YRatio=0.75 → 高≈0.32）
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
                // v0.28.60：单个粒子世界直径上限（默认 5 格）——防止任何图元因 px 误设被放大成整屏贴图
                float texW = 100f, ppu = 100f;
                if (p.Frames != null && p.Frames.Length > 0 && p.Frames[0] != null)
                {
                    texW = Mathf.Max(1f, p.Frames[0].rect.width);
                    ppu = Mathf.Max(1f, p.Frames[0].pixelsPerUnit);
                }
                float cap = p.MaxTiles > 0f ? p.MaxTiles : MaxWorldTiles;
                // v0.48.5：世界上限换算不能假设 PPU=100（高分辨率图元已按 DesignPpu 提升 PPU，
                // 旧公式会把上限压到 1/3，导致大号演出被悄悄缩小）
                float maxSx = (cap * ppu) / texW;
                if (sx > maxSx) sx = maxSx;
                sx *= p.WidthScale;
                float sy = sx * (p.YRatio / Mathf.Max(0.0001f, p.Aspect)) * p.LengthScale;
                p.Tr.localScale = new Vector3(sx, sy, 1f);
                if (p.FaceVel && p.Vel.sqrMagnitude > 0.0001f)
                {
                    p.Rot = Mathf.Atan2(p.Vel.y, p.Vel.x) * Mathf.Rad2Deg - 90f;
                }
                // 角速度起收缓动：有限寿命件首尾减速到 0、中段满速，消除匀速机械转；
                // 常驻循环件（Life=∞）保持恒定转速，不套用起收窗。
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
            // v0.47.0：swap-remove（O(1)）——原来 RemoveAt(index) 在大量粒子同时到期时是 O(n²) 搬移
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
