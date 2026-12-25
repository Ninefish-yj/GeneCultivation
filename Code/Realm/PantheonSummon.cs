
namespace Code.Realm
{
	/// <summary>
	/// 年度自动念诵入口。原“每年 35% 盲抽”已重构为有条件的两阶段仪式，
	/// 实际流程见 <see cref="PantheonRiteSession"/>；此处仅保留对外调用点。
	/// </summary>
	public static class PantheonSummon
	{
		/// <summary>由年度管线调用：推进自动预兆与降临流程。</summary>
		public static void AnnualSummonCheck()
		{
			PantheonRiteSession.AnnualRiteCheck();
		}
	}
}
