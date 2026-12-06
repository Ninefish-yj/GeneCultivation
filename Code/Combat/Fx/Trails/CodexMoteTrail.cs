
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 随身超能粒子轨迹（#496）：旧 1188 条目图元不再作招式爆发主素材，改作「该单位所持超能」的小号粒子，
    /// 随单位移动持续洒落、上浮淡出，读成一条稀疏的术法痕迹。
    /// 节流：每 0.6s 扫一次，单次最多 24 个单位、每单位 1 颗，仅屏内可见单位。
    /// </summary>
    internal static class CodexMoteTrail
    {
        private const float SweepEvery = 0.6f;
        private const int MaxPerSweep = 24;
        private const int MaxScan = 400;
        private const float MoteScale = 0.11f;

        private static float _nextSweep;

        internal static void Tick()
        {
            try
            {
                float now = Time.unscaledTime;
                if (now < _nextSweep) return;
                _nextSweep = now + SweepEvery;

                if (!Code.Core.PerfGovernor.FxAllowed) return;
                if (Code.Core.AnnualTickManager.IsHighSpeed) return;
                if (World.world == null || World.world.units == null) return;

                var alive = World.world.units.units_only_alive;
                if (alive == null || alive.Count == 0) return;

                int emitted = 0;
                int scanned = 0;
                for (int i = 0; i < alive.Count; i++)
                {
                    if (++scanned > MaxScan || emitted >= MaxPerSweep) break;
                    Actor a = alive[i];
                    if (a == null || !a.isAlive()) continue;

                    AbilityCodexEntry entry = AbilityCodexIdentity.Get(a);
                    if (entry == null) continue;

                    Vector2 at = a.current_position;
                    if (!CombatFxCore.OnScreen(at, 2f)) continue;

                    int stage = Mathf.Clamp(AbilityCodexStages.StageOf(a), 1, 3);
                    CodexStageFx spec = AbilityCodexFxSpecs.Of(entry.Id, stage);
                    if (spec == null) continue;

                    Sprite art = AbilityCodexArt.TryResolve(spec.Art);
                    if (art == null) continue;

                    Color tint = spec.Tint;
                    Vector2 jitter = new Vector2(Random.Range(-0.28f, 0.28f), Random.Range(-0.1f, 0.2f));
                    var p = CombatFxCore.Spawn(art, at + jitter, 0.1f,
                        Random.Range(0.55f, 0.9f), FxLayer.Top, 21);
                    if (p == null) continue;

                    float size = MoteScale * (0.75f + 0.12f * stage);
                    p.Sized(size, size * 0.35f);
                    p.Color(new Color(tint.r, tint.g, tint.b, 0f),
                            new Color(tint.r, tint.g, tint.b, 0.55f),
                            new Color(tint.r, tint.g, tint.b, 0f));
                    p.Moving(new Vector2(Random.Range(-0.12f, 0.12f), 0f), Random.Range(0.28f, 0.5f), 0.8f, 0f);
                    p.Spin = Random.Range(-40f, 40f);
                    emitted++;
                }
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[CodexMote] " + e.Message);
            }
        }

        internal static void Clear()
        {
            _nextSweep = 0f;
        }
    }
}
