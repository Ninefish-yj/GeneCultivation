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
        /// <summary>命中时：根据攻击方身上的机制基因，叠加额外特效
        /// v0.44.7：颜色跟着攻击方主元素走——雷系带蚀基因出紫色酸液，不是绿色
        /// </summary>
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
                bool hasSplash = false;   // 溅
                bool hasControl = false;  // 控

                foreach (string gid in geneIds)
                {
                    if (gid.StartsWith("gene_mech_strike")) hasStrike = true;
                    else if (gid.StartsWith("gene_mech_burn")) hasBurn = true;
                    else if (gid.StartsWith("gene_mech_erode")) hasErode = true;
                    else if (gid.StartsWith("gene_mech_drain")) hasDrain = true;
                    else if (gid.StartsWith("gene_mech_splash")) hasSplash = true;
                    else if (gid.StartsWith("gene_mech_control")) hasControl = true;
                }

                // 取攻击方主元素色——机制基因特效颜色跟着这个走
                Color c = baseColor;

                // 击基因：额外冲击星爆（跟着主元素色，外层亮内层白）
                if (hasStrike && CombatFxArt.HitStars != null && CombatFxArt.HitStars.Length > 0)
                {
                    Sprite star = CombatFxArt.HitStars[Random.Range(0, CombatFxArt.HitStars.Length)];
                    float scale = Mathf.Lerp(1.0f, 1.6f, Mathf.Clamp01(tier / 13f));
                    // 外层主元素色星爆
                    var mp = FxEase.SpawnEased(star, pos, 0f, 0.3f, FxLayer.Top, 90, c, scale, scale * 0.6f);
                    if (mp != null) mp.Rot = Random.Range(0f, 360f);
                    // 内层白色闪光
                    var mp2 = FxEase.SpawnEased(star, pos, 0f, 0.2f, FxLayer.Top, 95,
                        new Color(1f, 1f, 1f, 0.9f), scale * 0.6f, scale * 0.35f);
                    if (mp2 != null) mp2.Rot = Random.Range(0f, 360f);
                }

                // 灼基因：额外燃烧余烬粒子（跟着主元素色，亮一点的版本）
                if (hasBurn)
                {
                    int count = Mathf.Clamp(2 + tier / 4, 2, 6);
                    Sprite ember = ElementFxArt.Shatter("fire");
                    if (ember != null)
                    {
                        // 主元素色余烬
                        ScatterHelper(ember, pos, c, count,
                            0.5f, 1.5f, 0.2f, 0.4f, FxLayer.Over, 55, 2.5f);
                        // 亮一点的火星（提亮50%）
                        Color bright = Color.Lerp(c, Color.white, 0.5f);
                        ScatterHelper(ember, pos, bright, count / 2,
                            0.8f, 2.0f, 0.15f, 0.3f, FxLayer.Over, 60, 3.0f);
                    }
                }

                // 蚀基因：额外腐蚀液滴（跟着主元素色，暗一点的版本）
                if (hasErode)
                {
                    int count = Mathf.Clamp(2 + tier / 4, 2, 5);
                    Sprite acid = ElementFxArt.Shatter("wood");
                    if (acid != null)
                    {
                        // 主元素色腐蚀液
                        Color dark = Color.Lerp(c, Color.black, 0.3f);
                        ScatterHelper(acid, pos, dark, count,
                            0.4f, 1.2f, 0.25f, 0.5f, FxLayer.Over, 50, 2.0f);
                    }
                }

                // 摄基因：额外吸取漩涡（跟着主元素色，半透明）
                if (hasDrain)
                {
                    Sprite vortex = ElementFxArt.Focus("dark");
                    if (vortex != null)
                    {
                        // 主元素色漩涡
                        Color semi = c;
                        semi.a = 0.7f;
                        var mp = FxEase.SpawnEased(vortex, pos, 0f, 0.35f, FxLayer.Over, 65,
                            semi, 0.7f, 0.9f);
                        if (mp != null) mp.Spin = 180f;  // 旋转
                        // 亮一点的光点
                        Sprite spark = ElementFxArt.Shatter("dark");
                        if (spark != null)
                        {
                            Color bright = Color.Lerp(c, Color.white, 0.4f);
                            ScatterHelper(spark, pos, bright, 3,
                                0.3f, 0.8f, 0.2f, 0.35f, FxLayer.Top, 70, 1.0f);
                        }
                    }
                }

                // 溅基因：命中时向外多溅射一圈小粒子（溅射感）
                if (hasSplash)
                {
                    int count = Mathf.Clamp(4 + tier / 3, 4, 10);
                    Sprite debris = ElementFxArt.Shatter("");
                    if (debris != null)
                    {
                        Color splashColor = Color.Lerp(c, Color.white, 0.2f);
                        ScatterHelper(debris, pos, splashColor, count,
                            1.0f, 2.5f, 0.15f, 0.3f, FxLayer.Over, 58, 3.5f);
                    }
                }

                // 控基因：命中时出几条短光带缠住目标（定身感）
                if (hasControl)
                {
                    Sprite chain = ElementFxArt.Shatter("thunder");
                    if (chain != null)
                    {
                        Color chainColor = Color.Lerp(c, Color.white, 0.1f);
                        // 上下左右四个方向各一道短光
                        for (int i = 0; i < 4; i++)
                        {
                            float ang = i * 90f + Random.Range(-15f, 15f);
                            var mp = FxEase.SpawnEased(chain, pos, 0f, 0.25f, FxLayer.Over, 62,
                                chainColor, 0.4f, 0.2f);
                            if (mp != null) mp.Rot = ang;
                        }
                    }
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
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
