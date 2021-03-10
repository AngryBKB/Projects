using Framework.Core;
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

namespace Framework.Editor
{
    public static class XUICreateEditor
    {
        private static UIRoot uiRoot;

        public static UIRoot UIRoot
        {
            get
            {
                if (uiRoot == null)
                {
                    uiRoot = Object.FindObjectOfType<UIRoot>();
                }

                if (uiRoot == null)
                {
                    uiRoot = UIRoot.CreateUIRoot();
                }

                return uiRoot;
            }
        }

        [MenuItem("GameObject/UI/XText")]
        private static void CreateXText()
        {
            var xText = CreateUIElementRoot<XText>("XText", new Vector2(160, 30));
            xText.text = "New XText";
            xText.alignment = TextAnchor.MiddleCenter;
            xText.raycastTarget = false;

            PlaceUIElementRoot(xText.gameObject);
            Selection.activeGameObject = xText.gameObject;
        }

        [MenuItem("GameObject/UI/XImage")]
        private static void CreateXImage()
        {
            var xImage = CreateUIElementRoot<XImage>("XImage", new Vector2(100, 100));
            xImage.raycastTarget = false;

            PlaceUIElementRoot(xImage.gameObject);
            Selection.activeGameObject = xImage.gameObject;
        }

        [MenuItem("GameObject/UI/XButton")]
        private static void CreateXButton()
        {
            var xButton = CreateUIElementRoot<XButton>("XButton", new Vector2(160, 30));

            var xImage = xButton.gameObject.AddComponent<XImage>();
            xImage.type = Image.Type.Sliced;
            xImage.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            xButton.targetGraphic = xImage;

            var xText = CreateUIElementRoot<XText>("XText", new Vector2(160, 30));
            GameObjectUtility.SetParentAndAlign(xText.gameObject, xButton.gameObject);

            xText.text = "New XButton";
            xText.alignment = TextAnchor.MiddleCenter;
            xText.color = new Color32(50, 50, 50, 255);
            xText.raycastTarget = false;
            var textRectTransform = xText.GetComponent<RectTransform>();
            textRectTransform.anchorMin = Vector2.zero;
            textRectTransform.anchorMax = Vector2.one;
            textRectTransform.offsetMin = Vector2.zero;
            textRectTransform.offsetMax = Vector2.zero;

            PlaceUIElementRoot(xButton.gameObject);
            Selection.activeGameObject = xButton.gameObject;
        }

        [MenuItem("GameObject/UI/XRawImage")]
        private static void CreateXRawImage()
        {
            var xRawImage = CreateUIElementRoot<XRawImage>("XRawImage", new Vector2(100, 100));
            xRawImage.raycastTarget = false;

            PlaceUIElementRoot(xRawImage.gameObject);
            Selection.activeGameObject = xRawImage.gameObject;
        }

        private static T CreateUIElementRoot<T>(string name, Vector2 size) where T : MonoBehaviour
        {
            var component = new GameObject(name, typeof(RectTransform)).AddComponent<T>();
            component.GetComponent<RectTransform>().sizeDelta = size;
            return component;
        }

        private static void PlaceUIElementRoot(GameObject gameObject)
        {
            var parent = GetUIElementParent();
            GameObjectUtility.SetParentAndAlign(gameObject, parent);
            GameObjectUtility.EnsureUniqueNameForSibling(gameObject);
            Undo.RegisterCreatedObjectUndo(gameObject, $"Create {gameObject.name}");
        }

        private static GameObject GetUIElementParent()
        {
            GameObject parent;
            var selectObjs = Selection.gameObjects;
            if (selectObjs.Length > 0 && selectObjs[0].GetComponentsInParent<Canvas>(true).Length > 0)
            {
                parent = selectObjs[0];
            }
            else
            {
                parent = UIRoot.transform.Find("Canvas/Main").gameObject;
            }

            return parent;
        }
    }
}