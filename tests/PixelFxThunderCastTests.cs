#if UNIT_TESTS
using System.Collections.Generic;
using Code.Combat.Fx.PixelFx;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests
{
    public sealed class PixelFxThunderCastTests
    {
        [Fact]
        public void AllExpandedThunderTechniquesUseTheirActualCastAnchor()
        {
            var bySource = new HashSet<string>();
            var effects = new HashSet<string>();
            int count = 0;
            foreach (var row in TechniqueRoster.All)
            {
                if (!PxTechniqueTable.RowsThunderFire.ContainsKey(row.Id)) continue;
                if (AbilityCodexBranches.BranchIdOf(AbilityCodexDb.Get(row.RequireEntryId)) != "thunder") continue;
                Assert.True(PxTechniqueTable.TryGet(row.Id, out var layers));
                var layer = Assert.Single(layers);
                Assert.StartsWith("px-tech-volt-", layer.Fx);
                bool self = row.EffectKind == AbilityEffectKind.Buff || row.EffectKind == AbilityEffectKind.Move;
                Assert.Equal(self ? PxAnchor.Self : row.Pattern == AbilityFxPattern.Field ? PxAnchor.Ground : PxAnchor.Target,
                    layer.Anchor);
                Assert.True(bySource.Add(row.RequireEntryId + "/" + layer.Fx), row.Id);
                effects.Add(layer.Fx);
                count++;
            }
            Assert.Equal(444, count);
            Assert.Equal(61, effects.Count);
        }

        [Theory]
        [InlineData("tq_zhulei_julei", "Dart")]
        [InlineData("tq_zhulei_qulei", "Wave")]
        [InlineData("tq_zhulei_wanlei", "Summon")]
        [InlineData("tq_tf_418_1", "Wave")]
        [InlineData("tq_tf_418_2", "Chain")]
        [InlineData("tq_tf_418_3", "Mark")]
        [InlineData("tq_tf_418_4", "Slash")]
        [InlineData("tq_tf_418_5", "Guard")]
        public void ShapeMatchesAttack(string id, string shape)
        {
            Assert.True(PxTechniqueTable.TryGet(id, out var layers));
            Assert.StartsWith("px-tech-volt-" + shape + "-", Assert.Single(layers).Fx);
        }

        [Fact]
        public void ShapesDrawDistinctSilhouettesAndFadeAtEnd()
        {
            var seen = new HashSet<ulong>();
            foreach (string shape in new[] { "Slash", "Dart", "Wave", "Chain", "Burst", "Bind",
                "Guard", "Step", "Beam", "Fissure", "Summon", "Storm", "Mark" })
            {
                string id = "px-tech-volt-" + shape + "-2";
                var meta = PxEffects.MetaOf(id);
                var fx = PxEffects.Create(id);
                var frame = new PxFrame(meta.W, meta.H);
                var p = new PxPainter(frame);
                p.Place(meta.Ox, meta.Oy);
                fx.Update(0.38f);
                fx.DrawBack(p);
                fx.Draw(p);
                int count = 0;
                ulong silhouette = 0;
                for (int i = 0; i < frame.Color.Length; i++)
                {
                    if (frame.Color[i] == 0) continue;
                    silhouette = unchecked(silhouette * 31 + (ulong)i);
                    count++;
                }
                Assert.True(count > 20, shape);
                Assert.True(seen.Add(silhouette), shape);
                frame.Clear();
                fx.Update(meta.Duration);
                fx.DrawBack(p);
                fx.Draw(p);
                Assert.DoesNotContain(frame.Color, pixel => pixel != 0);
                Assert.DoesNotContain(frame.Light, pixel => pixel != 0);
            }
        }
    }
}
#endif
