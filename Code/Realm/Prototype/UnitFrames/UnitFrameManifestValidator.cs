using System.Collections.Generic;

namespace Code.Realm.Prototype.UnitFrames
{
    /// <summary>
    /// 清单校验 + 帧分组排序（纯逻辑，无 Unity / Actor 依赖）。
    /// 校验口径：帧名必须是 <c>idle_N / walk_N / swim_N</c>；同一分组内序号唯一且按数值升序；
    /// 轴心在 0..1；PPU > 0；清单引用的磁盘文件若给了现存文件集合则必须存在。校验不过 <see cref="UnitFrameValidationReport.Ok"/>=false，
    /// 调用方回退原版外形，不出帧。
    /// </summary>
    public static class UnitFrameManifestValidator
    {
        /// <summary>各分组帧数上限（对齐原版序列：idle ≤4，walk/swim ≤6）。</summary>
        public const int MaxIdleFrames = 4;
        public const int MaxMoveFrames = 6;

        /// <summary>
        /// 校验清单。<paramref name="pExistingFiles"/> 为目录内现存文件名集合（可为 null，表示不核对磁盘文件）。
        /// </summary>
        public static UnitFrameValidationReport Validate(UnitFrameManifest pManifest, ISet<string> pExistingFiles)
        {
            var report = new UnitFrameValidationReport();
            if (pManifest == null)
            {
                report.AddError("清单对象为空");
                return report;
            }

            if (pManifest.Ppu <= 0f) report.AddError("PixelsPerUnit 必须 > 0");
            if (pManifest.PivotX < 0f || pManifest.PivotX > 1f) report.AddError("PivotX 超出 0..1");
            if (pManifest.PivotY < 0f || pManifest.PivotY > 1f) report.AddError("PivotY 超出 0..1");

            if (pManifest.Frames.Count == 0)
            {
                report.AddError("清单 Frames 为空");
                return report;
            }

            var seenNames = new HashSet<string>();
            var byAnim = new Dictionary<UnitFrameAnim, List<UnitFrameEntry>>
            {
                { UnitFrameAnim.Idle, new List<UnitFrameEntry>() },
                { UnitFrameAnim.Walk, new List<UnitFrameEntry>() },
                { UnitFrameAnim.Swim, new List<UnitFrameEntry>() },
            };

            foreach (var entry in pManifest.Frames)
            {
                if (entry == null) { report.AddError("存在空帧条目"); continue; }
                if (!UnitFrameNameParser.TryParse(entry.Name, out var anim, out var seq))
                {
                    report.AddError("帧名非法：" + entry.Name);
                    continue;
                }
                if (!UnitFramePathGuard.IsSafeRelativeFile(entry.File))
                {
                    report.AddError("帧文件名不安全：" + entry.File);
                    continue;
                }
                if (pExistingFiles != null && !pExistingFiles.Contains(entry.File))
                {
                    report.AddError("清单引用的帧文件缺失：" + entry.File);
                    continue;
                }
                if (!seenNames.Add(entry.Name))
                {
                    report.AddError("帧名重复：" + entry.Name);
                    continue;
                }

                entry.Anim = anim;
                entry.Seq = seq;
                byAnim[anim].Add(entry);
            }

            foreach (var kv in byAnim)
            {
                kv.Value.Sort(UnitFrameNameParser.CompareSeq);

                // 同组序号唯一性。
                for (int i = 1; i < kv.Value.Count; i++)
                {
                    if (kv.Value[i].Seq == kv.Value[i - 1].Seq)
                        report.AddError(kv.Key + " 组内序号重复：" + kv.Value[i].Name);
                }

                int cap = kv.Key == UnitFrameAnim.Idle ? MaxIdleFrames : MaxMoveFrames;
                if (kv.Value.Count > cap)
                    report.AddWarning(kv.Key + " 帧数 " + kv.Value.Count + " 超过原版上限 " + cap);

                // 清单 Animations 里列出的帧名，应能在 Frames 明细里找到。
                if (pManifest.Animations.TryGetValue(kv.Key, out var listed))
                {
                    foreach (var name in listed)
                    {
                        bool found = kv.Value.Exists(e => e.Name == name);
                        if (!found) report.AddWarning("Animations 列出的帧无明细：" + name);
                    }
                }
            }

            if (!byAnim[UnitFrameAnim.Idle].Exists(e => e.Anim == UnitFrameAnim.Idle))
                report.AddWarning("缺 idle 组（静止帧），单位可能无法待机动画");
            if (byAnim[UnitFrameAnim.Walk].Count == 0)
                report.AddWarning("缺 walk 组（行走帧）");
            if (byAnim[UnitFrameAnim.Swim].Count == 0)
                report.AddWarning("缺 swim 组（游泳帧），陆上单位可忽略");

            pManifest.Frames.Clear();
            foreach (var kv in byAnim) pManifest.Frames.AddRange(kv.Value);
            return report;
        }

        /// <summary>
        /// 取某分组按序号升序的帧明细（校验通过后调用）。返回空列表表示该分组无帧。
        /// </summary>
        public static List<UnitFrameEntry> OrderedFrames(UnitFrameManifest pManifest, UnitFrameAnim pAnim)
        {
            var list = new List<UnitFrameEntry>();
            if (pManifest == null) return list;
            foreach (var e in pManifest.Frames)
            {
                if (e.Anim == pAnim) list.Add(e);
            }
            list.Sort(UnitFrameNameParser.CompareSeq);
            return list;
        }

        /// <summary>分组帧名数组（供 asset.animation_idle/walk/swim 赋值）。</summary>
        public static string[] FrameNames(UnitFrameManifest pManifest, UnitFrameAnim pAnim)
        {
            var ordered = OrderedFrames(pManifest, pAnim);
            var names = new string[ordered.Count];
            for (int i = 0; i < ordered.Count; i++) names[i] = ordered[i].Name;
            return names;
        }
    }
}
