
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class ShardStormFx
    {
        private static Sprite[] _shards;

        private static Sprite[] Shards
        {
            get
            {
                if (_shards == null || _shards.Length == 0) Build();
                return _shards;
            }
        }

        private static void Build()
        {
            var list = new Sprite[4];
            list[0] = Make(24, 24, (x, y) => ShardTri(x, y, 24, 24));
            list[1] = Make(10, 28, (x, y) => ShardNeedle(x, y, 10, 28));
            list[2] = Make(20, 20, (x, y) => ShardChunk(x, y, 20, 20));
            list[3] = Make(28, 14, (x, y) => ShardBlade(x, y, 28, 14));
            _shards = list;
        }

        private static Sprite Make(int w, int h, System.Func<int, int, float> pAlpha)
            => CombatFxArt.BuildSprite(w, h, pAlpha, 100f, FilterMode.Point);

        private static float ShardTri(int x, int y, int w, int h)
        {
            float nx = x / (float)(w - 1), ny = y / (float)(h - 1);
            float left = 0.15f + (0.5f - 0.15f) * ny;
            float right = 0.85f - (0.85f - 0.5f) * ny;
            if (ny < 0f || ny > 1f) return 0f;
            if (nx < left || nx > right) return 0f;
            float edge = Mathf.Min(nx - left, right - nx);
            if (Mathf.Abs(nx - 0.5f) < 0.04f) return 1f;
            return edge < 0.03f ? 1f : 0.72f;
        }

        private static float ShardNeedle(int x, int y, int w, int h)
        {
            float nx = Mathf.Abs(x / (float)(w - 1) - 0.5f) * 2f;
            float ny = y / (float)(h - 1);
            float halfW = 1f - ny;
            float body = nx < halfW ? 1f : 0f;
            if (body > 0f && nx > halfW - 0.25f) return 1f;
            return body * 0.8f;
        }

        private static float ShardChunk(int x, int y, int w, int h)
        {
            float nx = x / (float)(w - 1), ny = y / (float)(h - 1);
            float d = Mathf.Sqrt((nx - 0.5f) * (nx - 0.5f) + (ny - 0.5f) * (ny - 0.5f));
            float jag = 0.05f * Mathf.Sin(Mathf.Atan2(ny - 0.5f, nx - 0.5f) * 5f);
            if (d > 0.46f + jag) return 0f;
            if (d > 0.34f) return 1f;
            return 0.65f;
        }

        private static float ShardBlade(int x, int y, int w, int h)
        {
            float nx = x / (float)(w - 1), ny = y / (float)(h - 1);
            float curve = 0.5f + 0.18f * Mathf.Sin(nx * Mathf.PI);
            float dist = Mathf.Abs(ny - curve);
            float taper = 0.10f * (1f - Mathf.Abs(nx - 0.5f) * 1.4f);
            if (dist < taper) return Mathf.Abs(nx - 0.5f) < 0.06f ? 1f : 0.85f;
            return 0f;
        }

        public static void Play(Vector2 center, Color c, int tier)
        {
            try
            {
                if (!CombatFxCore.OnScreen(center, 1.5f)) return;
                int t = Mathf.Clamp(tier, 1, 13);
                int count = 10 + Mathf.Min(10, t);
                float radius = 2.2f + t * 0.12f;

                for (int i = 0; i < count; i++)
                {
                    float ang = Mathf.PI * 2f / count * i;
                    Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                    Vector2 start = center + dir * radius;

                    var sh = CombatFxCore.Spawn(Shards[UnityEngine.Random.Range(0, Shards.Length)],
                        start, 1f / 24f, 0.55f + UnityEngine.Random.Range(0f, 0.2f), FxLayer.Top, 88);
                    if (sh == null) continue;
                    sh.Rot = ang * Mathf.Rad2Deg + UnityEngine.Random.Range(-20f, 20f);
                    sh.Spin = UnityEngine.Random.Range(-160f, 160f);
                    sh.Color(new Color(1f, 1f, 1f, 0.95f), new Color(c.r, c.g, c.b, 0.85f))
                      .Sized(0.28f + t * 0.012f, 0.42f + t * 0.016f)
                      .Moving(dir * (3.2f + t * 0.1f) - dir * (7f + t * 0.35f), 0f, 2.2f, 0f);
                }

                try
                {
                    if (t >= 9) Code.Combat.DSTerrainDestruction.DestroyTerrain(center, radius * 1.15f, 0.3f,
                        Code.Combat.TerrainDestructionType.Generic, null, Code.Combat.DestructionShape.Spokes);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                CombatFxDirector.Schedule(0.42f, () =>
                {
                    try
                    {
                        for (int i = 0; i < 6 + Mathf.Min(6, t); i++)
                        {
                            float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                            Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                            var p = CombatFxCore.Spawn(Shards[1], center, 1f / 10f, 0.5f, FxLayer.Top, 90);
                            if (p == null) continue;
                            p.Rot = ang * Mathf.Rad2Deg;
                            p.Color(new Color(1f, 1f, 1f, 0.9f), new Color(c.r, c.g, c.b, 0f))
                             .Sized(0.3f, 0.16f)
                             .Moving(dir * UnityEngine.Random.Range(6f, 12f), 0f, 3.5f, 0f);
                        }
                    }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                });
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }
}