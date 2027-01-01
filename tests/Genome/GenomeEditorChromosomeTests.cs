#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.Linq;
using Code.Realm.Genome;
using Xunit;

namespace GeneCultivation.Tests.Genome
{
    public sealed class GenomeEditorChromosomeTests : IDisposable
    {
        private readonly GeneEditor _editor = new GeneEditor();
        private readonly List<GenomeChromosome> _chromosomes = new List<GenomeChromosome>();

        public GenomeEditorChromosomeTests()
        {
            for (int i = 0; i < 2; i++)
                _chromosomes.Add(GenomeLayoutCore.FromVanillaShape(GenomeDef.VanillaMedium, 24, new[] { 3 }, new[] { 1 }));
            _chromosomes[0].SetLocusGene(0, "first_start");
            _chromosomes[0].SetLocusGene(7, "first_seven");
            GenomeEditorSession.CurrentNucleus = new TestNucleus(_chromosomes);
            _editor.loadChromosomes(true);
        }

        public void Dispose() => GenomeEditorSession.CurrentNucleus = null;

        [Fact]
        public void ClickEmptyChild_SelectsSecondChromosomeSlotWithoutWritingUntilGeneChosen()
        {
            _editor._pool_elements_chromosomes.Items[1].Click();
            var target = _editor._pool_elements_loci.Items.Single(x => x.locus_index == 7);
            int writes = GenomeEditorSync.Writes;
            target._gene_button.Press();
            Assert.Same(target, _editor._selected_locus);
            Assert.Null(GenomeEditorLocusSelection.SelectedButton(_editor));
            Assert.Equal(writes, GenomeEditorSync.Writes);

            var gene = new GeneAsset("chosen");
            _editor._dictionary_gene_buttons[gene] = new GeneButton();
            GenomeBridge_ClickGeneAsset.Prefix(_editor, gene);
            Assert.Same(_editor._dictionary_gene_buttons[gene], GenomeEditorLocusSelection.SelectedButton(_editor));
            Assert.Equal("chosen", _chromosomes[1].Loci[7].GeneId);
            Assert.Equal("first_seven", _chromosomes[0].Loci[7].GeneId);
            Assert.Equal(writes + 1, GenomeEditorSync.Writes);

            var next = _editor._pool_elements_loci.Items.Single(x => x.locus_index == 9);
            next.Press();
            Assert.Same(next, _editor._selected_locus);
            Assert.Null(GenomeEditorLocusSelection.SelectedButton(_editor));
        }

        [Fact]
        public void PooledEmptySlots_DoNotAccumulateListenersOrEnableSpecialSlots()
        {
            for (int i = 0; i < 4; i++)
                _editor.clickChromosome(_chromosomes[i % 2]);
            var selected = _editor._selected_locus;
            foreach (int index in new[] { 1, 3 })
            {
                var blocked = _editor._pool_elements_loci.Items.Single(x => x.locus_index == index);
                blocked.Press();
                blocked._gene_button.Press();
                Assert.Same(selected, _editor._selected_locus);
            }
            var empty = _editor._pool_elements_loci.Items.Single(x => x.locus_index == 7);
            int calls = _editor.Selections;
            empty._gene_button.Press();
            Assert.Equal(calls + 1, _editor.Selections);
            _editor.clickChromosome(_chromosomes[0]);
            var occupied = _editor._pool_elements_loci.Items.Single(x => x.locus_index == 7);
            Assert.False(occupied._gene_button.HasExtraListener);
        }

        [Fact]
        public void StaleEmptyClick_CannotSelectAnotherChromosome()
        {
            var selected = _editor._selected_locus;
            var empty = _editor._pool_elements_loci.Items.Single(x => x.locus_index == 9);
            empty._chromosome = _chromosomes[1];
            Assert.Throws<InvalidOperationException>(() => empty._gene_button.Press());
            Assert.Same(selected, _editor._selected_locus);
        }

        [Fact]
        public void RepeatedEdits_KeepSecondChromosomeAndLocus_WhenPoolOrderChanges()
        {
            Assert.Same(_chromosomes[0], _editor._selected_chromosome);
            var firstBefore = _chromosomes[0].Loci.ToArray();
            _editor._pool_elements_chromosomes.Items[1].Click();
            _editor.selectLocus(_editor._pool_elements_loci.Items.Single(x => x.locus_index == 7));
            foreach (string gene in new[] { "second_a", "second_b" })
            {
                var oldButton = _editor._selected_locus;
                Assert.False(GenomeBridge_ClickGeneAsset.Prefix(_editor, new GeneAsset(gene)));
                Assert.Same(_chromosomes[1], _editor._selected_chromosome);
                Assert.NotSame(oldButton, _editor._selected_locus);
                Assert.Equal(7, _editor._selected_locus.locus_index);
                Assert.Same(_chromosomes[1], _editor._selected_locus._chromosome);
                Assert.Equal(Color.gray, _editor._pool_elements_chromosomes.Items[0].color);
                Assert.Equal(Color.white, _editor._pool_elements_chromosomes.Items[1].color);
                var reloaded = GenomeCodec.DecodeNucleus(GenomeEditorSync.Saved);
                Assert.Equal(firstBefore, reloaded[0].Loci);
                Assert.True(reloaded[1].Loci[0].IsEmpty);
                Assert.Equal(gene, reloaded[1].Loci[7].GeneId);
            }
        }

        [Fact]
        public void DropAndSwapOnSecondChromosome_WriteOnceAndKeepTheDropTarget()
        {
            _editor._pool_elements_chromosomes.Items[1].Click();
            var chrom = _chromosomes[1];
            void Select(int index) =>
                _editor.selectLocus(_editor._pool_elements_loci.Items.Single(x => x.locus_index == index));

            Select(7);
            GenomeBridge_ClickGeneAsset.ApplyDrop(_editor, new GeneAsset("a"), -1);
            Select(9);
            GenomeBridge_ClickGeneAsset.ApplyDrop(_editor, new GeneAsset("b"), -1);
            int before = GenomeEditorSync.Writes;
            GenomeBridge_ClickGeneAsset.ApplyDrop(_editor, chrom.getGene(7), 7);
            var saved = GenomeCodec.DecodeNucleus(GenomeEditorSync.Saved);
            Assert.Equal(before + 1, GenomeEditorSync.Writes);
            Assert.Equal("first_seven", saved[0].Loci[7].GeneId);
            Assert.True(saved[0].Loci[9].IsEmpty);
            Assert.Equal("b", saved[1].Loci[7].GeneId);
            Assert.Equal("a", saved[1].Loci[9].GeneId);
            Assert.Same(chrom, _editor._selected_chromosome);
            Assert.Equal(9, _editor._selected_locus.locus_index);
        }

        [Fact]
        public void StaleDragSource_DoesNotOverwriteEitherLocus()
        {
            var chrom = _chromosomes[0];
            Assert.Throws<InvalidOperationException>(() =>
                GenomeBridge_ClickGeneAsset.ApplyDrop(_editor, new GeneAsset("stale"), 7));
            Assert.Equal("first_start", chrom.Loci[0].GeneId);
            Assert.Equal("first_seven", chrom.Loci[7].GeneId);
        }

        [Fact]
        public void StaleLocusFromAnotherChromosome_CannotWrite()
        {
            _editor._selected_locus._chromosome = _chromosomes[1];
            Assert.Throws<InvalidOperationException>(() =>
                GenomeBridge_ClickGeneAsset.Prefix(_editor, new GeneAsset("wrong")));
            Assert.Equal("first_start", _chromosomes[0].Loci[0].GeneId);
            Assert.True(_chromosomes[1].Loci[0].IsEmpty);
        }

        [Fact]
        public void OutsideModSession_LeavesVanillaEditorInControl()
        {
            GenomeEditorSession.CurrentNucleus = null;
            Assert.True(GenomeBridge_LoadChromosomes.Prefix(_editor, true));
            Assert.True(GenomeBridge_ClickGeneAsset.Prefix(_editor, new GeneAsset("vanilla")));
            Assert.True(GenomeBridge_ChromosomeUpdated.Prefix(_editor));
        }
    }
}

// 直接执行生产代码中的三个 Harmony 前缀。测试替身只提供原版控件、回调和存档边界。
namespace Code.Realm.Genome
{
    internal enum Color { white, gray }
    internal record GeneAsset(string Id)
    {
        public bool isAvailable() => true;
        public bool is_empty => string.IsNullOrEmpty(Id);
        public bool can_drop_and_grab => !is_empty;
    }
    internal record TestNucleus(List<GenomeChromosome> chromosomes);
    internal static class GenomeEditorSession
    {
        public static TestNucleus CurrentNucleus;
        public static bool IsActive => CurrentNucleus != null;
        public static readonly Actor TargetActor = new Actor();
    }
    internal static class GenomeEditorSync
    {
        public static string Saved;
        public static int Writes;
        public static void PersistCurrentNucleus(Actor actor, TestNucleus nucleus)
        {
            Writes++;
            Saved = GenomeCodec.EncodeNucleus(nucleus.chromosomes);
        }
    }
    internal static class GenomeBridgeDiag { public static string P3Diag; }
    public static partial class GenomeBridge_ClickGeneAsset
    {
        internal static void NotifySpecialLocusForbidden() => throw new InvalidOperationException();
    }
    public partial class GenomeChromosome
    {
        internal bool canAddToLocus(int index) => GenomeLayoutCore.CanPlaceAt(this, index);
        private readonly Dictionary<int, GeneAsset> _assets = new();
        internal GeneAsset getGene(int index) => _assets.TryGetValue(index, out var gene)
            ? gene : _assets[index] = new GeneAsset(Loci[index].GeneId);
        internal void setGene(GeneAsset gene, int index)
        {
            _assets[index] = gene;
            SetLocusGene(index, gene.Id);
        }
        internal void setDirty() { }
        internal void recalculate() { }
    }
    internal sealed class GameObject
    {
        public GeneEditor Editor;
        public LocusElement Locus;
        public T GetComponentInParent<T>() where T : class => Locus as T ?? Editor as T;
    }
    internal class GeneButton
    {
        public GameObject Sender;
        protected Action<GameObject> Listener;
        public bool HasExtraListener => Listener != null;
        public void addClickAction(Action<GameObject> action) => Listener += action;
        public void removeClickAction(Action<GameObject> action) => Listener -= action;
        public void Press() => Listener?.Invoke(Sender);
    }
    internal sealed class LocusElement : GeneButton
    {
        public LocusElement image => this;
        public LocusElement gameObject => this;
        public readonly GeneButton _gene_button = new GeneButton();
        public GeneAsset getGeneAsset() => _chromosome.getGene(locus_index);
        public bool canAddGene() => _chromosome.canAddToLocus(locus_index);
        public void Show(GeneEditor editor)
        {
            Listener = null;
            Sender = _gene_button.Sender = new GameObject { Locus = this, Editor = editor };
            GenomeEditorLocusSelection.Bind(this);
        }
        public bool activeSelf = true;
        public Color color;
        public GenomeChromosome _chromosome;
        public int locus_index;
        public Action Click;
        public void show(GenomeChromosome chromosome, Action<GenomeChromosome> click)
            => Click = () => click(chromosome);
    }
    internal sealed class TestPool
    {
        public readonly List<LocusElement> Items = new List<LocusElement>();
        private int _next;
        public void clear()
        {
            Items.Reverse();
            foreach (var item in Items) item.activeSelf = false;
            _next = 0;
        }
        public LocusElement getNext()
        {
            if (_next == Items.Count) Items.Add(new LocusElement());
            Items[_next].activeSelf = true;
            return Items[_next++];
        }
        public List<LocusElement> getListTotal() => Items;
    }
    internal sealed class GeneEditor
    {
        public readonly TestPool _pool_elements_chromosomes = new TestPool();
        public readonly TestPool _pool_elements_loci = new TestPool();
        public GenomeChromosome _selected_chromosome;
        public readonly Dictionary<GeneAsset, GeneButton> _dictionary_gene_buttons = new();
        public LocusElement _selected_locus;
        public int Selections;
        public void selectLocus(LocusElement item) { Selections++; _selected_locus = item; }
        public void loadChromosomes(bool first) => GenomeBridge_LoadChromosomes.Prefix(this, first);
        public void chromosomeUpdatedEvent() => GenomeBridge_ChromosomeUpdated.Prefix(this);
        public void clickChromosome(GenomeChromosome chromosome)
        {
            _selected_chromosome = chromosome;
            showGenes(chromosome);
            selectLocus(_pool_elements_loci.Items.First(x => chromosome.canAddToLocus(x.locus_index)));
        }
        public void showGenes(GenomeChromosome chromosome)
        {
            _pool_elements_loci.clear();
            for (int i = 0; i < chromosome.Loci.Count; i++)
            {
                var element = _pool_elements_loci.getNext();
                element._chromosome = chromosome;
                element.locus_index = i;
                element.Show(this);
            }
        }
    }
}
#endif
