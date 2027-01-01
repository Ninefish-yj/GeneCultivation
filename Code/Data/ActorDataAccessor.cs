namespace Code.Data
{
    /// <summary>直接访问当前单位的原版字段。对象池复用或更换档案后，旧数据不会滞留在缓存中。</summary>
    public static class ActorDataAccessor
    {
        public static ActorData GetData(Actor actor) => actor?.data;

        public static BaseStats GetStats(Actor actor) => actor?.stats;

        public static void SetData(Actor actor, ActorData data)
        {
            if (actor != null) actor.data = data;
        }
    }
}
