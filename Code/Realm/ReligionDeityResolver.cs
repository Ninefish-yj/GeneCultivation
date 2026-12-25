
using Code.Data;

namespace Code.Realm
{
	/// <summary>
	/// 把一个宗教映射到其信仰对象：在世创教者本人，或回归池中对应的上代真神记录。
	/// 池内匹配走稳定键（ActorUid → 神名 → 普通名），不再只按 creator_name 精确比对。
	/// </summary>
	public static class ReligionDeityResolver
	{
		/// <summary>解析宗教对应的神。返回池内真神记录；若信仰对象是在世创教者则返回 null。</summary>
		public static TrueGodManager.TrueGodData ResolveDeity(Religion religion, out string displayText)
		{
			displayText = "";
			if (religion == null) return null;

			Actor creator = ActorLookup.ById(religion.data.creator_id);
			if (creator != null)
			{
				string divine = RealmMechanics.GetLocalizedDivineName(creator);
				displayText = !string.IsNullOrEmpty(divine) ? divine : creator.getName();
				// 创教者本人仍在世：信仰对象即其本人，不属于回归池召回。
				return null;
			}

			string creatorName = religion.data.creator_name;
			if (string.IsNullOrEmpty(creatorName)) return null;

			TrueGodManager.TrueGodData god = TrueGodManager.FindGodByChantKey(creatorName);
			if (god == null) return null;

			displayText = TrueGodManager.GetGodDisplayName(god);
			return god;
		}

		/// <summary>旧兼容签名：返回展示名，out 一个可被 <see cref="TrueGodManager.FindGodByChantKey"/> 命中的键。</summary>
		public static string ResolveDeityName(Religion religion, out string summonKey)
		{
			summonKey = null;
			TrueGodManager.TrueGodData god = ResolveDeity(religion, out string text);
			if (god == null) return text;
			summonKey = !string.IsNullOrEmpty(god.ActorUid) ? god.ActorUid : TrueGodManager.GetGodDisplayName(god);
			return text;
		}
	}
}
