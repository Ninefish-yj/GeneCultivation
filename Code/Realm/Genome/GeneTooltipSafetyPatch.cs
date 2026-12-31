
using HarmonyLib;

namespace Code.Realm.Genome
{
    [HarmonyPatch(typeof(Chromosome), nameof(Chromosome.getNotConnectedText))]
    public static class ChromosomeNotConnectedTextPatch
    {
        private const string Placeholder = "<color=#444444>???????</color>";

        private static bool Prefix(char pChar, ref string __result)
        {
            if (pChar == 'A' || pChar == 'C' || pChar == 'G' || pChar == 'T') return true;
            __result = Placeholder;
            return false;
        }
    }
}
