using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 旧 396 条图鉴里标注 <see cref="AbilityEffectKind.Summon"/>、但设计上并非真随从的 9 条归档条目复核口径。
    ///
    /// 这些条目已随 e6b20222（清空 396 条超能数据）整层删除，不在当前 435 条图鉴内
    /// （守卫见 tests/Realm/SummonRosterTests.cs）。2026-12-28 裁定：暂不扩回图鉴、归档，后面单独做素材时再扩；
    /// 蜂群不复用 bee 映射。本表只固化两件事，不生成任何 Actor、不写召唤资产：
    ///   1. 每条的设计意图分类（真随从 / 替身分身 / 场地储备 / 复活）；
    ///   2. 将来所属系重建、条目重新入册时各自应走的承接管线与落地前置阻塞。
    ///
    /// 归档原文取自 e6b20222^ 的 AbilityCodexData.Beast/Space/Life/Death.cs，条目 id 现已被元素系复用，
    /// 旧名不得再回到现役图鉴。
    /// </summary>
    public enum SummonIntentKind
    {
        /// <summary>真随从：生成有归属、有寿命、计入随从上限的独立单位，走 SummonEngine。</summary>
        RealMinion,

        /// <summary>替身 / 分身 / 诱饵：本体离体部分或自身复制体，不计随从上限、无独立阵营。</summary>
        SelfDouble,

        /// <summary>场地 / 延时储备：场域、种子储备或植物催生，不生成常驻单位。</summary>
        FieldOrReserve,

        /// <summary>复活 / 短时复归：死者短暂还魂清醒，不是随从，结束即消散。</summary>
        Revival,
    }

    /// <summary>一条归档召唤条目的意图复核记录（纯数据，无 Unity / Actor 依赖）。</summary>
    public sealed class SummonIntentRecord
    {
        /// <summary>旧条目 id（旧 396 编号；现役图鉴已不复用该名）。</summary>
        public readonly string Id;

        public readonly string NameZh;
        public readonly AbilitySeries Series;
        public readonly int Tier;

        /// <summary>设计意图判定。</summary>
        public readonly SummonIntentKind Intent;

        /// <summary>将来重建时的承接管线口径（说明文字）。</summary>
        public readonly string Settlement;

        /// <summary>落地前置阻塞：缺失 API / 素材；归档裁定不影响现役逻辑。</summary>
        public readonly string Blocker;

        public SummonIntentRecord(
            string pId, string pNameZh, AbilitySeries pSeries, int pTier,
            SummonIntentKind pIntent, string pSettlement, string pBlocker)
        {
            Id = pId;
            NameZh = pNameZh;
            Series = pSeries;
            Tier = pTier;
            Intent = pIntent;
            Settlement = pSettlement;
            Blocker = pBlocker;
        }
    }

    /// <summary>归档 9 条召唤条目的意图名册与查询入口（纯数据，可无头单测）。</summary>
    public static class SummonIntent
    {
        private static readonly SummonIntentRecord[] _archived =
        {
            new SummonIntentRecord(
                "sprite_036", "壁虎断尾", AbilitySeries.Beast, 4, SummonIntentKind.SelfDouble,
                "离体断肢作诱饵替身：爬向一侧引开追兵，本体脱身；配合自身 dodge 状态。替身不计随从上限、无独立阵营，不进 SummonEngine 随从计数。",
                "现役无分身/诱饵 Actor API；Beast 系图鉴尚未重建，条目未入册前不能施放。"),
            new SummonIntentRecord(
                "sprite_040", "乌鸦衔信", AbilitySeries.Beast, 3, SummonIntentKind.RealMinion,
                "信使型真随从：乌鸦落肩随行，随 SummonEngine 生成、归属、寿命与随从上限一并走既有管线；传信/窃物属于功能语义，不改变随从判定。",
                "原版生物名册无鸟形候选素材；Beast 系图鉴尚未重建；信使/窃物交互无对应 API。"),
            new SummonIntentRecord(
                "sprite_044", "蜂群", AbilitySeries.Beast, 5, SummonIntentKind.RealMinion,
                "战斗型群蜂随从：多条召唤扑击敌人，命中带 poisoned 状态；随从数量/寿命/上限由 SummonEngine 承担。",
                "2026-12-28 裁定：暂不扩回图鉴、归档；不复用既有 bee 映射作代步外形，将来随专属素材一并落地；Beast 系图鉴尚未重建。"),
            new SummonIntentRecord(
                "sprite_188", "双身", AbilitySeries.Space, 6, SummonIntentKind.SelfDouble,
                "自身实体分身：一分为二两侧夹击，分身受到/造成的攻击回流本体；分身是本体复制体，不计随从上限、不进 SummonEngine。",
                "现役无分身复制与意识同步 API；Space 系图鉴尚未重建。"),
            new SummonIntentRecord(
                "sprite_241", "种子库", AbilitySeries.Life, 3, SummonIntentKind.FieldOrReserve,
                "体内种子储备：随时催生藤蔓药草，属延时资源与生长场地，不是随从；种子储量计数 + 延时生长管线。",
                "现役无储备/生长管线 API；Life 系图鉴尚未重建。"),
            new SummonIntentRecord(
                "sprite_246", "护花", AbilitySeries.Life, 5, SummonIntentKind.RealMinion,
                "贴身护持型植物随从：巨花留在身侧卷咬靠近者，兼有贴身护盾的演出语义；随从生命周期走 SummonEngine。",
                "原版生物名册无植物候选素材；Life 系图鉴尚未重建；花体美术待定。"),
            new SummonIntentRecord(
                "sprite_260", "世界树", AbilitySeries.Life, 9, SummonIntentKind.FieldOrReserve,
                "庇护 + 治愈场域：巨树覆盖大片区域并治愈其中万物，走既有 AbilityField / 地形铺场管线，不生成常驻随从；巨树被毁反噬召唤者。",
                "Life 系图鉴尚未重建；巨型植物美术待定。"),
            new SummonIntentRecord(
                "sprite_275", "尸变", AbilitySeries.Death, 4, SummonIntentKind.RealMinion,
                "尸傀随从：由刚死不久的尸体转化，新鲜度影响强度；净化/圣光会使其崩解。随从本体走 SummonEngine，尸体来源拾取与新鲜度档由专属规则判定。",
                "尸体拾取 API 待在反编译层核实；Death 系图鉴尚未重建。"),
            new SummonIntentRecord(
                "sprite_281", "还魂", AbilitySeries.Death, 4, SummonIntentKind.Revival,
                "死者短暂还魂：把一缕魂魄塞回死者身体维持片刻清醒，说完最后一句话即消散；不是随从，结束即回，不进随从计数。",
                "复活 Actor 接线待专属系统；新鲜度窗口校验由 RevivalRules 纯规则先行落地；Death 系图鉴尚未重建。"),
        };

        private static readonly Dictionary<string, SummonIntentRecord> _byId = BuildIndex();

        private static Dictionary<string, SummonIntentRecord> BuildIndex()
        {
            var map = new Dictionary<string, SummonIntentRecord>(_archived.Length);
            for (int i = 0; i < _archived.Length; i++)
                map[_archived[i].Id] = _archived[i];
            return map;
        }

        /// <summary>归档 9 条记录只读视图。</summary>
        public static IReadOnlyList<SummonIntentRecord> Archived
        {
            get { return _archived; }
        }

        /// <summary>按旧条目 id 查询意图记录；未命中返回 false。</summary>
        public static bool TryGet(string pId, out SummonIntentRecord pRecord)
        {
            if (string.IsNullOrEmpty(pId))
            {
                pRecord = null;
                return false;
            }
            return _byId.TryGetValue(pId, out pRecord);
        }

        /// <summary>该意图是否走 SummonEngine 真随从管线。</summary>
        public static bool IsRealMinion(SummonIntentKind pIntent)
        {
            return pIntent == SummonIntentKind.RealMinion;
        }
    }
}
