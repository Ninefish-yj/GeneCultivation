// ============================================================
// 文件: Code/Realm/PioneerRegistry.cs
// 职责: 每个境界的首位突破者记录（全图唯一）+ 新世界/读档重置策略。
// 说明: v0.47.19 从 RealmJudge 抽出；RealmJudge 保留同名公开方法作为门面。
// ============================================================

using System.Collections.Generic;

namespace Code.Realm
{
    public static class PioneerRegistry
    {        private static readonly Dictionary<int, string> _pioneers = new Dictionary<int, string>();
        private static string _pioneerWorldName = null;  // 记录当前加载的世界名称，用于检测新世界创建
        private static bool _loadedFromSave = false;     // 刚通过PioneerSavePatcher从存档恢复先驱数据

        /// <summary>清除所有先驱者数据（内部方法）</summary>
        public static void Clear()
        {
            _pioneers.Clear();
            // 世界未加载完成时不更新世界名标记（loadWorld是异步流程，Postfix阶段World.world可能仍为null，
            // 此时置null会导致读档后TryRecord误判"新世界"而清空刚恢复的先驱记录）
            if (World.world != null) _pioneerWorldName = World.world.name;
        }

        /// <summary>标记刚从存档恢复先驱数据：读档后首次记录时只对齐世界名，不触发新世界重置</summary>
        public static void MarkLoadedFromSave()
        {
            _loadedFromSave = true;
        }

        /// <summary>设置先驱者（内部方法，不触发通知）</summary>
        public static void Set(int tier, string name)
        {
            _pioneers[tier] = name;
        }

        /// <summary>获取所有先驱者数据（内部方法）</summary>
        public static Dictionary<int, string> GetAll()
        {
            return new Dictionary<int, string>(_pioneers);
        }

        /// <summary>重置先驱记录（新世界/读档时调用）</summary>
        public static void Reset()
        {
            if (_loadedFromSave)
            {
                // 刚通过PioneerSavePatcher从存档恢复：不清空，只消费标记并对齐世界名
                // （否则读档后OnWorldLoaded会把恢复的先驱记录冲掉，导致首位被重新记录）
                _loadedFromSave = false;
                if (World.world != null) _pioneerWorldName = World.world.name;
                return;
            }
            _pioneers.Clear();
            if (World.world != null) _pioneerWorldName = World.world.name;
        }

        public static bool TryRecord(Actor actor, int tier)
        {
            // 检查当前世界名称是否变化（新世界创建时自动重置先驱记录）
            string currentWorldName = World.world != null ? World.world.name : null;

            if (_loadedFromSave)
            {
                // 刚从存档恢复：只对齐世界名，绝不能重置（否则读档后首位会被重新记录）
                _pioneerWorldName = currentWorldName;
                _loadedFromSave = false;
            }
            else if (currentWorldName != null && _pioneerWorldName != null && currentWorldName != _pioneerWorldName)
            {
                // 两个有效世界名不同：确为新世界，重置先驱记录
                _pioneers.Clear();
                _pioneerWorldName = currentWorldName;
            }
            else if (currentWorldName != null && _pioneerWorldName == null)
            {
                // 世界已加载但标记为空（冷启动首次记录）：对齐标记，不重置
                _pioneerWorldName = currentWorldName;
            }

            if (_pioneers.ContainsKey(tier)) return false;
            _pioneers[tier] = actor.getName();
            return true;
        }
    }
}
