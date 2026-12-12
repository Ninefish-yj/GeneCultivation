using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 世界格到 Sprite 尺寸的换算：把"想要占几格"翻成 CombatFxCore.Spawn 需要的 px 倍率。
    /// 各演出层统一走这里，避免每处各抄一份公式。
    /// </summary>
    internal static class FxScale
    {
        internal static float Px(Sprite sprite, float worldTiles)
        {
            if (sprite == null) return 0.1f;
            float texW = Mathf.Max(1f, sprite.rect.width);
            float ppu = Mathf.Max(1f, sprite.pixelsPerUnit);
            return worldTiles * ppu / (texW * 100f);
        }
    }
}
