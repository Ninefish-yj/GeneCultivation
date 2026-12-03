using Code.Combat.Fx;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 领域记录键：条目 id × 段位（1/2/3），对齐 1188 段规格粒度（方案 §3.1/§2.2）。
    /// 纯值相等：同 id 同段位视为同一条领域条目，字典可直接以本结构为键。
    /// </summary>
    public struct CodexDomainKey
    {
        public readonly string EntryId;
        public readonly int Stage;

        public CodexDomainKey(string pEntryId, int pStage)
        {
            EntryId = pEntryId;
            Stage = pStage;
        }

        public override bool Equals(object pOther)
        {
            if (!(pOther is CodexDomainKey)) return false;
            CodexDomainKey k = (CodexDomainKey)pOther;
            return string.Equals(EntryId, k.EntryId, System.StringComparison.Ordinal)
                && Stage == k.Stage;
        }

        public override int GetHashCode()
        {
            int h = Stage;
            if (EntryId != null) h = h * 31 + EntryId.GetHashCode();
            return h;
        }

        public static bool operator ==(CodexDomainKey pLeft, CodexDomainKey pRight)
        {
            return pLeft.Equals(pRight);
        }

        public static bool operator !=(CodexDomainKey pLeft, CodexDomainKey pRight)
        {
            return !pLeft.Equals(pRight);
        }
    }

    /// <summary>
    /// 领域层记录载体（#425 类型层地基，方案 §3.1/§4）：键 (entryId, stage) 的纯数据 POCO，
    /// 承载一条 1188 段规格的领域演出选型。与技巧层（<see cref="CodexSkill"/>/CodexTechnique 槽）
    /// 互不持有：领域信封不进技巧槽，技巧选型也不挂领域记录。
    /// 本切片只落纯数据结构，不接运行时读取；实机盘片/环/核心编排挂账 #422。
    ///
    /// 字段取舍（方案 §4 保留/降级/弃用清单）：
    /// - 图元 Art/SecondaryArt 与形态大类 <see cref="Pattern"/> 属条目级选型，由本记录直接携带；
    /// - 配色/环径/数量/亮度脉动通道/扩散/Extras/环境件等信封参数，整体引用
    ///   <see cref="CodexFxEnvelope"/> 作为信封主体（复用其钳制语义与 Default 门面基准，不重复列字段）；
    /// - 弹道 Ballistic/HomingTurn/ArcHeight/CurveBend/Anchor、顿帧 HitStop、震屏 Shake
    ///   为招式专用，领域演出弃用；类型层随信封保留，领域侧不消费；
    /// - 地形 Terrain/残留 Residue/氛围 Ambient 降级为场域边缘氛围件；地形改写仍走独立链路，
    ///   本类型不接地形改写逻辑。
    /// </summary>
    public sealed class CodexDomainRecord
    {
        public readonly CodexDomainKey Key;
        public readonly AbilityFxPattern Pattern;
        public readonly string Art;
        public readonly string SecondaryArt;
        public readonly CodexFxEnvelope Envelope;

        public CodexDomainRecord(string pEntryId, int pStage, AbilityFxPattern pPattern,
            string pArt, string pSecondaryArt, CodexFxEnvelope pEnvelope)
        {
            Key = new CodexDomainKey(pEntryId, pStage);
            Pattern = pPattern;
            Art = pArt;
            SecondaryArt = pSecondaryArt;
            Envelope = pEnvelope;
        }

        public string EntryId { get { return Key.EntryId; } }
        public int Stage { get { return Key.Stage; } }
    }

    /// <summary>
    /// 共享实例缓存骨架（方案 §3.1：同条目同段位的多个引用共用一份领域记录，不复制数值）。
    /// 本轮只落字典结构与登记/取用入口，不被运行时调用；实机装配与清理挂账 #422。
    /// 纯逻辑容器：不接触 Actor / 存档 / UnityEngine。
    /// </summary>
    public static class CodexDomainRecordCache
    {
        private static readonly System.Collections.Generic.Dictionary<CodexDomainKey, CodexDomainRecord> s_records
            = new System.Collections.Generic.Dictionary<CodexDomainKey, CodexDomainRecord>();

        public static int Count { get { return s_records.Count; } }

        public static CodexDomainRecord Get(CodexDomainKey pKey)
        {
            CodexDomainRecord record;
            return s_records.TryGetValue(pKey, out record) ? record : null;
        }

        /// <summary>
        /// 登记一条记录；同键已存在时返回既有共享实例，不覆盖原记录。
        /// </summary>
        public static CodexDomainRecord Register(CodexDomainRecord pRecord)
        {
            if (pRecord == null) return null;
            CodexDomainRecord existing;
            if (s_records.TryGetValue(pRecord.Key, out existing)) return existing;
            s_records[pRecord.Key] = pRecord;
            return pRecord;
        }

        public static void Clear()
        {
            s_records.Clear();
        }
    }
}
