// ============================================================
// 文件: Code/Combat/Fx/CombatElementFx.cs
// 职责: 原素差异化「碎屑层」——在既有命中图元（HitStar / ElementFxArt.Burst）
//       和场域纹章（ElementSigilFx.ShowDomain）之上，叠一层元素专属表现：
//         主图元 = v0.39.29 新增的高级程序化图元（三瓣火/多角碎冰/多分叉雷/放射血花/卷曲暗雾）
//         碎屑   = 原有 Glyph* 小图元，带初速/自旋/抛物线下落
// 原素 id: 取自 ElementTraceFx.PrimaryElement，英文小写
//          fire / ice / thunder / wood / earth / metal / water /
//          wind / light / dark / space / spirit / blood / machine
// 约束: 全部池化粒子，不新增贴图文件（图元在 CombatFxArt.Init 里程序化生成）。
// ============================================================

using UnityEngine;

namespace Code.Combat.Fx
{
    public static class CombatElementFx
    {
        /// <summary>命中：高级主图元一炸 + 元素碎屑四散</summary>
        public static void HitAddon(Vector2 pos, Color c, string element, int tier)
        {
            if (string.IsNullOrEmpty(element)) return;
            element = ElementFxArt.Normalize(element);
            try
            {
                if (!CombatFxCore.OnScreen(pos, 2f)) return;

                // 主图元：v0.48.6 优先元素精细图元（火旋涡/冰莲/雷暴云…），无则回退旧命中图元
                ElementArt art = Art(element);
                Sprite main = art.Glyph ?? art.Hit;
                if (main != null)
                {
                    float scale = Mathf.Lerp(0.9f, 1.35f, Mathf.Clamp01(tier / 13f));
                    var mp = FxEase.SpawnEased(main, pos, 0f, 0.42f, FxLayer.Over, 70, c,
                        scale, scale * 0.9f);
                    if (mp != null)
                    {
                        mp.Rot = Random.Range(0f, 360f);
                        mp.Spin = Random.Range(-30f, 30f);
                    }
                }

                // 碎屑：数量随阶位
                int count = Mathf.Clamp(2 + tier / 3, 2, 8);
                Sprite debris = art.Debris;
                if (debris != null)
                {
                    Scatter(debris, pos, c, count, 0.4f, 1.2f, 0.16f, 0.34f, FxLayer.Over, 60, 2.2f);
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>场域：底层大图元铺开 + 半径内均匀撒点，跟着领域寿命淡出</summary>
        public static void DomainAddon(Vector2 pos, Color c, string element, float radius, float life)
        {
            if (string.IsNullOrEmpty(element) || radius <= 0f) return;
            element = ElementFxArt.Normalize(element);
            try
            {
                if (!CombatFxCore.OnScreen(pos, radius + 1f)) return;

                // 铺底：v0.48.6 所有元素均用精细图元压场（14 系各有专属场域）
                ElementArt art = Art(element);
                Sprite main = art.Glyph ?? art.Main;
                if (main != null)
                {
                    var mp = FxEase.SpawnEased(main, pos, 0f, life * 1.1f, FxLayer.Ground, 2, c,
                        radius * 1.9f, radius * 1.2f);
                    if (mp != null)
                    {
                        mp.Rot = Random.Range(0f, 360f);
                        mp.Spin = Random.Range(-12f, 12f);
                    }
                }

                int count = Mathf.Clamp(Mathf.CeilToInt(radius * 2.5f), 4, 24);
                Sprite debris = art.Debris;
                if (debris != null)
                {
                    ScatterInRadius(debris, pos, c, count, radius * 0.8f, life, 0.18f, 0.40f);
                }

                // 雷电：额外撒一圈短电弧，频率更高
                if (element == "thunder")
                {
                    ScatterInRadius(CombatFxArt.AdvancedLightning, pos, c,
                        Mathf.Max(3, count / 2), radius * 0.7f, life * 0.5f, 0.22f, 0.42f);
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        // ------------------------------------------------------------ 图元映射

        private struct ElementArt
        {
            internal Sprite Glyph;    // 元素精细主图元（128px 多层；命中/场域共用）
            internal Sprite Hit;      // 旧命中主图元（无精细图元时兜底）
            internal Sprite Main;     // 旧场域铺底（无精细图元时兜底）
            internal Sprite Debris;   // 碎屑
        }

        /// <summary>14 系元素 → 精细图元/兜底命中/碎屑 的唯一映射表（元素名已归一）。</summary>
        private static ElementArt Art(string element)
        {
            ElementArt a;
            switch (element)
            {
                case "fire":
                    a = new ElementArt { Hit = CombatFxArt.HitFlame, Main = CombatFxArt.AdvancedFlame, Debris = CombatFxArt.GlyphFlame }; break;
                case "ice":
                    a = new ElementArt { Hit = CombatFxArt.HitIceCrystal, Main = CombatFxArt.AdvancedIceShard, Debris = CombatFxArt.GlyphIceCrystal }; break;
                case "thunder":
                    a = new ElementArt { Hit = CombatFxArt.HitBolt, Main = CombatFxArt.AdvancedLightning, Debris = CombatFxArt.GlyphBolt }; break;
                case "blood":
                    a = new ElementArt { Hit = CombatFxArt.HitBloodSplash, Main = CombatFxArt.AdvancedBloodSplash, Debris = CombatFxArt.GlyphBloodDrop }; break;
                case "dark":
                    a = new ElementArt { Hit = CombatFxArt.HitMist, Main = CombatFxArt.AdvancedDarkMist, Debris = CombatFxArt.GlyphShadowArc }; break;
                case "water": a = new ElementArt { Hit = CombatFxArt.HitWave }; break;
                case "wind": a = new ElementArt { Hit = CombatFxArt.HitWindEdge }; break;
                case "earth": a = new ElementArt { Hit = CombatFxArt.HitRock }; break;
                case "metal": a = new ElementArt { Hit = CombatFxArt.HitMetalEdge }; break;
                case "wood": a = new ElementArt { Hit = CombatFxArt.HitVine }; break;
                case "light": a = new ElementArt { Hit = CombatFxArt.HitHolyRay }; break;
                case "space": a = new ElementArt { Hit = CombatFxArt.HitVoid }; break;
                case "spirit": a = new ElementArt { Hit = CombatFxArt.HitSoul }; break;
                case "machine": a = new ElementArt { Hit = CombatFxArt.HitGear }; break;
                default: a = default; break;
            }
            a.Glyph = ElementFxArt.Glyph(element);   // 无专属精细图元 → null，调用方回退 Hit/Main
            return a;
        }

        // ------------------------------------------------------------ 内部

        /// <summary>以 pos 为中心环形甩出一撮图元，带初速与自旋</summary>
        private static void Scatter(Sprite art, Vector2 pos, Color c, int count,
            float minDist, float maxDist, float sizeFrom, float sizeTo,
            FxLayer layer, int order, float speed)
        {
            for (int i = 0; i < count; i++)
            {
                float ang = Random.value * Mathf.PI * 2f;
                Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                float dist = Random.Range(minDist, maxDist);

                var p = FxEase.SpawnEased(art, pos + dir * dist, 0f,
                    Random.Range(0.25f, 0.55f), layer, order, c,
                    Random.Range(sizeFrom, sizeTo), sizeTo * 0.4f);
                if (p == null) continue;

                p.Moving(dir * Random.Range(speed * 0.6f, speed), Random.Range(0.5f, 2f), 1.6f, 2.5f);
                p.Spin = Random.Range(-120f, 120f);
                p.Rot = Random.Range(0f, 360f);
            }
        }

        /// <summary>在圆盘内均匀撒点（sqrt 保证面积均匀），缓慢上浮</summary>
        private static void ScatterInRadius(Sprite art, Vector2 pos, Color c, int count,
            float radius, float life, float sizeFrom, float sizeTo)
        {
            for (int i = 0; i < count; i++)
            {
                float ang = Random.value * Mathf.PI * 2f;
                float r = Mathf.Sqrt(Random.value) * radius;
                Vector2 p0 = pos + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * r;

                var p = FxEase.SpawnEased(art, p0, 0f,
                    Mathf.Max(0.35f, life * Random.Range(0.7f, 1.1f)), FxLayer.Ground, 4, c,
                    Random.Range(sizeFrom, sizeTo), sizeFrom * 0.6f);
                if (p == null) continue;

                p.Moving(new Vector2(Random.Range(-0.3f, 0.3f), Random.Range(-0.3f, 0.3f)),
                    Random.Range(0.3f, 0.9f), 1.2f, 0f);
                p.Spin = Random.Range(-40f, 40f);
                p.Rot = Random.Range(0f, 360f);
            }
        }
    }
}
