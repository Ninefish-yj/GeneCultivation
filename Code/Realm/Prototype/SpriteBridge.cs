// ============================================================
// 超能图鉴桥接层 · 万物有价 v2.0
// 连接：现有标签引擎（PrototypeTag） + 图鉴世界观（SpriteDef）
// 原则：不破坏现有效果，只叠加世界观设定层
// ============================================================

using System.Collections.Generic;

namespace Code.Realm.Prototype
{
    /// <summary>
    /// 超能图鉴桥接层
    /// 每个超能 = 现有PrototypeDef（效果） + SpriteDef（世界观设定）
    /// </summary>
    public static class SpriteBridge
    {
        private static Dictionary<string, SpriteDef> _byId;
        private static Dictionary<string, SpriteDef> _byPrototypeId;

        static SpriteBridge()
        {
            _byId = new Dictionary<string, SpriteDef>();
            _byPrototypeId = new Dictionary<string, SpriteDef>();
            
            foreach (var s in SpriteDatabase.All)
            {
                _byId[s.Id] = s;
            }
            
            // 自动映射：按名称匹配（中文名相同则关联）
            AutoMapByName();
        }

        /// <summary>按图鉴Id查询</summary>
        public static SpriteDef GetById(string spriteId)
        {
            return _byId.TryGetValue(spriteId, out var s) ? s : null;
        }

        /// <summary>按现有PrototypeId查询对应的图鉴设定</summary>
        public static SpriteDef GetByPrototypeId(string prototypeId)
        {
            return _byPrototypeId.TryGetValue(prototypeId, out var s) ? s : null;
        }

        /// <summary>自动按中文名映射（粗略匹配，可手动调整）</summary>
        private static void AutoMapByName()
        {
            var prototypeList = PrototypeRegistry.All;
            foreach (var p in prototypeList)
            {
                // 在图鉴里找同名的
                foreach (var s in SpriteDatabase.All)
                {
                    if (s.Name == p.NameZh)
                    {
                        _byPrototypeId[p.Id] = s;
                        break;
                    }
                }
            }
        }

        /// <summary>获取某单位的超能完整设定（用于UI显示）</summary>
        public static string GetSpriteDesc(string prototypeId)
        {
            var s = GetByPrototypeId(prototypeId);
            if (s == null) return "";
            
            return $"【{s.Series}·{s.Name}】\n" +
                   $"机制：{s.Mechanism}\n" +
                   $"画面：{s.Scene}\n" +
                   $"代价：{s.Cost}\n" +
                   $"克制：{s.Counter}\n" +
                   $"注：{s.Note}";
        }
    }
}
