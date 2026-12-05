
using Code.Data;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class AbilityCodexFx
    {
        private const float Px = 1f / 128f;
        // 普通超能全局放大系数：把此前偏小的主美术抬到接近终极技的醒目量级
        private const float ScaleBoost = 1.8f;

        public static void Play(Actor pCaster, Vector2 pPos, AbilityCodexEntry pEntry, Actor pTarget = null)
        {
            Play(pCaster, pPos, pEntry, pTarget, 1, null);
        }

        public static void Play(Actor pCaster, Vector2 pPos, AbilityCodexEntry pEntry, Actor pTarget, int pStage)
        {
            Play(pCaster, pPos, pEntry, pTarget, pStage, null, default(CodexVariantPlan));
        }

        /// <summary>
        /// pSkill 为技巧层 × 段位选型技能（CodexSkill）；逐字段独立回退：Skill 选型 → 条目级 CodexStageFx 段规格 → 条目兜底。
        /// pSkill 为 null 时现有演出行为逐字段不变。Pattern 形态跟随 entry.Pattern 不覆盖；
        /// Skill.EffectKind/StatusId/TargetTier 属机制字段，本期不进 Fx 结算。
        /// pPlan 为变体解析结果；HasVariant=false 时逐字段回退条目原值，演出行为不变。
        /// </summary>
        public static void Play(Actor pCaster, Vector2 pPos, AbilityCodexEntry pEntry, Actor pTarget, int pStage, CodexSkill pSkill)
        {
            Play(pCaster, pPos, pEntry, pTarget, pStage, pSkill, default(CodexVariantPlan));
        }

        public static void Play(Actor pCaster, Vector2 pPos, AbilityCodexEntry pEntry, Actor pTarget, int pStage, CodexSkill pSkill, CodexVariantPlan pPlan)
        {
            if (pEntry == null) return;
            try
            {
                // 境界门禁（#418）：>= 高阶境界才激活高阶轨迹奇观；信封来源切换随 #419 数据迁移逐系落地。
                int realmTier = 0;
                try { realmTier = Code.Data.CultivationData.GetRealmTier(pCaster); }
                catch (System.Exception) { realmTier = 0; }
                bool highTier = realmTier >= HighTierRealm;

                CodexStageFx fx = AbilityCodexFxSpecs.Of(pEntry.Id, pStage);
                if (fx == null)
                {
                    if (Code.Core.GeneCultivationConfig.EnableVerboseLog)
                        Code.Core.DSDebug.Verbose("[CodexFx] 无规格 entry=" + pEntry.Id + " stage=" + pStage);
                    return;
                }

                SeriesStyleResolved style = SeriesStyleResolver.Resolve(pEntry.Series, pPlan);

                Sprite art = ResolveSkillArt(pSkill, fx, pEntry);
                Sprite sub = ResolveSkillSubArt(pSkill, fx, pEntry);

                string frameKey = pSkill != null && !string.IsNullOrEmpty(pSkill.Art) ? pSkill.Art : fx.Art;
                FxFlipbook flip;
                bool hasFlip = AbilityCodexArt.TryResolveFrames(frameKey, out flip);
                Sprite[] frames = hasFlip ? flip.Frames : null;
                float flipFps = hasFlip ? flip.Fps : 15f;
                bool flipLoop = hasFlip && flip.Loop;

                Color tint;
                if (pSkill != null && pSkill.Rgb != 0u) tint = RgbColor(pSkill.Rgb);
                else if (fx.Rgb != 0u) tint = fx.Tint;
                else tint = AbilityCodexArt.Tint(pEntry);

                // Power/Radius 仅作附加乘区，不替换 CodexStageFx 寿命/延迟/亮度/弹道等信封参数。
                float skillPower = pSkill != null && pSkill.Power > 0f ? pSkill.Power : 1f;
                float skillRadius = pSkill != null && pSkill.Radius > 0f ? pSkill.Radius : 1f;
                float scale = (fx.Scale > 0f ? fx.Scale : 1f) * TierScale(pEntry.Tier) * ScaleBoost * skillPower;
                float time = fx.TimeMult > 0f ? fx.TimeMult : 1f;
                float s0 = Mathf.Max(0.04f, fx.Size0 * scale * skillRadius);
                float s1 = Mathf.Max(0.08f, fx.Size1 * scale * skillRadius);
                float life = Mathf.Max(0.12f, fx.Life * time);
                float lead = fx.LeadTime;
                float impactDelay = fx.ImpactDelay;
                float alpha0 = Mathf.Clamp01(fx.Alpha0);
                float alpha1 = Mathf.Clamp01(fx.Alpha1);
                float spin = fx.Spin;
                int count = Mathf.Clamp(fx.Count, 1, 6);


                if (Code.Core.GeneCultivationConfig.EnableVerboseLog)
                    Code.Core.DSDebug.Verbose("[CodexFx] " + pEntry.Id + " s" + pStage
                        + (pPlan.HasVariant ? " variant=" + pPlan.VariantId : "")
                        + (style.HasVariantFamily ? " family=" + style.VariantFamily : "")
                        + " art=" + fx.Art + " frames=" + (frames != null ? frames.Length : 0));

                switch (pEntry.Pattern)
                {
                    case AbilityFxPattern.Projectile:
                        SpawnProjectile(pCaster, pPos, art, frames, flipFps, flipLoop, tint, s0, s1, life, lead, alpha0, alpha1, spin, fx, time, pTarget);
                        break;
                    case AbilityFxPattern.Field:
                        SpawnField(pPos, art, frames, flipFps, flipLoop, sub, tint, s0, s1, life, lead, alpha0, alpha1, spin, fx);
                        break;
                    case AbilityFxPattern.Summon:
                        SpawnSummon(pCaster, pPos, art, frames, flipFps, flipLoop, sub, tint,
                            s0, s1, life, lead, alpha0, alpha1, spin, fx, time);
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

                // 领域形态（#453）：铺场主形态之外挂双层铭文环（外环小篆 + 内环卢恩），
                // 条目名由注册表按中文名/Id 尾段编号解析；无对应铭文则不产出。
                if (pEntry.Pattern == AbilityFxPattern.Field)
                    SpawnInscriptionRing(pEntry, pPos, tint, s1, life);

                // 出手阶段订阅点：主形态 spawn 完成后广播 Enter。
                FxTimelineBus.Publish(FxTimelinePhase.Enter, new FxTimelineEvent(
                    pCaster, pTarget, pPos, tint, scale, time, pEntry.Pattern, fx, pEntry.Tier, null));

                // 条目层普及原语：出手残像(#393) 与破空风线(#394)，选型与分级各自封闭在分部文件内。
                // 二者与 SpawnDetail 本期保留条目选型直调（非副作用耦合），后续可迁入 Enter 相位订阅。
                EntryTrail(pCaster, pPos, pEntry, pTarget, pStage, pPlan);
                EntrySwoosh(pCaster, pPos, pEntry, pTarget, pStage, pPlan);
                EntryWaveLine(pCaster, pPos, pEntry, pTarget, pStage, pPlan);
                EntryLotusTrail(pCaster, pPos, pEntry, pTarget, pStage, pPlan, highTier);

                // 收敛：一个技能只跑一套连贯特效 = 主形态(上方switch) + 命中反馈 + 细节层。
                // 不再叠加 Ambient/Extras/Accent/Vanilla 四套独立系统，避免画面糊成一团。
                SpawnImpact(pCaster, pPos, tint, fx, scale, time, pEntry.Pattern);
                SpawnDetail(pCaster, pPos, tint, fx, scale, time, pEntry.Pattern);
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[AbilityCodexFx] " + e.Message);
            }
        }

        /// <summary>
        /// 领域双层铭文环（#453）：按条目中文名/Id 尾段编号解析铭文，挂独立 Root 字环演出。
        /// 解析失败或无可用字位图时不产出；异常隔离，不影响主形态演出。
        /// </summary>
        private static void SpawnInscriptionRing(AbilityCodexEntry pEntry, Vector2 pPos,
            Color pTint, float pRadius, float pLife)
        {
            try
            {
                if (pEntry == null || pRadius <= 0f || pLife <= 0f) return;
                if (!InscriptionRegistry.TryResolve(pEntry.Name, pEntry.Id, out var inscription)) return;
                Code.Combat.Fx.Inscription.InscriptionRingFx.Spawn(pPos, inscription, pTint, pRadius, pLife);
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[AbilityCodexFx] 铭文环挂载异常: " + e.Message);
            }
        }

        private static void ApplyEnvelope(CombatFxParticle p, Color pTint, float pA0, float pA1)
        {
            if (p == null) return;
            float a0 = Mathf.Clamp01(pA0);
            float a1 = Mathf.Clamp01(pA1);
            Color clear = new Color(pTint.r, pTint.g, pTint.b, 0f);
            Color mid = new Color(pTint.r, pTint.g, pTint.b, a0);
            Color hi = new Color(
                Mathf.Min(1f, pTint.r * 0.55f + 0.45f),
                Mathf.Min(1f, pTint.g * 0.55f + 0.45f),
                Mathf.Min(1f, pTint.b * 0.55f + 0.45f), a0);
            Color end = new Color(pTint.r, pTint.g, pTint.b, a1);
            p.Color(clear, mid, hi, mid, end);
        }

        private static void ApplyFade(CombatFxParticle p, Color pTint, float pA0, float pA1)
        {
            if (p == null) return;
            Color clear = new Color(pTint.r, pTint.g, pTint.b, 0f);
            Color mid = new Color(pTint.r, pTint.g, pTint.b, Mathf.Clamp01(pA0));
            Color end = new Color(pTint.r, pTint.g, pTint.b, Mathf.Clamp01(pA1));
            p.Color(clear, mid, end);
        }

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
            // Curve 形态的水平弯曲由积分器按 CurveBend 接管，p.Curve（Tick 渲染层正弦起伏）置零，避免两套侧向偏移叠加；
            // Homing/Arc 沿用原口径写 CurveBend，Straight 沿用 fx.Curve。
            p.Curve = fx.Ballistic == BallisticKind.Curve ? 0f
                : fx.Ballistic != BallisticKind.Straight ? fx.CurveBend : fx.Curve;
        }

        private static BallisticSpec BuildBallistic(CodexStageFx fx, Actor pTarget, float pDuration)
        {
            if (fx == null || fx.Ballistic == BallisticKind.Straight) return null;
            return new BallisticSpec(fx.Ballistic, pTarget, fx.HomingTurn, fx.ArcHeight,
                fx.CurveBend, pDuration);
        }

        private static Color ShiftHue(Color pTint, float pDeg)
        {
            Color.RGBToHSV(pTint, out float h, out float s, out float v);
            if (s < 0.3f) return pTint;
            h = Mathf.Repeat(h + pDeg / 360f, 1f);
            Color c = Color.HSVToRGB(h, s, v);
            c.a = pTint.a;
            return c;
        }

        private static Sprite ResolveSkillArt(CodexSkill pSkill, CodexStageFx pFx, AbilityCodexEntry pEntry)
        {
            Sprite art = null;
            if (pSkill != null && !string.IsNullOrEmpty(pSkill.Art)) art = AbilityCodexArt.TryResolve(pSkill.Art);
            if (art == null) art = AbilityCodexArt.TryResolve(pFx.Art);
            if (art == null) art = AbilityCodexArt.Resolve(pEntry.Art);
            return art;
        }

        private static Sprite ResolveSkillSubArt(CodexSkill pSkill, CodexStageFx pFx, AbilityCodexEntry pEntry)
        {
            Sprite sub = null;
            if (pSkill != null && !string.IsNullOrEmpty(pSkill.SecondaryArt)) sub = AbilityCodexArt.TryResolve(pSkill.SecondaryArt);
            if (sub == null && !string.IsNullOrEmpty(pFx.SubArt)) sub = AbilityCodexArt.TryResolve(pFx.SubArt);
            if (sub == null && pEntry != null && !string.IsNullOrEmpty(pEntry.SecondaryArt)) sub = AbilityCodexArt.TryResolve(pEntry.SecondaryArt);
            return sub;
        }

        private static Color RgbColor(uint pRgb)
        {
            return new Color(((pRgb >> 16) & 255) / 255f, ((pRgb >> 8) & 255) / 255f, (pRgb & 255) / 255f, 1f);
        }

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

        private static CombatFxParticle SpawnArt(Vector2 pPos, Sprite pArt, Sprite[] pFrames, float pFps, bool pLoop,
            float pLife, FxLayer pLayer, int pOrder, float pPx)
        {
            CombatFxParticle p = pFrames != null && pFrames.Length > 1
                ? CombatFxCore.Spawn(pFrames, pPos, pPx, pLife, pLayer, pOrder)
                : CombatFxCore.Spawn(pArt, pPos, pPx, pLife, pLayer, pOrder);
            if (p != null && p.R != null && CombatFxCore.NormalMaterial != null)
                p.R.sharedMaterial = CombatFxCore.NormalMaterial;
            if (p != null && pFrames != null && pFrames.Length > 1)
            {
                p.Fps = pFps;
                p.Loop = pLoop;
                if (pLoop) p.FramePhase = UnityEngine.Random.value;
            }
            return p;
        }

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
            // 飞行体寿命对齐飞行时长，避免 Drag=0 匀速飞到目标后继续穿过（超射）
            float flightLife = Mathf.Min(pLife, flight);

            CombatFxParticle p = SpawnArt(from, pArt, pFrames, pFps, pLoop, flightLife, FxLayer.Top, 32, Px);
            if (p != null)
            {
                p.Delay = pDelay;
                p.Moving(dir * speed, 0f, 0f, 0f).Sized(pS0, pS1);
                ApplyEnvelope(p, pTint, pA0, pA1);
                ApplySpecChannels(p, pFx);
                p.FaceVel = true;
                p.Rot = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                p.Spin = pSpin;
                p.SetBallistic(pBallistic ?? BuildBallistic(pFx, pTarget, flight));
                // 在途段拖尾：跟随飞行体实时位置，落地/回收时随粒子淡出（复用 Slash 的 TrailSystem）
                Color trailTint = new Color(pTint.r, pTint.g, pTint.b, Mathf.Clamp01(pA0) * 0.5f);
                TrailSystem.StartParticle(p, null, trailTint, Mathf.Max(0.02f, pS1 * 0.12f), 0.2f, flight + pDelay);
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

        /// <summary>
        /// 召唤形态。此前是"Field 原样复制一遍 + 补一颗爆"，没有召唤物、没有生成过程，
        /// 11 条条目之间的差别只剩尺寸。改成：双层逆向法阵 → 上升光柱 → 落地印记，
        /// 三层叠出"从地里升起一个东西"的读法。
        /// </summary>
        private static void SpawnSummon(Actor pCaster, Vector2 pPos, Sprite pArt, Sprite[] pFrames,
            float pFps, bool pLoop, Sprite pSub, Color pTint, float pS0, float pS1,
            float pLife, float pDelay, float pA0, float pA1, float pSpin, CodexStageFx pFx, float pTime)
        {
            Sprite ring = CombatFxArt.HandRuneRing ?? pArt;
            if (ring != null)
            {
                for (int i = 0; i < 2; i++)
                {
                    CombatFxParticle r = CombatFxCore.Spawn(ring, pPos, Px,
                        pLife * (0.92f - i * 0.12f), FxLayer.Ground, 20 + i);
                    if (r == null) continue;
                    r.Delay = pDelay + i * 0.05f;
                    r.Sized(pS0 * (0.85f + i * 0.32f), pS1 * (0.95f + i * 0.28f));
                    ApplyFade(r, pTint, pA0 * (0.90f - i * 0.20f), pA1);
                    ApplySpecChannels(r, pFx);
                    r.Spin = (i == 0 ? 1f : -1f) * (pSpin + 18f);
                }
            }

            Sprite pillar = CombatFxArt.AtomPillar ?? pSub;
            if (pillar != null)
            {
                CombatFxParticle c = CombatFxCore.Spawn(pillar, pPos, Px, pLife * 0.75f, FxLayer.Over, 29);
                if (c != null)
                {
                    c.Delay = pDelay + 0.06f;
                    c.Sized(pS1 * 0.24f, pS0 * 0.42f);
                    ApplyFade(c, pTint, pA0 * 0.75f, pA1);
                    c.Spin = pSpin * 0.5f;
                }
            }

            SpawnBurst(pPos, pSub ?? pArt, pFrames, pFps, pLoop, pTint,
                pS0 * 0.72f, pS1 * 0.88f, pLife, pDelay + 0.12f, pA0, pA1, pSpin, 2);
        }

        private static void SpawnAttach(Actor pTarget, Sprite pArt, Color pTint, float pS1,
            float pDelay, float pLife, float pA0, float pA1, float pSpin, CodexStageFx pFx = null)
        {
            if (pTarget == null || pArt == null) return;
            Vector2 at = FxAnchors.Of(pTarget, pTarget.current_position) + new Vector2(0f, 0.3f);

            // 此前走 CombatFxCore.Spawn，条目的帧书完全不生效，3 秒只靠 alpha 曲线撑着。
            Sprite[] frames = null;
            float fps = 15f;
            bool loop = false;
            if (pFx != null && !string.IsNullOrEmpty(pFx.Art))
            {
                FxFlipbook book;
                if (AbilityCodexArt.TryResolveFrames(pFx.Art, out book)
                    && book.Frames != null && book.Frames.Length > 1)
                {
                    frames = book.Frames;
                    fps = book.Fps;
                    loop = book.Loop;
                }
            }

            CombatFxParticle p = frames != null
                ? SpawnArt(at, pArt, frames, fps, loop, pLife, FxLayer.Over, 26, Px)
                : CombatFxCore.Spawn(pArt, at, Px, pLife, FxLayer.Over, 26);
            if (p == null) return;
            p.Delay = pDelay;
            p.FollowActor = pTarget;
            p.FollowOffset = new Vector2(0f, 0.3f);
            p.Sized(pS1 * 0.35f, pS1 * 0.55f);
            ApplyEnvelope(p, pTint, pA0, pA1);
            ApplySpecChannels(p, pFx);
            p.Spin = pSpin;

            // 贴身的负向效果需要"在跳"的证据，否则看不出是持续伤害还是挂着好看。
            Sprite ring = CombatFxArt.Shocks != null && CombatFxArt.Shocks.Length > 0
                ? CombatFxArt.Shocks[0] : null;
            if (ring == null) return;
            for (int i = 0; i < 2; i++)
            {
                CombatFxParticle r = CombatFxCore.Spawn(ring, at, Px, pLife * 0.30f, FxLayer.Ground, 24);
                if (r == null) continue;
                r.Delay = pDelay + pLife * (0.22f + i * 0.34f);
                r.FollowActor = pTarget;
                r.FollowOffset = new Vector2(0f, 0f);
                r.Sized(pS1 * 0.30f, pS1 * 0.62f);
                ApplyFade(r, pTint, pA0 * 0.55f, 0f);
                r.Spin = 0f;
            }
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

            // 增益此前只有一颗静态贴图，67 条条目看起来完全一样。
            // 补三颗不同相位的环绕光点：贴图本身不转，但三颗的相位差能读出"在绕"。
            Sprite mote = CombatFxArt.HandSparkAir ?? pArt;
            for (int i = 0; i < 3; i++)
            {
                float a = i * Mathf.PI * 2f / 3f;
                Vector2 off = new Vector2(Mathf.Cos(a) * pS1 * 0.52f, 0.16f + Mathf.Sin(a) * 0.10f);
                CombatFxParticle m = CombatFxCore.Spawn(mote, at + off, Px * 0.6f, pLife * 0.92f, FxLayer.Over, 28);
                if (m == null) continue;
                m.Delay = pDelay + i * 0.055f;
                m.FollowActor = pCaster;
                m.FollowOffset = off;
                m.Sized(pS1 * 0.16f, pS1 * 0.04f);
                ApplyFade(m, pTint, pA0 * 0.85f, 0f);
                m.Spin = 110f + i * 45f;
            }

            // 脚下脉动环：给增益一个落地锚点，否则光只浮在半空。
            Sprite ring = CombatFxArt.Shocks != null && CombatFxArt.Shocks.Length > 1
                ? CombatFxArt.Shocks[1] : null;
            if (ring != null)
            {
                CombatFxParticle r = CombatFxCore.Spawn(ring, at, Px, pLife * 0.85f, FxLayer.Ground, 19);
                if (r != null)
                {
                    r.Delay = pDelay;
                    r.FollowActor = pCaster;
                    r.FollowOffset = Vector2.zero;
                    r.Sized(pS0 * 0.55f, pS1 * 0.95f);
                    ApplyFade(r, pTint, pA0 * 0.5f, 0f);
                    r.Spin = 0f;
                }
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
                // 单环只是"换大一圈的单帧贴图"，读不出扩散。三圈错开起始半径与延迟，
                // 才是波前一层层推出去的样子。
                for (int i = 0; i < 3; i++)
                {
                    CombatFxParticle p = CombatFxCore.Spawn(ring, pPos, Px,
                        pLife * (1f + i * 0.16f), FxLayer.Ground, 22 + i);
                    if (p == null) continue;
                    p.Delay = pDelay + i * 0.085f;
                    p.Sized(pS0 * (0.55f + i * 0.24f), pS1 * (0.72f + i * 0.24f));
                    ApplyFade(p, pTint, Mathf.Min(1f, pA0 * (0.95f - i * 0.18f) + 0.05f), pA1);
                    ApplySpecChannels(p, pFx);
                    p.Spin = 0f;
                }
            }
            SpawnBurst(pPos, pArt, pFrames, pFps, pLoop, pTint, pS0 * 0.8f, pS1 * 0.85f, pLife, pDelay, pA0, pA1, pSpin, 1);
        }

        private static void SpawnBeam(Actor pCaster, Vector2 pPos, Sprite pArt, Sprite[] pFrames,
            float pFps, bool pLoop, Color pTint, float pS0, float pS1,
            float pLife, float pDelay, float pA0, float pA1, float pSpin, CodexStageFx pFx, float pTime)
        {
            Vector2 from = pCaster != null ? FxAnchors.Of(pCaster, pPos) + new Vector2(0f, 0.25f) : pPos;
            FxLinePath path = FxLinePath.Straight(from, pPos);
            if (path.IsDegenerate)
            {
                SpawnBurst(pPos, pArt, pFrames, pFps, pLoop, pTint, pS0, pS1, pLife, pDelay, pA0, pA1, pSpin, 1);
                return;
            }
            float dist = path.Length;
            float ang = path.RectAngle;
            float beamLife = Mathf.Max(0.18f, (pFx.Release + pFx.Impact) * pTime);
            Vector2 mid = path.Mid;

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

        private static void SpawnChain(Actor pCaster, Vector2 pPos, Sprite pArt, Sprite[] pFrames,
            float pFps, bool pLoop, Color pTint, float pS0, float pS1,
            float pLife, float pDelay, float pA0, float pA1, float pSpin, CodexStageFx pFx, float pTime)
        {
            Vector2 from = pCaster != null ? FxAnchors.Of(pCaster, pPos) + new Vector2(0f, 0.25f) : pPos;
            int count = Mathf.Max(1, pFx.Count);
            Sprite link = CombatFxArt.AtomCurrent ?? CombatFxArt.AtomChain ?? pArt;
            FxLinePath path = FxLinePath.ChainSegments(from, pPos, count, pS1 * 0.12f);
            if (path.IsDegenerate || link == null)
            {
                SpawnBurst(pPos, pArt, pFrames, pFps, pLoop, pTint, pS0, pS1, pLife, pDelay, pA0, pA1, pSpin, count);
                return;
            }
            float chainLife = Mathf.Max(0.18f, (pFx.Release + pFx.Impact) * pTime);
            for (int i = 0; i < count; i++)
            {
                Vector2 segMid = path.SegmentMid(i);
                float segAng = path.SegmentAngleAt(i);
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

        private static void SpawnSlash(Actor pCaster, Vector2 pPos, Sprite pArt, Sprite[] pFrames,
            float pFps, bool pLoop, Color pTint, float pS0, float pS1,
            float pLife, float pDelay, float pA0, float pA1, float pSpin, CodexStageFx pFx, float pTime)
        {
            Vector2 from = pCaster != null ? FxAnchors.Of(pCaster, pPos) : pPos;
            Vector2 delta = pPos - from;
            float ang = delta.sqrMagnitude > 0.0001f
                ? FxLinePath.SegmentAngle(from, pPos) : 0f;
            Sprite arc = CombatFxArt.AtomCrescent ?? pArt;
            if (arc == null)
            {
                SpawnBurst(pPos, pArt, pFrames, pFps, pLoop, pTint, pS0, pS1, pLife, pDelay, pA0, pA1, pSpin, 1);
                return;
            }
            // 单张按方向角定住，本质是"旋转了一次的贴图"。三段错开 16 度、逐段延迟，
            // 才能读出刀刃扫过去的过程。
            for (int i = 0; i < 3; i++)
            {
                CombatFxParticle p = SpawnArt(pPos, arc, null, 15f, false,
                    pLife * (1f - i * 0.10f), FxLayer.Top, 33 + i, Px);
                if (p == null) continue;
                p.Delay = pDelay + i * 0.05f;
                p.Rot = ang + (i - 1) * 16f;
                p.Sized(pS0 * (0.90f + i * 0.07f), pS1 * (0.92f + i * 0.06f));
                ApplyEnvelope(p, pTint, pA0 * (1f - i * 0.15f), pA1);
                ApplySpecChannels(p, pFx);
                p.Spin = pSpin * (i == 2 ? 1.4f : 1f);
            }
            SpawnBurst(pPos, pArt, pFrames, pFps, pLoop, pTint, pS0 * 0.8f, pS1 * 0.85f, pLife, pDelay, pA0, pA1, pSpin, 1);
        }

        private static void SpawnImpact(Actor pCaster, Vector2 pPos, Color pTint, CodexStageFx pFx,
            float pScale, float pTime, AbilityFxPattern pPattern)
        {
            float delay = pFx.ImpactDelay;
            int residue = pFx.Residue;
            float impact = pFx.Impact * pTime;

            // 命中/残留副作用已迁到 FxTimelineBus 的 Impact/Residue 订阅方。
            // Schedule 门禁（World 空/暂停/高倍速/超预算丢弃）与延迟参数沿用
            // CombatFxDirector.Schedule 既有口径，发布层不绕过；错误隔离由总线逐订阅方兜底。
            var evt = new FxTimelineEvent(pCaster, null, pPos, pTint, pScale, pTime,
                pPattern, pFx, 0, null);

            CombatFxDirector.Schedule(delay, delegate
            {
                FxTimelineBus.Publish(FxTimelinePhase.Impact, evt);
            });

            if (residue > 0)
            {
                CombatFxDirector.Schedule(delay + impact * 0.5f, delegate
                {
                    FxTimelineBus.Publish(FxTimelinePhase.Residue, evt);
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

        private static void SpawnExtras(Vector2 pPos, Color pTint, CodexStageFx pFx,
            float pS1, float pTime)
        {
            string[] extras = pFx.Extras;
            if (extras == null || extras.Length == 0) return;
            int n = Mathf.Min(4, extras.Length);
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
            // 这三个键此前在 Extras 路径解析到 Rings/Shocks，在 Art 路径解析到 Hand*，
            // 同名不同图。统一走 TryResolve，避免"主图和附加层长得不一样"。
            return AbilityCodexArt.TryResolve(pKey);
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
