namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 技巧名册合流：火篇 483 条（九律 48 条 + 同源超能 385 条 + 火主·御火 5 条 + 驭火链 45 条 <c>ThunderFire/TechniqueRowsTF*.cs</c>）
    /// + 水篇 499 条（水之九律 55 条 + 泉脉传承链 24 条 + 同源超能 415 条 + 水主·御水 5 条）
    /// + 雷篇 462 条（九律 27 条 + 同源 378 条 + 驭雷链 45 条 + 雷主直控 5 条 + 样板 282..289 共 16 条，其中 282..289 各 2 条 = 16 条），合计 1444 条，本类只做合流。
    /// 名册 1444 条全部为非领域一般技巧；435 条领域技全部由 <see cref="AbilityDomainRegistry"/> 合成，不在本名册内。
    /// 九律彼此并列独立；同链 Tier+1 进化只发生在传承链内部。纯数据、无 Unity 依赖，供 <see cref="TechniqueDb"/> 映射与单元测试直接校验。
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
                TechniqueRows010.All, TechniqueRows011.All, TechniqueRows012.All,
                TechniqueRows013.All, TechniqueRows014.All, TechniqueRows015.All,
                TechniqueRows016.All, TechniqueRows017.All,
                TechniqueRows018.All, TechniqueRows019.All,
                // <<WATER_EXTRA_START>>
                TechniqueRows020.All,
                TechniqueRows021.All,
                TechniqueRows022.All,
                TechniqueRows023.All,
                TechniqueRows024.All,
                TechniqueRows025.All,
                TechniqueRows026.All,
                TechniqueRows027.All,
                TechniqueRows028.All,
                TechniqueRows029.All,
                TechniqueRows030.All,
                TechniqueRows031.All,
                // <<WATER_EXTRA_END>>
                // 火主/水主·御火/御水直控技巧组（各 5 条，只挂主超能自身）
                TechniqueRowsLordFire.All,
                TechniqueRowsLordWater.All,
                // 雷系样板 18 条（9 条样板超能各 2 条 + 雷主直控 2 条）
                TechniqueRowsThunder.All,
                // <<THUNDER_FIRE_ROWS_START>>
                TechniqueRowsTF001.All,
                TechniqueRowsTF002.All,
                TechniqueRowsTF003.All,
                TechniqueRowsTF004.All,
                TechniqueRowsTF005.All,
                TechniqueRowsTF006.All,
                TechniqueRowsTF007.All,
                TechniqueRowsTF008.All,
                TechniqueRowsTF009.All,
                // <<THUNDER_FIRE_ROWS_END>>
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
