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
    public static partial class CombatFxDirector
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
                // v0.48.3：受击白闪（0.1 秒）——让每一次有效命中都有"打中了"的瞬时反馈
                try
                {
                    FxEase.SpawnEased(CombatFxArt.White, pos, 0f, 0.1f, FxLayer.Top, 70,
                        new Color(1f, 1f, 1f, 0.5f), 0.22f, 0.55f, 0f);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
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

        // ----------------------------------------------------- 打击感补充 --

        private static float _lastHitShakeTime = -1f;

        /// <summary>命中震屏：按伤害与境界给极轻的镜头反馈，全局节流避免眩晕。</summary>
        public static void HitShake(float damage, int tier)
        {
            if (!Code.Core.PerfGovernor.FxAllowed) return;
            if (Code.Core.AnnualTickManager.IsHighSpeed) return;
            if (damage < 10f && tier < 6) return;   // 挠痒级伤害不震

            float now = Time.unscaledTime;
            if (now - _lastHitShakeTime < 0.12f) return;
            _lastHitShakeTime = now;

            float p = Mathf.Clamp01(damage / 1200f);
            float amp = 0.008f + 0.022f * p + (tier >= 10 ? 0.008f : 0f);
            float dur = 0.05f + 0.06f * p;
            try
            {
                World.world.startShake(Mathf.Min(dur, 0.12f), Mathf.Min(amp, 0.045f), 0.3f);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] HitShake: " + e.Message);
            }
        }

        private static float _lastDeathBurstTime = -10f;

        /// <summary>死亡爆发：登神/原型单位死亡时的收尾演出（高境界追加冲击波与震屏）。</summary>
        public static void DeathBurst(Actor victim)
        {
            if (victim == null) return;
            if (!Code.Core.PerfGovernor.FxAllowed) return;
            if (Code.Core.AnnualTickManager.IsHighSpeed) return;
            if (!(Code.Data.CultivationData.IsAscended(victim) || Code.Realm.Prototype.PrototypeRegistry.HasPrototype(victim))) return;

            float now = Time.unscaledTime;
            if (now - _lastDeathBurstTime < 0.08f) return;   // 大规模死亡风暴时只保留少量收尾
            _lastDeathBurstTime = now;

            int tier = Code.Data.CultivationData.GetRealmTier(victim);
            int fxTier = Mathf.Clamp(tier, 1, 13);
            Vector2 pos;
            try { pos = AnchorOf(victim, victim.current_position); }
            catch { return; }
            if (!CombatFxCore.OnScreen(pos, 0.6f)) return;

            try { SpellBurst(victim, pos, fxTier); } catch (Exception e) { Code.Core.DSDebug.Verbose("[CombatFx] DeathBurst: " + e.Message); }
            if (fxTier >= 6)
            {
                try { Shockwave(pos, 2f + fxTier * 0.45f); } catch (Exception e) { Code.Core.DSDebug.Verbose("[CombatFx] DeathShockwave: " + e.Message); }
            }
            if (fxTier >= 10)
            {
                HitShake(2500f + fxTier * 220f, fxTier);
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

        // ----------------------------------------- 残影/速度线（v0.27.26）--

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

    }
}
