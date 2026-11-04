// ============================================================
// 招式 → 图元编排表（v0.28.43：四阶四套专属流程）
//   Band 0 = 1-3 阶（微醒）：克制，2~3 个图元
//   Band 1 = 4-7 阶（觉醒）：加环 + 速度线
//   Band 2 = 8-10 阶（蜕变）：加碎裂 + 网点 + 冻结感
//   Band 3 = 11-13 阶（升华）：加白闪/集中线 + 碎片风暴 + 光束
// 每个形式在各档是"不同的组合"，不是同一套的缩放。
// ============================================================

using UnityEngine;

namespace Code.Combat.Fx
{
    public enum FxForm { Light, Heavy, Lunge, Slash, Ranged, Domain, Ultimate }

    public static class FxChoreography
    {
        private static int _band;
        private static int _tier;
        private static float _k;

        public static void Play(FxForm pForm, Vector2 pPos, Color pColor, int pTier, string pElement = null)
        {
            try
            {
                _tier = Mathf.Clamp(pTier, 1, 13);
                _band = _tier <= 3 ? 0 : _tier <= 7 ? 1 : _tier <= 10 ? 2 : 3;
                _k = 0.85f + _tier * 0.03f;
                switch (pForm)
                {
                    case FxForm.Light: Light(pPos, pColor); break;
                    case FxForm.Heavy: Heavy(pPos, pColor); break;
                    case FxForm.Lunge: Lunge(pPos, pColor); break;
                    case FxForm.Slash: Slash(pPos, pColor); break;
                    case FxForm.Ranged: Ranged(pPos, pColor); break;
                    case FxForm.Domain: Domain(pPos, pColor); break;
                    case FxForm.Ultimate: Ultimate(pPos, pColor); break;
                }
            }
            catch (System.Exception) { }
        }

        // ---------- 通用积木 ----------
        private static void Spark(Vector2 pos, Color c, int n, float speed)
        {
            for (int i = 0; i < n; i++)
            {
                float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                var s = FxEase.SpawnEased(CombatFxArt.Sparks[UnityEngine.Random.Range(0, CombatFxArt.Sparks.Length)],
                    pos, 0f, 0.28f, FxLayer.Top, 45, c, 0.022f * _k, 0.008f, 0.3f);
                if (s != null) s.Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * speed, 0f, 2.2f, 0f);
            }
        }

        private static void Debris(Vector2 pos, Color c, int n)
        {
            for (int i = 0; i < n; i++)
            {
                float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                var d = FxEase.SpawnEased(CombatFxArt.Debris[UnityEngine.Random.Range(0, CombatFxArt.Debris.Length)],
                    pos, 0f, 0.5f, FxLayer.Top, 44, new Color(c.r * 0.8f + 0.2f, c.g * 0.8f + 0.15f, c.b * 0.8f, 1f),
                    0.06f * _k, 0.025f, 0.25f);
                if (d != null) d.Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * UnityEngine.Random.Range(2f, 5f),
                    UnityEngine.Random.Range(2f, 4f), 1f, 7f);
            }
        }

        private static void RingAt(Vector2 pos, Color c, float from, float to, float life = 0.45f)
        {
            FxEase.Ring(CombatFxArt.AnimRing, pos, 0f, life, FxLayer.Ground, 60, c, from * _k, to * _k);
        }

        private static void BurstAt(Vector2 pos, Color c, float size)
        {
            var b = FxEase.SpawnEased(CombatFxArt.AnimBurst, pos, 0f, 0.28f, FxLayer.Top, 70, c, size * 0.55f, size * _k, 0.35f);
            if (b != null) b.Spin = UnityEngine.Random.Range(-40f, 40f);
        }

        // ---------- Light：轻击 ----------
        private static void Light(Vector2 pos, Color c)
        {
            if (_band == 0)
            {
                BurstAt(pos, c, 0.55f);
                Spark(pos, c, 2, 3.5f);
                return;
            }
            if (_band == 1)
            {
                BurstAt(pos, c, 0.7f);
                Spark(pos, c, 3, 4f);
                RingAt(pos, c, 0.15f, 0.55f, 0.3f);
                return;
            }
            if (_band == 2)
            {
                BurstAt(pos, c, 0.9f);
                Spark(pos, c, 4, 5f);
                RingAt(pos, c, 0.2f, 0.8f, 0.35f);
                CombatFxManga.Emphasis(pos, c, _tier);
                return;
            }
            // band 3
            CombatFxManga.PanelFlash(pos, c, _tier);
            BurstAt(pos, c, 1.1f);
            Spark(pos, c, 5, 6f);
            RingAt(pos, c, 0.25f, 1.0f, 0.4f);
            CombatFxManga.Emphasis(pos, c, _tier);
        }

        // ---------- Heavy：重击 ----------
        private static void Heavy(Vector2 pos, Color c)
        {
            if (_band == 0)
            {
                BurstAt(pos, c, 0.9f);
                Debris(pos, c, 3);
                return;
            }
            if (_band == 1)
            {
                BurstAt(pos, c, 1.2f);
                Debris(pos, c, 5);
                RingAt(pos, c, 0.3f, 1.2f, 0.45f);
                Spark(pos, c, 4, 6f);
                return;
            }
            if (_band == 2)
            {
                BurstAt(pos, c, 1.5f);
                Debris(pos, c, 7);
                RingAt(pos, c, 0.4f, 1.6f, 0.5f);
                CombatFxManga.Shatter(pos, c, 2.0f);
                CombatFxManga.HalftoneFloor(pos, c, 1.6f);
                return;
            }
            // band 3
            CombatFxManga.PanelFlash(pos, c, _tier);
            BurstAt(pos, c, 1.9f);
            Debris(pos, c, 9);
            RingAt(pos, c, 0.45f, 2.0f, 0.55f);
            CombatFxManga.Shatter(pos, c, 2.6f);
            CombatFxManga.Beam(pos, c, _tier);
        }

        // ---------- Lunge：突进 ----------
        private static void Lunge(Vector2 pos, Color c)
        {
            if (_band == 0)
            {
                FxEase.SpawnEased(CombatFxArt.AnimSlash, pos, 0f, 0.2f, FxLayer.Over, 48, c, 0.5f, 0.8f, 0.3f);
                return;
            }
            if (_band == 1)
            {
                FxEase.SpawnEased(CombatFxArt.AnimSlash, pos, 0f, 0.24f, FxLayer.Over, 48, c, 0.6f * _k, 1.0f * _k, 0.3f);
                CombatFxDirector.SpeedLines(pos, new Vector2(1f, 0f), 4, 0.28f, c);
                RingAt(pos, c, 0.12f, 0.6f, 0.3f);
                return;
            }
            if (_band == 2)
            {
                FxEase.SpawnEased(CombatFxArt.AnimSlash, pos, 0f, 0.26f, FxLayer.Over, 48, c, 0.7f * _k, 1.15f * _k, 0.3f);
                CombatFxDirector.SpeedLines(pos, new Vector2(1f, 0f), 6, 0.3f, c);
                RingAt(pos, c, 0.2f, 0.9f, 0.35f);
                Spark(pos, c, 4, 5f);
                return;
            }
            // band 3
            CombatFxManga.Swoosh(pos + new Vector2(-1.5f, 0f), pos, c);
            FxEase.SpawnEased(CombatFxArt.AnimSlash, pos, 0f, 0.28f, FxLayer.Over, 48, c, 0.8f * _k, 1.35f * _k, 0.3f);
            CombatFxDirector.SpeedLines(pos, new Vector2(1f, 0f), 8, 0.32f, c);
            RingAt(pos, c, 0.3f, 1.2f, 0.4f);
            BurstAt(pos, c, 1.2f);
        }

        // ---------- Slash：斩击 ----------
        private static void Slash(Vector2 pos, Color c)
        {
            int arcs = _band == 0 ? 1 : _band == 1 ? 2 : _band == 2 ? 2 : 3;
            for (int i = 0; i < arcs; i++)
            {
                var arc = FxEase.SpawnEased(CombatFxArt.AnimSlash, pos + new Vector2(0f, 0.06f * i),
                    0f, 0.24f - i * 0.03f, FxLayer.Over, 48 - i, c, (0.7f - i * 0.08f) * _k, (1.1f + i * 0.1f) * _k, 0.3f);
                if (arc != null) { arc.Rot = -90f + (i - 0.5f) * (24f + 12f * _band); arc.Spin = (1 - i) * 35f; }
            }
            if (_band >= 1)
            {
                var tail = FxEase.SpawnEased(CombatFxArt.MangaSpeedLines[1], pos, 0f, 0.26f, FxLayer.Behind, 4,
                    new Color(c.r, c.g, c.b, 0.75f), 0.7f * _k, 1.1f * _k, 0.25f);
                if (tail != null) tail.Rot = UnityEngine.Random.Range(-20f, 20f);
            }
            if (_band >= 2) CombatFxManga.HalftoneFloor(pos, c, 1.2f);
            if (_band == 3) CombatFxManga.Shatter(pos, c, 1.8f);
        }

        // ---------- Ranged：远程 ----------
        private static void Ranged(Vector2 pos, Color c)
        {
            FxEase.SpawnEased(CombatFxArt.Burst, pos, 0.08f, 0.22f, FxLayer.Over, 40, c, 0.10f * _k, 0.32f * _k, 0.3f);
            if (_band >= 1) RingAt(pos, c, 0.1f, 0.5f, 0.3f);
            if (_band >= 2)
            {
                for (int i = 0; i < 3; i++)
                {
                    var g = FxEase.SpawnEased(CombatFxArt.Glint, pos + new Vector2(0f, 0.12f * i),
                        0f, 0.35f, FxLayer.Top, 34, c, 0.05f, 0.02f, 0.4f);
                    if (g != null) g.Moving(new Vector2(0f, 0.7f), 0f, 1.5f, 0f);
                }
            }
            if (_band == 3) CombatFxManga.Beam(pos, c, _tier);
        }

        // ---------- Domain：领域 ----------
        private static void Domain(Vector2 pos, Color c)
        {
            CombatFxManga.HalftoneFloor(pos, c, (1.2f + _tier * 0.06f));
            RingAt(pos, c, 0.3f, 1.6f, 0.8f);
            if (_band >= 1) FxEase.Ring(CombatFxArt.Rings[1], pos, 0.09f, 0.7f, FxLayer.Ground, 13, Color.white, 0.2f, 1.1f);
            int motes = _band == 0 ? 4 : _band == 1 ? 7 : _band == 2 ? 10 : 13;
            for (int i = 0; i < motes; i++)
            {
                float ang = Mathf.PI * 2f / motes * i;
                Vector2 p = pos + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * (1.1f + _tier * 0.05f);
                FxEase.SpawnEased(CombatFxArt.Sparks[UnityEngine.Random.Range(0, CombatFxArt.Sparks.Length)],
                    p, 0f, 0.75f, FxLayer.Over, 26, c, 0.05f, 0.01f, 0.5f);
            }
            if (_band == 3) CombatFxManga.Beam(pos, c, _tier);
        }

        // ---------- Ultimate：大招 ----------
        private static void Ultimate(Vector2 pos, Color c)
        {
            if (_band == 0)
            {
                BurstAt(pos, c, 1.2f);
                RingAt(pos, c, 0.3f, 1.2f, 0.45f);
                Debris(pos, c, 4);
                return;
            }
            if (_band == 1)
            {
                CombatFxManga.HitStar(pos, c, _tier, 3000f);
                RingAt(pos, c, 0.4f, 1.8f, 0.55f);
                CombatFxDirector.Schedule(0.1f, () => ShardStormFx.Play(pos, c, _tier));
                return;
            }
            if (_band == 2)
            {
                CombatFxManga.PanelFlash(pos, c, _tier);
                CombatFxManga.HitStar(pos, c, _tier, 4000f);
                RingAt(pos, c, 0.5f, 2.4f, 0.65f);
                CombatFxManga.Shatter(pos, c, 2.4f);
                CombatFxDirector.Schedule(0.12f, () => ShardStormFx.Play(pos, c, _tier));
                CombatFxManga.HalftoneFloor(pos, c, 2.0f);
                return;
            }
            // band 3：全套
            CombatFxManga.PanelFlash(pos, c, _tier);
            CombatFxManga.HitStar(pos, c, _tier, 5000f);
            RingAt(pos, c, 0.6f, 3.0f, 0.8f);
            CombatFxManga.Shatter(pos, c, 3.0f);
            CombatFxDirector.Schedule(0.12f, () => ShardStormFx.Play(pos, c, _tier));
            CombatFxDirector.Schedule(0.22f, () => CombatFxManga.Beam(pos, c, _tier));
            CombatFxManga.HalftoneFloor(pos, c, 2.4f);
            CombatFxManga.Emphasis(pos, c, _tier);
        }
    }
}