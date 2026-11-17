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
            try
            {
                if (!CombatFxCore.OnScreen(pos, 2f)) return;

                // 主图元：越大伤害越大（靠 tier 粗估规模）
                Sprite main = HitArt(element);
                if (main != null)
                {
                    float scale = Mathf.Lerp(0.85f, 1.25f, Mathf.Clamp01(tier / 13f));
                    var mp = FxEase.SpawnEased(main, pos, 0f, 0.42f, FxLayer.Over, 70, c,
                        scale, scale * 0.55f);
                    if (mp != null)
                    {
                        mp.Rot = Random.Range(0f, 360f);
                        mp.Spin = Random.Range(-30f, 30f);
                    }
                }

                // 碎屑：数量随阶位
                int count = Mathf.Clamp(2 + tier / 3, 2, 8);
                Sprite debris = DebrisArt(element);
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
            try
            {
                if (!CombatFxCore.OnScreen(pos, radius + 1f)) return;

                // 铺底：火/暗用大片雾状图元压场，其余靠碎屑即可
                Sprite main = MainArt(element);
                if (main != null && (element == "fire" || element == "dark" || element == "blood"))
                {
                    var mp = FxEase.SpawnEased(main, pos, 0f, life * 1.1f, FxLayer.Ground, 2, c,
                        radius * 1.6f, radius * 1.9f);
                    if (mp != null)
                    {
                        mp.Rot = Random.Range(0f, 360f);
                        mp.Spin = Random.Range(-12f, 12f);
                    }
                }

                int count = Mathf.Clamp(Mathf.CeilToInt(radius * 2.5f), 4, 24);
                Sprite debris = DebrisArt(element);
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

        /// <summary>命中主图元（v0.39.34：14 系齐全）</summary>
        private static Sprite HitArt(string element)
        {
            switch (element)
            {
                case "fire": return CombatFxArt.HitFlame;
                case "ice": return CombatFxArt.HitIceCrystal;
                case "thunder": return CombatFxArt.HitBolt;
                case "blood": return CombatFxArt.HitBloodSplash;
                case "dark": return CombatFxArt.HitMist;
                case "water": return CombatFxArt.HitWave;
                case "wind": return CombatFxArt.HitWindEdge;
                case "earth": return CombatFxArt.HitRock;
                case "metal": return CombatFxArt.HitMetalEdge;
                case "wood": return CombatFxArt.HitVine;
                case "light": return CombatFxArt.HitHolyRay;
                case "space": return CombatFxArt.HitVoid;
                case "spirit": return CombatFxArt.HitSoul;
                case "machine": return CombatFxArt.HitGear;
                default: return null;
            }
        }

        /// <summary>高级主图元（v0.39.29 程序化生成，场域用）</summary>
        private static Sprite MainArt(string element)
        {
            switch (element)
            {
                case "fire": return CombatFxArt.AdvancedFlame;
                case "ice": return CombatFxArt.AdvancedIceShard;
                case "thunder": return CombatFxArt.AdvancedLightning;
                case "blood": return CombatFxArt.AdvancedBloodSplash;
                case "dark": return CombatFxArt.AdvancedDarkMist;
                default: return null;
            }
        }

        /// <summary>碎屑用原有小图元（尺寸小，细节够）</summary>
        private static Sprite DebrisArt(string element)
        {
            switch (element)
            {
                case "fire": return CombatFxArt.GlyphFlame;
                case "ice": return CombatFxArt.GlyphIceCrystal;
                case "thunder": return CombatFxArt.GlyphBolt;
                case "blood": return CombatFxArt.GlyphBloodDrop;
                case "dark": return CombatFxArt.GlyphShadowArc;
                default: return null;
            }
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
