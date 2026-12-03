using UnityEngine;

namespace Code.Combat.Fx
{
    // #429 接触投影助手：在目标脚下压印一枚软边椭圆接触影。
    // 几何复用 #427 AtomGroundDisc 烘焙盘片：压扁椭圆 SDF（GroundDiscCoverage）与软边 falloff
    // 已烧进贴图 alpha；助手本身不烘焙新图元、不登记图集，只做取图 / 放置 / 跟随 / 寿命口径封装。
    public static partial class AbilityCodexFx
    {
        // 贴地层最低序：排在既有贴地环（order 6~24）之下，不遮挡单位主形态。
        private const int ContactShadowOrder = 2;

        // 默认不透明度：深灰低 alpha，对齐既有贴地半透环口径（0.26~0.30 区间）。
        private const float ContactShadowDefaultAlpha = 0.26f;

        // 默认瞬态寿命：对齐 Attach/Buff 脚下环的 0.35~0.5s 量级；
        // 常驻跟随影由调用方传 9999f，跟随单位死亡后走既有回收路径自清。
        private const float ContactShadowDefaultLife = 0.5f;

        // #429 脚下下压量：压印位置按身体中心口径传入时，需纵向回落至脚底地面平面。
        // 依据一（既有代码口径）：FxAnchors.BodyCenterOffset(0.17f) 是锚点→身体中心的既有上抬量；
        //   同目录 CastEffect.SpellBurst 的地面环即按 pos.y - BodyCenterOffset 从身体中心回落到地面
        //   （Code/Combat/Fx/Effects/CastEffect.cs，Rings[1] 地面环分支）。
        // 依据二（反编译 Actor.updatePos()）：原版影子平面 = current_position(+shake_offset)，
        //   身体变换 y 才叠加 move_jump_offset / position_height；地面锚点即 current_position。
        // 故回落锚点直接复用同一 BodyCenterOffset，不自造数值。
        private const float ContactShadowGroundDrop = FxAnchors.BodyCenterOffset;

        // 阴影基色：近黑深灰；贴图自带的定向明暗经深色 tint 压平，仅保留边缘软度。
        private static readonly Color ContactShadowColor = new Color(0.03f, 0.03f, 0.035f, 1f);

        /// <summary>
        /// 脚下接触影放置入口。
        /// pPos：压印位置（世界坐标，身体中心口径；内部自动下压回脚底地面平面）；
        /// pSize：盘片横向尺寸（世界 tile 宽，椭圆压扁比由贴图内建）；
        /// pOpacity：阴影不透明度（0~1，深色半透明）；pFollow：可选跟随单位（null 则静态压印）；
        /// pLife：寿命（秒）；返回粒子句柄，对象池未取到时为 null。
        /// 层级 FxLayer.Ground、低 order、Normal 普通混合（不叠加法）；
        /// 跟随口径对齐既有贴地环（Stepped 0.62），纵向按 ContactShadowGroundDrop 下压至脚底平面。
        /// </summary>
        public static CombatFxParticle ContactShadow(Vector2 pPos, float pSize,
            float pOpacity = ContactShadowDefaultAlpha, Actor pFollow = null, float pLife = ContactShadowDefaultLife)
        {
            Sprite disc = CombatFxArt.AtomGroundDisc;
            if (disc == null || pSize <= 0f) return null;

            // #429 脚下下压：身体中心口径位置回落至脚底地面平面。
            // 下压量按单位体型 scale 比例化（对齐 CombatStatusFx 0.17*scale 先例，UnitScale 口径）；
            // 静态压印无单位参照，scale 回落 1，保持基准常量。
            float dropScale = pFollow != null ? AbilityFx.UnitScale(pFollow) : 1f;
            float drop = ContactShadowGroundDrop * dropScale;

            // px 口径对齐 FxEase.PxFor：按贴图设计宽折算，pSize 即世界 tile 宽。
            float px = 1f / Mathf.Max(1f, disc.rect.width);
            Vector2 stamp = new Vector2(pPos.x, pPos.y - drop);
            CombatFxParticle p = CombatFxCore.Spawn(disc, stamp, px, pLife, FxLayer.Ground, ContactShadowOrder);
            if (p == null) return null;

            p.Blend(FxBlend.Normal);

            float alpha = Mathf.Clamp01(pOpacity);
            Color tint = new Color(ContactShadowColor.r, ContactShadowColor.g, ContactShadowColor.b, alpha);
            p.Color(tint, tint);
            p.Sized(pSize, pSize);

            if (pFollow != null)
            {
                p.FollowActor = pFollow;
                p.FollowOffset = new Vector2(0f, -drop);
                p.Stepped(0.62f);
            }
            return p;
        }
    }
}
