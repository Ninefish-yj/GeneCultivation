using System;
using System.Globalization;

namespace Code.Realm.Prototype.UnitFrames
{
    /// <summary>
    /// 帧名 / 文件名解析与数值排序（纯逻辑，无 Unity 依赖）。
    /// 帧名契约（反编译 719 核实）：<c>idle_N</c>、<c>walk_N</c>、<c>swim_N</c>，N 为非负整数；
    /// 原版 <see cref="ActorAnimationSequences"/> 的行走数组用 <c>walk_</c> 前缀（不是 walking_）。
    /// </summary>
    public static class UnitFrameNameParser
    {
        /// <summary>已知动画前缀 → 分组。键小写匹配。</summary>
        private static readonly string[] _animKeys = { "idle", "walk", "swim" };

        /// <summary>
        /// 解析帧名（如 <c>walk_3</c>）。成功返回 true；前缀未知、序号缺失或非整数返回 false。
        /// </summary>
        public static bool TryParse(string pName, out UnitFrameAnim pAnim, out int pSeq)
        {
            pAnim = UnitFrameAnim.Idle;
            pSeq = 0;
            if (string.IsNullOrEmpty(pName)) return false;

            int us = pName.IndexOf('_');
            if (us <= 0 || us == pName.Length - 1) return false;

            string prefix = pName.Substring(0, us);
            string seqText = pName.Substring(us + 1);

            int animIndex = Array.IndexOf(_animKeys, prefix.ToLowerInvariant());
            if (animIndex < 0) return false;

            if (!int.TryParse(seqText, NumberStyles.None, CultureInfo.InvariantCulture, out pSeq)) return false;
            if (pSeq < 0) return false;

            pAnim = (UnitFrameAnim)animIndex;
            return true;
        }

        /// <summary>
        /// 解析磁盘文件名（如 <c>myunit_walk_3.png</c>）：去掉扩展名后取最后两段识别 <c>anim_seq</c>。
        /// 清单 Frames 条目已带 file/name 时优先用清单；文件枚举兜底走这里。
        /// </summary>
        public static bool TryParseFile(string pFileName, out string pFrameName, out UnitFrameAnim pAnim, out int pSeq)
        {
            pFrameName = null;
            pAnim = UnitFrameAnim.Idle;
            pSeq = 0;
            if (string.IsNullOrEmpty(pFileName)) return false;

            string name = pFileName;
            int dot = name.LastIndexOf('.');
            if (dot > 0) name = name.Substring(0, dot);

            int lastUs = name.LastIndexOf('_');
            if (lastUs <= 0) return false;
            int prevUs = name.LastIndexOf('_', lastUs - 1);
            if (prevUs <= 0) return false;

            string frameName = name.Substring(prevUs + 1);
            if (!TryParse(frameName, out pAnim, out pSeq)) return false;

            pFrameName = frameName;
            return true;
        }

        /// <summary>
        /// 帧序号数值比较（<c>walk_10</c> 排在 <c>walk_2</c> 之后），不是字典序。
        /// 序号相同再按帧名兜底，保证排序稳定。
        /// </summary>
        public static int CompareSeq(UnitFrameEntry pA, UnitFrameEntry pB)
        {
            if (ReferenceEquals(pA, pB)) return 0;
            if (pA == null) return -1;
            if (pB == null) return 1;
            int bySeq = pA.Seq.CompareTo(pB.Seq);
            return bySeq != 0 ? bySeq : string.CompareOrdinal(pA.Name, pB.Name);
        }

        /// <summary>分组键 → 清单 Animations 字典用的字符串（idle/walk/swim）。</summary>
        public static string AnimKey(UnitFrameAnim pAnim)
        {
            return _animKeys[(int)pAnim];
        }
    }
}
