
namespace Code.Data
{
    public static class ActorLookup
    {
        public static Actor ById(long pId)
        {
            if (pId <= 0) return null;
            if (World.world == null || World.world.units == null) return null;
            try
            {
                return World.world.units.get(pId) as Actor;
            }
            catch (System.Exception __safeEx)
            { Code.Core.Safe.Report("ActorLookup", __safeEx); return null; }
        }
    }
}
