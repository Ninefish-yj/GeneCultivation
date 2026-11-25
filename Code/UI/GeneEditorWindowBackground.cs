// ============================================================
// 文件: GeneEditorWindowBackground.cs
// 模组: 基因修炼 (GeneCultivation)
// 职责: 基因库窗口背景挂载——克隆原版亚种窗后，把底板背景替换为模组高清星云底图，
//       并在窗口最底层补一层纯色兜底，保证位图缺失/覆盖不到时不露白、不露世界地图。
//
// 拉伸契约（核实反编译 ScrollWindow）：
//   - 窗口底板 = 预制体根 GetChild(0)（_bg_rect）；其 sizeDelta 参与窗口滑出位置
//     计算（getHidePosRight/Left / getDistBetweenWindows），故**不改动底板自身
//     锚点与尺寸**，只换底板自带 Image 的 sprite。
//   - 位图层复用底板 Image，type=Simple 整张拉伸铺满底板，preserveAspect=false。
//   - 纯色兜底层挂在窗口根下最底层（siblingIndex=0），stretch 铺满根节点；
//     作为根级兄弟置于底板之前绘制，不会反盖位图。raycastTarget 关闭，不挡交互。
// ============================================================

using System;
using UnityEngine;
using UnityEngine.UI;
using Code.Core;

namespace Code.UI
{
    /// <summary>基因库窗口背景挂载（独立职责，不混入窗口生命周期与渲染逻辑）</summary>
    public static class GeneEditorWindowBackground
    {
        /// <summary>背景位图相对 GameResources 的路径（不含扩展名）</summary>
        private const string BgSpriteRel = "otherAssets/genesBackground";

        /// <summary>兜底层节点名（幂等查找用）</summary>
        private const string FallbackName = "[GC]BgFallback";

        /// <summary>在克隆窗口上挂接模组背景；任何失败仅记日志，不影响窗口本体</summary>
        public static void Apply(ScrollWindow window)
        {
            if (window == null) return;
            try
            {
                // 反编译 ScrollWindow.init：底板 = 根节点第 0 子节点
                Transform bgRoot = window.transform.childCount > 0
                    ? window.transform.GetChild(0)
                    : window.transform;

                Image bgImage = bgRoot.GetComponent<Image>();
                if (bgImage == null)
                    bgImage = bgRoot.GetComponentInChildren<Image>(true);

                Sprite bgSprite = GeneIconCache.GetUiIcon(BgSpriteRel);

                if (bgImage != null)
                {
                    if (bgSprite != null)
                    {
                        bgImage.sprite = bgSprite;
                        bgImage.type = Image.Type.Simple;
                        bgImage.preserveAspect = false;
                        bgImage.color = Color.white;   // 不沿用原版染色，避免叠色
                    }
                    DSDebug.Verbose("[GeneCultivation][Bg] 背景节点=" + bgRoot.name +
                        " ImageFound=" + (bgImage != null) + " SpriteLoaded=" + (bgSprite != null));
                }
                else
                {
                    DSDebug.Warning("[GeneCultivation][Bg] 底板未找到 Image: " + bgRoot.name);
                }

                EnsureFallback(window.transform);
            }
            catch (Exception e)
            {
                DSDebug.Warning("[GeneCultivation][Bg] 背景挂载异常: " + e.Message);
            }
        }

        /// <summary>窗口根下最底层纯色兜底 Image（深空紫黑），stretch 铺满根节点。幂等。</summary>
        private static void EnsureFallback(Transform windowRoot)
        {
            var existing = windowRoot.Find(FallbackName);
            if (existing != null) return;

            var go = new GameObject(FallbackName, typeof(RectTransform));
            go.transform.SetParent(windowRoot, false);
            Stretch((RectTransform)go.transform);

            var img = go.AddComponent<Image>();
            img.color = DSUITheme.WindowBg;
            img.type = Image.Type.Simple;
            img.raycastTarget = false;

            // 最底层先绘制，底板位图与窗口内容叠在其上
            go.transform.SetAsFirstSibling();
        }

        /// <summary>四边 Stretch 铺满父节点，偏移归零</summary>
        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
