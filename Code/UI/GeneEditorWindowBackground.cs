
using System;
using UnityEngine;
using UnityEngine.UI;
using Code.Core;

namespace Code.UI
{
    public static class GeneEditorWindowBackground
    {
        private const string BgSpriteRel = "otherAssets/genesBackground";

        private const string FallbackName = "[GC]BgFallback";

        public static void Apply(ScrollWindow window)
        {
            if (window == null) return;
            try
            {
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
                        bgImage.color = Color.white;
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

            go.transform.SetAsFirstSibling();
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
