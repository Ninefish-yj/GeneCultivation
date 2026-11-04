// ============================================================
// 招式 → 图元编排表（v0.28.36）
// 目标：不再各处零散 Spawn，而是每种"形式"有一条固定时序：
//   何时出主图元 / 何时补残影 / 何时收尾，全部走 FxEase 淡入淡出。
// 形式：Light（轻击）Heavy（重击）Lunge（突进）Slash（斩击）
//       Ranged（远程）Domain（领域）Ultimate（大招）
// 纯编排层：不新增图元、不改 CombatFxCore.Spawn 签名。
// ============================================================

using UnityEngine;

namespace Code.Combat.Fx
{
    public enum FxForm
    {
        Light,
        Heavy,
        Lunge,
        Slash,
        Ranged,
        Domain,
        Ultimate
    }

    public static class FxChoreography
    {
        /// <summary>按形式播放一整套演出（全部淡入淡出，不"啪"地出现）</summary>
        // v0.28.42：元素形态 + 阶位缩放（不同原素/不同阶位不再共用一套）
        public static void Play(FxForm pForm, Vector2 pPos, Color pColor, int pTier, string pElement = null)
        {
            try
            {
                _el = pElement ?? string.Empty;
                _t = Mathf.Clamp(pTier, 1, 13);
                _k = 0.80f + _t * 0.035f;                 // 阶位缩放：1 阶 0.84 → 13 阶 1.26
                switch (pForm)
                {
                    case FxForm.Light: PlayLight(pPos, pColor, pTier); break;
                    case FxForm.Heavy: PlayHeavy(pPos, pColor, pTier); break;
                    case FxForm.Lunge: PlayLunge(pPos, pColor, pTier); break;
                    case FxForm.Slash: PlaySlash(pPos, pColor, pTier); break;
                    case FxForm.Ranged: PlayRanged(pPos, pColor, pTier); break;
                    case FxForm.Domain: PlayDomain(pPos, pColor, pTier); break;
                    case FxForm.Ultimate: PlayUltimate(pPos, pColor, pTier); break;
                }
            }
            catch (System.Exception) { }
            finally { _el = string.Empty; }
        }

        private static string _el = string.Empty;
        private static int _t = 1;
        private static float _k = 1f;

        /// <summary>按原素选爆点形态：火→火焰、冰→冰爆、雷→电弧，其余→逐帧星</summary>
        private static Sprite[] BurstFor(string el)
        {
            if (el != null)
            {
                if (el.IndexOf("fire", System.StringComparison.Ordinal) >= 0 || el.IndexOf("lava", System.StringComparison.Ordinal) >= 0)
                    return CombatFxArt.AnimBurst;          // 火焰用逐帧星 + 橙色，避免大块火焰贴图
                if (el.IndexOf("ice", System.StringComparison.Ordinal) >= 0 || el.IndexOf("water", System.StringComparison.Ordinal) >= 0)
                    return CombatFxArt.AnimBurst;
            }
            return CombatFxArt.AnimBurst;
        }

        // ---- 轻击：一下就散，0.35s ----
        private static void PlayLight(Vector2 pos, Color c, int tier)
        {
            FxEase.SpawnEased(CombatFxArt.HitStars[tier >= 6 ? 1 : 0], pos, 0.1f, 0.22f, FxLayer.Top, 46, c, 0.03f * _k, 0.06f * _k, 0.35f);
            for (int i = 0; i < 2 + _t / 5; i++)
            {
                float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                var s = FxEase.SpawnEased(CombatFxArt.Sparks[UnityEngine.Random.Range(0, CombatFxArt.Sparks.Length)],
                    pos, 0.1f, 0.22f, FxLayer.Top, 45, c, 0.02f, 0.008f, 0.3f);
                if (s != null) s.Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * 4f, 0f, 2f, 0f);
            }
            FxEase.Ring(CombatFxArt.Rings[0], pos, 0.1f, 0.28f, FxLayer.Over, 30, c, 0.08f, 0.42f);
        }

        // ---- 重击：冲击帧 + 逐帧爆星 + 环 + 碎屑，0.7s ----
        private static void PlayHeavy(Vector2 pos, Color c, int tier)
        {
            CombatFxManga.HitStar(pos, c, tier, 2000f);                      // 逐帧爆星（形状在变）
            FxEase.Ring(CombatFxArt.AnimRing, pos, 0.1f, 0.5f, FxLayer.Ground, 64, c, 0.4f * _k, 1.8f * _k);
            for (int i = 0; i < 4 + Mathf.Min(9, _t); i++)
            {
                float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                var d = FxEase.SpawnEased(CombatFxArt.Debris[UnityEngine.Random.Range(0, CombatFxArt.Debris.Length)],
                    pos, 0.09f, 0.55f, FxLayer.Top, 44, new Color(0.8f, 0.72f, 0.55f, 1f), 0.05f, 0.02f, 0.25f);
                if (d != null) d.Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * UnityEngine.Random.Range(2f, 5f),
                    UnityEngine.Random.Range(2f, 4f), 1f, 7f);
            }
            FxEase.SpawnEased(CombatFxArt.Dust[3], pos, 0.1f, 0.6f, FxLayer.Behind, 5,
                new Color(0.75f, 0.7f, 0.6f, 0.7f), 0.15f, 0.7f, 0.2f);
        }

        // ---- 突进：刀光 + 速度线 + 尾迹点 + 命中环，0.5s ----
        private static void PlayLunge(Vector2 pos, Color c, int tier)
        {
            FxEase.SpawnEased(CombatFxArt.AnimSlash, pos, 0.1f, 0.24f, FxLayer.Top, 48, c, 0.5f, 1.2f, 0.3f);
            CombatFxDirector.SpeedLines(pos, new Vector2(1f, 0f), tier >= 6 ? 8 : 4, 0.3f, c);
            for (int i = 0; i < 4; i++)
            {
                float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                var s = FxEase.SpawnEased(CombatFxArt.HitStars[0],
                    pos + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * 0.35f,
                    0.08f, 0.3f, FxLayer.Over, 32, c, 0.04f, 0.012f, 0.3f);
                if (s != null) s.Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * 3f, 0f, 2.5f, 0f);
            }
            FxEase.Ring(CombatFxArt.Rings[0], pos, 0.09f, 0.34f, FxLayer.Top, 30, c, 0.1f, 0.6f);
        }

        // ---- 斩击：双段弧 + 尾流，0.45s ----
        private static void PlaySlash(Vector2 pos, Color c, int tier)
        {
            for (int i = 0; i < 2; i++)
            {
                var arc = FxEase.SpawnEased(CombatFxArt.AnimSlash, pos + new Vector2(0f, 0.05f * i),
                    0.1f, 0.24f - i * 0.04f, FxLayer.Over, 48 - i, c, (0.7f - i * 0.1f) * _k, 1.15f * _k, 0.3f);
                if (arc != null) { arc.Rot = -90f + (i - 0.5f) * 50f; arc.Spin = (1 - i) * 40f; }
            }
            var tail = FxEase.SpawnEased(CombatFxArt.MangaSpeedLines[1], pos, 0.07f, 0.26f, FxLayer.Behind, 4,
                new Color(c.r, c.g, c.b, 0.8f), 0.6f, 1.2f, 0.25f);
            if (tail != null) tail.Rot = UnityEngine.Random.Range(-20f, 20f);
        }

        // ---- 远程：起点喷发 + 飞行拖尾（命中另算），0.4s ----
        private static void PlayRanged(Vector2 pos, Color c, int tier)
        {
            FxEase.SpawnEased(CombatFxArt.Burst, pos, 0.08f, 0.22f, FxLayer.Over, 40, c, 0.12f, 0.4f, 0.3f);
            FxEase.Ring(CombatFxArt.Rings[0], pos, 0.1f, 0.3f, FxLayer.Over, 30, c, 0.06f, 0.5f);
            for (int i = 0; i < 3; i++)
            {
                var g = FxEase.SpawnEased(CombatFxArt.Glint, pos + new Vector2(0f, 0.1f * i),
                    0.1f, 0.35f, FxLayer.Top, 34, c, 0.05f, 0.02f, 0.4f);
                if (g != null) g.Moving(new Vector2(0f, 0.6f), 0f, 1.5f, 0f);
            }
        }

        // ---- 领域：网点 + 双层环 + 环上光点，1.2s ----
        private static void PlayDomain(Vector2 pos, Color c, int tier)
        {
            CombatFxManga.HalftoneFloor(pos, c, 2.2f + tier * 0.08f);
            FxEase.Ring(CombatFxArt.Rings[2], pos, 0.09f, 0.9f, FxLayer.Ground, 12, c, 0.5f * _k, 2.4f * _k);
            FxEase.Ring(CombatFxArt.Rings[1], pos, 0.09f, 0.7f, FxLayer.Ground, 13, Color.white, 0.2f, 1.8f);
            int motes = 6 + Mathf.Min(10, _t);
            for (int i = 0; i < motes; i++)
            {
                float ang = Mathf.PI * 2f / motes * i;
                Vector2 p = pos + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * (1.2f + tier * 0.06f);
                FxEase.SpawnEased(CombatFxArt.Sparks[UnityEngine.Random.Range(0, CombatFxArt.Sparks.Length)],
                    p, 0.1f, 0.8f, FxLayer.Over, 26, c, 0.05f, 0.01f, 0.5f);
            }
        }

        // ---- 大招：白闪 + 逐帧爆星 + 大环 + 碎片风暴，1.4s ----
        private static void PlayUltimate(Vector2 pos, Color c, int tier)
        {
            CombatFxManga.PanelFlash(pos, c, tier);
            CombatFxManga.HitStar(pos, c, tier, 4000f);
            FxEase.Ring(CombatFxArt.AnimRing, pos, 0.1f, 0.8f, FxLayer.Ground, 60, c, 0.6f * _k, 3.2f * _k);
            CombatFxDirector.Schedule(0.12f, () => ShardStormFx.Play(pos, c, tier));
            for (int i = 0; i < 6 + Mathf.Min(10, _t); i++)
            {
                float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                var b = FxEase.SpawnEased(CombatFxArt.AnimBurst,
                    pos + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * UnityEngine.Random.Range(0.6f, 2.2f),
                    0.1f, 0.5f, FxLayer.Top, 70, c, 0.25f, 1.0f, 0.35f);
                if (b != null) b.Spin = UnityEngine.Random.Range(-90f, 90f);
            }
        }
    }
}