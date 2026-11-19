// ============================================================
// 文件: Code/Combat/Fx/Ambience/ResidueDirector.cs
// 归属: CombatFx（大招残留余韵）
// 职责: 按残留类型在锚点生成收束后的余韵——可走粒子场的先接粒子场；
//       依赖地形染色的类型在 Tile 染色 API 核实前留 TODO，不臆造调用。
// ============================================================
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class ResidueDirector
    {
        /// <summary>在指定点生成一类残留。</summary>
        public static void Spawn(ResidueKind kind, Vector2 point, Color color, int tier)
        {
            switch (kind)
            {
                case ResidueKind.EmbersFalling:
                    SpawnEmbers(point, color);
                    break;
                case ResidueKind.SigilEcho:
                    SpawnSigilEcho(point, color);
                    break;
                case ResidueKind.ScorchedEarth:
                case ResidueKind.FrostField:
                    // TODO(反编译核实): 地形 / Tile 染色 API 确认后，在此蔓延焦土 / 霜面。
                    break;
            }
        }

        /// <summary>空中余烬缓慢飘落（有限寿命粒子场）。</summary>
        private static void SpawnEmbers(Vector2 point, Color color)
        {
            var profile = ParticleFieldProfile.For(ParticleFieldKind.FallingAsh)
                .WithLife(1.8f)
                .WithFieldLife(3.5f)
                .WithRadius(2.5f);
            ParticleFieldDirector.AttachPoint(point, profile, color);
        }

        /// <summary>地面法阵残影：一圈法环缓慢扩大后淡出。</summary>
        private static void SpawnSigilEcho(Vector2 point, Color color)
        {
            Sprite ring = CombatFxArt.Rings != null && CombatFxArt.Rings.Length > 1
                ? CombatFxArt.Rings[1] : CombatFxArt.White;
            if (ring == null) return;

            Color clear = new Color(color.r, color.g, color.b, 0f);
            FxEase.Ring(ring, point, 0.1f, 2.5f, FxLayer.Ground, 11,
                new Color(color.r, color.g, color.b, 0.35f), 1.6f, 2.4f);
        }
    }
}
