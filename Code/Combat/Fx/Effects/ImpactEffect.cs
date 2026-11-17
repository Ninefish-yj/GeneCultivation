// ============================================================
// 文件: Effects/ImpactEffect.cs
// 归属: CombatFxDirector（战斗演出门面，partial）
// 职责: 命中与受击：白闪、命中组合、冲击帧、震屏。
// ============================================================
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {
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

        /// <summary>漫画冲击帧：白闪 + 命中者白色剪影；11/12/13 阶各有专属神性图元。</summary>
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
