using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    internal static class DimensionAnimalRules
    {
        // 对应原版 Subspecies 的非智慧物种繁殖年龄及 Actor 的年龄分段。
        internal static int Maturity(int lifespan) => (int)Math.Ceiling(Math.Pow(lifespan, 0.55) * 1.1);

        internal static bool CanBreed(double now, double born, int initialAge, int lifespan,
            int offspring, int children, double lastBirth, int timeoutMonths, bool immortal, int? breedingAge = null)
        {
            if (born > now || lifespan < 1 || offspring < 1 || now - lastBirth < timeoutMonths * 5d) return false;
            int age = initialAge + (int)((now - born) / 60d);
            if (age < (breedingAge ?? Maturity(lifespan))) return false;
            float ratio = immortal ? 0f : (float)age / lifespan;
            float factor = ratio > 0.9f ? 0.1f : ratio > 0.7f ? 0.2f :
                ratio > 0.5f ? 0.5f : ratio > 0.3f ? 0.8f : 1f;
            return children < Math.Ceiling(offspring * factor);
        }

        internal static bool PairedBirth(List<string> traits) =>
            traits != null && traits.Contains("reproduction_strategy_viviparity") &&
            traits.Contains("reproduction_sexual") && !traits.Contains("reproduction_strategy_oviparity") &&
            !traits.Contains("hovering");

        internal static bool Related(long a, long a1, long a2, long b, long b1, long b2) =>
            a == b1 || a == b2 || b == a1 || b == a2 ||
            (a1 > 0 && (a1 == b1 || a1 == b2)) || (a2 > 0 && (a2 == b1 || a2 == b2));

        // 只取相邻四格。行尾与下一行行首不相邻。
        internal static IEnumerable<int> Neighbors(int x, int y, int width, int height)
        {
            int cell = x + y * width;
            if (x > 0) yield return cell - 1;
            if (x + 1 < width) yield return cell + 1;
            if (y > 0) yield return cell - width;
            if (y + 1 < height) yield return cell + width;
        }
    }
}
