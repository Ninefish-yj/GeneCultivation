namespace Code.UI
{
    internal static class OrgTabLayout
    {
        // 六个页签只采用整行排列，长译文在单列内折行。
        public static int Columns(float pWidth, float pCellWidth, float pGap)
        {
            if (pWidth >= 6f * pCellWidth + 5f * pGap) return 6;
            if (pWidth >= 3f * pCellWidth + 2f * pGap) return 3;
            if (pWidth >= 2f * pCellWidth + pGap) return 2;
            return 1;
        }
    }
}
