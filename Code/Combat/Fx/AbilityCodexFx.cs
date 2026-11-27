// ============================================================
// 文件: AbilityCodexFx.cs
// 职责: 图鉴超能演出。v0.53.0 起完全由 特效规格.json 驱动：
//       五相位时序（起手/蓄力/释放/命中/余韵）、粒子尺寸/透明度/寿命/自转/数量、
//       震屏档位、命中停顿、地形/残留/氛围全部按段位取表，不再用形态常量近似。
// 说明: 慢动作(slowmo)与镜头推拉(lens) WorldBox 无对应 API，未接入。
// ============================================================

using Code.Data;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class AbilityCodexFx
    {
        private const float Px = 1f / 128f;

        /// <summary>按图鉴条目播放一次超能演出（一段）。</summary>
        public static void Play(Actor pCaster, Vector2 pPos, AbilityCodexEntry pEntry, Actor pTarget = null)
        {
            Play(pCaster, pPos, pEntry, pTarget, 1);
        }

        /// <summary>按当前段位播放；所有参数取自规格表。</summary>
        public static void Play(Actor pCaster, Vector2 pPos, AbilityCodexEntry pEntry, Actor pTarget, int pStage)
        {
            if (pEntry == null) return;
            try
            {
                CodexStageFx fx = AbilityCodexFxSpecs.Of(pEntry.Id, pStage);
                if (fx == null)
                {
                    if (Code.Core.GeneCultivationConfig.EnableVerboseLog)
                        Code.Core.DSDebug.Verbose("[CodexFx] 无规格 entry=" + pEntry.Id + " stage=" + pStage);
                    return;
                }

                Sprite art = AbilityCodexArt.TryResolve(fx.Art) ?? AbilityCodexArt.Resolve(pEntry.Art);
                Sprite sub = string.IsNullOrEmpty(fx.SubArt) ? null : AbilityCodexArt.TryResolve(fx.SubArt);
                if (sub == null && !string.IsNullOrEmpty(pEntry.SecondaryArt))
                    sub = AbilityCodexArt.TryResolve(pEntry.SecondaryArt);

                // v0.57.0：元素类主图元改用循环序列帧（形状真的在流动）
                FxFlipbook flip;
                bool hasFlip = AbilityCodexArt.TryResolveFrames(fx.Art, out flip);
                Sprite[] frames = hasFlip ? flip.Frames : null;
                float flipFps = hasFlip ? flip.Fps : 15f;
                bool flipLoop = hasFlip && flip.Loop;

                Color tint = fx.Tint;
                // v0.59.44：段级阶梯之外，再按品质 Tier 叠体型乘子——同段内 S/SS/SSS 明显比低阶大，
                // F~C 保持基准 1.0；乘子同时作用于主图元、冲击环、残留与帧书 tiles。
                float scale = (fx.Scale > 0f ? fx.Scale : 1f) * TierScale(pEntry.Tier);
                float time = fx.TimeMult > 0f ? fx.TimeMult : 1f;
                float s0 = Mathf.Max(0.04f, fx.Size0 * scale);
                float s1 = Mathf.Max(0.08f, fx.Size1 * scale);
                float life = Mathf.Max(0.12f, fx.Life * time);
                float lead = fx.LeadTime;
                float impactDelay = fx.ImpactDelay;   // 命中帧：爆发/震屏/停帧/环同刻锚点
                float alpha0 = Mathf.Clamp01(fx.Alpha0);
                float alpha1 = Mathf.Clamp01(fx.Alpha1);
                float spin = fx.Spin;
                int count = Mathf.Clamp(fx.Count, 1, 6);

                // 段级外部手绘帧书：命中则以帧书为主演出，跳过程序化主图元层；
                // 素材缺失/帧不足时 Play 返回 null，回退下方程序化图元流程。
                // v0.59.40：规格表没写 FrameBook 时按图元名自动匹配"最像的一本"，
                // 否则 1188 条规格全部落在程序化分支上（帧书等于没接入）。
                string bookId;
                bool bookPlayed = TryPlayStageBook(fx, pEntry, pCaster, pTarget, pPos,
                    tint, s1, scale, time, out bookId);

                // 诊断：一条超能"有没有演出、用的是哪个图元/帧书"一目了然，
                // 排查"技能打出去没特效"时不必猜是 spec 缺、图元缺还是帧书缺。
                if (Code.Core.GeneCultivationConfig.EnableVerboseLog)
                    Code.Core.DSDebug.Verbose("[CodexFx] " + pEntry.Id + " s" + pStage
                        + " art=" + fx.Art + " frames=" + (frames != null ? frames.Length : 0)
                        + " book=" + (bookPlayed ? bookId : "-"));

                if (!bookPlayed) switch (pEntry.Pattern)
                {
                    case AbilityFxPattern.Projectile:
                        SpawnProjectile(pCaster, pPos, art, frames, flipFps, flipLoop, tint, s0, s1, life, lead, alpha0, alpha1, spin, fx, time, pTarget);
                        break;
                    case AbilityFxPattern.Field:
                        SpawnField(pPos, art, frames, flipFps, flipLoop, sub, tint, s0, s1, life, lead, alpha0, alpha1, spin, fx);
                        break;
                    case AbilityFxPattern.Summon:
                        SpawnField(pPos, art, frames, flipFps, flipLoop, sub, tint, s0, s1, life, lead, alpha0, alpha1, spin, fx);
                        SpawnBurst(pPos, sub ?? art, null, 15f, false, tint, s0 * 0.7f, s1 * 0.7f, life, impactDelay, alpha0, alpha1, spin, count);
                        break;
                    case AbilityFxPattern.Attach:
                        SpawnAttach(pTarget != null ? pTarget : pCaster, art, tint, s1, lead, life, alpha0, alpha1, spin, fx);
                        break;
                    case AbilityFxPattern.Buff:
                        SpawnBuff(pCaster, art, tint, s0, s1, lead, life, alpha0, alpha1, spin, fx);
                        break;
                    case AbilityFxPattern.Wave:
                        SpawnWave(pPos, art, frames, flipFps, flipLoop, tint, s0, s1, impactDelay, life, alpha0, alpha1, spin, fx);
                        break;
                    case AbilityFxPattern.Beam:
                        SpawnBeam(pCaster, pPos, art, frames, flipFps, flipLoop, tint, s0, s1, life, lead, alpha0, alpha1, spin, fx, time);
                        break;
                    case AbilityFxPattern.Chain:
                        SpawnChain(pCaster, pPos, art, frames, flipFps, flipLoop, tint, s0, s1, life, lead, alpha0, alpha1, spin, fx, time);
                        break;
                    case AbilityFxPattern.Slash:
                        SpawnSlash(pCaster, pPos, art, frames, flipFps, flipLoop, tint, s0, s1, life, lead, alpha0, alpha1, spin, fx, time);
                        break;
                    default:
                        SpawnBurst(pPos, art, frames, flipFps, flipLoop, tint, s0, s1, life, impactDelay, alpha0, alpha1, spin, count);
                        if (sub != null)
                            SpawnBurst(pPos, sub, null, 15f, false, ShiftHue(tint, -16f), s0 * 0.8f, s1 * 0.65f, life * 0.9f,
                                impactDelay + fx.Release * time * 0.15f, alpha0 * 0.85f, alpha1, -spin, 1);
                        break;
                }

                SpawnImpact(pCaster, pPos, tint, fx, scale, time);
                SpawnAmbient(pPos, tint, fx, scale, time);
                SpawnExtras(pPos, tint, fx, s1, time);

                // 第二层点缀：主图元保留流派识别，原子按流派池轮换，色相偏冷拉开层次。
                Vector2 accentAt = pEntry.Pattern == AbilityFxPattern.Attach && pTarget != null
                    ? pTarget.current_position
                    : pPos;
                SpawnAccent(accentAt, pEntry, pEntry.Art, ShiftHue(tint, 18f), s1 * 2f, time);
                AbilityCodexVanillaFx.Spawn(accentAt, pEntry, tint, s1 * 2f, time);
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[AbilityCodexFx] " + e.Message);
            }
        }

        /// <summary>
        /// 段级外部手绘帧书派发。命中素材返回 true（主演出由帧书承担）；
        /// 帧书缺失/帧不足返回 false，调用方回退程序化图元。跟随型（Attach/Buff）走常驻循环，
        /// 其余单次爆发/场域走单次帧书。
        /// </summary>
        private static bool TryPlayStageBook(CodexStageFx pFx, AbilityCodexEntry pEntry, Actor pCaster, Actor pTarget,
            Vector2 pPos, Color pTint, float pS1, float pScale, float pTime, out string pBookId)
        {
            pBookId = null;
            Actor pFollow = null;

            // 规格显式指定优先；没写则按图元名/系列自动匹配现有 40 套里最像的一本。
            string id = pFx.FrameBook;
            if (string.IsNullOrEmpty(id)) id = ExternalFxMatcher.Resolve(pFx, pEntry);
            if (string.IsNullOrEmpty(id)) return false;
            pBookId = id;

            FxLayer layer = FxLayer.Top;
            switch (pEntry.Pattern)
            {
                case AbilityFxPattern.Field:
                case AbilityFxPattern.Summon:
                case AbilityFxPattern.Wave:
                    layer = FxLayer.Ground;
                    break;
                case AbilityFxPattern.Attach:
                    pFollow = pTarget != null ? pTarget : pCaster;
                    layer = FxLayer.Over;
                    break;
                case AbilityFxPattern.Buff:
                    pFollow = pCaster;
                    layer = FxLayer.Over;
                    break;
                default:
                    layer = FxLayer.Top;
                    break;
            }

            // 弹道帧书：Projectile 且施法者在场时，帧书从施法者锚点起飞飞向目标点；
            // 其余形态仍在目标点原地单次播放。
            Vector2? from = null;
            float flightTime = 0f;
            if (pEntry.Pattern == AbilityFxPattern.Projectile && pCaster != null && pFollow == null)
            {
                from = FxAnchors.Of(pCaster, pPos) + new Vector2(0f, 0.25f);
                flightTime = pFx.Release * pTime;
            }

            float tiles = Mathf.Max(0.8f, pS1 * pScale * 1.6f);
            CombatFxParticle book = pFollow != null
                ? ExternalFxPlayer.PlayLooped(id, pPos, tiles, pFollow, layer, 30)
                : ExternalFxPlayer.Play(id, pPos, tiles, layer, null, pTint, 30, from, flightTime);
            if (book == null)
            {
                pBookId = null;   // 素材存在但播放失败（池满/超预算）：诊断串如实显示回退
                return false;
            }
            return true;
        }

        /// <summary>
        /// 五段演出包络：透明淡入 → 本色 → 高光 → 本色保持 → 淡出。
        /// 替代原来两段 Color(a0→a1) 的硬起手：第一站透明先淡入到规格亮度，主体保持后再淡出，
        /// 消除"啪地蹦出来"与寿命末帧硬消失。RGB 高光口径与 FxEase 一致。
        /// </summary>
        private static void ApplyEnvelope(CombatFxParticle p, Color pTint, float pA0, float pA1)
        {
            if (p == null) return;
            float a0 = Mathf.Clamp01(pA0);
            float a1 = Mathf.Clamp01(pA1);
            Color clear = new Color(pTint.r, pTint.g, pTint.b, 0f);
            Color mid = new Color(pTint.r, pTint.g, pTint.b, a0);
            // v0.59.44：高光站朝白混由 0.65 收到 0.45（本色权重 0.35→0.55），避免主图元中段被抬成浅色。
            Color hi = new Color(
                Mathf.Min(1f, pTint.r * 0.55f + 0.45f),
                Mathf.Min(1f, pTint.g * 0.55f + 0.45f),
                Mathf.Min(1f, pTint.b * 0.55f + 0.45f), a0);
            Color end = new Color(pTint.r, pTint.g, pTint.b, a1);
            p.Color(clear, mid, hi, mid, end);
        }

        /// <summary>三段淡入淡出包络：透明 → 主体亮度 → 淡出。用于环/残留/氛围/点缀等低透明层。</summary>
        private static void ApplyFade(CombatFxParticle p, Color pTint, float pA0, float pA1)
        {
            if (p == null) return;
            Color clear = new Color(pTint.r, pTint.g, pTint.b, 0f);
            Color mid = new Color(pTint.r, pTint.g, pTint.b, Mathf.Clamp01(pA0));
            Color end = new Color(pTint.r, pTint.g, pTint.b, Mathf.Clamp01(pA1));
            p.Color(clear, mid, end);
        }

        /// <summary>把规格表补全通道（亮度/强度/波动/形态/混合/锚点）写到粒子；缺列字段为默认值。</summary>
        private static void ApplySpecChannels(CombatFxParticle p, CodexStageFx fx)
        {
            if (p == null || fx == null) return;
            p.Brightness = fx.Brightness;
            p.Intensity = fx.Intensity;
            p.PulseFreq = fx.PulseFreq;
            p.WaveAmp = fx.WaveAmp;
            p.LengthScale = fx.LengthScale;
            p.WidthScale = fx.WidthScale;
            p.Twist = fx.Twist;
            p.BlendMode = fx.Blend;
            p.AnchorBone = fx.Anchor;
            // 曲率：弹道非直线时横向偏移走 curve_bend，否则走形态 curve
            p.Curve = fx.Ballistic != BallisticKind.Straight ? fx.CurveBend : fx.Curve;
        }

        /// <summary>按规格构造弹道；Straight 或全默认时返回 null（现状直线匀速）。</summary>
        private static BallisticSpec BuildBallistic(CodexStageFx fx, Actor pTarget, float pDuration)
        {
            if (fx == null || fx.Ballistic == BallisticKind.Straight) return null;
            return new BallisticSpec(fx.Ballistic, pTarget, fx.HomingTurn, fx.ArcHeight,
                fx.CurveBend, pDuration);
        }

        /// <summary>v0.57.1：色相偏移，给第二层/点缀层制造冷暖对比（低饱和的图元保持不变）。</summary>
        private static Color ShiftHue(Color pTint, float pDeg)
        {
            Color.RGBToHSV(pTint, out float h, out float s, out float v);
            if (s < 0.3f) return pTint;
            h = Mathf.Repeat(h + pDeg / 360f, 1f);
            Color c = Color.HSVToRGB(h, s, v);
            c.a = pTint.a;
            return c;
        }

        /// <summary>
        /// 品质 Tier 体型乘子（1..9 = F/E/D/C/B/A/S/SS/SSS）。段级尺寸阶梯之外的品质维度加码：
        /// 低阶(F~C)基准 1.0 不动，B/A 微提，S/SS/SSS 逐级放大；保守档，实机观感偏小时再上调。
        /// </summary>
        private static float TierScale(int pTier)
        {
            switch (pTier)
            {
                case 5: return 1.05f;
                case 6: return 1.10f;
                case 7: return 1.18f;
                case 8: return 1.28f;
                case 9: return 1.40f;
                default: return 1.00f;
            }
        }

        /// <summary>序列帧或单图元二选一生成（v0.57.0）。</summary>
        private static CombatFxParticle SpawnArt(Vector2 pPos, Sprite pArt, Sprite[] pFrames, float pFps, bool pLoop,
            float pLife, FxLayer pLayer, int pOrder, float pPx)
        {
            CombatFxParticle p = pFrames != null && pFrames.Length > 1
                ? CombatFxCore.Spawn(pFrames, pPos, pPx, pLife, pLayer, pOrder)
                : CombatFxCore.Spawn(pArt, pPos, pPx, pLife, pLayer, pOrder);
            // v0.58.1：主图元改回实色混合。叠加混合在草地/沙漠等亮背景上会把它抬成白色，
            // 颜色被冲淡；实色混合保留原色相与对比度，发光交给点缀原子与屏幕层。
            if (p != null && p.R != null && CombatFxCore.NormalMaterial != null)
                p.R.sharedMaterial = CombatFxCore.NormalMaterial;
            if (p != null && pFrames != null && pFrames.Length > 1)
            {
                p.Fps = pFps;
                p.Loop = pLoop;
                // v0.59.32：循环帧书随机起始相位——同屏多个火焰/旋风不再锁步扇动
                if (pLoop) p.FramePhase = UnityEngine.Random.value;
            }
            return p;
        }

        /// <summary>中心爆发：按规格数量散布，带起手延迟。</summary>
        private static void SpawnBurst(Vector2 pPos, Sprite pArt, Sprite[] pFrames, float pFps, bool pLoop,
            Color pTint, float pS0, float pS1,
            float pLife, float pDelay, float pA0, float pA1, float pSpin, int pCount)
        {
            if (pArt == null && (pFrames == null || pFrames.Length == 0)) return;
            for (int i = 0; i < pCount; i++)
            {
                float ang = (i / (float)pCount) * Mathf.PI * 2f;
                Vector2 radial = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                Vector2 off = pCount > 1 ? radial * (pS1 * 0.35f) : Vector2.zero;
                CombatFxParticle p = SpawnArt(pPos + off, pArt, pFrames, pFps, pLoop, pLife, FxLayer.Top, 30 + i, Px);
                if (p == null) continue;
                p.Delay = pDelay + i * 0.02f;
                p.Sized(pS0 * (1f + 0.06f * i), pS1);
                ApplyEnvelope(p, pTint, pA0, pA1);
                p.Punch();
                p.Spin = (i & 1) == 0 ? pSpin : -pSpin;
                // v0.59.31：爆发带一点外扩初速（阻力快速吃掉），读起来是"炸开"而不是"原地胀大"；
                //   单发时改为轻微上浮，让中心核有一股"顶上去"的势。
                if (pCount > 1) p.Moving(radial * (1.2f + pS1 * 0.35f), 0f, 3.2f, 0f);
                else p.Moving(Vector2.zero, 0.35f, 3.2f, 0f);
            }
        }

        private static void SpawnProjectile(Actor pCaster, Vector2 pPos, Sprite pArt, Sprite[] pFrames,
            float pFps, bool pLoop, Color pTint,
            float pS0, float pS1, float pLife, float pDelay, float pA0, float pA1, float pSpin,
            CodexStageFx pFx, float pTime, Actor pTarget = null, BallisticSpec pBallistic = null)
        {
            if (pArt == null && (pFrames == null || pFrames.Length == 0)) return;
            Vector2 from = pCaster != null ? FxAnchors.Of(pCaster, pPos) + new Vector2(0f, 0.25f) : pPos;
            Vector2 delta = pPos - from;
            Vector2 dir = delta.sqrMagnitude > 0.0001f ? delta.normalized : Vector2.right;
            float flight = Mathf.Max(0.12f, pFx.Release * pTime);
            float speed = Mathf.Clamp(delta.magnitude / flight, 2f, 18f);

            CombatFxParticle p = SpawnArt(from, pArt, pFrames, pFps, pLoop, pLife, FxLayer.Top, 32, Px);
            if (p != null)
            {
                p.Delay = pDelay;
                // 匀速弹道：drag=0（指数衰减系数），由 flight 时长控制抵达；旧版把 flight 当 drag 传入，
                // 长距离/长飞行时速度指数衰减，弹道半程减速飞不到目标点。
                p.Moving(dir * speed, 0f, 0f, 0f).Sized(pS0, pS1);
                ApplyEnvelope(p, pTint, pA0, pA1);
                ApplySpecChannels(p, pFx);
                p.FaceVel = true;
                p.Rot = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                p.Spin = pSpin;
                p.SetBallistic(pBallistic ?? BuildBallistic(pFx, pTarget, flight));
            }
            SpawnBurst(pPos, pArt, pFrames, pFps, pLoop, pTint, pS0 * 0.9f, pS1, pLife * 0.8f, pDelay + flight, pA0, pA1, pSpin, 1);
        }

        private static void SpawnField(Vector2 pPos, Sprite pArt, Sprite[] pFrames, float pFps, bool pLoop,
            Sprite pSub, Color pTint,
            float pS0, float pS1, float pLife, float pDelay, float pA0, float pA1, float pSpin,
            CodexStageFx pFx = null)
        {
            if (pArt != null || (pFrames != null && pFrames.Length > 0))
            {
                CombatFxParticle p = SpawnArt(pPos, pArt, pFrames, pFps, pLoop, pLife, FxLayer.Ground, 18, Px);
                if (p != null)
                {
                    p.Delay = pDelay;
                    p.Sized(pS0, pS1);
                    ApplyEnvelope(p, pTint, pA0, pA1);
                    ApplySpecChannels(p, pFx);
                    p.Spin = pSpin;
                }
            }
            if (pSub != null)
            {
                CombatFxParticle s = CombatFxCore.Spawn(pSub, pPos + new Vector2(0f, 0.1f), Px, pLife * 0.8f, FxLayer.Top, 24);
                if (s != null)
                {
                    s.Delay = pDelay + pLife * 0.1f;
                    s.Sized(pS0 * 0.6f, pS1 * 0.7f);
                    ApplyFade(s, pTint, pA0 * 0.8f, pA1);
                    s.Spin = -pSpin;
                }
            }
        }

        private static void SpawnAttach(Actor pTarget, Sprite pArt, Color pTint, float pS1,
            float pDelay, float pLife, float pA0, float pA1, float pSpin, CodexStageFx pFx = null)
        {
            if (pTarget == null || pArt == null) return;
            CombatFxParticle p = CombatFxCore.Spawn(pArt, FxAnchors.Of(pTarget, pTarget.current_position) + new Vector2(0f, 0.3f), Px,
                pLife, FxLayer.Over, 26);
            if (p == null) return;
            p.Delay = pDelay;
            p.FollowActor = pTarget;
            p.FollowOffset = new Vector2(0f, 0.3f);
            p.Sized(pS1 * 0.35f, pS1 * 0.55f);
            ApplyEnvelope(p, pTint, pA0, pA1);
            ApplySpecChannels(p, pFx);
            p.Spin = pSpin;
        }

        private static void SpawnBuff(Actor pCaster, Sprite pArt, Color pTint, float pS0, float pS1,
            float pDelay, float pLife, float pA0, float pA1, float pSpin, CodexStageFx pFx = null)
        {
            if (pCaster == null || pArt == null) return;
            Vector2 at = FxAnchors.Of(pCaster, pCaster.current_position) + new Vector2(0f, 0.2f);
            CombatFxParticle p = CombatFxCore.Spawn(pArt, at, Px, pLife, FxLayer.Over, 27);
            if (p != null)
            {
                p.Delay = pDelay;
                p.FollowActor = pCaster;
                p.FollowOffset = new Vector2(0f, 0.2f);
                p.Sized(pS0, pS1);
                ApplyEnvelope(p, pTint, pA0, pA1);
                ApplySpecChannels(p, pFx);
                p.Spin = pSpin;
            }
        }

        private static void SpawnWave(Vector2 pPos, Sprite pArt, Sprite[] pFrames, float pFps, bool pLoop,
            Color pTint, float pS0, float pS1,
            float pDelay, float pLife, float pA0, float pA1, float pSpin, CodexStageFx pFx = null)
        {
            Sprite ring = CombatFxArt.Shocks != null && CombatFxArt.Shocks.Length > 1
                ? CombatFxArt.Shocks[1] : pArt;
            if (ring != null)
            {
                CombatFxParticle p = CombatFxCore.Spawn(ring, pPos, Px, pLife, FxLayer.Ground, 22);
                if (p != null)
                {
                    p.Delay = pDelay;
                    p.Sized(pS0 * 0.8f, pS1 * 1.1f);
                    ApplyFade(p, pTint, Mathf.Min(1f, pA0 + 0.05f), pA1);
                    ApplySpecChannels(p, pFx);
                    p.Spin = 0f;
                }
            }
            SpawnBurst(pPos, pArt, pFrames, pFps, pLoop, pTint, pS0 * 0.8f, pS1 * 0.85f, pLife, pDelay, pA0, pA1, pSpin, 1);
        }

        /// <summary>
        /// 光束贯穿：施法者→目标拉一条定向细光主线（White 1×1 沿连线拉伸，口径同 SpeedLines），
        /// 叠光束原子高光芯，命中点补爆发。基准贴图朝上，Rot 按连线角 -90 修正。
        /// </summary>
        private static void SpawnBeam(Actor pCaster, Vector2 pPos, Sprite pArt, Sprite[] pFrames,
            float pFps, bool pLoop, Color pTint, float pS0, float pS1,
            float pLife, float pDelay, float pA0, float pA1, float pSpin, CodexStageFx pFx, float pTime)
        {
            Vector2 from = pCaster != null ? FxAnchors.Of(pCaster, pPos) + new Vector2(0f, 0.25f) : pPos;
            Vector2 delta = pPos - from;
            float dist = delta.magnitude;
            if (dist < 0.05f)
            {
                SpawnBurst(pPos, pArt, pFrames, pFps, pLoop, pTint, pS0, pS1, pLife, pDelay, pA0, pA1, pSpin, 1);
                return;
            }
            Vector2 dir = delta / dist;
            float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
            float beamLife = Mathf.Max(0.18f, (pFx.Release + pFx.Impact) * pTime);
            Vector2 mid = (from + pPos) * 0.5f;

            CombatFxParticle line = CombatFxCore.Spawn(CombatFxArt.White, mid, Px, beamLife, FxLayer.Top, 34);
            if (line != null)
            {
                line.Delay = pDelay;
                line.Sized(dist, dist);
                line.YRatio = 0.14f;
                line.Rot = ang;
                ApplyFade(line, pTint, pA0, pA1);
            }
            Sprite core = CombatFxArt.AtomBeam ?? pArt;
            if (core != null)
            {
                CombatFxParticle c = SpawnArt(mid, core, null, 15f, false, beamLife, FxLayer.Top, 35, Px);
                if (c != null)
                {
                    c.Delay = pDelay;
                    c.Rot = ang;
                    c.Sized(dist * 0.8f, pS1 * 0.5f);
                    ApplyFade(c, pTint, Mathf.Min(1f, pA0 + 0.1f), pA1);
                    ApplySpecChannels(c, pFx);
                }
            }
            SpawnBurst(pPos, pArt, pFrames, pFps, pLoop, pTint, pS0, pS1, pLife, pDelay + beamLife * 0.6f, pA0, pA1, pSpin, 1);
        }

        /// <summary>
        /// 锁链/电流折线：施法者→目标均分 count 段，段间侧向交替错折；链/电原子朝右基准，
        /// Rot 按段方向角。命中点补爆发。
        /// </summary>
        private static void SpawnChain(Actor pCaster, Vector2 pPos, Sprite pArt, Sprite[] pFrames,
            float pFps, bool pLoop, Color pTint, float pS0, float pS1,
            float pLife, float pDelay, float pA0, float pA1, float pSpin, CodexStageFx pFx, float pTime)
        {
            Vector2 from = pCaster != null ? FxAnchors.Of(pCaster, pPos) + new Vector2(0f, 0.25f) : pPos;
            Vector2 delta = pPos - from;
            float dist = delta.magnitude;
            int count = Mathf.Max(1, pFx.Count);
            Sprite link = CombatFxArt.AtomCurrent ?? CombatFxArt.AtomChain ?? pArt;
            if (dist < 0.05f || link == null)
            {
                SpawnBurst(pPos, pArt, pFrames, pFps, pLoop, pTint, pS0, pS1, pLife, pDelay, pA0, pA1, pSpin, count);
                return;
            }
            Vector2 dir = delta / dist;
            Vector2 side = new Vector2(-dir.y, dir.x);
            float chainLife = Mathf.Max(0.18f, (pFx.Release + pFx.Impact) * pTime);
            for (int i = 0; i < count; i++)
            {
                float t0 = i / (float)count;
                float t1 = (i + 1) / (float)count;
                Vector2 a = Vector2.Lerp(from, pPos, t0);
                Vector2 b = Vector2.Lerp(from, pPos, t1);
                float sway = (i & 1) == 0 ? 1f : -1f;
                Vector2 segMid = (a + b) * 0.5f + side * sway * pS1 * 0.12f;
                Vector2 seg = b - a;
                float segAng = Mathf.Atan2(seg.y, seg.x) * Mathf.Rad2Deg;
                CombatFxParticle p = SpawnArt(segMid, link, null, 15f, false, chainLife, FxLayer.Top, 31 + i, Px);
                if (p == null) continue;
                p.Delay = pDelay + i * 0.02f;
                p.Rot = segAng;
                p.Sized(pS0, pS1);
                ApplyFade(p, pTint, pA0, pA1);
                ApplySpecChannels(p, pFx);
            }
            SpawnBurst(pPos, pArt, pFrames, pFps, pLoop, pTint, pS0, pS1, pLife, pDelay + chainLife * 0.6f, pA0, pA1, pSpin, 1);
        }

        /// <summary>
        /// 斩弧横扫：目标点月牙弧朝攻击方向摆出，短起收横扫；月牙弧朝右基准，Rot 按攻击角。
        /// 命中点补爆发。
        /// </summary>
        private static void SpawnSlash(Actor pCaster, Vector2 pPos, Sprite pArt, Sprite[] pFrames,
            float pFps, bool pLoop, Color pTint, float pS0, float pS1,
            float pLife, float pDelay, float pA0, float pA1, float pSpin, CodexStageFx pFx, float pTime)
        {
            Vector2 from = pCaster != null ? FxAnchors.Of(pCaster, pPos) : pPos;
            Vector2 delta = pPos - from;
            float ang = delta.sqrMagnitude > 0.0001f
                ? Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg : 0f;
            Sprite arc = CombatFxArt.AtomCrescent ?? pArt;
            if (arc == null)
            {
                SpawnBurst(pPos, pArt, pFrames, pFps, pLoop, pTint, pS0, pS1, pLife, pDelay, pA0, pA1, pSpin, 1);
                return;
            }
            CombatFxParticle p = SpawnArt(pPos, arc, null, 15f, false, pLife, FxLayer.Top, 33, Px);
            if (p != null)
            {
                p.Delay = pDelay;
                p.Rot = ang;
                p.Sized(pS0, pS1);
                ApplyEnvelope(p, pTint, pA0, pA1);
                ApplySpecChannels(p, pFx);
                p.Spin = pSpin;
            }
            SpawnBurst(pPos, pArt, pFrames, pFps, pLoop, pTint, pS0 * 0.8f, pS1 * 0.85f, pLife, pDelay, pA0, pA1, pSpin, 1);
        }

        /// <summary>命中帧：扩散环 + 震屏 + 地形。</summary>
        private static void SpawnImpact(Actor pCaster, Vector2 pPos, Color pTint, CodexStageFx pFx,
            float pScale, float pTime)
        {
            float delay = pFx.ImpactDelay;
            float ringLife = Mathf.Max(0.22f, (pFx.Impact + pFx.Settle * 0.6f) * pTime);
            float r0 = Mathf.Max(0.04f, pFx.Ring0 * pScale);
            float r1 = Mathf.Max(0.08f, pFx.Ring1 * pScale);
            int shake = pFx.Shake;
            int terrain = pFx.Terrain;
            int residue = pFx.Residue;
            float settle = pFx.Settle * pTime;
            float impact = pFx.Impact * pTime;
            float hitStop = pFx.HitStop;

            CombatFxDirector.Schedule(delay, delegate
            {
                try
                {
                    Sprite ring = CombatFxArt.Rings != null && CombatFxArt.Rings.Length > 0
                        ? CombatFxArt.Rings[Mathf.Clamp(r1 > 1.2f ? 2 : (r1 > 0.6f ? 1 : 0), 0, CombatFxArt.Rings.Length - 1)]
                        : null;
                    CombatFxParticle p = CombatFxCore.Spawn(ring, pPos, Px, ringLife, FxLayer.Ground, 20);
                    if (p != null)
                    {
                        p.Sized(r0, r1);
                        ApplyFade(p, pTint, 0.75f, 0f);
                        p.Spin = 20f;
                    }
                    ApplyShake(shake);
                    // v0.57.0：屏幕层冲击帧（白闪 + 集中线）。普通招不出屏效，避免连续闪烁
                    int screenLvl = shake >= 3 ? 3 : (shake >= 2 || hitStop > 0f ? 2 : 0);
                    if (screenLvl > 0) ScreenFxLayer.Impact(pTint, screenLvl);
                    if (hitStop > 0f) CombatFxHitStop.Request(pPos, hitStop);
                    ApplyTerrain(pCaster, pPos, terrain);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[AbilityCodexFx] impact " + e.Message); }
            });

            if (residue > 0)
            {
                CombatFxDirector.Schedule(delay + impact * 0.5f, delegate
                {
                    try { SpawnResidue(pPos, pTint, residue, pScale, settle); }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[AbilityCodexFx] residue " + e.Message); }
                });
            }
        }

        private static void ApplyShake(int pLevel)
        {
            if (pLevel <= 0 || World.world == null) return;
            float dur, intensity;
            switch (pLevel)
            {
                case 1: dur = 0.16f; intensity = 0.10f; break;
                case 2: dur = 0.22f; intensity = 0.22f; break;
                default: dur = 0.30f; intensity = 0.45f; break;
            }
            FxShakeGate.Request(dur, 0.04f, intensity);
        }

        private static void ApplyTerrain(Actor pCaster, Vector2 pPos, int pTerrain)
        {
            if (pTerrain <= 0) return;
            int realmTier = 1;
            try { if (pCaster != null) realmTier = CultivationData.GetRealmTier(pCaster); }
            catch (System.Exception) { }
            if (realmTier <= 0) realmTier = 1;
            string element = pTerrain == 4 ? "fire" : null;
            CombatFx.ApplyTerrain(pPos, realmTier, element, pCaster, 0.5f);
        }

        /// <summary>地面残留：焦痕/裂纹/符文光/灰烬等，低透明长存。</summary>
        private static void SpawnResidue(Vector2 pPos, Color pTint, int pKind, float pScale, float pSettle)
        {
            Sprite sprite = ResidueSprite(pKind);
            if (sprite == null) return;
            float life = Mathf.Max(2.5f, pSettle + 2.4f);
            CombatFxParticle p = CombatFxCore.Spawn(sprite, pPos, Px, life, FxLayer.Ground, 6);
            if (p == null) return;
            p.Sized(0.28f * pScale, 0.55f * pScale);
            ApplyFade(p, pTint, 0.42f, 0.02f);
            p.Spin = 0f;
        }

        private static Sprite ResidueSprite(int pKind)
        {
            switch (pKind)
            {
                case 1: return CombatFxArt.HandCrack;
                case 2: return CombatFxArt.HandRuneGlow;
                case 3: return CombatFxArt.HandAsh;
                case 4: return CombatFxArt.HandEmber;
                case 5: return CombatFxArt.HandScorch;
                case 6: return CombatFxArt.HandWaterStain;
                default: return null;
            }
        }

        /// <summary>空气氛围：施法当下在四周缓慢飘散的微粒。</summary>
        private static void SpawnAmbient(Vector2 pPos, Color pTint, CodexStageFx pFx,
            float pScale, float pTime)
        {
            int kind = pFx.Ambient;
            if (kind <= 0) return;
            Sprite sprite = AmbientSprite(kind);
            if (sprite == null) return;
            for (int i = 0; i < 2; i++)
            {
                Vector2 at = pPos + new Vector2((i == 0 ? -1f : 1f) * (0.3f + pFx.Ring1 * pScale * 0.5f), 0.15f);
                CombatFxParticle p = CombatFxCore.Spawn(sprite, at, Px, 2.0f * pTime, FxLayer.Top, 12);
                if (p == null) continue;
                p.Delay = pFx.LeadTime + i * 0.08f;
                p.Moving(new Vector2(i == 0 ? -0.15f : 0.15f, 0.45f), 0f, 0f, 0f);
                p.Sized(0.16f, 0.04f);
                ApplyFade(p, pTint, 0.35f, 0f);
            }
        }

        private static Sprite AmbientSprite(int pKind)
        {
            switch (pKind)
            {
                case 1: return CombatFxArt.HandVoidWarp;
                case 2: return CombatFxArt.HandSparkAir;
                case 3: return CombatFxArt.HandMist;
                case 4: return CombatFxArt.HandEmbersFloat;
                case 5: return CombatFxArt.HandSoulWisp;
                default: return null;
            }
        }

        /// <summary>规格附加层：一段 aux / 二三段 upgrade_add。</summary>
        private static void SpawnExtras(Vector2 pPos, Color pTint, CodexStageFx pFx,
            float pS1, float pTime)
        {
            string[] extras = pFx.Extras;
            if (extras == null || extras.Length == 0) return;
            int n = Mathf.Min(4, extras.Length);   // v0.58.0：三段第 4 层（DivineCircle）不再被截断
            for (int i = 0; i < n; i++)
            {
                Sprite sprite = AddArtSprite(extras[i]);
                if (sprite == null) continue;
                CombatFxParticle p = CombatFxCore.Spawn(sprite, pPos, Px, 0.55f * pTime, FxLayer.Ground, 34 + i * 2);
                if (p == null) continue;
                p.Delay = pFx.LeadTime + i * 0.05f;
                p.Sized(pS1 * (0.22f + 0.06f * i), pS1 * (0.9f + 0.15f * i));
                ApplyFade(p, pTint, 0.75f, 0f);
                p.Spin = (i & 1) == 0 ? 18f : -18f;
            }
        }

        private static Sprite Pick(Sprite[] pArray, int pIndex)
        {
            return pArray != null && pArray.Length > pIndex ? pArray[pIndex] : null;
        }

        private static Sprite AddArtSprite(string pKey)
        {
            if (string.IsNullOrEmpty(pKey)) return null;
            if (pKey.StartsWith("Rings["))
            {
                int idx;
                string inner = pKey.Substring(6, pKey.Length - 7);
                if (int.TryParse(inner, out idx)) return Pick(CombatFxArt.Rings, Mathf.Clamp(idx, 0, 2));
            }
            switch (pKey)
            {
                case "RuneRing": return Pick(CombatFxArt.Rings, 1);
                case "DivineCircle": return Pick(CombatFxArt.Rings, 2);
                case "Burst": return Pick(CombatFxArt.Shocks, 1);
                default: return AbilityCodexArt.TryResolve(pKey);
            }
        }

        private static void SpawnAccent(Vector2 pPos, AbilityCodexEntry pEntry, string pBaseKey,
            Color pTint, float pSize, float pTime)
        {
            Sprite accent = AbilityCodexAtoms.ResolveAccent(pEntry, pBaseKey);
            if (accent == null) return;
            uint h = AbilityCodexAtoms.StableHash(pEntry.Id);
            float ox = ((h & 7u) / 7f - 0.5f) * 0.22f * pSize;
            float oy = (((h >> 3) & 7u) / 7f - 0.5f) * 0.22f * pSize;
            CombatFxParticle p = CombatFxCore.Spawn(accent, pPos + new Vector2(ox, oy), Px,
                0.30f * pTime, FxLayer.Top, 24);
            if (p == null) return;
            p.Delay = 0.04f;
            p.Sized(pSize * 0.08f, pSize * 0.22f);
            ApplyFade(p, pTint, 0.80f, 0f);
            p.Spin = (h & 1u) == 0 ? 120f : -120f;
        }
    }
}
