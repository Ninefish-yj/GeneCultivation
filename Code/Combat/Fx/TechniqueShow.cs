using Code.Realm.AbilityCodex;
using UnityEngine;
using static Code.Combat.Fx.CombatFxPrim;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 招式演出：比途径被动更重的一段出手，按招式类型分派，固定四拍——
    /// 起手聚气（Gather）→ 释放主形态 → 命中定帧（Freeze/SlowMo/暗角聚焦）→ 余韵残痕（Scorch/余烬）。
    /// 只读条目与招式字段，不改结算；任何图元缺失都静默降级，绝不阻断施法。
    /// </summary>
    internal static class TechniqueShow
    {
        /// <summary>返回 true 表示已按招式类型演出；false 让调用方回退通用五类形态。</summary>
        internal static bool Play(AbilityCastContext pCtx, TechniqueDef pDef)
        {
            if (pCtx == null || pCtx.Entry == null || pDef == null || World.world == null) return false;
            try
            {
                AbilityCodexEntry e = pCtx.Entry;
                Vector2 center = pCtx.Center;
                if (!CombatFxCore.OnScreen(center, 0.8f)) return false;

                Vector2 hand = pCtx.Caster != null && pCtx.Caster.isAlive()
                    ? pCtx.Caster.current_position
                    : center - new Vector2(1f, 0f);

                Color tint = TintOf(e.Rgb);
                float scale = Mathf.Clamp(e.Radius, 1f, 7f);

                switch (pDef.Kind)
                {
                    case TechniqueId.Melee:
                        PlayMelee(e, hand, center, tint, scale);
                        break;
                    case TechniqueId.Ranged:
                        PlayRanged(e, hand, center, tint, scale);
                        break;
                    case TechniqueId.Field:
                        PlayField(e, center, tint, scale, pDef.RequireRealmTier >= TechniqueCaster.FieldRealmGate);
                        break;
                    case TechniqueId.Mobility:
                        PlayMobility(e, hand, center, tint, scale);
                        break;
                    case TechniqueId.Boon:
                        PlayBoon(e, pCtx.Caster, hand, tint, scale);
                        break;
                    case TechniqueId.Summon:
                        PlaySummon(e, center, tint, scale);
                        break;
                    case TechniqueId.Hex:
                        PlayHex(e, center, tint, scale);
                        break;
                    case TechniqueId.Oracle:
                        PlayOracle(e, hand, center, tint, scale);
                        break;
                    default:
                        return false;
                }
                return true;
            }
            catch (System.Exception ex)
            {
                Code.Core.DSDebug.Verbose("[TechniqueShow] " + ex.Message);
                return false;
            }
        }

        // ---------------- 各型 ----------------

        /// <summary>
        /// 近战：四拍重击——蓄力（手边收光 + 头顶一闪）→ 过顶余烬巨弧挥落 →
        /// 砸地（白闪、冲击环、放射裂纹、双向扬尘、短火柱）→ 余韵（焦痕与余烬）。
        /// </summary>
        private static void PlayMelee(AbilityCodexEntry e, Vector2 hand, Vector2 center, Color tint, float scale)
        {
            Sprite art = Art(e);
            Sprite sec = Sec(e, art);

            // 一、蓄力：手边收光，头顶闪一下"要来了"。
            Gather(art, hand, scale * 0.55f, 0.16f, tint, 1.05f, 0.15f);
            Sprite glint = CombatFxArt.Glint;
            if (glint != null)
            {
                var g = CombatFxCore.Spawn(glint, center + new Vector2(-scale * 0.35f, scale * 1.55f),
                    Px(glint, scale * 0.9f), 0.30f, FxLayer.Behind, OrderSpark);
                if (g != null)
                {
                    g.Delay = 0.05f;
                    g.Size0 = 0.22f;
                    g.Size1 = 1.55f;
                    g.Grad = Fade(Color.white, 1f);
                    g.BlendMode = FxBlend.Additive;
                }
            }

            // 二、挥落：从身后上方过顶扫到落点。两层叠加——宽橙焰打底、白芯压中，
            //     t 递增延时读作一口气挥落，头段白热、尾段余烬压暗。
            Vector2 arcFrom = center + new Vector2(-scale * 1.15f, scale * 1.95f);
            Vector2 arcCtrl = center + new Vector2(-scale * 0.10f, scale * 2.60f);
            Arc(arcFrom, arcCtrl, center, 18, scale * 1.00f, 0.44f,
                new Color(1f, 0.47f, 0.16f), new Color(1f, 0.98f, 0.94f), 0.13f, 0.58f);
            Arc(arcFrom, arcCtrl, center, 16, scale * 0.66f, 0.36f,
                Color.white, new Color(1f, 1f, 0.98f), 0.12f, 0.34f);

            // 三、砸地：白闪压住，双层冲击环撑开，地面放射裂纹，两侧扬尘，短火柱补高度。
            //     落点统一挂 arcSweep 的延时，等弧头真的扫到才炸，避免"光先到、刀后到"。
            const float arcSweep = 0.13f;
            Flash(art, center, scale * 0.62f, 0.42f, Color.Lerp(Color.white, tint, 0.30f), 1.45f, 0.55f, OrderSpark, arcSweep);
            Ring(center, scale * 1.05f, 0.62f, tint, 2.0f, arcSweep);
            Ring(center, scale * 0.60f, 0.44f, Color.Lerp(Color.white, tint, 0.25f), 1.55f, arcSweep);
            Crack(center, scale, 10, 0.95f, tint, arcSweep);
            Dust(center, -1f, scale * 0.70f, 1.05f, tint, arcSweep);
            Dust(center, -1f, scale * 0.55f, 0.95f, tint, arcSweep + 0.06f);
            Dust(center, 1f, scale * 0.70f, 1.05f, tint, arcSweep);
            Dust(center, 1f, scale * 0.55f, 0.95f, tint, arcSweep + 0.06f);
            Pillar(art, center, scale * 0.5f, tint, 2.4f, arcSweep);

            // 四、余韵：热气托起余烟、余烬上浮、焦痕留地、定格收束。
            Dust(center, 0f, scale * 1.05f, 1.70f, tint, arcSweep + 0.22f, 0.45f, 2.00f);
            Dust(center, 0f, scale * 0.80f, 1.60f, tint, arcSweep + 0.36f, 0.35f, 1.80f);
            for (int i = 0; i < 12; i++)
            {
                Vector2 at = center + Random.insideUnitCircle * scale * 0.45f;
                Spark(sec, at, scale * 0.40f, 0.85f + i * 0.05f, tint);
            }
            Impact(e, center, tint, scale);
            Scorch(center, scale * 0.55f, 2.8f, tint);
        }

        /// <summary>远程：手边聚成一点，甩出一条三层光矢，落点炸开，尾焰上浮。</summary>
        private static void PlayRanged(AbilityCodexEntry e, Vector2 hand, Vector2 center, Color tint, float scale)
        {
            Sprite art = Art(e);
            Sprite sec = Sec(e, art);

            Gather(art, hand, scale * 0.4f, 0.14f, tint, 0.9f, 0.1f);

            // 三层：外焰宽淡、主色中、白芯细，叠出"有厚度的一条"。
            Trail(sec, hand, center, 12, scale * 0.62f, 0.30f, tint);
            Trail(art, hand, center, 12, scale * 0.42f, 0.36f, tint);
            Trail(art, Vector2.Lerp(hand, center, 0.35f), center, 8, scale * 0.22f, 0.30f,
                Color.Lerp(Color.white, tint, 0.35f));

            Flash(art, center, scale * 0.72f, 0.52f, tint, 0.7f, 1.55f, OrderSpark);
            Flash(sec, center, scale * 0.40f, 0.40f, Color.Lerp(Color.white, tint, 0.4f), 0.8f, 1.2f, OrderSpark);

            for (int i = 0; i < 4; i++)
                Spark(sec, center + Random.insideUnitCircle * scale * 0.5f, scale * 0.38f, 0.7f, tint);

            Impact(e, center, tint, scale);
        }

        /// <summary>场域：脚下双层环撑开，四向低火柱压住范围，环上余烬上浮，地面留焦痕。
        /// 六阶起环才活得住（场域雏形）；五阶以下只是落点，环推出去就散，不留场。</summary>
        private static void PlayField(AbilityCodexEntry e, Vector2 center, Color tint, float scale, bool pLasting)
        {
            Sprite art = Art(e);
            Sprite sec = Sec(e, art);

            // 环径对齐机制半径：视觉略小于判定，宁可看着没踩进去其实已经烧到。
            float r = Mathf.Max(scale, 1.4f);
            Gather(art, center, r * 0.62f, 0.16f, tint, 1.15f, 0.25f);

            float life = pLasting ? Mathf.Clamp(e.Duration * 0.6f, 1.9f, 3.1f) : 0.85f;
            Ring(center, r * 0.95f, life, tint, 2.15f);
            Ring(center, r * 0.52f, 1.35f, tint, 1.55f);

            // 环上四点：贴着圆周生余烬，范围边界才"看得见"。
            for (int i = 0; i < 4; i++)
            {
                float ang = Mathf.PI * 0.25f + i * Mathf.PI * 0.5f;
                Vector2 at = center + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang) * 0.45f) * r * 0.80f;
                var p = CombatFxCore.Spawn(sec, at, Px(sec, scale * 0.32f), life * 0.8f, FxLayer.Behind, OrderSpark);
                if (p == null) continue;
                p.Vel = new Vector2(0f, Random.Range(0.18f, 0.30f));
                p.Size0 = 0.7f;
                p.Size1 = 0.2f;
                p.Grad = Fade(tint, 0.85f);
                p.BlendMode = FxBlend.Additive;
            }

            // 上浮符文：外层小篆概念字、内层 Elder Futhark 卢恩字符，从环面升起后渐淡消散。
            // 开场这批只做亮相；场域雏形的后续符文由 OnTick 节拍续生（见 FieldRuneTick），
            // 覆盖整个场域存续窗口；落点只在开场飘一小撮即散。
            Sprite[] seals = CombatFxArt.SealGlyphs;
            Sprite[] runes = CombatFxArt.RuneGlyphs;
            int sealN = pLasting ? 5 : 3;
            int runeN = pLasting ? 3 : 0;
            float runeLife = pLasting ? 1.6f : 0.7f;
            for (int i = 0; i < sealN; i++)
            {
                float ang = Mathf.PI * 0.25f + i * Mathf.PI * 2f / sealN;
                Vector2 at = center + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang) * 0.72f) * r * 0.72f;
                RuneFloat(seals[i % seals.Length], at, 0.30f, runeLife, tint, Random.Range(-0.22f, 0.22f));
            }
            for (int i = 0; i < runeN; i++)
            {
                float ang = Mathf.PI * 0.25f + i * Mathf.PI * 2f / runeN;
                Vector2 at = center + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang) * 0.72f) * r * 0.40f;
                RuneFloat(runes[i % runes.Length], at, 0.24f, runeLife * 0.85f, Color.Lerp(Color.white, tint, 0.35f), Random.Range(-0.18f, 0.18f));
            }

            for (int i = 0; i < 2; i++)
            {
                Vector2 at = center + new Vector2((i == 0 ? -1f : 1f) * r * 0.5f, 0f);
                Pillar(art, at, r * 0.42f, tint, 2.6f);
            }

            Flash(sec, center, r * 0.26f, 0.85f, Color.Lerp(Color.white, tint, 0.4f), 0.75f, 1.1f, OrderSpark);
            Scorch(center, r * 0.85f, Mathf.Clamp(e.Duration, 2f, 6f), tint);
            Impact(e, center, tint, r * 0.7f);
        }

        /// <summary>身法：脚边起灰，移位一段残影，落点扬尘并留燃痕。</summary>
        private static void PlayMobility(AbilityCodexEntry e, Vector2 hand, Vector2 center, Color tint, float scale)
        {
            Sprite art = Art(e);
            Sprite sec = Sec(e, art);

            Ring(hand, scale * 0.7f, 0.55f, tint, 0.9f);
            Gather(art, hand, scale * 0.45f, 0.12f, tint, 0.8f, 0.2f);

            Trail(sec, hand, center, 10, scale * 0.5f, 0.40f, tint);
            Trail(art, Vector2.Lerp(hand, center, 0.5f), center, 6, scale * 0.28f, 0.30f, Color.white);

            Ring(center, scale * 0.55f, 0.75f, tint, 1.4f);
            for (int i = 0; i < 6; i++)
            {
                Vector2 at = center + Random.insideUnitCircle * scale * 0.35f;
                Spark(sec, at, scale * 0.32f, 0.6f + i * 0.05f, tint);
            }
            Scorch(center, scale * 0.4f, 1.8f, tint);
            Flash(art, center, scale * 0.35f, 0.4f, Color.Lerp(Color.white, tint, 0.4f), 0.6f, 1.05f, OrderSpark);
        }

        /// <summary>加持：心口三层内燃、脚下随行双环、周身余烬上浮，撑到持续时间的大半。</summary>
        private static void PlayBoon(AbilityCodexEntry e, Actor caster, Vector2 hand, Color tint, float scale)
        {
            if (caster == null || !caster.isAlive()) return;
            Sprite art = Art(e);
            Sprite sec = Sec(e, art);
            float radial = Mathf.Clamp(scale, 2.2f, 3.6f) * 0.72f;
            float life = Mathf.Clamp(e.Duration * 0.72f, 2.2f, 3.8f);

            Gather(art, hand, mathclampScale(scale), 0.15f, tint, 1.1f, 0.2f);

            Follow(art, caster, hand, radial, 0.70f, 1.12f, life, tint, 0.80f, 26f, FxLayer.Ground, OrderGround, 0.35f, 1.6f, 0.12f);
            Follow(art, caster, hand, radial, 0.55f, 0.66f, life, tint, 0.42f, -38f, FxLayer.Ground, OrderGround, 0.35f);
            Follow(sec, caster, hand, 2.0f, 0.90f, 2.10f, 2.6f, tint, 0.70f, 0f, FxLayer.Behind, OrderSpark, 0.5f, 2.2f, 0.16f);
            Follow(sec, caster, hand, 1.2f, 0.60f, 1.30f, 1.9f, tint, 0.95f, 0f, FxLayer.Behind, OrderSpark, 0.5f, 2.6f, 0.10f);
            Follow(sec, caster, hand, 0.7f, 0.40f, 0.95f, 1.2f,
                Color.Lerp(Color.white, tint, 0.45f), 1f, 0f, FxLayer.Behind, OrderSpark, 0.5f, 3.0f, 0.08f);

            for (int i = 0; i < 6; i++)
            {
                var p = CombatFxCore.Spawn(sec, hand + Random.insideUnitCircle * 0.7f,
                    Px(sec, 0.55f), 2.6f, FxLayer.Behind, OrderSpark);
                if (p == null) continue;
                p.Vel = new Vector2(Random.Range(-0.04f, 0.04f), Random.Range(0.16f, 0.28f));
                p.Size0 = 0.7f;
                p.Size1 = 0.12f;
                p.Grad = Fade(tint, 0.85f);
                p.BlendMode = FxBlend.Additive;
                p.FollowActor = caster;
                p.FollowLag = 0.5f;
            }

            Impact(e, hand, tint, scale * 0.7f);
        }

        /// <summary>召唤：中心符环立起，四点向心汇聚，落点扬尘。</summary>
        private static void PlaySummon(AbilityCodexEntry e, Vector2 center, Color tint, float scale)
        {
            Sprite art = Art(e);
            Sprite sec = Sec(e, art);

            Flash(art, center, scale * 0.85f, 0.75f, tint, 0.4f, 1.35f, OrderBody);
            Ring(center, scale * 1.1f, 1.4f, tint, 1.7f);

            for (int i = 0; i < 4; i++)
            {
                float ang = i * Mathf.PI * 0.5f + Mathf.PI * 0.25f;
                Vector2 at = center + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * scale * 1.2f;
                var p = CombatFxCore.Spawn(sec, at, Px(sec, scale * 0.35f), 0.6f, FxLayer.Behind, OrderSpark);
                if (p == null) continue;
                p.Vel = (center - at) * 1.6f;
                p.Drag = 0.2f;
                p.Size0 = 0.5f;
                p.Size1 = 1.0f;
                p.Grad = Fade(tint, 0.85f);
                p.BlendMode = FxBlend.Additive;
            }

            Flash(sec, center, scale * 0.5f, 0.5f, Color.Lerp(Color.white, tint, 0.4f), 0.6f, 1.5f, OrderSpark);
            Scorch(center, scale * 0.8f, 2.4f, tint);
        }

        /// <summary>咒缚：头顶暗环下沉压向目标，三点钉落。</summary>
        private static void PlayHex(AbilityCodexEntry e, Vector2 center, Color tint, float scale)
        {
            Sprite art = Art(e);
            Sprite sec = Sec(e, art);
            Color dark = new Color(tint.r * 0.75f, tint.g * 0.55f, tint.b * 0.7f, 1f);

            var p = CombatFxCore.Spawn(art, center + new Vector2(0f, 2.6f), Px(art, scale * 0.9f),
                0.7f, FxLayer.Behind, OrderBody);
            if (p != null)
            {
                p.Vel = new Vector2(0f, -1.5f);
                p.LengthScale = 0.55f;
                p.WidthScale = 1.35f;
                p.Size0 = 0.95f;
                p.Size1 = 0.55f;
                p.Grad = FadeHold(dark, 0.85f);
                p.BlendMode = FxBlend.Additive;
            }

            Ring(center, scale * 0.85f, 1.0f, dark, 1.2f);
            for (int i = 0; i < 3; i++)
            {
                Vector2 at = center + new Vector2((i - 1) * scale * 0.35f, 1.6f);
                var s = CombatFxCore.Spawn(sec, at, Px(sec, scale * 0.3f), 0.65f, FxLayer.Behind, OrderSpark);
                if (s == null) continue;
                s.Vel = new Vector2(0f, -1.1f);
                s.Drag = 0.2f;
                s.Size0 = 0.8f;
                s.Size1 = 1.15f;
                s.Grad = Fade(dark, 0.9f);
                s.BlendMode = FxBlend.Additive;
            }

            Flash(art, center, scale * 0.6f, 0.55f, dark, 0.5f, 1.3f, OrderSpark);
            Impact(e, center, dark, scale * 0.7f);
        }

        /// <summary>卜算：头顶一线光垂直打下，沿途光点汇聚，落点散开。</summary>
        private static void PlayOracle(AbilityCodexEntry e, Vector2 hand, Vector2 center, Color tint, float scale)
        {
            Sprite art = Art(e);
            Sprite sec = Sec(e, art);

            Gather(art, hand, scale * 0.5f, 0.18f, tint, 1.0f, 0.2f);

            Vector2 top = center + new Vector2(0f, 3.4f);
            Trail(art, top, center, 11, scale * 0.34f, 0.32f, Color.Lerp(Color.white, tint, 0.5f));
            Flash(art, center, scale * 0.7f, 0.68f, tint, 0.55f, 1.55f, OrderSpark);

            for (int i = 0; i < 5; i++)
            {
                Vector2 at = center + Random.insideUnitCircle * scale * 0.6f;
                Spark(sec, at, scale * 0.32f, 0.75f, tint);
            }

            Impact(e, center, tint, scale);
        }

        // ---------------- 命中分量 ----------------

        /// <summary>命中定帧：按招式阶位决定定格、慢放与暗角强度；阶位越高压得越实，但都有上限。</summary>
        private static void Impact(AbilityCodexEntry e, Vector2 at, Color tint, float scale)
        {
            int tier = Mathf.Clamp(e.Tier, 1, 13);
            float freeze = Mathf.Min(0.095f, 0.028f + tier * 0.009f);
            float dim = Mathf.Min(0.26f, 0.06f + tier * 0.022f);

            CombatFxCinema.Freeze(freeze);
            CombatFxCinema.SlowMo(0.42f, 0.22f + tier * 0.02f);
            CombatFxCinema.DimPulse(dim, new Color(0.02f, 0.01f, 0.01f, 1f), 0.10f, 0.10f, 0.30f);

            Ring(at, scale * 0.85f, 0.6f, Color.Lerp(Color.white, tint, 0.45f), 1.5f);
        }

        /// <summary>
        /// 场域节拍续生符文：每跳补一枚小篆概念字，隔跳补一枚 Elder Futhark 卢恩字符，短寿命浮起即散。
        /// 由场域 OnTick 按节拍调用，保证符文覆盖整场存续、不在中段空掉。图元缺失静默降级。
        /// </summary>
        internal static void FieldRuneTick(AbilityCodexEntry e, Vector2 center, float radius)
        {
            if (e == null || World.world == null) return;
            try
            {
                Color tint = TintOf(e.Rgb);
                float r = Mathf.Max(radius, 1.4f);

                int sealIdx = Random.Range(0, CombatFxArt.SealGlyphs.Length);
                float ang = Random.Range(0f, Mathf.PI * 2f);
                Vector2 at = center + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang) * 0.72f) * r * 0.72f;
                RuneFloat(CombatFxArt.SealGlyphs[sealIdx], at, 0.30f, Random.Range(1.3f, 1.7f), tint,
                    Random.Range(-0.22f, 0.22f));

                if (Random.value > 0.5f)
                {
                    int runeIdx = Random.Range(0, CombatFxArt.RuneGlyphs.Length);
                    float ang2 = Random.Range(0f, Mathf.PI * 2f);
                    Vector2 at2 = center + new Vector2(Mathf.Cos(ang2), Mathf.Sin(ang2) * 0.72f) * r * 0.40f;
                    RuneFloat(CombatFxArt.RuneGlyphs[runeIdx], at2, 0.24f, Random.Range(1.1f, 1.4f),
                        Color.Lerp(Color.white, tint, 0.35f), Random.Range(-0.18f, 0.18f));
                }
            }
            catch (System.Exception ex)
            {
                Code.Core.DSDebug.Verbose("[TechniqueShow] runeTick " + ex.Message);
            }
        }

        /// <summary>一枚上浮符文：缓慢升起、轻旋、渐淡；图元缺失时静默降级。</summary>
        private static void RuneFloat(Sprite pGlyph, Vector2 at, float tiles, float life, Color tint, float spin)
        {
            if (pGlyph == null) return;
            var p = CombatFxCore.Spawn(pGlyph, at, Px(pGlyph, tiles), life, FxLayer.Behind, OrderSpark);
            if (p == null) return;
            p.Vel = new Vector2(Random.Range(-0.03f, 0.03f), Random.Range(0.13f, 0.20f));
            p.Size0 = 0.85f;
            p.Size1 = 0.55f;
            p.Rot = Random.Range(-0.25f, 0.25f);
            p.Spin = spin;
            p.Grad = Fade(tint, 0.55f);
            p.BlendMode = FxBlend.Additive;
        }

        private static Sprite Art(AbilityCodexEntry e) { return AbilityCodexArt.TryResolve(e.Art); }

        private static Sprite Sec(AbilityCodexEntry e, Sprite pFallback)
        {
            return AbilityCodexArt.TryResolve(e.SecondaryArt) ?? pFallback;
        }

        private static float mathclampScale(float s) { return Mathf.Clamp(s * 0.6f, 0.8f, 3f); }
    }
}
