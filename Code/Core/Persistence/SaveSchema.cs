// ============================================================
// 文件: Code/Core/Persistence/SaveSchema.cs
// 职责: 存档 schema 版本 + 逐版本迁移链。
// 约束:
//   1. 迁移只允许"补键/补默认值"，禁止删键、禁止改已有键语义；
//   2. 每个迁移必须幂等（旧档重复进来结果一致）；
//   3. 版本号只增不减。
// ============================================================

using System.Collections.Generic;
using Code.Core.Persistence;

namespace Code.Core.Persistence
{
    /// <summary>一次迁移：把存档从 From 版本推进到 From+1</summary>
    public interface IDataMigration
    {
        int From { get; }
        string Id { get; }
        void Apply(ActorData data);
    }

    public static class SaveSchema
    {
        /// <summary>当前 schema 版本。新增迁移时 +1，并在 _migrations 注册对应 From</summary>
        public const int Current = 1;

        private static readonly List<IDataMigration> _migrations = new List<IDataMigration>();

        /// <summary>最近一次迁移执行情况（供调试面板/日志查看）</summary>
        public static string LastResult { get; private set; } = "未运行";

        /// <summary>注册迁移（在 ModClass 初始化阶段调用；也可在此文件的静态构造里注册）</summary>
        public static void Register(IDataMigration pMigration)
        {
            if (pMigration == null) return;
            for (int i = 0; i < _migrations.Count; i++)
            {
                if (_migrations[i].From == pMigration.From) return;   // 同一版本只保留一次
            }
            _migrations.Add(pMigration);
            _migrations.Sort((a, b) => a.From.CompareTo(b.From));
        }

        /// <summary>把单个存档数据推进到 Current 版本。调用方负责 try/catch 边界。</summary>
        public static void Migrate(ActorData pData)
        {
            if (pData == null || pData.custom_data_int == null) return;

            int from = pData.custom_data_int.TryGetValue(SaveKeys.SchemaVersion, out int v) ? v : 0;
            if (from >= Current) return;

            for (int i = 0; i < _migrations.Count; i++)
            {
                IDataMigration m = _migrations[i];
                if (m.From < from || m.From >= Current) continue;
                m.Apply(pData);
            }

            pData.custom_data_int[SaveKeys.SchemaVersion] = Current;
            LastResult = $"{from} → {Current}";
            DSDebug.Verbose($"[存档] schema 迁移完成 {LastResult}");
        }
    }
}
