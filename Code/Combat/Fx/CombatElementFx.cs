// ============================================================
// 文件: Code/Combat/Fx/CombatElementFx.cs
// 职责: 原素差异化「碎屑层」——在既有命中图元（HitStar / ElementFxArt.Burst）
//       和场域纹章（ElementSigilFx.ShowDomain）之上，再叠一层元素专属粒子，
//       解决"同阶不同原素看起来一样"的同质化。
// 原素 id: 取自 ElementTraceFx.PrimaryElement，英文小写
//          fire / ice / thunder / wood / earth / metal / water /
//          wind / light / dark / space / spirit / blood / machine
// 约束: 只用池化粒子 + 现有图元，不新增贴图。
// ============================================================

using UnityEngine;

namespace Code.Combat.Fx
{
    public static class CombatElementFx
    {
        /// <summary>命中碎屑：火=余烬 / 冰=冰晶 / 雷=电弧 / 血=血滴 / 暗=暗弧</summary>
        public static void HitAddon(Vector2 pos, Color c, string element, int tier)
        {
            if (string.IsNullOrEmpty(element)) return;
            try
            {
                if (!CombatFxCore.OnScreen(pos, 2f)) return;

                int count = Mathf.Clamp(2 + tier / 3, 2, 8);
                switch (element)
                {
                    case "fire":
                        Scatter(CombatFxArt.GlyphFlame, pos, c, count, 0.4f, 1.1f, 0.22f, 0.36f, FxLayer.Over, 60, 1.8f);
                        break;
                    case "ice":
                        Scatter(CombatFxArt.GlyphIceCrystal, pos, c, count, 0.4f, 1.2f, 0.18f, 0.30f, FxLayer.Over, 60, 2.2f);
                        break;
                    case "thunder":
                        Scatter(CombatFxArt.GlyphBolt, pos, c, Mathf.Max(2, count - 1), 0.3f, 0.9f, 0.16f, 0.28f, FxLayer.Over, 62, 3.0f);
                        break;
                    case "blood":
                        Scatter(CombatFxArt.GlyphBloodDrop, pos, c, count + 2, 0.3f, 1.0f, 0.14f, 0.26f, FxLayer.Over, 58, 2.4f);
                        break;
                    case "dark":
                        Scatter(CombatFxArt.GlyphShadowArc, pos, c, count, 0.5f, 1.3f, 0.26f, 0.44f, FxLayer.Over, 56, 1.4f);
                        break;
                }
            }
            catch (System.Exception) { }
        }

        /// <summary>场域碎屑：铺满半径内的一层元素微粒，跟着领域寿命一起淡出</summary>
        public static void DomainAddon(Vector2 pos, Color c, string element, float radius, float life)
        {
            if (string.IsNullOrEmpty(element) || radius <= 0f) return;
            try
            {
                if (!CombatFxCore.OnScreen(pos, radius + 1f)) return;

                int count = Mathf.Clamp(Mathf.CeilToInt(radius * 2.5f), 4, 24);
                switch (element)
                {
                    case "fire":
                        ScatterInRadius(CombatFxArt.GlyphFlame, pos, c, count, radius * 0.75f, life, 0.22f, 0.40f);
                        break;
                    case "ice":
                        ScatterInRadius(CombatFxArt.GlyphIceCrystal, pos, c, count, radius * 0.80f, life, 0.18f, 0.34f);
                        break;
                    case "thunder":
                        ScatterInRadius(CombatFxArt.GlyphBolt, pos, c, Mathf.Max(3, count - 2), radius * 0.70f, life * 0.5f, 0.16f, 0.30f);
                        break;
                    case "blood":
                        ScatterInRadius(CombatFxArt.GlyphBloodDrop, pos, c, count, radius * 0.75f, life, 0.14f, 0.28f);
                        break;
                    case "dark":
                        ScatterInRadius(CombatFxArt.GlyphShadowArc, pos, c, Mathf.Max(3, count - 1), radius * 0.85f, life, 0.26f, 0.48f);
                        break;
                }
            }
            catch (System.Exception) { }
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
