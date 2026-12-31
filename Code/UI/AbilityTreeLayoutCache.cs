namespace Code.UI
{
    /// <summary>
    /// 超能树布局签名：影响节点/连线构建的全部外部状态。与绘制命中（<c>_selected</c> 高亮）无关，
    /// 只描述 <see cref="AbilityTreeWindow.BuildNodes"/> 读到的状态。纯数据，可在无头测试里比较。
    /// </summary>
    public struct AbilityTreeLayoutSignature
    {
        /// <summary>当前单位 id；无单位为 -1。</summary>
        public long ActorId;

        /// <summary>单位当前主超能条目 id；未觉醒为 null。</summary>
        public string AbilityId;

        /// <summary>当前超能所处阶段（1..3）。</summary>
        public int Stage;

        /// <summary>是否路径视图（否则全图视图）。</summary>
        public bool PathMode;

        /// <summary>十二系展开位掩码（第 i 位 = 系 i 是否展开）。</summary>
        public long OpenBits;

        /// <summary>当前展开分支键（系列序号:分支id）；空串表示未展开分支。</summary>
        public string OpenBranch;

        /// <summary>界面是否英文（节点文字随语言本地化）。</summary>
        public bool English;
    }

    /// <summary>
    /// 超能树布局缓存判定（纯逻辑，不依赖 Unity / Actor）：
    /// 签名任一字段变化即需要重建节点与连线；其余帧直接复用缓存的 <c>_nodes/_edges</c>。
    /// </summary>
    public static class AbilityTreeLayoutCache
    {
        /// <summary>把十二系展开布尔数组编码成位掩码（第 i 位 = 系 i 是否展开）。</summary>
        public static long EncodeOpen(bool[] open)
        {
            long bits = 0L;
            if (open == null) return bits;
            for (int i = 0; i < open.Length; i++)
            {
                if (open[i]) bits |= 1L << i;
            }
            return bits;
        }

        /// <summary>两次签名是否不一致（不一致才需要重建布局）。</summary>
        public static bool NeedsRebuild(AbilityTreeLayoutSignature prev, AbilityTreeLayoutSignature cur)
        {
            return prev.ActorId != cur.ActorId
                || !string.Equals(prev.AbilityId, cur.AbilityId, System.StringComparison.Ordinal)
                || prev.Stage != cur.Stage
                || prev.PathMode != cur.PathMode
                || prev.OpenBits != cur.OpenBits
                || !string.Equals(prev.OpenBranch, cur.OpenBranch, System.StringComparison.Ordinal)
                || prev.English != cur.English;
        }
    }
}
