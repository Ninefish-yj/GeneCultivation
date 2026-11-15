// ============================================================
// 文件: Code/Data/ActorLookup.cs
// 职责: 按 ID 取单位的**唯一实现**（原 SystemManagerExtensions/AnnualTickManager/
//       DimensionRealmManager/DisasterManager 各自复制过一份）。
// 约定: 世界未就绪/单位已不在时返回 null，不抛异常（调用方按 null 处理）。
// ============================================================

namespace Code.Data
{
    public static class ActorLookup
    {
        /// <summary>按 ID 查找单位；找不到返回 null</summary>
        public static Actor ById(long pId)
        {
            if (pId <= 0) return null;
            if (World.world == null || World.world.units == null) return null;
            try
            {
                // 走原版 SystemManager.get(long)：一次字典查，避免反射取 dict（跨程序集 FieldAccessException）
                return World.world.units.get(pId) as Actor;
            }
            catch (System.Exception)
            {
                return null;
            }
        }
    }
}
