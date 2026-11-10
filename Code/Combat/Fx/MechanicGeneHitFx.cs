// ============================================================
// 文件: Code/Combat/Fx/MechanicGeneHitFx.cs
// 职责: 机制基因命中特效——让玩家视觉上看到基因联动的效果
//       玩家反馈"原来是标签啊"——现在打出去就能看到：
//       带击基因→命中出额外冲击星爆
//       带灼基因→命中出燃烧余烬
//       带蚀基因→命中出腐蚀酸液滴
//       带摄基因→命中出紫色吸取漩涡
// 接入点: CombatFxDirector.HitImpact，在元素特效之后调用
// ============================================================

using UnityEngine;

namespace Code.Combat.Fx
{
    public static class MechanicGeneHitFx
    {
        /// <summary>命中时：根据攻击方身上的机制基因，叠加额外特效</summary>
        public static void OnHit(Actor attacker, Vector2 pos, Color baseColor, int tier)
        {
            if (attacker == null) return;
            try
            {
                if (!CombatFxCore.OnScreen(pos, 2f)) return;

                var geneIds = Code.Data.CultivationData.GetUnlockedElements(attacker);
                if (geneIds == null || geneIds.Count == 0) return;

                bool hasStrike = false;   // 击
                bool hasBurn = false;     // 灼
                bool hasErode = false;    // 蚀
                bool hasDrain = false;    // 摄

                foreach (string gid in geneIds)
                {
                    if (gid.StartsWith("gene_mech_strike")) hasStrike = true;
                    else if (gid.StartsWith("gene_mech_burn")) hasBurn = true;
                    else if (gid.StartsWith("gene_mech_erode")) hasErode = true;
                    else if (gid.StartsWith("gene_mech_drain")) hasDrain = true;
                }

                // 击基因：额外冲击星爆（金色+白色双色，更亮更闪）
                if (hasStrike && CombatFxArt.HitStars != null && CombatFxArt.HitStars.Length > 0)
                {
                    Sprite star = CombatFxArt.HitStars[Random.Range(0, CombatFxArt.HitStars.Length)];
                    float scale = Mathf.Lerp(1.0f, 1.6f, Mathf.Clamp01(tier / 13f));
                    // 外层金色星爆
                    var mp = FxEase.SpawnEased(star, pos, 0f, 0.3f, FxLayer.Top, 90,
                        new Color(1f, 0.85f, 0.3f), scale, scale * 0.6f);
                    if (mp != null) mp.Rot = Random.Range(0f, 360f);
                    // 内层白色闪光
                    var mp2 = FxEase.SpawnEased(star, pos, 0f, 0.2f, FxLayer.Top, 95,
                        new Color(1f, 1f, 1f, 0.9f), scale * 0.6f, scale * 0.35f);
                    if (mp2 != null) mp2.Rot = Random.Range(0f, 360f);
                }

                // 灼基因：额外燃烧余烬粒子（橙红+亮黄双色，带火星）
                if (hasBurn)
                {
                    int count = Mathf.Clamp(2 + tier / 4, 2, 6);
                    Sprite ember = ElementFxArt.Debris("fire");
                    if (ember != null)
                    {
                        // 橙红色余烬
                        ScatterHelper(ember, pos, new Color(1f, 0.4f, 0.1f), count,
                            0.5f, 1.5f, 0.2f, 0.4f, FxLayer.Over, 55, 2.5f);
                        // 亮黄色火星
                        ScatterHelper(ember, pos, new Color(1f, 0.9f, 0.3f), count / 2,
                            0.8f, 2.0f, 0.15f, 0.3f, FxLayer.Over, 60, 3.0f);
                    }
                }

                // 蚀基因：额外腐蚀酸液滴（荧光绿+暗紫双色，更有腐蚀性）
                if (hasErode)
                {
                    int count = Mathf.Clamp(2 + tier / 4, 2, 5);
                    Sprite acid = ElementFxArt.Debris("wood");  // 用绿色碎屑当酸液
                    if (acid != null)
                    {
                        // 荧光绿酸液
                        ScatterHelper(acid, pos, new Color(0.3f, 1f, 0.2f), count,
                            0.4f, 1.2f, 0.25f, 0.5f, FxLayer.Over, 50, 2.0f);
                        // 暗紫色毒气
                        Sprite poison = ElementFxArt.Main("dark");
                        if (poison != null)
                        {
                            var mp = FxEase.SpawnEased(poison, pos, 0f, 0.3f, FxLayer.Over, 52,
                                new Color(0.5f, 0.2f, 0.8f, 0.6f), 0.5f, 0.7f);
                            if (mp != null) mp.Spin = -60f;
                        }
                    }
                }

                // 摄基因：额外紫色吸取漩涡（深紫+粉紫双色，带光点）
                if (hasDrain)
                {
                    Sprite vortex = ElementFxArt.Main("dark");
                    if (vortex != null)
                    {
                        // 深紫色漩涡
                        var mp = FxEase.SpawnEased(vortex, pos, 0f, 0.35f, FxLayer.Over, 65,
                            new Color(0.5f, 0.2f, 0.9f), 0.7f, 0.9f);
                        if (mp != null) mp.Spin = 180f;  // 旋转
                        // 粉紫色光点
                        Sprite spark = ElementFxArt.Debris("dark");
                        if (spark != null)
                        {
                            ScatterHelper(spark, pos, new Color(0.9f, 0.5f, 1f), 3,
                                0.3f, 0.8f, 0.2f, 0.35f, FxLayer.Top, 70, 1.0f);
                        }
                    }
                }
            }
            catch (System.Exception) { }
        }

        /// <summary>辅助：撒粒子（复用CombatElementFx的Scatter逻辑）</summary>
        private static void ScatterHelper(Sprite sprite, Vector2 pos, Color c, int count,
            float minSpeed, float maxSpeed, float minLife, float maxLife,
            FxLayer layer, int order, float gravity)
        {
            for (int i = 0; i < count; i++)
            {
                float ang = Random.Range(0f, Mathf.PI * 2f);
                float spd = Random.Range(minSpeed, maxSpeed);
                float life = Random.Range(minLife, maxLife);
                var mp = CombatFxCore.Spawn(sprite, pos, 0f, life, layer, order);
                if (mp != null)
                {
                    mp.Color(c);
                    mp.Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * spd,
                        Random.Range(1f, gravity), 1f, gravity);
                    mp.Spin = Random.Range(-120f, 120f);
                }
            }
        }
    }
}
