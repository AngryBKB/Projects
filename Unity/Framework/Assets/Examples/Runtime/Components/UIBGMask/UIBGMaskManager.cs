using System.Collections.Generic;
using Framework.Core;
using UnityEngine;

namespace Examples
{
    [DefaultExecutionOrder(-10)]
    public class UIBGMaskManager : MonoSingleton<UIBGMaskManager>
    {
        private UIBGMaskHandler handler;
        private UIBGMask current;
        private readonly List<UIBGMask> masks = new List<UIBGMask>(4);

        protected override void Init()
        {
            var go = new GameObject("Mask");
            handler = go.AddComponent<UIBGMaskHandler>();
            handler.SetParent(transform);
            handler.button.AddListener(OnAction);
        }

        public static void Add(UIBGMask mask)
        {
            if (hasInstance)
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
            if (hasInstance)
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
                current.OnDeactive();
            }

            current = mask;
            if (current == null)
            {
#if UNITY_EDITOR
                if (!GameApplication.hasInstance || GameApplication.Instance.isExitingPlayMode)
                {
                    return;
                }
#endif
                
                handler.SetActive(false);
                handler.SetParent(transform);
            }
            else
            {
                handler.SetActive(true);
                current.OnSetup(handler);
                current.OnActive();
            }
        }

        private void OnAction()
        {
            if (current != null)
            {
                current.InvokeClicked();
            }
        }

        protected override void OnDestroy()
        {
            if (handler != null)
            {
                Destroy(handler.cachedGameObject);
                handler = null;
            }
            
            masks.Clear();
            base.OnDestroy();
        }
    }
}