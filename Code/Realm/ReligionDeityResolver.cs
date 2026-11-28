// ============================================================
// 文件: Realm/ReligionDeityResolver.cs
// 职责: 解析某宗教所信神明的显示名。宗教面板神明行与单位窗信徒行共用，
//       避免两处各写一份教主存活/陨落与回归池查找逻辑。
//       只做读取，不写存档、不改原版逻辑。
// ============================================================

using System;
using Code.Data;

namespace Code.Realm
{
    public static class ReligionDeityResolver
    {
        /// <summary>
        /// 解析宗教所信神明的显示文本；<paramref name="summonKey"/> 非空表示神明已陨落、
        /// 可从神系回归池召回。取不到神明（凡人创教等）时返回空串。
        /// </summary>
        public static string ResolveDeityName(Religion religion, out string summonKey)
        {
            summonKey = null;
            if (religion == null) return "";

            Actor creator = ActorLookup.ById(religion.data.creator_id);
            if (creator != null)
            {
                // 身上存有神名则优先显示神名（不限阶位）
                string divine = RealmMechanics.GetLocalizedDivineName(creator);
                if (!string.IsNullOrEmpty(divine)) return divine;

                int tier = CultivationData.GetRealmTier(creator);
                if (tier >= 11) return creator.getName();
                return ""; // 非修炼单位创教：取不到神明，由调用方决定兜底
            }

            // 创建者已陨落：在回归池按创教时记录的名字找同名快照
            string creatorName = religion.data.creator_name;
            if (string.IsNullOrEmpty(creatorName)) return "";
            var pool = TrueGodManager.GetReincarnations();
            if (pool == null) return "";
            for (int i = 0; i < pool.Count; i++)
            {
                var god = pool[i];
                if (god == null || !string.Equals(god.Name, creatorName, StringComparison.Ordinal)) continue;
                string text = !string.IsNullOrEmpty(god.DivineName) ? god.DivineName : god.Name;
                summonKey = text;
                return text;
            }
            return "";
        }
    }
}
