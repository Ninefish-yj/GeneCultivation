// ============================================================
// 超能 × 阶位 → 特效签名（技能方案 B 的第一步）
// 目标：让**每个超能**在每个阶位都有可区分的表现，而不是 398 个超能共用一套。
// 做法：Category 决定"形态语言"，SubCategory/元素决定色与纹路，Tier 决定规模与层级。
// 说明：这是"表现层签名"，不新增 5174 个技能条目（那会撑爆技能栏与存档）；
//       技能实体仍按阶位注册，但**演出完全按超能身份分派**。
// ============================================================

namespace Code.Combat.Fx
{
    public struct PrototypeFxProfile
    {
        public FxForm Form;
        public string Element;
        public string Motif;     // 场域纹路 key（m1/m2/m3 等）
        public float ScaleMul;
    }

    public static class PrototypeFxProfileTable
    {
        /// <summary>取该单位"当前超能 + 当前阶位"的演出签名</summary>
        public static PrototypeFxProfile For(Actor pActor, int pTier)
        {
            var p = new PrototypeFxProfile
            {
                Form = FxForm.Heavy,
                Element = null,
                Motif = null,
                ScaleMul = 1f
            };
            try
            {
                if (pActor == null) return p;
                var def = Code.Realm.Prototype.PrototypeRegistry.GetForActor(pActor);
                string cat = def != null && !string.IsNullOrEmpty(def.Category) ? def.Category : "";
                string sub = def != null && !string.IsNullOrEmpty(def.SubCategory) ? def.SubCategory : "";

                // ① 大类 → 形态语言
                if (cat.Contains("元素")) { p.Form = FxForm.Ranged; p.Element = ElementFromSub(sub); p.Motif = "m3"; }
                else if (cat.Contains("自然")) { p.Form = FxForm.Domain; p.Element = "wood"; p.Motif = "m3"; }
                else if (cat.Contains("精神")) { p.Form = FxForm.Ranged; p.Element = "spirit"; p.Motif = "m2"; }
                else if (cat.Contains("时空")) { p.Form = FxForm.Domain; p.Element = "space"; p.Motif = "m2"; }
                else if (cat.Contains("光明")) { p.Form = FxForm.Ultimate; p.Element = "light"; p.Motif = "m1"; }
                else if (cat.Contains("黑暗")) { p.Form = FxForm.Ultimate; p.Element = "dark"; p.Motif = "m1"; }
                else if (cat.Contains("生命")) { p.Form = FxForm.Light; p.Element = "wood"; p.Motif = "m3"; }
                else if (cat.Contains("死亡")) { p.Form = FxForm.Heavy; p.Element = "blood"; p.Motif = "m2"; }
                else if (cat.Contains("强化") || cat.Contains("戍卫")) { p.Form = FxForm.Lunge; p.Element = "metal"; p.Motif = "m3"; }
                else if (cat.Contains("星辰") || cat.Contains("机关")) { p.Form = FxForm.Ranged; p.Element = "machine"; p.Motif = "m2"; }
                else if (cat.Contains("血族")) { p.Form = FxForm.Heavy; p.Element = "blood"; p.Motif = "m1"; }
                else if (cat.Contains("神话")) { p.Form = FxForm.Ultimate; p.Element = "spirit"; p.Motif = "m1"; }

                // ② 阶位 → 规模与形态强化（低阶克制、高阶复杂）
                if (pTier <= 3) p.Form = p.Form == FxForm.Ultimate ? FxForm.Heavy : FxForm.Light;
                else if (pTier <= 6 && p.Form == FxForm.Ultimate) p.Form = FxForm.Domain;
                p.ScaleMul = 0.9f + 0.03f * pTier;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            return p;
        }

        private static string ElementFromSub(string pSub)
        {
            try
            {
                if (string.IsNullOrEmpty(pSub)) return "fire";
                if (pSub.Contains("火") || pSub.Contains("炎")) return "fire";
                if (pSub.Contains("冰") || pSub.Contains("霜")) return "ice";
                if (pSub.Contains("雷") || pSub.Contains("电")) return "thunder";
                if (pSub.Contains("水")) return "water";
                if (pSub.Contains("风")) return "wind";
                if (pSub.Contains("土") || pSub.Contains("岩")) return "earth";
                if (pSub.Contains("木") || pSub.Contains("草")) return "wood";
                if (pSub.Contains("金")) return "metal";
                if (pSub.Contains("光")) return "light";
                if (pSub.Contains("暗") || pSub.Contains("影")) return "dark";
                if (pSub.Contains("血")) return "blood";
                if (pSub.Contains("灵")) return "spirit";
                if (pSub.Contains("空间") || pSub.Contains("虚空")) return "space";
                if (pSub.Contains("机械") || pSub.Contains("机")) return "machine";
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            return "fire";
        }
    }
}