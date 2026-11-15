// ============================================================
// 战斗表现层·演出导演（v0.18.47）
// 业务侧的唯一切口（单一职责：表现编排 + 门禁 + 预算）：
//   SpellBurst          —— 技能释放演出（粒子/音效/轻击停，按境界缩放）
//   HitImpact           —— 伤害命中演出（星形/火花/碎片/音效/击停，伤害阈值防刷屏）
//   Shockwave           —— 地形破坏冲击波（地面环/碎石/音效）
//   AscensionCeremony   —— 登神升华演出（慢动作/冻结/暗幕/金色冲击环）
// 门禁策略（防性能问题）：
//   近距（相机缩放 ≤ 60）才全演出；击停独立冷却；粒子总量预算。
// ============================================================
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class CombatFxDirector
    {
        /// <summary>登神暗幕自动恢复的计时器（秒）。</summary>
        private static float _ascendVeilTimer;
        private const float MaxFullZoom = 60f;

        // v0.21.41 单招编排·延迟调度：多段打击节奏（双击/三连/级联）的第二段、第三段特效。
        private static readonly List<Action> _scheduled = new List<Action>();
        private static readonly List<float> _scheduledAt = new List<float>();

        /// <summary>延迟调度：delay 秒后执行 fn（Tick 每帧驱动；世界暂停/销毁自动跳过）。</summary>
        public static void Schedule(float delay, Action fn)
        {
            if (fn == null) return;
            if (World.world == null || World.world.isPaused()) return;
            // v0.47.0：队列上限 + 高倍速直接丢弃。
            // 高倍速下 CombatFxDirector.Tick() 是不跑的（见 CombatFxFramePatch），
            // 这里的入队原来只进不出 → 闭包无限堆积（每击 1~3 个），是内存与 GC 的隐性泄漏。
            if (Code.Core.AnnualTickManager.IsHighSpeed) return;
            if (_scheduled.Count >= MaxScheduled) return;
            _scheduled.Add(fn);
            _scheduledAt.Add(Time.unscaledTime + Mathf.Max(0.05f, delay));
        }

        private const int MaxScheduled = 256;

        private static void EnsureArt()
        {
            CombatFxArt.EnsureInit();
        }

        /// <summary>门禁：世界运行中、相机近距、目标在屏幕内——才允许全演出。</summary>
        internal static bool CanFull(Vector2 at)
        {
            if (World.world == null || World.world.isPaused()) return false;
            Camera cam = Camera.main;
            if (cam == null || cam.orthographicSize > MaxFullZoom) return false;
            return CombatFxCore.OnScreen(at, 0.1f);
        }

        /// <summary>按境界档选择主色。</summary>
        // 注意：与 RealmAuraFx / CombatMoveDirector 的 TierColor 是【有意的分档差异】，不是复制错误，不要合并
        private static Color TierColor(int tier)
        {
            if (tier >= 13) return new Color(1f, 0.85f, 0.25f); // 超神：金
            if (tier >= 11) return new Color(0.75f, 0.9f, 1f);  // 登神：苍蓝
            if (tier >= 6) return new Color(0.55f, 0.8f, 1f);   // 使徒：蓝
            return new Color(1f, 1f, 1f);                       // 低阶：白
        }

        // ----------------------------------------------------- 技能释放 --

        /// <summary>技能释放演出：中心光斑 + 命中星 + 火花迸发 + 音效；高境界追加轻击停。</summary>
        /// <summary>v0.28.23：单位演出锚点——飞行时抬到 position_height，避免特效贴地（虚空出手观感）</summary>
        private static Vector2 AnchorOf(Actor a, Vector2 fallback)
        {
            try
            {
                if (a == null) return fallback;
                Vector2 p = a.current_position + a.move_jump_offset;   // v0.28.30 对齐原版 updatePos
            // v0.28.94：position_height 是"抬高量"，但飞行单位会给出很大的值 → 特效飘到天上；压到 1.2 格内
            float h = a.position_height;
            if (h > 1.2f) h = 1.2f;
            if (h < -0.5f) h = -0.5f;
            p.y += h;
                return p;
            }
            catch (System.Exception) { return fallback; }
        }

        // v0.40.3：命中触发的自动施法期间静音"施法者脚下大爆发"（命中特效只留在目标处）
        private static int _suppressSpellBurst;
        public static void BeginSuppressSpellBurst() { _suppressSpellBurst++; }
        public static void EndSuppressSpellBurst() { if (_suppressSpellBurst > 0) _suppressSpellBurst--; }

        public static void SpellBurst(Actor actor, Vector2 pos, int tier)
        {
            if (_suppressSpellBurst > 0) return;
            if (!Code.Core.PerfGovernor.FxAllowed) return;   // v0.47.26：UltraLow 档省掉演出计算
            try
            {
                EnsureArt();
                if (actor != null) Code.Core.DSDebug.Verbose($"[FX] SpellBurst {actor.getName()} pos=({pos.x:F1},{pos.y:F1}) tier={tier}");
                if (!CanFull(pos)) return;
                // v0.18.91：技能释放从单位身体中心爆开（脚底+0.17），原贴脚底/悬头顶
                pos.y += FxAnchors.BodyCenterOffset;
                // v0.28.37：技能演出回归"基因原素"路线——有原素就用原素主色
                Color c = ElementTraceFx.ColorFor(actor, TierColor(tier));
        // v0.28.98：再叠一层"该超能专属"的签名演出
        try { CombatFx.PlayForPrototype(actor, pos, tier, TierColor(tier)); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                // v0.28.32：12 阶以上叠"碎片风暴"（原创碎片图元 + 三段式汇聚）
                try { if (tier >= 12) ShardStormFx.Play(pos, c, tier); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                // v0.28.26：按原素选动漫图元（火→火焰、冰→冰爆、雷→电弧），高阶追加光束                // v0.28.26：按原素选动漫图元（火→火焰、冰→冰爆、雷→电弧），高阶追加光束
                try
                {
                    string elId = ElementTraceFx.ElementId(actor);
                    // v0.40.0：普通攻击命中不再铺法阵——物理打击用命中图元/碎屑即可，
                    // 法阵只留给"施法型技能 / 领域型技能 / 常驻光环"（见 PrototypeSkillTable 与 DomainAuraFx）
                    // 元素爆点缩到主体内，避免遮挡
                    CombatFxManga.ElementBurst(pos, c, tier, elId);
                    if (tier >= 12) CombatFxManga.Beam(pos, c, tier);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                // v0.28.24：漫画分镜语法——高阶/大伤害叠"白闪 + 集中线 + 强调记号"
                try
                {
                    if (tier >= 9) CombatFxManga.Emphasis(pos, c, tier);
                    if (tier >= 11) CombatFx.Shockwave(pos, c, tier, 2.2f);   // v0.37.2: no white flash
                    CombatFxManga.Sparkle(pos, c, tier);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            // v0.28.0：基因原素路线——纹路 + 元素残留
                // 中心光斑（快速收缩；px=0.08×帧宽21→1.68×size，目标 1.6→0.6 世界单位，v0.26.18 ×2）
                CombatFxCore.Spawn(CombatFxArt.Burst, pos, 0.08f, 0.25f, FxLayer.Over, 30)
                    .Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.2f, 0.12f);
                // 命中星 2-3 颗（旋转发散；px=0.1×帧宽17→1.7×size，目标 1.0→0.4，v0.26.18 ×2）
                int stars = 2 + Mathf.Min(1, tier / 6);
                for (int i = 0; i < stars; i++)
                {
                    float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    float spd = UnityEngine.Random.Range(4f, 9f);
                    CombatFxCore.Spawn(CombatFxArt.HitStars[UnityEngine.Random.Range(0, CombatFxArt.HitStars.Length)],
                        pos, 0.1f, 0.4f, FxLayer.Top, 40)
                        .Color(c).Sized(0.058f, 0.024f)
                        .Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * spd, 0f, 2f, 0f);
                }
                // 火花迸发（数量随境界；px=0.1×帧宽9→0.9×size，目标 0.7→0.3，v0.26.18 ×2）
                int sparks = 3 + Mathf.Min(6, tier / 2);
                for (int i = 0; i < sparks; i++)
                {
                    float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    float spd = UnityEngine.Random.Range(2f, 7f + tier);
                    float life = UnityEngine.Random.Range(0.2f, 0.5f);
                    CombatFxCore.Spawn(CombatFxArt.Sparks[UnityEngine.Random.Range(0, CombatFxArt.Sparks.Length)],
                        pos, 0.1f, life, FxLayer.Top, 45)
                        .Color(c, new Color(c.r, c.g, c.b, 0f))
                        .Sized(0.02f, 0.01f)
                        .Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * spd, UnityEngine.Random.Range(1f, 3f), 1.5f, 0f);
                }
                CombatFxSound.Play(tier >= 6 ? CombatFxSound.Powerup : CombatFxSound.Whoosh, pos);
                if (tier >= 8)
                {
                    CombatFxHitStop.Request(pos, Mathf.Min(0.16f, 0.06f + 0.01f * tier));
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] SpellBurst: " + e.Message);
            }
        }

        // ----------------------------------------------------- 伤害命中 --

        /// <summary>
        /// 伤害命中演出：低阈值（>20）+ 频率冷却防刷屏（同一单位 0.12s 内至多一次），规模随伤害上升。
        /// 在 Actor.getHit 前缀内调用（此时伤害尚未结算）。
        /// </summary>
        internal static readonly Dictionary<Actor, float> _hitCooldown = new Dictionary<Actor, float>();
        private static float _lastHitCooldownPrune = 0f;   // v0.45.30：定期清理死单位条目，防内存泄漏

        public static void HitImpact(Actor victim, float damage)
        {
            if (!Code.Core.PerfGovernor.FxAllowed) return;   // v0.47.26：UltraLow 档跳过整段演出计算
            try
            {
                // v0.47.0：高倍速下命中演出整体跳过（命中次数按倍速放大，而演出是纯观感）
                if (Code.Core.AnnualTickManager.IsHighSpeed) return;
                EnsureArt();
                if (victim == null || !victim.isAlive()) return;
                Vector2 pos = AnchorOf(victim, victim.current_position);
                if (!CanFull(pos)) return;
                if (damage < 20f) return;  // 低阈值：普通伤害也有受击火花
                // 频率冷却：防普攻每帧刷屏
                if (_hitCooldown.TryGetValue(victim, out float last))
                {
                    if (Time.unscaledTime - last < 0.12f) return;
                }
                _hitCooldown[victim] = Time.unscaledTime;
                float scale = Mathf.Min(1f, damage / 3000f);
                // v0.18.91：受击演出对准单位身体中心（大众认知：伤害作用在身体上）
                // v0.21.18：跟随浮空高度——人被击飞抛上天，命中火花/星星打在天上（空中连击的"在天上打"）
                pos.y += FxAnchors.BodyCenterOffset + Code.Combat.Moves.CombatImpactPose.AirOffsetY(victim);
                // v0.40.3：命中火花/爆炸用**攻击者**的原素色；攻方无原素时退回受击者，再退回中性白
                Actor hitBy = victim.attack_target as Actor;
                Color neutral = new Color(0.85f, 0.90f, 1f);
                Color c = hitBy != null
                    ? ElementTraceFx.ColorFor(hitBy, ElementTraceFx.ColorFor(victim, neutral))
                    : ElementTraceFx.ColorFor(victim, neutral);
                // v0.28.36：命中改走编排表（轻击/重击两套时序，全部淡入淡出）
                FxComposition.HitImpact(pos, c, Code.Data.CultivationData.GetRealmTier(victim), damage);   // v0.37.2：受击改成"意象组合"
                // v0.28.92：近战交手节奏——攻方收招后撤、受击方被顶开，然后再次贴近
                try
                {
                    Actor atk = hitBy;
                    if (atk != null && atk != victim)
                    {
                        // v0.30.0：关闭交手推挤（会造成"打一下就弹一下"的怪异位移）
                        // v0.28.96：接上一直没被调用的 ElementTraceFx.OnHit（原素溅射/拖影）
                        try { ElementTraceFx.OnHit(atk, pos, Code.Data.CultivationData.GetRealmTier(atk)); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    }
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                // v0.28.72：每次命中都留下与纹理一致的地形改动（逐阶半径）
                try { CombatFx.ApplyTerrain(pos, Code.Data.CultivationData.GetRealmTier(victim), ElementTraceFx.PrimaryElement(victim), null, 0.8f); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                if (damage >= 800f)
                {
                    try { FxEase.SpawnEased(CombatFxArt.Crack, pos, 0.05f, 0.5f, FxLayer.Ground, 4, new Color(0.28f, 0.24f, 0.22f, 0.7f), 0.5f, 1.4f, 0f); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }   // v0.35.0：受击不再借领域纹章
                }
                // v0.28.25：漫画/动画分镜——冲击帧（白闪 + 单位白剪影）+ 保持帧后再炸
                // v0.45.20：冲击帧改为攻方登神/真神/超神专属，且显示在攻方头上
                try
                {
                    int vTier = Code.Data.CultivationData.GetRealmTier(victim);
                    int atkTier = hitBy != null ? Code.Data.CultivationData.GetRealmTier(hitBy) : vTier;   // v0.39.36：规模跟攻方境界
                    if (atkTier >= 11)   // v0.45.20：只有攻方登神/真神/超神才触发冲击帧
                    {
                        // v0.45.20：冲击帧显示在攻方头上，而不是被攻击方头上
                        Vector2 atkPos = hitBy != null ? hitBy.current_position : pos;
                        ImpactFrame(hitBy, atkPos, atkTier);
                        CombatFx.Shockwave(pos, c, atkTier, 1.8f);   // v0.37.2: no white flash
                    }
                    // v0.28.26：接上"画好但从没上场"的动漫图元（拳击星/爆星）
                    // v0.39.35：命中主图元改按**攻方**原素（谁是施法者就溅谁的元素），
                    //           取不到攻方再退回受击者原素
                // v0.39.42：参战即登记为领域活跃单位（不扫全图）
                Code.Realm.DSDomainSystem.RegisterActive(victim);
                Code.Realm.DSDomainSystem.RegisterActive(hitBy);
                // v0.39.38：参战的高阶单位纳入场域跟踪名单
                DomainAuraFx.Track(victim);
                DomainAuraFx.Track(hitBy);
                string vEl = ElementTraceFx.PrimaryElement(hitBy);
                Color hitC = c;
                if (!string.IsNullOrEmpty(vEl))
                {
                    hitC = ElementTraceFx.ColorFor(hitBy, c);
                    var eb = FxEase.SpawnEased(ElementFxArt.Burst(vEl), pos, 0f, 0.26f, FxLayer.Top, 96, hitC,
                        damage >= 1200f ? 0.9f : 0.6f, damage >= 1200f ? 1.8f : 1.2f);
                    if (eb != null) eb.Spin = UnityEngine.Random.Range(-40f, 40f);
                }
                else
                {
                    vEl = ElementTraceFx.PrimaryElement(victim);
                    hitC = c;
                    if (string.IsNullOrEmpty(vEl)) CombatFxManga.HitStar(pos, c, vTier, damage);
                    else
                    {
                        var eb2 = FxEase.SpawnEased(ElementFxArt.Burst(vEl), pos, 0f, 0.26f, FxLayer.Top, 96, hitC,
                            damage >= 1200f ? 0.9f : 0.6f, damage >= 1200f ? 1.8f : 1.2f);
                        if (eb2 != null) eb2.Spin = UnityEngine.Random.Range(-40f, 40f);
                    }
                }
                // v0.39.28：原素碎屑层——按攻方原素补元素专属粒子（火=余烬/冰=冰晶/雷=电弧/血=血滴/暗=暗弧）
                CombatElementFx.HitAddon(pos, hitC, vEl, atkTier);
                // v0.44.0：机制基因命中特效——让玩家视觉上看到基因联动效果
                MechanicGeneHitFx.OnHit(hitBy, pos, hitC, atkTier);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                if (damage >= 800f)
                {
                    for (int i = 0; i < 3 + (int)(scale * 3f); i++)
                    {
                        float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                        float spd = UnityEngine.Random.Range(2f, 5f);
                        CombatFxCore.Spawn(CombatFxArt.Debris[UnityEngine.Random.Range(0, CombatFxArt.Debris.Length)],
                            pos, 0.09f, UnityEngine.Random.Range(0.25f, 0.5f), FxLayer.Top, 46)
                            .Color(new Color(0.75f, 0.7f, 0.55f)).Sized(0.1f, 0.056f)
                            .Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * spd, UnityEngine.Random.Range(2f, 5f), 1f, 6f);
                    }
                    CombatFxHitStop.Request(pos, Mathf.Min(0.22f, 0.05f + damage / 40000f));
                }
                CombatFxSound.Play(damage >= 2000f ? CombatFxSound.HitStone : CombatFxSound.HitGeneric, pos);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] HitImpact: " + e.Message);
            }
        }

        // ----------------------------------------------------- 地形破坏 --

        /// <summary>地形破坏冲击波：地面细环 + 粗冲击环 + 碎石扬起 + 重音效；大范围追加击停。</summary>
        public static void Shockwave(Vector2 pos, float radius)
        {
            // v0.28.26：碎裂图元 + 网点底纹（重击/地形破坏的分镜感）
            try { CombatFxManga.Shatter(pos, new Color(0.95f, 0.9f, 0.8f), radius); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }   // v0.33.2：网点底纹移除
            try
            {
                EnsureArt();
                if (!CanFull(pos)) return;
                float cap = Mathf.Min(radius, 60f); // 演出尺寸封顶（v0.18.88 40→60，破坏规模同步放大，特效跟上破坏力）
            // v0.21.30 尺寸重标：Sized=世界宽起止，px×100 换算后命中爆炸环 1.2~3 世界单位（掀地不遮屏）
            float capW = Mathf.Min(4f, 1.4f + cap * 0.2f);
                // 地面细环（扩张淡出）
                int ringIdx = cap >= 25f ? 2 : (cap >= 12f ? 1 : 0);
                CombatFxCore.Spawn(CombatFxArt.Rings[ringIdx], pos, 0.1f, 0.55f, FxLayer.Ground, 10)
                    .Color(new Color(0.85f, 0.75f, 0.5f, 0f), new Color(0.6f, 0.5f, 0.3f, 0f))
                    .Sized(capW * 0.1f, capW * 0.16f);
                // 粗冲击环（高亮、快速扩张）
                int shkIdx = cap >= 25f ? 2 : (cap >= 12f ? 1 : 0);
                CombatFxCore.Spawn(CombatFxArt.Shocks[shkIdx], pos, 0.1f, 0.4f, FxLayer.Top, 30)
                    .Color(new Color(1f, 0.95f, 0.6f), new Color(1f, 0.75f, 0.3f, 0f))
                    .Sized(capW * 0.1f, capW * 0.15f);
                // 碎石扬起（带重力回落）
                for (int i = 0; i < 6 + (int)(cap * 0.4f); i++)
                {
                    float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    float spd = UnityEngine.Random.Range(1.5f, 4f);
                    CombatFxCore.Spawn(CombatFxArt.Debris[UnityEngine.Random.Range(0, CombatFxArt.Debris.Length)],
                        pos, 0.09f, UnityEngine.Random.Range(0.3f, 0.7f), FxLayer.Top, 40)
                        .Color(new Color(0.7f, 0.6f, 0.45f)).Sized(0.06f, 0.03f)
                        .Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * spd, UnityEngine.Random.Range(3f, 7f), 0.8f, 8f);
                }
                // 尘土软斑
                CombatFxCore.Spawn(CombatFxArt.Dust[3], pos, 0.1f, 0.7f, FxLayer.Behind, 5)
                    .Color(new Color(0.8f, 0.75f, 0.65f, 0f), new Color(0.6f, 0.55f, 0.45f, 0f))
                    .Sized(capW * 0.1f, capW * 0.2f);
                CombatFxSound.Play(radius >= 20f ? CombatFxSound.ExplosionSmall : CombatFxSound.DropImpact, pos);
                if (radius >= 20f) CombatFxHitStop.Request(pos, 0.12f);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] Shockwave: " + e.Message);
            }
        }

        // ----------------------------------------------------- 超能冲刺 --

        /// <summary>
        /// 超能战斗动作演出（v0.18.66，突进/残影/受击反应编排，纯特效模拟不碰 AI）：
        /// 攻击者→目标 冲刺拖影光点链 + 攻击者原位置残影淡出 + 目标命中环。
        /// 出镜率由调用方（AbilityFx 50% 门禁）控制，这里只做门禁 + 预算。
        /// </summary>
        public static void DashStrike(Actor attacker, Vector2 targetPos)
        {
            try { CombatFxManga.Swoosh(AnchorOf(attacker, attacker.current_position), targetPos, ElementTraceFx.ColorFor(attacker, TierColor(Code.Data.CultivationData.GetRealmTier(attacker)))); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            try
            {
                EnsureArt();
                if (attacker == null) return;
                Vector2 from = AnchorOf(attacker, attacker.current_position);
                if (!CanFull(targetPos) || !CanFull(from)) return;
                // v0.18.91：演出高度对准身体中心（脚底+0.17），拖影/残影/命中环不再贴地或悬头顶
                from.y += FxAnchors.BodyCenterOffset;
                targetPos.y += FxAnchors.BodyCenterOffset;
                // v0.28.37：突进取攻击者原素色
                Color c = ElementTraceFx.ColorFor(attacker, new Color(1f, 0.95f, 0.75f));
                // v0.28.36：突进改走编排表（刀光 + 速度线 + 尾迹 + 命中环）
                CombatFx.Play(FxForm.Lunge, targetPos, c, Code.Data.CultivationData.GetRealmTier(attacker), ElementTraceFx.ElementId(attacker));
                try { CombatFx.ApplyTerrain(targetPos, Code.Data.CultivationData.GetRealmTier(attacker), ElementTraceFx.PrimaryElement(attacker), attacker, 1f); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                try { CombatFxManga.Swoosh(from, targetPos, c); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                CombatFxSound.Play(CombatFxSound.Whoosh, targetPos);
                // v0.28.39：突进沿途直线破坏（顺着冲刺方向撕开一条）
                try
                {
                    int dt = Code.Data.CultivationData.GetRealmTier(attacker);
                    if (dt >= 7) Code.Combat.DSTerrainDestruction.DestroyTerrain(targetPos, Mathf.Max(1.6f, (targetPos - from).magnitude * 0.6f), 0.25f,
                        Code.Combat.TerrainDestructionType.Generic, attacker, Code.Combat.DestructionShape.Line,
                        Mathf.Atan2((targetPos - from).y, (targetPos - from).x) * Mathf.Rad2Deg);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                // 真突进：攻击者本体朝目标前冲（视觉偏移，AI 无感）
                ActorDash(attacker, targetPos - from, Mathf.Min(0.55f, (targetPos - from).magnitude * 0.35f));
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] DashStrike: " + e.Message);
            }
        }

        // ----------------------------------------- 残影/速度线（v0.27.26 借鉴战斗之神）--

        /// <summary>取单位当前渲染精灵（自定义渲染/预制体单位返回 null 静默跳过）。</summary>
        private static Sprite UnitSprite(Actor a)
        {
            try
            {
                if (a == null || a.asset == null) return null;
                if (a.asset.ignore_generic_render || a.asset.has_avatar_prefab) return null;
                Sprite s = a.hasColoredSprite() ? a.getLastColoredSprite() : null;
                if (s == null) s = a.calculateMainSprite();
                return s;
            }
            catch { return null; }
        }

        /// <summary>v0.28.25：动画"冲击帧"——全屏感白闪 + 命中者白色剪影，1~2 帧后消失（漫画分镜的定格）
        /// v0.45.21：加神性图元——金色光环、符文法阵、金色光芒
        /// v0.45.22：三阶各不相同——登神/真神/超神各有专属特效</summary>
        public static void ImpactFrame(Actor a, Vector2 pos, int tier)
        {
            try
            {
                if (!CanFull(pos)) return;
                EnsureArt();
                int t = Mathf.Clamp(tier, 1, 13);
                // 1) 白闪（盖住命中点，短促）
                var flash = CombatFxCore.Spawn(CombatFxArt.White, pos, 0.5f, 0.06f, FxLayer.Top, 99);
                if (flash != null)
                    flash.Color(new Color(1f, 1f, 1f, 0.55f), new Color(1f, 1f, 1f, 0f))
                        .Sized(5f + t * 0.35f, 9f + t * 0.5f);
                // 2) 单位白剪影（反色冲击帧的灵魂）
                Sprite s = UnitSprite(a);
                float scale = 1f;
                if (s != null && a != null && a.asset != null)
                {
                    float ppu = s.pixelsPerUnit > 1f ? s.pixelsPerUnit : 100f;
                    scale = Mathf.Max(0.3f, (float)a.asset.actor_size / 13f);
                    var sil = CombatFxCore.Spawn(s, pos + new Vector2(0f, FxAnchors.BodyCenterOffset), 1f / ppu, 0.08f, FxLayer.Top, 98);
                    if (sil != null)
                    {
                        sil.Color(Color.white, new Color(1f, 1f, 1f, 0f));
                        sil.Sized(scale * 1.15f, scale * 0.95f);
                    }
                }
                // v0.45.22：三阶各不相同——登神/真神/超神各有专属特效
                if (tier >= 11 && CombatFxArt.Rings != null && CombatFxArt.Rings.Length > 0)
                {
                    // 登神（11阶）：金色光环（基础版）
                    var halo = CombatFxCore.Spawn(CombatFxArt.Rings[0], pos + new Vector2(0f, FxAnchors.BodyCenterOffset), 0.12f, 0.12f, FxLayer.Top, 97);
                    if (halo != null)
                    {
                        // 登神：淡金色；真神：亮金色；超神：耀眼金色
                        float brightness = tier >= 13 ? 1.0f : (tier >= 12 ? 0.85f : 0.7f);
                        halo.Color(new Color(1f, 0.95f * brightness, 0.6f * brightness, 0.8f), new Color(1f, 0.85f * brightness, 0.3f * brightness, 0f));
                        halo.Sized(scale * 2.0f, scale * 2.0f);
                    }
                }
                // 真神（12阶）及以上：符文法阵
                if (tier >= 12 && CombatFxArt.Rings != null && CombatFxArt.Rings.Length > 1)
                {
                    var rune = CombatFxCore.Spawn(CombatFxArt.Rings[1], pos, 0.1f, 0.15f, FxLayer.Ground, 5);
                    if (rune != null)
                    {
                        // 真神：金色；超神：亮金色+更大
                        float brightness = tier >= 13 ? 1.0f : 0.8f;
                        float sizeMult = tier >= 13 ? 1.3f : 1.0f;
                        rune.Color(new Color(1f, 0.9f * brightness, 0.5f * brightness, 0.6f), new Color(1f, 0.8f * brightness, 0.2f * brightness, 0f));
                        rune.Sized(scale * 1.5f * sizeMult, scale * 1.5f * sizeMult);
                    }
                }
                // 超神（13阶）：金色光芒（最强版）
                if (tier >= 13)
                {
                    var glow = CombatFxCore.Spawn(CombatFxArt.White, pos + new Vector2(0f, FxAnchors.BodyCenterOffset), 0.3f, 0.1f, FxLayer.Top, 96);
                    if (glow != null)
                    {
                        glow.Color(new Color(1f, 0.95f, 0.7f, 0.6f), new Color(1f, 0.9f, 0.4f, 0f));
                        glow.Sized(scale * 2.5f, scale * 2.5f);
                    }
                }
            }
            catch (Exception) { }
        }

        /// <summary>v0.28.25：动画"smear 拖影"——位移路线上叠 2~3 个沿运动方向倾斜的本体残影</summary>
        public static void Smear(Actor a, Vector2 from, Vector2 to, Color tint)
        {
            try
            {
                if (a == null || a.asset == null) return;
                Vector2 d = to - from;
                if (d.sqrMagnitude < 0.04f) return;
                float ang = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg - 90f;
                Sprite s = UnitSprite(a);
                if (s == null) return;
                float ppu = s.pixelsPerUnit > 1f ? s.pixelsPerUnit : 100f;
                float scale = Mathf.Max(0.3f, (float)a.asset.actor_size / 13f);
                for (int i = 0; i < 3; i++)
                {
                    float k = 1f - i * 0.3f;
                    Vector2 p = Vector2.Lerp(from, to, k);
                    if (!CanFull(p)) continue;
                    var p2 = CombatFxCore.Spawn(s, p + new Vector2(0f, FxAnchors.BodyCenterOffset), 1f / ppu, 0.14f + 0.05f * i, FxLayer.Behind, 2);
                    if (p2 == null) continue;
                    p2.Rot = ang;
                    p2.Color(new Color(tint.r, tint.g, tint.b, 0.45f * k), new Color(tint.r, tint.g, tint.b, 0f));
                    p2.Sized(scale * (1f + 0.1f * i), scale * (0.85f));
                }
            }
            catch (Exception) { }
        }

        /// <summary>单位剪影残影（借鉴战斗之神 Ghost/Afterimage）：单位当前精灵做半透明淡出幻影。
        /// 与 DashStrike 的光点拖影不同——这是"单位本体形状"的残影，突进/闪现最出效果。</summary>
        public static void Afterimage(Actor a, Vector2 pos, float alpha, float life, Color tint)
        {
            try
            {
                if (a == null || a.asset == null) return;
                if (!CanFull(pos)) return;
                EnsureArt();
                Sprite s = UnitSprite(a);
                if (s == null) return;
                float ppu = s.pixelsPerUnit > 1f ? s.pixelsPerUnit : 100f;
                float px = 1f / ppu;
                float scale = Mathf.Max(0.3f, (float)a.asset.actor_size / 13f);   // 与 AbilityFx 同口径
                pos.y += FxAnchors.BodyCenterOffset;                                                     // 身体中心对齐
                var p = CombatFxCore.Spawn(s, pos, px, life, FxLayer.Behind, 3);
                if (p == null) return;
                p.Color(new Color(tint.r, tint.g, tint.b, alpha), new Color(tint.r, tint.g, tint.b, 0f));
                p.Sized(scale, scale);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] Afterimage: " + e.Message);
            }
        }

        /// <summary>位移残影链：沿路径撒 count 个残影（近实远虚），突进/闪现类招式的"掠过感"。</summary>
        public static void AfterimageTrail(Actor a, Vector2 from, Vector2 to, int count, float alpha, Color tint)
        {
            try
            {
                if (a == null || count <= 0) return;
                float dist = Vector2.Distance(from, to);
                if (dist < 0.35f) return;
                int n = Mathf.Min(count, 5);
                for (int i = 0; i < n; i++)
                {
                    float t = 1f - (float)i / n;
                    Vector2 p = Vector2.Lerp(from, to, t);
                    Afterimage(a, p, alpha * (0.22f + 0.78f * t), 0.3f + 0.18f * t, tint);
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] AfterimageTrail: " + e.Message);
            }
        }

        /// <summary>速度线（借鉴战斗之神 CineKit.SpeedLines）：沿打击方向拉出细长光线并反向掠动，冲击速度感。
        /// White 1×1 拉伸 + YRatio 压扁成细条，Rot 定向，Moving 反向制造"高速掠过"。</summary>
        public static void SpeedLines(Vector2 center, Vector2 dir, int n, float life, Color c)
        {
            try
            {
                if (n <= 0) return;
                if (!CanFull(center)) return;
                EnsureArt();
                Vector2 d = dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector2.right;
                Vector2 side = new Vector2(-d.y, d.x);
                float ang = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg - 90f;
                int count = Mathf.Min(n, 10);
                for (int i = 0; i < count; i++)
                {
                    float off = ((i / (float)count) - 0.5f) * 0.5f;   // 垂直方向散布（世界单位）
                    Vector2 p0 = center + side * off - d * UnityEngine.Random.Range(0f, 0.45f);
                    var ln = CombatFxCore.Spawn(CombatFxArt.White, p0, 1f, life * UnityEngine.Random.Range(0.7f, 1.1f), FxLayer.Over, 4);
                    if (ln == null) continue;
                    ln.Color(c, new Color(c.r, c.g, c.b, 0f));
                    ln.Sized(0.55f + UnityEngine.Random.Range(0f, 0.3f), 0.1f);   // X 长度 0.55~0.85 世界单位
                    ln.YRatio = 0.16f;                                             // Y 压扁成细条
                    ln.Rot = ang;
                    ln.Moving(-d * (6f + UnityEngine.Random.Range(0f, 3f)), 0f, 2.5f, 0f);  // 朝反向掠过
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] SpeedLines: " + e.Message);
            }
        }

        // ----------------------------------------------------- 御剑剑气斩（v0.18.70）--

        /// <summary>
        /// 御剑剑气斩：攻击者→目标中点横扫月牙剑弧（旋转扫过，修仙剑光），
        /// 再向目标飞射 2 道剑气。适配 MultiShot/Execute 等斩系标签，
        /// 纯特效模拟不碰 AI，与 DashStrike 同级门禁。
        /// </summary>
        public static void SlashArc(Actor attacker, Vector2 targetPos)
        {
            // v0.28.26：真·新月刀光图元（MangaSlash），角度对齐攻击方向
            try
            {
                Vector2 _sd = targetPos - AnchorOf(attacker, attacker.current_position);
                if (_sd.sqrMagnitude > 0.0001f)
                    CombatFxManga.Slash(targetPos, Mathf.Atan2(_sd.y, _sd.x) * Mathf.Rad2Deg, ElementTraceFx.ColorFor(attacker, TierColor(Code.Data.CultivationData.GetRealmTier(attacker))), Code.Data.CultivationData.GetRealmTier(attacker));
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            try
            {
                EnsureArt();
                if (attacker == null) return;
                Vector2 from = AnchorOf(attacker, attacker.current_position);
                if (!CanFull(targetPos) || !CanFull(from)) return;
                Vector2 dir = targetPos - from;
                float dist = dir.magnitude;
                if (dist < 0.5f) dist = 1f;
                dir /= dist;
                Vector2 mid = (from + targetPos) * 0.5f;
                // v0.18.91：剑弧/剑气对准身体中心高度（脚底+0.17），不再悬在头顶
                mid.y += FxAnchors.BodyCenterOffset;
                // v0.28.37：剑气取攻击者原素色（冰=青、火=橙、雷=紫）
                Color c = ElementTraceFx.ColorFor(attacker, new Color(0.82f, 0.93f, 1f));
                float baseAng = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                // v0.27.60 漫画斩击：主弧用 MangaSlash（粗月牙+尾部速度线），2 段叠扫（大→小）
                for (int i = 0; i < 2; i++)
                {
                    float t = i / 2f;
                    var arc = CombatFxCore.Spawn(CombatFxArt.MangaSlash, mid, 0.08f, 0.3f - t * 0.1f, FxLayer.Over, 32);
                    if (arc == null) continue;
                    arc.Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.13f, 0.05f);
                    arc.Rot = baseAng - 90f + (t - 0.5f) * 70f;     // 弧面朝向目标，从一侧扫向另一侧
                    arc.Spin = (1f - t) * 55f;
                }
                // 旧版 Slash 补第 3 段细弧（保留厚度感）
                var arc3 = CombatFxCore.Spawn(CombatFxArt.Slash, mid, 0.08f, 0.2f, FxLayer.Over, 32);
                if (arc3 != null)
                {
                    arc3.Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.13f, 0.05f);
                    arc3.Rot = baseAng - 90f + 35f;
                    arc3.Spin = 25f;
                }
                // v0.27.60 漫画速度线（斩击轨迹尾流，贴斩击方向）
                var sl = CombatFxCore.Spawn(CombatFxArt.MangaSpeedLines[1], mid, 0.07f, 0.25f, FxLayer.Behind, 4);
                if (sl != null)
                {
                    sl.Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.10f, 0.16f);
                    sl.Rot = baseAng + 90f;
                    sl.Spin = 20f;
                }
                // 剑气飞射：2 道 Blade 朝目标（从身体中上部飞出）
                Vector2 origin = from + new Vector2(0f, FxAnchors.BodyCenterOffset);
                for (int i = 0; i < 2; i++)
                {
                    Vector2 off = new Vector2(dir.y, -dir.x) * (i == 0 ? -0.35f : 0.35f);
                    Vector2 bFrom = origin + off;
                    Vector2 bDir = targetPos - bFrom;
                    if (bDir.magnitude < 0.2f) bDir = dir;
                    var blade = CombatFxCore.Spawn(CombatFxArt.Blade, bFrom, 0.1f, 0.42f, FxLayer.Over, 35);
                    if (blade == null) continue;
                    blade.Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.042f, 0.016f)
                         .Moving(bDir.normalized * (Mathf.Max(0.6f, bDir.magnitude) / 0.4f), 0f, 1.2f, 0f);
                    blade.Rot = Mathf.Atan2(bDir.y, bDir.x) * Mathf.Rad2Deg - 90f;
                }
                CombatFxSound.Play(CombatFxSound.Whoosh, mid);
                // v0.28.39：地形破坏顺着刀光——扇形弧，不再是一个圆
                try
                {
                    int st = Code.Data.CultivationData.GetRealmTier(attacker);
                    if (st >= 5) Code.Combat.DSTerrainDestruction.DestroyTerrain(mid, 2.2f + st * 0.12f, 0.22f,
                        Code.Combat.TerrainDestructionType.Generic, attacker, Code.Combat.DestructionShape.Arc, baseAng);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] SlashArc: " + e.Message);
            }
        }

        // ----------------------------------------------------- 震地重击（v0.18.70）--

        /// <summary>
        /// 震地重击：命中点击停定帧 + 地面放射裂纹 + 粗冲击波环 + 碎石飞溅。
        /// 适配 Knockback/Gravity/Petrify 等重击系标签。
        /// </summary>
        public static void GroundSlam(Actor attacker, Vector2 targetPos)
        {
            try
            {
                EnsureArt();
                if (attacker == null) return;
                if (!CanFull(targetPos)) return;
                Color c = new Color(0.96f, 0.84f, 0.58f);           // 大地土黄
                // 击停（重击定帧）
                CombatFxHitStop.Request(targetPos, 0.1f);
                // 地面裂纹（贴地 Behind 层，淡出）
                CombatFxCore.Spawn(CombatFxArt.Crack, targetPos, 0.09f, 0.7f, FxLayer.Behind, 2)
                    .Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.089f, 0.056f);
                // v0.27.60 漫画碎裂纹（护甲碎裂感，贴地）
                CombatFxCore.Spawn(CombatFxArt.MangaShatter, targetPos, 0.09f, 0.6f, FxLayer.Behind, 3)
                    .Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.06f, 0.10f);
                // v0.27.60 漫画爆裂星芒（重击核心）
                CombatFxCore.Spawn(CombatFxArt.MangaBurstStar, targetPos, 0.09f, 0.4f, FxLayer.Over, 29)
                    .Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.14f, 0.14f);
                // 粗冲击波环（扩张淡出）
                CombatFxCore.Spawn(CombatFxArt.Shocks[2], targetPos, 0.09f, 0.55f, FxLayer.Over, 30)
                    .Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.12f, 0.26f);
                // 碎石飞溅（4 块，抛物线）
                for (int i = 0; i < 4; i++)
                {
                    float a = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    float spd = UnityEngine.Random.Range(3f, 6f);
                    CombatFxCore.Spawn(CombatFxArt.Debris[UnityEngine.Random.Range(0, CombatFxArt.Debris.Length)],
                        targetPos, 0.1f, 0.55f, FxLayer.Top, 40)
                        .Color(c, new Color(c.r, c.g, c.b, 0f))
                        .Sized(0.05f, 0.02f)
                        .Moving(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * spd, UnityEngine.Random.Range(2f, 4f), 2f, -4f);
                }
                CombatFxSound.Play(CombatFxSound.DropImpact, targetPos);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] GroundSlam: " + e.Message);
            }
        }

        // ----------------------------------------------------- 雷法电链（v0.18.70）--

        /// <summary>
        /// 雷法电链：命中处放射 2~3 道锯齿电弧（短闪电，表现溅射连锁）。
        /// 适配 Chain 标签（引擎已实现 30% 溅射伤害，这里是溅射的视觉呈现）。
        /// 纯视觉方案，不遍历单位（避免依赖不确定的原版遍历 API）。
        /// </summary>
        public static void ChainArc(Actor victim)
        {
            try
            {
                EnsureArt();
                if (victim == null || !victim.isAlive()) return;
                Vector2 pos = AnchorOf(victim, victim.current_position);
                if (!CanFull(pos)) return;
                // v0.18.91：电弧从身体中心放射（脚底+0.17），原贴脚底弧光被地面截断
                pos.y += FxAnchors.BodyCenterOffset;
                Color c = new Color(0.55f, 0.82f, 1f);              // 雷蓝
                int arcs = 2 + UnityEngine.Random.Range(0, 2);
                for (int i = 0; i < arcs; i++)
                {
                    float a = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    float len = UnityEngine.Random.Range(1.5f, 2.6f);
                    Vector2 dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                    // 每道电弧拆 2 段（中段抖动，贴合 Zap 折线观感）
                    Vector2 mid = pos + dir * len * 0.5f + new Vector2(
                        UnityEngine.Random.Range(-0.4f, 0.4f), UnityEngine.Random.Range(-0.4f, 0.4f));
                    SpawnZap(pos, mid, c);
                    SpawnZap(mid, pos + dir * len, c);
                }
                // v0.27.60 卡通闪电主雷（粗锯齿+分支，垂直劈落点缀）
                var bolt = CombatFxCore.Spawn(CombatFxArt.ToonBolt, pos, 0.09f, 0.25f, FxLayer.Over, 37);
                if (bolt != null)
                {
                    bolt.Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.10f, 0.22f);
                    bolt.Rot = UnityEngine.Random.Range(0f, 360f);
                }
                CombatFxSound.Play(CombatFxSound.HitMetal, pos);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] ChainArc: " + e.Message);
            }
        }

        /// <summary>单道锯齿电弧：Zap 图元旋转朝向连线（宽=线长，高≈0.35 世界单位）。</summary>
        private static void SpawnZap(Vector2 from, Vector2 to, Color c)
        {
            Vector2 d = to - from;
            float dist = Mathf.Max(0.3f, d.magnitude);
            Vector2 dir = d / dist;
            var zap = CombatFxCore.Spawn(CombatFxArt.Zap, (from + to) * 0.5f, 0.09f, 0.22f, FxLayer.Over, 36);
            if (zap == null) return;
            zap.Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(dist / 9f, dist * 0.05f);
            zap.Rot = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
        }

        // ----------------------------------------------------- 领域展开（v0.18.70）--

        /// <summary>
        /// 领域展开：符文法阵环（旋转扩散 2 波）+ 圆周 4 根光柱（Blade 竖条，半透明）
        /// + 中心光斑。范围技能释放时调用，尺寸=影响范围（半透明不挡视野）。
        /// </summary>
        public static void DomainCircle(Vector2 pos, float radius, Color c, int pTier = 0)
        {
            try
            {
                EnsureArt();
                if (!CanFull(pos)) return;
                if (radius < 0.5f) radius = 0.5f;
            // v0.28.2：法阵强度（0=关 1=弱 2=标准）；弱档整体缩小 + 更淡，且视觉半径封顶 14 格防糊屏
            float circleStrength = Code.Core.GeneCultivationConfig.MagicCircleStrength;
            if (circleStrength <= 0.01f) return;
            if (radius > 14f) radius = 14f;
            float alpha = circleStrength >= 1.5f ? 1f : 0.55f;
                // 中心光斑（快速扩散淡出；v0.26.18 ×2）
                CombatFxCore.Spawn(CombatFxArt.Burst, pos, 0.08f, 0.5f, FxLayer.Behind, 3)
                    .Color(new Color(c.r, c.g, c.b, 0.4f), new Color(c.r, c.g, c.b, 0f))
                    .Sized(0.38f, radius * 0.112f);
                // v0.27.60 漫画集中线背景（领域威压放射线，淡）
                CombatFxCore.Spawn(CombatFxArt.MangaFocusLines, pos, 0.08f, 0.5f, FxLayer.Behind, 4)
                    .Color(new Color(c.r, c.g, c.b, 0.25f), new Color(c.r, c.g, c.b, 0f))
                    .Sized(radius * 0.5f, radius * 0.6f);
                // v0.28.29：三层叠加法阵（外圈缓转 + 内层反旋 + 轴向拉伸），优先用外部贴图 ui/fx_circle.png
                Sprite circleSprite = CombatFxArt.CustomCircle != null ? CombatFxArt.CustomCircle : CombatFxArt.DivineCircle;
                float baseScale = radius * (circleStrength >= 1.5f ? 0.95f : 0.78f);
                // v0.28.48：法阵层数/形态按阶位（低阶只有细环，高阶才叠到三层 + 地面纹路）
                int layers = pTier <= 5 ? 2 : 3;
                if (pTier > 0)
                {
                    try { ElementSigilFx.Show(pos, null, c, pTier, 1.1f); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                }
                for (int layer = 0; layer < layers; layer++)
                {
                    var ring = CombatFxCore.Spawn(circleSprite, pos, 1f / 256f, 0.95f, layer == 0 ? FxLayer.Over : FxLayer.Ground, 26 - layer);
                    if (ring == null) continue;
                    float la = (layer == 0 ? 0.85f : 0.32f) * alpha;
                    ring.Color(new Color(c.r, c.g, c.b, la), new Color(c.r, c.g, c.b, 0f));
                    ring.Sized(baseScale * (1f + layer * 0.12f), baseScale * (1f + layer * 0.12f) * (1f - layer * 0.18f));
                    ring.Rot = layer * 12f;
                    ring.Spin = (layer == 1 ? -18f : 22f);
                }
                // 环外金色电弧（参考图效果）
                for (int i = 0; i < 5; i++)
                {
                    float aa = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    Vector2 bp2 = pos + new Vector2(Mathf.Cos(aa), Mathf.Sin(aa)) * baseScale * 0.42f;
                    var bolt = CombatFxCore.Spawn(CombatFxArt.ToonBolt, bp2, 0.09f, 0.26f, FxLayer.Top, 80);
                    if (bolt == null) continue;
                    bolt.Rot = aa * Mathf.Rad2Deg;
                    bolt.Color(new Color(1f, 0.95f, 0.7f, 0.9f), new Color(c.r, c.g, c.b, 0f));
                    bolt.Sized(baseScale * 0.30f, baseScale * 0.42f);
                }
                // v0.28.2 环上粒子：把"实心大圆"改成"细环 + 沿环流动的粒子"，减少挡视野
            int ringMotes = circleStrength >= 1.5f ? 12 : 8;
            for (int i = 0; i < ringMotes; i++)
            {
                float a = (Mathf.PI * 2f / ringMotes) * i;
                Vector2 start = pos + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius * 0.45f;
                Vector2 tangent = new Vector2(-Mathf.Sin(a), Mathf.Cos(a));
                var mote = CombatFxCore.Spawn(CombatFxArt.Sparks[UnityEngine.Random.Range(0, CombatFxArt.Sparks.Length)],
                    start, 0.1f, 0.5f + UnityEngine.Random.Range(0f, 0.2f), FxLayer.Over, 28);
                if (mote == null) continue;
                mote.Color(new Color(c.r, c.g, c.b, 0.85f), new Color(c.r, c.g, c.b, 0f))
                    .Sized(0.05f * alpha, 0.02f)
                    .Moving(tangent * (2.2f + radius * 0.12f), 0f, 2.5f, 0f);
            }
            // 圆周 4 根光柱（Blade 竖条，半透明；v0.26.18 外移+加粗 ×2）
                for (int i = 0; i < 4; i++)
                {
                    float a = 45f + i * 90f;
                    Vector2 bp = pos + new Vector2(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad)) * radius * 1.24f;
                    var beam = CombatFxCore.Spawn(CombatFxArt.Blade, bp, 0.08f, 0.7f, FxLayer.Behind, 4);
                    if (beam == null) continue;
                    beam.Color(new Color(c.r, c.g, c.b, 0.32f), new Color(c.r, c.g, c.b, 0f))
                             .Sized(radius * 0.12f, radius * 0.04f);
                    beam.Rot = a;                                    // Blade 横向 → 旋转成竖/斜光柱
                }
                CombatFxSound.Play(CombatFxSound.Powerup, pos);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] DomainCircle: " + e.Message);
            }
        }

        // ----------------------------------------------------- 登神升华 --

        /// <summary>
        /// 登神升华演出：慢动作 + 瞬间冻结 + 暗幕 + 金色冲击环（Cine 层，冻结中继续发光）。
        /// 世界「屏息」一瞬，然后恢复。
        /// </summary>
        // ============================================================
        // 境界突破演出（v0.28.34，按《晋升演出复刻方案》四档实现）
        // 红线：不弹横幅、不用贴图直接"啪"出现（全部走 FxEase 的淡入淡出）
        // ============================================================
        /// <summary>v0.30.5：突破演出按阶位给出**有含义**的表现（不再是一套放大缩小）：
        /// 1-2 初醒：小火花 + 一次轻微闪光
        /// 3-4 成式：双环 + 上升粒子
        /// 5-6 驭场：地面纹章 + 冲击环
        /// 7-8 固形：碎裂 + 网点（形体定型）
        /// 9-10 破界：三环 + 集中线 + 中等爆炸
        /// 11 登神：光柱 + 双环 + 大爆炸
        /// 12 真神：+ 碎片风暴 + 雷击
        /// 13 超神：全套 + 压暗 + 震屏 + 天灾</summary>
        public static void BreakthroughCeremony(Actor actor, int newTier)
        {
            try
            {
                if (actor == null || newTier < 1) return;
                // v0.47.13：高倍速下跳过突破仪式（纯观感；突破链本身已由队列限流）
                if (Code.Core.AnnualTickManager.IsHighSpeed) return;
                int t = Mathf.Clamp(newTier, 1, 13);
                Vector2 pos = AnchorOf(actor, actor.current_position) + new Vector2(0f, FxAnchors.BodyCenterOffset);
                Color c = TierColor(t);
                EnsureArt();

                // v0.35.5: 突破只看"六边形印记"——去掉满屏白条(Focus)、火花喷溅、碎片风暴
                // 层级：① 原版小爆炸（很小，只做"有反应"的底）② 六边形印记（主体）③ 一圈冲击环（贴地）
                // v0.36.1: no vanilla explosion at all for ascension/deep awakening

                // 主体：六边形印记（一次性，0.85~1.5 格，随阶位略大）
                try { CombatFx.HexSeal(pos, c, t, 1f); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                // 贴地冲击环：只留一圈，半径克制
                try
                {
                    FxEase.Ring(CombatFxArt.Shocks[1], pos, 0.08f, 0.75f, FxLayer.Ground, 8, c,
                                0.30f, 1.1f + t * 0.06f);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                // 13 阶保留"超神"仪式感（压暗 + 轻震），不再叠加天灾/碎片
                if (t >= 13)
                {
                    try { CombatFxCinema.Dim(0.35f, Color.white, 0.25f); CombatFxCinema.Undim(0.45f); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    try { World.world.startShake(0.18f, 0.05f, 0.3f); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] BreakthroughCeremony: " + e.Message);
            }
        }

        private static void MicroAwaken(Vector2 pos, Color c)
        {
            FxEase.Ring(CombatFxArt.Rings[0], pos, 0.08f, 0.5f, FxLayer.Cine, 5, c, 0.1f, 0.5f);
            for (int i = 0; i < 3; i++)
            {
                float ox = UnityEngine.Random.Range(-0.12f, 0.12f);
                var p = FxEase.SpawnEased(CombatFxArt.HitStars[0], pos + new Vector2(ox, 0.3f),
                    0.05f, 0.65f, FxLayer.Cine, 20, c, 0.02f, 0.05f, 0.5f);
                if (p == null) continue;
                p.Moving(new Vector2(ox * 0.6f, 0.8f), 0f, 0.6f, 0f);
            }
            Schedule(0.2f, () => { try { CombatFxSound.Play(CombatFxSound.Inspiration, pos); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); } });
        }

        /// <summary>档2：觉醒（4-7 阶）1.2s，法阵 + 光柱 + 冲击环 + 双螺旋</summary>
        private static void AwakenCeremony(Vector2 pos, Color c)
        {
            CombatFxCinema.SlowMo(0.6f, 0.8f);
            Schedule(0.1f, () =>
            {
                var arr = FxEase.SpawnFadeIn(CombatFxGlyphs.Get("art_glyph_wararray"), pos,
                    1f / 128f, 1.0f, FxLayer.Cine, 7, new Color(c.r, c.g, c.b, 0.85f), 0.85f, 1.05f);
                if (arr != null) { arr.Spin = 10f; arr.Rot = UnityEngine.Random.Range(0f, 90f); }
            });
            Schedule(0.2f, () =>
            {
                FxEase.SpawnFadeIn(CombatFxArt.HolyLight, pos + new Vector2(0f, 1.0f),
                    0.02f, 0.8f, FxLayer.Cine, 15, new Color(c.r, c.g, c.b, 0.7f), 0.12f, 2.0f);
            });
            Schedule(0.4f, () => FxEase.Ring(CombatFxArt.Shocks[1], pos, 0.1f, 0.7f, FxLayer.Cine, 10, c, 0.2f, 1.2f));
            Schedule(0.5f, () =>
            {
                for (int i = 0; i < 8; i++)
                {
                    float ang = (float)i / 8f * Mathf.PI * 2f;
                    var p = FxEase.SpawnEased(CombatFxArt.Sparks[UnityEngine.Random.Range(0, CombatFxArt.Sparks.Length)],
                        pos, 0.06f, 0.6f, FxLayer.Cine, 20, c, 0.08f, 0.02f, 0.3f);
                    if (p == null) continue;
                    p.Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * 5f, 2f, 0.5f, 0f);
                }
            });
            Schedule(0.6f, () =>
            {
                var h = FxEase.SpawnEased(CombatFxArt.GeneHelix, pos + new Vector2(0f, 0.4f),
                    0.01f, 0.75f, FxLayer.Cine, 18, new Color(c.r, c.g, c.b, 0.75f), 0.5f, 1.0f, 0.5f);
                if (h != null) h.Moving(new Vector2(0f, 0.35f), 0f, 1.2f, 0f);
            });
            Schedule(0.8f, () => CombatFxCinema.SlowMo(1.0f, 0.4f));
        }

        /// <summary>档3：蜕变（8-10 阶）2.0s，碎片 + 龟裂 + 冻结 + 双层法阵 + 网点</summary>
        private static void TransformCeremony(Vector2 pos, Color c, int tier)
        {
            CombatFxCinema.SlowMo(0.4f, 1.2f);
            CombatFxCinema.Dim(0.35f, new Color(0.05f, 0.05f, 0.15f), 0.4f);
            Schedule(0.2f, () => ShardStormFx.Play(pos, c, tier));
            Schedule(0.5f, () =>
            {
                FxEase.SpawnFadeIn(CombatFxArt.Crack, pos, 0.05f, 1.5f, FxLayer.Ground, 3,
                    new Color(0.25f, 0.25f, 0.28f, 0.75f), 0.6f, 1.5f);
            });
            Schedule(0.6f, () =>
            {
                CombatFxCinema.Freeze(0.2f);
                CombatFxManga.HitStar(pos, c, tier, 0f);
                CombatFxManga.Shatter(pos, c, 2.0f);
            });
            Schedule(0.8f, () =>
            {
                FxEase.Ring(CombatFxArt.Rings[2], pos, 0.08f, 1.5f, FxLayer.Cine, 5, c, 0.3f, 2.0f);
                FxEase.Ring(CombatFxArt.Rings[1], pos, 0.08f, 1.5f, FxLayer.Cine, 6, Color.white, 0.2f, 1.0f);
            });
            // v0.33.2：网点底纹移除
            Schedule(1.2f, () =>
            {
                CombatFxCinema.SlowMo(1.0f, 0.5f);
                Schedule(0.3f, () => CombatFxCinema.Undim(0.8f));
            });
        }
        public static void AscensionCeremony(Actor actor)
        {
            try
            {
                EnsureArt();
                if (actor == null) return;
                Vector2 pos = AnchorOf(actor, actor.current_position);
                if (!CanFull(pos)) return;
                // v0.18.91：登神演出从身体中心展开（脚底+0.17），神形从身体上方 0.3 浮现而非头顶 0.8
                pos.y += FxAnchors.BodyCenterOffset;
                Color gold = new Color(1f, 0.85f, 0.3f);
                // 时间：慢动作 0.25×1.2s + 冻结 0.35s（冲击帧）
                CombatFxCinema.SlowMo(0.25f, 1.2f);
                CombatFxCinema.Freeze(0.35f);
                CombatFxCinema.Dim(0.5f, new Color(0.02f, 0.02f, 0.06f), 0.5f);
                _ascendVeilTimer = 1.1f;
                // v0.25.99 登神法阵（程序化十二芒星+符文环+火焰纹，脚底金色展开）
                var arr = CombatFxCore.Spawn(CombatFxGlyphs.Get("art_glyph_wararray"), pos, 1f / 128f, 1.15f, FxLayer.Cine, 12);
                if (arr != null)
                {
                    arr.Sized(1.4f, 1.4f);
                    arr.Spin = 0.6f;
                    arr.Color(gold, new Color(1f, 0.9f, 0.55f, 0f));
                }
                // 金色冲击环 ×2（Cine 层：冻结中仍扩张发光）
                CombatFxCore.Spawn(CombatFxArt.Shocks[2], pos, 0.12f, 0.9f, FxLayer.Cine, 10)
                    .Color(gold, new Color(gold.r, gold.g, gold.b, 0f))
                    .Sized(0.2f, 0.5f);
                CombatFxCore.Spawn(CombatFxArt.Rings[2], pos, 0.12f, 1.1f, FxLayer.Cine, 5)
                    .Color(new Color(1f, 0.95f, 0.7f), new Color(1f, 0.8f, 0.3f, 0f))
                    .Sized(0.25f, 0.62f);
                // 金色星雨（px=0.1×帧宽17→1.7×size，目标 0.6→0.2）
                for (int i = 0; i < 10; i++)
                {
                    float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    float spd = UnityEngine.Random.Range(3f, 8f);
                    CombatFxCore.Spawn(CombatFxArt.HitStars[UnityEngine.Random.Range(0, CombatFxArt.HitStars.Length)],
                        pos, 0.1f, UnityEngine.Random.Range(0.5f, 0.9f), FxLayer.Cine, 20)
                        .Color(gold, new Color(gold.r, gold.g, gold.b, 0f)).Sized(0.035f, 0.012f)
                        .Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * spd, UnityEngine.Random.Range(2f, 5f), 0.5f, 0f);
                }
                CombatFxSound.Play(CombatFxSound.Inspiration, pos);
                CombatFxSound.Play(CombatFxSound.ExplosionMeteorite, pos);
                // 神形显现（v0.19.19 程序化自生成）：登神单位上方浮现金色半透明神祇虚影动画
                // （替代 v0.18.66-0.19.18 的原版 unit_anim boss 待机动画素材，零素材依赖）
                var deity = AbilityFx.PickDivineVision();
                if (deity != null)
                {
                    // v0.18.91：神形按帧宽归一化到 1.5 世界单位宽（原 3.4 宽×6.5 高遮屏），
                    // 从身体上方 0.3 浮起缓慢上升，金色半透明
                    float fw = deity[0] != null ? deity[0].rect.width : 128f;
                    if (fw <= 0f) fw = 128f;
                    float size = 1.5f / (0.012f * fw);
                    CombatFxCore.Spawn(deity, pos + new Vector2(0f, 0.3f), 0.012f, 1.6f, FxLayer.Cine, 15)
                        .Color(new Color(1f, 0.9f, 0.5f, 0.85f), new Color(1f, 0.8f, 0.35f, 0f))
                        .Sized(size, size * 0.4f)
                        .Moving(new Vector2(0f, 1.1f), 0f, 0f, 0f);
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] AscensionCeremony: " + e.Message);
            }
        }

        // ----------------------------------------------------- 真突进 --

        /// <summary>
        /// 真突进（v0.18.66，冲刺前冲偏移）：
        /// 攻击瞬间给攻击者 move_jump_offset.x 一个朝目标的前冲偏移，随后滑回。
        /// 只动视觉偏移字段（x 分量原版从不写，y 归跳跃悬浮），不碰 AI 移动/寻路，无同步风险。
        /// </summary>
        internal sealed class DashState
        {
            public float OriginX;   // 突进前 move_jump_offset.x
            public float Peak;      // 峰值偏移（含方向）
            public float Timer;     // 剩余时间
            public float Dur;       // 总时长
        }

        internal static readonly Dictionary<Actor, DashState> _dashes = new Dictionary<Actor, DashState>();
        private static readonly List<Actor> _dashDeadBuf = new List<Actor>(8);   // v0.47.32：复用，避免每帧 new

        internal static void ActorDash(Actor a, Vector2 dir, float dist, float dur = 0.18f)
        {
            if (a == null || dir.sqrMagnitude < 0.0001f) return;
            if (_dashes.TryGetValue(a, out var cur))
            {
                // 连续突进：先还原再重设
                a.move_jump_offset = new Vector2(cur.OriginX, a.move_jump_offset.y);
            }
            Vector2 norm = dir.normalized;
            _dashes[a] = new DashState
            {
                OriginX = a.move_jump_offset.x,
                Peak = norm.x * dist,
                Timer = dur,
                Dur = dur
            };
            a.move_jump_offset = new Vector2(_dashes[a].OriginX + _dashes[a].Peak, a.move_jump_offset.y);
        }

        private static void TickDashes(float dt)
        {
            if (_dashes.Count == 0) return;
            var dead = new List<Actor>();
            foreach (var kv in _dashes)
            {
                Actor a = kv.Key;
                DashState s = kv.Value;
                if (a == null || !a.isAlive())
                {
                    dead.Add(kv.Key);
                    continue;
                }
                s.Timer -= dt;
                float t = s.Dur > 0f ? Mathf.Clamp01(s.Timer / s.Dur) : 0f;
                a.move_jump_offset = new Vector2(s.OriginX + s.Peak * t, a.move_jump_offset.y);
                if (s.Timer <= 0f) dead.Add(kv.Key);
            }
            foreach (var k in dead) _dashes.Remove(k);
            _dashDeadBuf.Clear();
        }

        // ---------------------------------------------------------- 驱动 --

        /// <summary>每帧驱动（FramePatch Postfix 调用）：登神暗幕定时恢复 + 突进滑回衰减 + 延迟调度。</summary>
        internal static void Tick()
        {
            if (_ascendVeilTimer > 0f)
            {
                _ascendVeilTimer -= Mathf.Min(Time.unscaledDeltaTime, 0.05f);
                if (_ascendVeilTimer <= 0f)
                {
                    CombatFxCinema.Undim(0.8f);
                }
            }
            long tSched = Code.Core.PerfMeter.Begin();
            try { TickScheduled(); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxScheduled, tSched); }
            long tDash = Code.Core.PerfMeter.Begin();
            try { TickDashes(Time.unscaledDeltaTime); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxDash, tDash); }
            long tSpot = Code.Core.PerfMeter.Begin();
            try { CombatSpotlight.Tick(); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxSpotlight, tSpot); }   // v0.21.39 决斗聚焦：焦点标记跟随 + 窗口结束恢复
            long tAura = Code.Core.PerfMeter.Begin();
            try { DomainAuraFx.Tick(); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxDomainAura, tAura); }      // v0.39.38 高阶单位脚下持续场域纹路
            long tDom = Code.Core.PerfMeter.Begin();
            try { Code.Realm.DSDomainSystem.TickAuras(); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxDomainPulse, tDom); }   // v0.39.42：领域脉冲每秒一次（原接在年度结算里）
            Code.Integration.WorldfallBridge.DeferredTick();   // v0.40.1：Worldfall 兼容检测延后到进场后
            long tRead = Code.Core.PerfMeter.Begin();
            try { Code.Combat.AI.CombatRead.Tick(Time.unscaledDeltaTime); } finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.FxCombatRead, tRead); } // v0.21.40 读招反击：窗口后段回敬轻击

            // v0.45.30：定期清理_hitCooldown里的死单位条目，防内存泄漏（每60秒一次）
            if (Time.unscaledTime - _lastHitCooldownPrune > 60f)
            {
                _lastHitCooldownPrune = Time.unscaledTime;
                if (_hitCooldown.Count > 0)
                {
                    var dead = new List<Actor>();
                    foreach (var kv in _hitCooldown)
                    {
                        if (kv.Key == null || !kv.Key.isAlive()) dead.Add(kv.Key);
                    }
                    for (int i = 0; i < dead.Count; i++)
                    {
                        _hitCooldown.Remove(dead[i]);
                    }
                }
            }
        }

        /// <summary>延迟调度到期执行（时间一到就移出队列再执行，异常隔离）。</summary>
        private static void TickScheduled()
        {
            if (_scheduled.Count == 0) return;
            float now = Time.unscaledTime;
            List<Action> due = null;
            for (int i = _scheduled.Count - 1; i >= 0; i--)
            {
                if (_scheduledAt[i] <= now)
                {
                    if (due == null) due = new List<Action>();
                    due.Add(_scheduled[i]);
                    _scheduled.RemoveAt(i);
                    _scheduledAt.RemoveAt(i);
                }
            }
            if (due == null) return;
            for (int i = 0; i < due.Count; i++)
            {
                try { due[i](); }
                catch (Exception e) { Code.Core.DSDebug.Verbose("[ScheduledFx] " + e.Message); }
            }
        }

        /// <summary>世界销毁/存档切换：清空全部演出状态。</summary>
        public static void ClearAll()
        {
            _scheduled.Clear();       // v0.21.41 单招编排：清空延迟调度队列
            _scheduledAt.Clear();
            CombatFxCore.Clear();
            CombatFxHitStop.Clear();
            DomainAuraFx.Clear();     // v0.39.38 换档/世界销毁：清空场域跟踪名单
            Code.Realm.DSDomainSystem.ClearActive();   // v0.39.42：清空领域活跃名单
            CombatFxCinema.Clear();
            CombatSpotlight.Clear();  // v0.21.39 决斗聚焦：清空焦点标记与暗场
            foreach (var kv in _dashes)
            {
                if (kv.Key != null)
                    kv.Key.move_jump_offset = new Vector2(kv.Value.OriginX, kv.Key.move_jump_offset.y);
            }
            _dashes.Clear();
            _hitCooldown.Clear();
            _ascendVeilTimer = 0f;
        }
    }
}
