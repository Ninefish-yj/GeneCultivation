namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 火篇 56 条技巧名册：九条火律各自成表（<c>Fire/TechniqueRows00N.cs</c>），本类只做合流。
    /// 纯数据、无 Unity 依赖，供 <see cref="TechniqueDb"/> 映射与单元测试直接校验。
    /// 事实源：<c>verification/ability/tech_roster.json</c>。
    /// </summary>
    public static class TechniqueRoster
    {
        public static readonly TechniqueRow[] All = Concat();

        private static readonly System.Collections.Generic.Dictionary<string, TechniqueRow> _byId =
            BuildIndex();

        private static System.Collections.Generic.Dictionary<string, TechniqueRow> BuildIndex()
        {
            var map = new System.Collections.Generic.Dictionary<string, TechniqueRow>(All.Length);
            for (int i = 0; i < All.Length; i++) map[All[i].Id] = All[i];
            return map;
        }

        /// <summary>按 id 取行；取不到返回 default（其 Id 为 null）。</summary>
        public static TechniqueRow Find(string pId)
        {
            if (string.IsNullOrEmpty(pId)) return default(TechniqueRow);
            TechniqueRow row;
            return _byId.TryGetValue(pId, out row) ? row : default(TechniqueRow);
        }

        private static TechniqueRow[] Concat()
        {
            TechniqueRow[][] laws =
            {
                TechniqueRows001.All, TechniqueRows002.All, TechniqueRows003.All,
                TechniqueRows004.All, TechniqueRows005.All, TechniqueRows006.All,
                TechniqueRows007.All, TechniqueRows008.All, TechniqueRows009.All,
            };
            int total = 0;
            for (int i = 0; i < laws.Length; i++) total += laws[i].Length;
            TechniqueRow[] all = new TechniqueRow[total];
            int k = 0;
            for (int i = 0; i < laws.Length; i++)
                for (int j = 0; j < laws[i].Length; j++)
                    all[k++] = laws[i][j];
            return all;
        }
    }
}