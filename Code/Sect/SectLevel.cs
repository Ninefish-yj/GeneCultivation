
namespace Code.Sect
{
    /// <summary>
    /// 组织等级口径：按组织实力（库藏 + 成员个人贡献之和）分 5 级，
    /// 每级给全员叠加超能能量获取加成与突破风险减免。数值集中在此便于调平衡。
    /// </summary>
    public static class SectLevel
    {
        public sealed class LevelInfo
        {
            public int Level;
            /// <summary>达到该级所需的组织实力下限（含库藏与成员贡献之和）</summary>
            public float PowerRequired;
            /// <summary>全员超能能量获取额外加成（乘区，0.02 = +2%）</summary>
            public float EnergyBonus;
            /// <summary>全员突破风险减免（0.01 = 风险 -1%，作用于突破失败概率）</summary>
            public float BreakthroughBonus;
        }

        // 等级表：下标 0 对应 Lv1，依次递增；门槛严格递增
        private static readonly LevelInfo[] _levels =
        {
            new LevelInfo { Level = 1, PowerRequired = 0f,    EnergyBonus = 0.00f, BreakthroughBonus = 0.00f },
            new LevelInfo { Level = 2, PowerRequired = 500f,  EnergyBonus = 0.02f, BreakthroughBonus = 0.01f },
            new LevelInfo { Level = 3, PowerRequired = 1500f, EnergyBonus = 0.04f, BreakthroughBonus = 0.02f },
            new LevelInfo { Level = 4, PowerRequired = 3500f, EnergyBonus = 0.06f, BreakthroughBonus = 0.03f },
            new LevelInfo { Level = 5, PowerRequired = 7000f, EnergyBonus = 0.08f, BreakthroughBonus = 0.04f },
        };

        public static int MaxLevel => _levels.Length;

        /// <summary>按组织实力折算等级（1~5）。</summary>
        public static int GetLevel(float power)
        {
            int level = 1;
            for (int i = 0; i < _levels.Length; i++)
            {
                if (power >= _levels[i].PowerRequired) level = _levels[i].Level;
            }
            return level;
        }

        public static LevelInfo GetInfo(int level)
        {
            if (level < 1) level = 1;
            if (level > MaxLevel) level = MaxLevel;
            return _levels[level - 1];
        }

        /// <summary>升到下一级还需的组织实力；已满级返回 0。</summary>
        public static float GetNextGap(int level, float power)
        {
            if (level >= MaxLevel) return 0f;
            float next = _levels[level].PowerRequired;
            return System.Math.Max(0f, next - power);
        }

        /// <summary>全员超能能量获取加成（按等级）。</summary>
        public static float GetEnergyBonus(int level) => GetInfo(level).EnergyBonus;

        /// <summary>全员突破风险减免（按等级）。</summary>
        public static float GetBreakthroughBonus(int level) => GetInfo(level).BreakthroughBonus;
    }
}
