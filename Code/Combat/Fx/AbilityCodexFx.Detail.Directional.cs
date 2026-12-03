using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class AbilityCodexFx
    {
        // ============================================================
        // 定向细节层门面（带方向参）
        //
        // 供 Beam/Projectile/Chain 来向偏置、Slash 刃向扇形、
        // Summon/Wave 上抛偏置复用。粒子设置逐字对齐既有全向门面
        // SparkBurst / DebrisBurst，仅把径向 2π 散射换成以 pDir
        // 为中线的扇形散布；旧全向门面保留兼容，不删不改。
        // ============================================================

        /// <summary>
        /// 定向火花：沿 pDir 中线 ±(pConeAngle/2) 扇形散布的菱形/条形小火花，
        /// 带重力与拖尾感。pDir 为零向量（≈0）时回落全向 2π。
        /// </summary>
        internal static void DirectionalSparkBurst(Vector2 pPos, Color pTint, float pScale, int pCount,
            Vector2 pDir, float pConeAngle, float pSpeed, float pLife, int pBaseOrder = 40)
        {
            Sprite[] sp = CombatFxArt.Sparks;
            if (sp == null || sp.Length == 0 || pCount <= 0) return;
            pConeAngle = Mathf.Max(0f, pConeAngle);
            Vector2 dir = ResolveFanDir(pDir, out bool omnidirectional);
            for (int i = 0; i < pCount; i++)
            {
                float ang = FanAngle(dir, pConeAngle, i, pCount, omnidirectional, true);
                Vector2 spread = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                Sprite s = sp[Random.Range(0, sp.Length)];
                CombatFxParticle p = CombatFxCore.Spawn(s, pPos, Px,
                    pLife * Random.Range(0.7f, 1.2f), FxLayer.Top, pBaseOrder + i);
                if (p == null) continue;
                p.Delay = Random.value * 0.03f;
                p.Sized(pScale * 0.06f, pScale * 0.014f);
                p.Moving(spread * pSpeed * Random.Range(0.7f, 1.3f), 0f, 2.6f, 6.5f);
                p.Color(new Color(1f, 1f, 1f, 0.95f), pTint, new Color(pTint.r, pTint.g, pTint.b, 0f));
                p.Spin = Random.Range(-300f, 300f);
                p.Blend(FxBlend.Additive);
                p.FaceVel = true;
            }
        }

        /// <summary>
        /// 定向碎屑：噪声碎屑沿受扇形约束的抛物线弹出、旋转、受重力下坠。
        /// pDir 为零向量（≈0）时回落全向 2π。
        /// </summary>
        internal static void DirectionalDebrisBurst(Vector2 pPos, Color pTint, float pScale, int pCount,
            Vector2 pDir, float pConeAngle, float pLife, int pBaseOrder = 42)
        {
            Sprite[] db = CombatFxArt.Debris;
            if (db == null || db.Length == 0 || pCount <= 0) return;
            pConeAngle = Mathf.Max(0f, pConeAngle);
            Vector2 dir = ResolveFanDir(pDir, out bool omnidirectional);
            for (int i = 0; i < pCount; i++)
            {
                float ang = FanAngle(dir, pConeAngle, i, pCount, omnidirectional, false);
                Vector2 spread = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                Sprite s = db[Random.Range(0, db.Length)];
                CombatFxParticle p = CombatFxCore.Spawn(s, pPos, Px,
                    pLife * Random.Range(0.8f, 1.3f), FxLayer.Over, pBaseOrder + i);
                if (p == null) continue;
                p.Delay = Random.value * 0.04f;
                p.Sized(pScale * 0.10f, pScale * 0.03f);
                p.Moving(spread * Random.Range(1.5f, 3.4f) * Mathf.Max(0.5f, pScale), 0f, 1.8f, 9f);
                ApplyFade(p, pTint, 0.8f, 0f);
                p.Spin = Random.Range(-200f, 200f);
            }
        }

        /// <summary>
        /// 解析扇形中线方向：归一化 pDir；零向量（sqrMagnitude 小于阈值）标记为全向回落。
        /// 阈值 1e-4 与调用方（Beam/Chain/Projectile/Slash 的 delta 退化判断）对齐，避免双阈值夹缝。
        /// </summary>
        private static Vector2 ResolveFanDir(Vector2 pDir, out bool pOmnidirectional)
        {
            if (pDir.sqrMagnitude < 1e-4f)
            {
                pOmnidirectional = true;
                return Vector2.zero;
            }
            pOmnidirectional = false;
            return pDir.normalized;
        }

        /// <summary>
        /// 取单粒子散布角。定向时以中线为基准在 ±(pConeAngle/2) 内随机；
        /// 全向回落时对齐旧门面：火花按序号均布加抖动，碎屑纯随机 2π。
        /// </summary>
        private static float FanAngle(Vector2 pDir, float pConeAngle, int pIndex, int pCount,
            bool pOmnidirectional, bool pEvenSpread)
        {
            if (pOmnidirectional)
            {
                return pEvenSpread
                    ? (pIndex / (float)pCount) * Mathf.PI * 2f + Random.value * 0.55f
                    : Random.value * Mathf.PI * 2f;
            }
            float mid = Mathf.Atan2(pDir.y, pDir.x);
            return mid + Random.Range(-pConeAngle * 0.5f, pConeAngle * 0.5f);
        }
    }
}
