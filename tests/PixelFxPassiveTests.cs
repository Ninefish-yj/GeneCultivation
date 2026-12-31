#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Code.Combat.Fx.PixelFx;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 火/水九律被动显化表（三拍演出 + 律名小篆）冒烟：
    /// 18 条全登记、每条 3 层内容 + 1 层小篆（单次触发 ≤4 层）、锚点/机制半径符合被动表、
    /// 拟合层 fx 已实现域场接口、常驻层仍 ≤4 且只贴自己、水律滞涩/回澜豁免语义不丢。
    /// </summary>
    public class PixelFxPassiveTests
    {
        private static bool HasTag(PxPassiveSpec pSpec, string pTag)
        {
            foreach (var s in PxPassiveFxTable.AllSpecs(pSpec))
            {
                foreach (var t in s.Tags)
                    if (t == pTag) return true;
            }
            return false;
        }

        private static PxPassiveSpec Spec(string pEntryId)
        {
            PxPassiveSpec spec;
            Assert.True(PxPassiveFxTable.TryGet(pEntryId, out spec), "未登记条目 " + pEntryId);
            return spec;
        }

        private static int FitCount(PxPassiveSpec pSpec)
        {
            int n = 0;
            foreach (var s in pSpec.Active) if (s.FitRadiusTiles > 0f) n++;
            return n;
        }

        [Fact]
        public void Table_Valid_NoDup_Registered_Budget_Ok()
        {
            string reason;
            Assert.True(PxPassiveFxTable.Validate(out reason), reason);
        }

        [Fact]
        public void Fire_Nine_Laws_All_Registered_With_Four_Beat_Layers()
        {
            Assert.Equal(9, PxPassiveFxTable.FireIds.Length);
            foreach (string id in PxPassiveFxTable.FireIds)
            {
                PxPassiveSpec spec = Spec(id);
                Assert.Equal(3, spec.Active.Count);
                Assert.Equal(4, spec.TriggerLayerCount); // 3 层内容 + 1 层小篆
                bool struck = id == "sprite_008" || id == "sprite_009";
                Assert.Equal(struck, spec.Struck.Count > 0);
                Assert.Equal(struck, spec.Hit.Count == 0);
            }
        }

        [Fact]
        public void Water_Nine_Laws_All_Registered_With_Four_Beat_Layers()
        {
            Assert.Equal(9, PxPassiveFxTable.WaterIds.Length);
            foreach (string id in PxPassiveFxTable.WaterIds)
            {
                PxPassiveSpec spec = Spec(id);
                Assert.Equal(3, spec.Active.Count);
                Assert.Equal(4, spec.TriggerLayerCount);
                bool struck = id == "sprite_144" || id == "sprite_145";
                Assert.Equal(struck, spec.Struck.Count > 0);
            }
        }

        [Fact]
        public void Every_Referenced_Fx_Exists_In_Registry()
        {
            foreach (var spec in PxPassiveFxTable.All)
            {
                foreach (var s in PxPassiveFxTable.AllSpecs(spec))
                    Assert.True(PxEffects.MetaOf(s.Fx) != null, spec.EntryId + " 引用未注册 fx: " + s.Fx);
            }
        }

        [Fact]
        public void Trigger_Layers_Never_Exceed_Four_And_Have_Three_Beats()
        {
            foreach (var spec in PxPassiveFxTable.All)
            {
                Assert.True(spec.TriggerLayerCount >= PxPassiveFxTable.MinLayersPerTrigger,
                    spec.EntryId + " 层数 < 3");
                Assert.True(spec.TriggerLayerCount <= PxPassiveFxTable.MaxLayersPerTrigger,
                    spec.EntryId + " 层数 > 4");
                Assert.Equal(3, spec.Beats.Length);
                Assert.True(spec.Active[0].T <= 0.12f, spec.EntryId + " 起手层延时过大: " + spec.Active[0].T);
                // 三拍按时刻递增：起手 ≤ 落点 ≤ 余韵
                Assert.True(spec.Active[0].T <= spec.Active[1].T && spec.Active[1].T <= spec.Active[2].T,
                    spec.EntryId + " 三拍时刻未按序递增");
            }
        }

        [Fact]
        public void Hit_Laws_Start_From_Caster_Side()
        {
            foreach (string id in PxPassiveFxTable.FireIds)
            {
                if (id == "sprite_008" || id == "sprite_009") continue; // 受击型无攻击者
                PxPassiveFxSpec first = Spec(id).Active[0];
                if (id == "sprite_007")
                {
                    // 007 焚天：起手是「高空光柱垂直劈下」，直接落在目标处（flame-pillar），不用攻击者侧起手层
                    Assert.Equal("flame-pillar", first.Fx);
                    Assert.Equal(PxPassiveAnchor.Ground, first.Anchor);
                    continue;
                }
                Assert.True(first.Anchor == PxPassiveAnchor.OwnerFoot || first.Anchor == PxPassiveAnchor.OwnerHand,
                    id + " 起手层必须在攻击者侧（OwnerFoot/OwnerHand），实际 " + first.Anchor);
            }
            // 水律命中型（137..143）同理
            foreach (string id in new[]
                     { "sprite_137", "sprite_138", "sprite_139", "sprite_140", "sprite_141", "sprite_142", "sprite_143" })
            {
                PxPassiveFxSpec first = Spec(id).Active[0];
                Assert.True(first.Anchor == PxPassiveAnchor.OwnerFoot || first.Anchor == PxPassiveAnchor.OwnerHand,
                    id + " 起手层必须在攻击者侧");
            }
        }

        [Fact]
        public void Struck_Laws_Never_Use_Caster_Anchors()
        {
            foreach (string id in new[] { "sprite_008", "sprite_009", "sprite_144", "sprite_145" })
            {
                PxPassiveSpec spec = Spec(id);
                foreach (var s in spec.Active)
                    Assert.True(s.Anchor != PxPassiveAnchor.OwnerFoot && s.Anchor != PxPassiveAnchor.OwnerHand,
                        id + " 受击型不得用攻击者锚点");
                Assert.True(spec.Seal.Anchor != PxPassiveAnchor.OwnerFoot && spec.Seal.Anchor != PxPassiveAnchor.OwnerHand);
            }
        }

        [Theory]
        [InlineData("sprite_001", 0.8f)]
        [InlineData("sprite_002", 3.0f)]   // 薪火 1.5–3 格
        [InlineData("sprite_003", 1.8f)]   // 焚风 1.8 格
        [InlineData("sprite_004", 1.4f)]   // 熔骨 1.4 格
        [InlineData("sprite_005", 4.5f)]   // 燎原 2.5–4.5 格
        [InlineData("sprite_006", 1.4f)]   // 心火 1.4 格
        [InlineData("sprite_007", 2.5f)]   // 焚天 2.5 格
        [InlineData("sprite_008", 0f)]     // 余烬不熄：仅自身
        [InlineData("sprite_009", 5.0f)]   // 涅槃 5 格
        [InlineData("sprite_137", 1.2f)]   // 引露 低量级
        [InlineData("sprite_138", 1.6f)]   // 汇流 低量级
        [InlineData("sprite_139", 1.8f)]   // 渗蚀 低量级
        [InlineData("sprite_140", 1.4f)]   // 潜针 1.4 格
        [InlineData("sprite_141", 1.6f)]   // 漫潮 低量级
        [InlineData("sprite_142", 1.4f)]   // 沉渊 1.4 格
        [InlineData("sprite_143", 2.5f)]   // 倾天 2.5 格
        [InlineData("sprite_144", 1.4f)]   // 回澜 水幕 1.4 格
        [InlineData("sprite_145", 5.0f)]   // 归墟 5 格
        public void Mechanism_Radius_Matches_Passive_Table(string pEntryId, float pRadiusTiles)
        {
            Assert.Equal(pRadiusTiles, Spec(pEntryId).RadiusTiles, 3);
        }

        [Fact]
        public void Fitted_Layers_Match_Mechanism_Radius_And_Cover_Four_Beat()
        {
            // 有按格拟合层的条目：拟合半径不得超过机制半径；落点环/场域按机制半径铺开。
            foreach (var spec in PxPassiveFxTable.All)
            {
                foreach (var s in spec.Active)
                {
                    if (s.FitRadiusTiles <= 0f) continue;
                    Assert.True(s.FitRadiusTiles <= spec.RadiusTiles + 0.001f,
                        spec.EntryId + " " + s.Fx + " 拟合半径 " + s.FitRadiusTiles + " 超出机制半径 " + spec.RadiusTiles);
                    Assert.True(PxEffects.Create(s.Fx) is IPxDomainFieldEffect,
                        spec.EntryId + " " + s.Fx + " 拟合层未实现 IPxDomainFieldEffect");
                }
            }
            Assert.Equal(3.0f, FitOf("sprite_002", "fire-ring"), 3);
            Assert.Equal(1.8f, FitOf("sprite_003", "gust-arc"), 3);
            Assert.Equal(1.4f, FitOf("sprite_004", "magma-crack"), 3);
            Assert.Equal(4.5f, FitOf("sprite_005", "scorch-crack"), 3);
            Assert.Equal(2.5f, FitOf("sprite_007", "fire-ring"), 3);
            Assert.Equal(5.0f, FitOf("sprite_009", "fire-ring"), 3);
            Assert.Equal(1.2f, FitOf("sprite_137", "ripples"), 3);
            Assert.Equal(1.8f, FitOf("sprite_139", "acid-seep"), 3);
            Assert.Equal(1.4f, FitOf("sprite_140", "water-spike"), 3);
            Assert.Equal(1.6f, FitOf("sprite_141", "mud-tide"), 3);
            Assert.Equal(2.5f, FitOf("sprite_143", "wave-fall"), 3);
            Assert.Equal(1.4f, FitOf("sprite_144", "ripples"), 3);
            Assert.Equal(5.0f, FitOf("sprite_145", "wave-crash"), 3);
            Assert.True(FitCount(Spec("sprite_001")) == 0); // 低量级引火不铺地面环
        }

        private static float FitOf(string pEntryId, string pFx)
        {
            foreach (var s in Spec(pEntryId).Active)
                if (s.Fx == pFx) return s.FitRadiusTiles;
            Assert.Fail(pEntryId + " 缺拟合层 " + pFx);
            return 0f;
        }

        [Fact]
        public void MirrorFlags_Only_On_Caster_Side_Layers()
        {
            foreach (var spec in PxPassiveFxTable.All)
            {
                foreach (var s in spec.Active)
                {
                    if (!s.Mirror) continue;
                    Assert.True(s.Anchor == PxPassiveAnchor.OwnerHand || s.Anchor == PxPassiveAnchor.OwnerFoot
                                || s.Anchor == PxPassiveAnchor.Ground || s.Anchor == PxPassiveAnchor.Body || s.Anchor == PxPassiveAnchor.Chest,
                        spec.EntryId + " " + s.Fx + " 镜像层锚点非法");
                }
            }
        }

        [Fact]
        public void Fire_Semantic_Mappings()
        {
            // 001 引火 → 点燃（细火苗）；002 薪火 → 点燃
            Assert.True(HasTag(Spec("sprite_001"), "ignite"));
            Assert.True(HasTag(Spec("sprite_002"), "ignite"));
            // 004 熔骨 / 005 燎原 / 007 焚天 → 焦土/熔裂
            Assert.True(HasTag(Spec("sprite_004"), "scorch"));
            Assert.True(HasTag(Spec("sprite_005"), "scorch"));
            Assert.True(HasTag(Spec("sprite_007"), "scorch"));
            // 003 焚风 → 气浪
            Assert.True(HasTag(Spec("sprite_003"), "gust"));
            // 006 心火 → 内烧；008 → 回血；009 涅槃 → 重生
            Assert.True(HasTag(Spec("sprite_006"), "inner"));
            Assert.True(HasTag(Spec("sprite_008"), "recover"));
            Assert.True(HasTag(Spec("sprite_009"), "rebirth"));
            // 002 薪火 / 009 涅槃 / 007 焚天 带地面拟合环
            Assert.True(FitCount(Spec("sprite_002")) >= 1);
            Assert.True(FitCount(Spec("sprite_009")) >= 1);
            Assert.True(FitCount(Spec("sprite_007")) >= 1);
        }

        [Fact]
        public void Water_Semantic_Mappings()
        {
            // 137 引露 → 水痕；141 漫潮 / 143 倾天 → 淤泥；143 / 145 → 大潮；140 潜针 → 针刺；142 沉渊 → 下压
            Assert.True(HasTag(Spec("sprite_137"), "trace"));
            Assert.True(HasTag(Spec("sprite_141"), "mud"));
            Assert.True(HasTag(Spec("sprite_143"), "mud"));
            Assert.True(HasTag(Spec("sprite_143"), "tide"));
            Assert.True(HasTag(Spec("sprite_140"), "spike"));
            Assert.True(HasTag(Spec("sprite_142"), "press"));
            Assert.True(HasTag(Spec("sprite_145"), "tide"));
            Assert.True(HasTag(Spec("sprite_145"), "rebirth"));
        }

        [Theory]
        [InlineData("sprite_137")]
        [InlineData("sprite_138")]
        [InlineData("sprite_139")]
        [InlineData("sprite_140")]
        [InlineData("sprite_141")]
        [InlineData("sprite_142")]
        [InlineData("sprite_143")]
        [InlineData("sprite_145")]
        public void Water_Hit_And_Rebirth_Laws_Carry_Slow_Residue(string pEntryId)
        {
            Assert.True(HasTag(Spec(pEntryId), "slow"), pEntryId + " 缺滞涩留痕（水痕/泥沼/酸泡/落压）");
        }

        [Fact]
        public void ReturningWave_144_Is_Recover_Only_No_Slow()
        {
            // 设计口径：144 回澜 = 卸力免死回血，无滞涩；仅恢复反馈。
            PxPassiveSpec spec = Spec("sprite_144");
            Assert.True(HasTag(spec, "recover"));
            Assert.False(HasTag(spec, "slow"));
        }

        [Fact]
        public void Target_Passives_Eight_Registered_All_Dedicated_Motif()
        {
            // 本次专属演出覆盖的 8 条被动：全部登记；三拍只引用专属母题图元，不贴现成状态贴图/通用命中反馈。
            Assert.Equal(8, PxPassiveFxTable.TargetPassives.Count);
            foreach (var kv in PxPassiveFxTable.TargetPassives)
            {
                PxPassiveSpec spec;
                Assert.True(PxPassiveFxTable.TryGet(kv.Key, out spec), "未登记目标被动 " + kv.Key);
                foreach (var s in PxPassiveFxTable.AllSpecs(spec))
                {
                    Assert.True(PxPassiveFxTable.DedicatedFx.Contains(s.Fx),
                        kv.Key + " 引用非专属母题: " + s.Fx);
                    Assert.False(PxPassiveFxTable.GenericPlaceholderFx.Contains(s.Fx),
                        kv.Key + " 仍用通用占位反馈: " + s.Fx);
                }
            }
        }

        [Fact]
        public void New_Passive_Motifs_Registered_And_Createable()
        {
            string[] ids = { "gust-arc", "scorch-crack", "stick-thread", "ember-flick", "wave-fall" };
            foreach (string id in ids)
            {
                PxEffectMeta meta = PxEffects.MetaOf(id);
                Assert.NotNull(meta);
                var fx = PxEffects.Create(id);
                Assert.NotNull(fx);
                Assert.True(meta.Duration <= 2.0f, id + " 被动母题时长过长: " + meta.Duration);
                Assert.Equal(30, meta.Fps);
            }
        }

        [Fact]
        public void New_Passive_Motifs_Are_Not_Disc_Or_Ellipse_Assembly()
        {
            // 源码守卫：五个重做母题不得以纯圆盘/圆环/椭圆拼装（贴地光允许 Glow，母题形体由折线/裂纹/串珠/浪头笔触承担）。
            string root = RepoRoot();
            string dir = Path.Combine(root, "Code", "Combat", "Fx", "PixelFx");
            var files = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "gust-arc", "PxGustArc.cs" },
                { "scorch-crack", "PxScorchCrack.cs" },
                { "stick-thread", "PxStickThread.cs" },
                { "ember-flick", "PxEmberFlick.cs" },
                { "wave-fall", "PxWaveFall.cs" }
            };
            foreach (var kv in files)
            {
                string text = File.ReadAllText(Path.Combine(dir, kv.Value));
                Assert.DoesNotContain("p.Disc(", text);
                Assert.DoesNotContain("p.Circle(", text);
                Assert.DoesNotContain("p.Ellipse(", text);
            }
        }

        private static string RepoRoot()
        {
            DirectoryInfo dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Code", "Combat", "Fx", "PixelFx", "PxEffect.cs")))
                    return dir.FullName;
                dir = dir.Parent;
            }
            throw new DirectoryNotFoundException("找不到仓库根");
        }

        [Fact]
        public void Seal_Layer_Present_Tone_And_Text_Per_Law()
        {
            for (int i = 0; i < PxPassiveFxTable.FireIds.Length; i++)
            {
                PxPassiveSealSpec seal = Spec(PxPassiveFxTable.FireIds[i]).Seal;
                string dom = PxSealGlyphs.DomainTexts[i];
                Assert.False(seal.Water);
                Assert.Equal(dom.Substring(0, 2), seal.Text);        // 火律落印 = 域称前 2 字
                Assert.Equal(PxPassiveFxTable.SealTextChars, seal.Text.Length);
                Assert.Equal(PxPassiveAnchor.Ground, seal.Anchor);    // 落点地面，不压单位本体
                Assert.Equal(PxRenderLayer.UnitGround, seal.Layer);   // 地表层（压在单位精灵之下）
                Assert.True(seal.T >= 0.35f && seal.T <= 1.2f, "落印应落在余韵拍: " + seal.T);
            }
            for (int i = 0; i < PxPassiveFxTable.WaterIds.Length; i++)
            {
                PxPassiveSealSpec seal = Spec(PxPassiveFxTable.WaterIds[i]).Seal;
                string law = PxSealGlyphs.WaterTexts[i];
                Assert.True(seal.Water);
                Assert.Equal(law, seal.Text);                         // 水律落印 = 律名 2 字
                Assert.Equal(PxPassiveAnchor.Ground, seal.Anchor);
                Assert.Equal(PxRenderLayer.UnitGround, seal.Layer);
                Assert.True(seal.T >= 0.35f && seal.T <= 1.2f, "落印应落在余韵拍: " + seal.T);
            }
            // 落印图元：小篆可写（IPxSealTextEffect），不再是按格拟合的域场（IPxDomainFieldEffect）
            Assert.True(PxEffects.Create(PxPassiveFxTable.SealFx) is IPxSealTextEffect);
            Assert.False(PxEffects.Create(PxPassiveFxTable.SealFx) is IPxDomainFieldEffect);
            PxEffectMeta sealMeta = PxEffects.MetaOf(PxPassiveFxTable.SealFx);
            Assert.NotNull(sealMeta);
            Assert.Equal(PxLawSeal.Meta.Duration, sealMeta.Duration, 3);
            Assert.True(sealMeta.Duration <= 1.6f, "轻量落印不该长时间占台");
        }

        [Fact]
        public void Seal_Fire_And_Water_Texts_All_Resolvable()
        {
            foreach (string t in PxSealGlyphs.DomainTexts)
                foreach (char ch in t)
                    Assert.True(PxSealGlyphs.IndexOf(ch) >= 0, "火律字表缺字: " + ch);
            // 水律 9 条律名 18 字：归档字库已补入 汇/渗/倾/墟，全部可解（不再有缺字/半字）
            int full = 0;
            foreach (string t in PxSealGlyphs.WaterTexts)
            {
                Assert.Equal(2, t.Length);
                bool ok = true;
                foreach (char ch in t)
                {
                    if (PxSealGlyphs.IndexOf(ch) < 0) ok = false;
                }
                if (ok) full++;
            }
            Assert.Equal(9, full);
            // 雷律 9 条律名 18 字：归档字库已含全部字（电/蓄/雷/驰/霆/穿/殛/元 8 字新采），全部可解
            int thunderFull = 0;
            foreach (string t in PxSealGlyphs.ThunderTexts)
            {
                Assert.Equal(2, t.Length);
                bool ok = true;
                foreach (char ch in t) if (PxSealGlyphs.IndexOf(ch) < 0) ok = false;
                if (ok) thunderFull++;
            }
            Assert.Equal(9, thunderFull);
            Assert.Equal(83, PxSealGlyphs.Count); // 59 火 + 16 水新采 + 8 雷新采
        }

        [Fact]
        public void Live_Layers_Stay_Within_Existing_Budget()
        {
            int live = 0;
            foreach (var spec in PxPassiveFxTable.All)
                if (spec.Live.HasValue)
                {
                    live++;
                    // 常驻只贴自己：锚点只能是自身 Body（受击/命中后贴在承用者身上），不带跟随/拟合
                    PxPassiveFxSpec l = spec.Live.Value;
                    Assert.Equal(PxPassiveAnchor.Body, l.Anchor);
                    Assert.Equal(0f, l.FitRadiusTiles);
                    Assert.True(l.Layer == PxRenderLayer.Passive || l.Layer == PxRenderLayer.PassiveBack,
                        spec.EntryId + " 常驻层必须在 Passive/PassiveBack");
                }
            Assert.True(live <= 4, "常驻层 = " + live);
            Assert.True(Spec("sprite_002").Live.HasValue); // 002 热尘
            Assert.True(Spec("sprite_004").Live.HasValue); // 004 手部热雾
            Assert.True(Spec("sprite_006").Live.HasValue); // 006 心口光核
            Assert.True(Spec("sprite_008").Live.HasValue); // 008 灰壳
        }

        [Fact]
        public void No_Unknown_Entry_Ids()
        {
            var known = new HashSet<string>();
            known.UnionWith(PxPassiveFxTable.FireIds);
            known.UnionWith(PxPassiveFxTable.WaterIds);
            Assert.Equal(18, PxPassiveFxTable.All.Count);
            foreach (var spec in PxPassiveFxTable.All)
                Assert.Contains(spec.EntryId, known);
        }
    }
}
#endif
