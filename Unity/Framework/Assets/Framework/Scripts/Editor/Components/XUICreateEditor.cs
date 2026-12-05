using Framework.Core;
using TMPro;
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using Framework.Core.Game;

namespace Framework.Editor
{
    public static class XUICreateEditor
    {
        private static GameObject GetParent(MenuCommand menuCommand)
        {
            if (menuCommand.context is GameObject go)
            {
                if (go.GetComponentsInParent<Canvas>(true).Length > 0)
                {
                    return go;
                }
            }

            var root = Object.FindObjectOfType<UIRoot>();
            if (root == null)
            {
                root = UIRoot.CreateUIRoot();
            }

            return root.transform.Find("UI Layers/Page").gameObject;
        }

        [MenuItem("GameObject/UI/XText")]
        private static void CreateXText(MenuCommand menuCommand)
        {
            var parent = GetParent(menuCommand);
            var child = CreateXTextInternal();
            PlaceUIElementRoot(child, parent);
        }

        private static GameObject CreateXTextInternal()
        {
            var gameObject = new GameObject("XText");
            
            var rectTransform = gameObject.AddComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(160, 30);
            
            var xText = gameObject.AddComponent<XText>();
            xText.text = "New Text";
            xText.alignment = TextAnchor.MiddleCenter;
            xText.raycastTarget = false;

            return gameObject;
        }

        [MenuItem("GameObject/UI/XLocText")]
        private static void CreateXLocText(MenuCommand menuCommand)
        {
            var parent = GetParent(menuCommand);
            var child = CreateXLocTextInternal();
            PlaceUIElementRoot(child, parent);
        }

        private static GameObject CreateXLocTextInternal()
        {
            var gameObject = new GameObject("XLocText");

            var rectTransform = gameObject.AddComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(160, 30);

            var xLocText = gameObject.AddComponent<XLocText>();
            xLocText.text = "New LocText";
            xLocText.alignment = TextAnchor.MiddleCenter;
            xLocText.raycastTarget = false;

            return gameObject;
        }

        [MenuItem("GameObject/UI/XTextMeshProUGUI")]
        private static void CreateXTextMeshProUGUI(MenuCommand menuCommand)
        {
            var parent = GetParent(menuCommand);
            var child = CreateXTextMeshProUGUIInternal();
            PlaceUIElementRoot(child, parent);
        }

        private static GameObject CreateXTextMeshProUGUIInternal()
        {
            var gameObject = new GameObject("XTextMeshProUGUI");

            var rectTransform = gameObject.AddComponent<RectTransform>();
            rectTransform.sizeDelta = TMP_Settings.defaultTextMeshProUITextContainerSize;

            var xText = gameObject.AddComponent<XTextMeshProUGUI>();
            xText.text = "New Text";
            xText.alignment = TextAlignmentOptions.Center;
            xText.raycastTarget = false;
            xText.font = TMP_Settings.defaultFontAsset;

            return gameObject;
        }

        [MenuItem("GameObject/UI/XLocTextMeshProUGUI")]
        private static void CreateXLocTextMeshProUGUI(MenuCommand menuCommand)
        {
            var parent = GetParent(menuCommand);
            var child = CreateXLocTextMeshProUGUIInternal();
            PlaceUIElementRoot(child, parent);
        }

        private static GameObject CreateXLocTextMeshProUGUIInternal()
        {
            var gameObject = new GameObject("XLocTextMeshProUGUI");

            var rectTransform = gameObject.AddComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(200, 50);

            var xLocText = gameObject.AddComponent<XLocTextMeshProUGUI>();
            xLocText.text = "New LocText";
            xLocText.alignment = TextAlignmentOptions.Center;
            xLocText.raycastTarget = false;
            xLocText.font = TMP_Settings.defaultFontAsset;

            return gameObject;
        }

        [MenuItem("GameObject/UI/XImage")]
        private static void CreateXImage(MenuCommand menuCommand)
        {
            var parent = GetParent(menuCommand);
            var child = CreateXImageInternal();
            PlaceUIElementRoot(child, parent);
        }

        private static GameObject CreateXImageInternal()
        {
            var gameObject = new GameObject("XImage");

            var rectTransform = gameObject.AddComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(100, 100);

            var xImage = gameObject.AddComponent<XImage>();
            xImage.raycastTarget = false;

            return gameObject;
        }
        
        [MenuItem("GameObject/UI/XRawImage")]
        private static void CreateXRawImage(MenuCommand menuCommand)
        {
            var parent = GetParent(menuCommand);
            var child = CreateXRawImageInternal();
            PlaceUIElementRoot(child, parent);
        }

        private static GameObject CreateXRawImageInternal()
        {
            var gameObject = new GameObject("XRawImage");

            var rectTransform = gameObject.AddComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(100, 100);

            var xRawImage = gameObject.AddComponent<XRawImage>();
            xRawImage.raycastTarget = false;

            return gameObject;
        }

        [MenuItem("GameObject/UI/XButton")]
        private static void CreateXButton(MenuCommand menuCommand)
        {
            var parent = GetParent(menuCommand);
            var button = CreateXButtonInternal("XButton", new Vector2(160, 30));
            var text = CreateXTextInternal();
            var xText = text.GetComponent<XText>();
            xText.color = new Color(0.1961f, 0.196f, 0.1961f);
            var textRect = text.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            PlaceUIElementRoot(text, button);
            PlaceUIElementRoot(button, parent);
        }

        private static GameObject CreateXButtonInternal(string name, Vector2 size)
        {
            var gameObject = new GameObject(name);

            var rectTransform = gameObject.AddComponent<RectTransform>();
            rectTransform.sizeDelta = size;

            var xButton = gameObject.AddComponent<XButton>();
            var xImage = gameObject.AddComponent<XImage>();
            xImage.type = Image.Type.Sliced;
            xImage.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            xButton.targetGraphic = xImage;

            return gameObject;
        }

        [MenuItem("GameObject/UI/XButton (TMP)")]
        private static void CreateXButtonTMP(MenuCommand menuCommand)
        {
            var parent = GetParent(menuCommand);
            var button = CreateXButtonInternal("XButton (TMP)", TMP_Settings.defaultTextMeshProUITextContainerSize);
            var text = CreateXTextMeshProUGUIInternal();
            var xText = text.GetComponent<XTextMeshProUGUI>();
            xText.color = new Color(0.1961f, 0.196f, 0.1961f);
            var textRect = text.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            PlaceUIElementRoot(text, button);
            PlaceUIElementRoot(button, parent);
        }

        private static void PlaceUIElementRoot(GameObject child, GameObject parent)
        {
            GameObjectUtility.EnsureUniqueNameForSibling(child);
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(child, parent.scene);
            GameObjectUtility.SetParentAndAlign(child, parent);
            Undo.RegisterCreatedObjectUndo(child, $"Create {child.name}");
            Selection.activeGameObject = child;
        }
    }
}