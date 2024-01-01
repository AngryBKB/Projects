using System.Collections.Generic;
using Framework.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    [DefaultExecutionOrder(-10)]
    public class UIBGMaskManager : MonoSingletonNoCreate<UIBGMaskManager>
    {
        [SerializeField]
        private  Color color = new Color(0f, 0f, 0f, 0.6f);
        
        private RectTransform bg;
        private UIBGMask current;
        private readonly List<UIBGMask> masks = new List<UIBGMask>(4);

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (Application.isPlaying && bg != null)
            {
                if (bg.TryGetComponent(out RawImage image))
                {
                    image.color = color;
                }
            }
        }
#endif

        protected override void Init()
        {
            var go = new GameObject("Mask");
            bg = go.AddComponent<RectTransform>();
            bg.SetParent(transform);
            bg.sizeDelta = UIRoot.GetScreenSize();

            var image = go.AddComponent<RawImage>();
            image.color = color;

            var btn = go.AddComponent<XButton>();
            btn.enableSound = false;
            btn.transition = Selectable.Transition.None;
            btn.AddListener(OnAction);

            go.SetActive(false);
        }

        public static void Add(UIBGMask mask)
        {
            if (Instance != null)
            {
                Instance.AddInternal(mask);
            }
        }

        private void AddInternal(UIBGMask mask)
        {
            masks.Add(mask);
            Show(masks[masks.Count - 1]);
        }

        public static void Remove(UIBGMask mask)
        {
            if (Instance != null)
            {
                Instance.RemoveInternal(mask);
            }
        }

        private void RemoveInternal(UIBGMask mask)
        {
            var count = masks.Count;
            for (var i = count - 1; i >= 0; i--)
            {
                if (masks[i] == mask)
                {
                    masks.RemoveAt(i);
                    count -= 1;
                    if (i == count)
                    {
                        UIBGMask temp;
                        if (count > 0)
                        {
                            temp = masks[count - 1];
                        }
                        else
                        {
                            temp = null;
                        }

                        Show(temp);
                    }
                    
                    break;
                }
            }
        }

        private void Show(UIBGMask mask)
        {
            if (current == mask)
            {
                return;
            }

            if (current != null)
            {
                current.OnDeactive(bg);
            }

            current = mask;
            if (current == null)
            {
#if UNITY_EDITOR
                if (Game.Instance == null || Game.Instance.isExitingPlayMode)
                {
                    return;
                }
#endif
                
                bg.gameObject.SetActive(false);
                bg.SetParent(transform);
            }
            else
            {
                bg.gameObject.SetActive(true);
                current.OnActive(bg);
            }
        }

        private void OnAction()
        {
            if (current != null)
            {
                current.OnClicked();
            }
        }

        protected override void OnDestroy()
        {
            if (bg != null)
            {
                Destroy(bg.gameObject);
                bg = null;
            }
            
            masks.Clear();
            base.OnDestroy();
        }
    }
}