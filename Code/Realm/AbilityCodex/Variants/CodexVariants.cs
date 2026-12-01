
using System;
using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    public static class CodexVariants
    {
        public const int PerEntrySoftLimit = 4;

        private static readonly Dictionary<string, List<CodexVariant>> _byEntry =
            new Dictionary<string, List<CodexVariant>>(StringComparer.Ordinal);

        private static readonly CodexVariant[] _empty = new CodexVariant[0];

        static CodexVariants()
        {
            Register();
        }

        private static void Register()
        {
            Register(AbilityCodexVariantData.Element);
            Register(AbilityCodexVariantData.Beast);
            Register(AbilityCodexVariantData.Body);
            Register(AbilityCodexVariantData.Perception);
            Register(AbilityCodexVariantData.Mind);
            Register(AbilityCodexVariantData.Space);
            Register(AbilityCodexVariantData.Time);
            Register(AbilityCodexVariantData.Life);
            Register(AbilityCodexVariantData.Death);
            Register(AbilityCodexVariantData.Fate);
            Register(AbilityCodexVariantData.Machine);
            Register(AbilityCodexVariantData.Concept);
        }

        private static void Register(CodexVariant[] pVariants)
        {
            if (pVariants == null) return;
            for (int i = 0; i < pVariants.Length; i++) Add(pVariants[i]);
        }

        private static void Add(CodexVariant pVariant)
        {
            if (pVariant == null || string.IsNullOrEmpty(pVariant.EntryId)) return;

            List<CodexVariant> list;
            if (!_byEntry.TryGetValue(pVariant.EntryId, out list))
            {
                list = new List<CodexVariant>(PerEntrySoftLimit);
                _byEntry[pVariant.EntryId] = list;
            }
            for (int i = 0; i < list.Count; i++)
            {
                if (string.Equals(list[i].VariantId, pVariant.VariantId, StringComparison.Ordinal)) return;
            }
            list.Add(pVariant);
        }

        public static IReadOnlyList<CodexVariant> Of(string pEntryId)
        {
            if (string.IsNullOrEmpty(pEntryId)) return _empty;
            List<CodexVariant> list;
            return _byEntry.TryGetValue(pEntryId, out list) ? (IReadOnlyList<CodexVariant>)list : _empty;
        }

        public static int Count
        {
            get
            {
                int n = 0;
                foreach (KeyValuePair<string, List<CodexVariant>> kv in _byEntry) n += kv.Value.Count;
                return n;
            }
        }
    }
}
