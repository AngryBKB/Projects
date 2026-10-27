using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Logger;
using UnityEngine;

namespace Framework.Core.Game
{
    public class UIGroup : MonoBehaviour
    {
        private RectTransform rectTransform;
        private Canvas canvas;
        private UIManager uiManager;
        private UIGroupConfig config;
        private int canvasSortingOrder;
        private int currentSortingOrder;
        
        private readonly List<UIOperation> openedOps = new List<UIOperation>();
        private readonly List<UIOperation> openingOps = new List<UIOperation>();

        public event Action<UIGroup, UIOperation> onUIOpenedEvent;
        public event Action<UIGroup, UIOperation> onUIClosedEvent;

        public IReadOnlyList<UIOperation> OpenedOps
        {
            get
            {
                return openedOps;
            }
        }

        public void Init(UIManager inUIManager, UIGroupConfig inConfig)
        {
            uiManager = inUIManager;
            config = inConfig;
            rectTransform = transform as RectTransform;
            canvas = GetComponent<Canvas>();
            canvasSortingOrder = canvas.sortingOrder;
            currentSortingOrder = canvasSortingOrder;
        }

        public void OnOffsetChange()
        {
            foreach (var op in openedOps)
            {
                SetUIOffset(op);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void SetUIOffset(UIOperation op)
        {
            var rect = (RectTransform)op.ui.transform;
            UIUtility.SetUIOffset(rect, uiManager.offset);
        }

        public UIGroupConfig GetConfig()
        {
            return config;
        }

        public UIOperation OpenUI(UIConfig uiConfig, object[] args)
        {
            var op = UIManager.RequireUIOperation(uiConfig);
            op.parent = rectTransform;
            op.args = args;
            openingOps.Add(op);
            return op;
        }

        private UIOperation FindOperation(int id)
        {
            foreach (var op in openedOps)
            {
                if (op.id == id)
                {
                    return op;
                }
            }
            
            foreach (var op in openingOps)
            {
                if (op.id == id)
                {
                    return op;
                }
            }

            return null;
        }

        private void Update()
        {
            if (openingOps.Count == 0)
            {
                return;
            }
            
            var op = openingOps[0];
            if (op.state == UIState.Waiting)
            {
                op.Open();
            }
            else if (op.state != UIState.Loading)
            {
                if (op.state == UIState.LoadComplete && !op.isError)
                {
                    OnUIOpened(op);
                }
                else
                {
                    op.Complete();
                    op.Clear();
                    Log.ErrorFormat("open panel error: {0}", op.id);
                }

                openingOps.RemoveAt(0);
            }
        }

        public bool OnEscape()
        {
            if (!config.Escapable)
            {
                return false;
            }
            
            if (openingOps.Count > 0 || openedOps.Count == 0)
            {
                return false;
            }

            var index = openedOps.Count - 1;
            var op = openedOps[index];
            if (!op.config.Closable)
            {
                return false;
            }

            if (op.ui.Escape())
            {
                CloseUI(op);
                openedOps.RemoveAt(index);
            }
            
            return true;
        }

        public void CloseUI(int id, bool force)
        {
            for (var i = openingOps.Count - 1; i >= 0; i--)
            {
                var op = openingOps[i];
                if (!op.locked && id == op.id && (force || op.config.Closable))
                {
                    CloseUI(op);
                    openingOps.RemoveAt(i);
                    return;
                }
            }
            
            for (var i = openedOps.Count - 1; i >= 0; i--)
            {
                var op = openedOps[i];
                if (!op.locked && id == op.id && (force || op.config.Closable))
                {
                    CloseUI(op);
                    openedOps.RemoveAt(i);
                    return;
                }
            }
        }

        public void CloseUI(UIOperation operation, bool force)
        {
            for (var i = 0; i < openingOps.Count; i++)
            {
                var op = openingOps[i];
                if (!op.locked && operation == op && (force || op.config.Closable))
                {
                    CloseUI(op);
                    openingOps.RemoveAt(i);
                    return;
                }
            }
            
            for (var i = 0; i < openedOps.Count; i++)
            {
                var op = openedOps[i];
                if (!op.locked && operation == op && (force || op.config.Closable))
                {
                    CloseUI(op);
                    openedOps.RemoveAt(i);
                    return;
                }
            }
        }
        
        public void CloseAllUI(bool force, List<int> exclude = null)
        {
            var hasExclude = exclude != null && exclude.Count > 0;
            for (var i = openingOps.Count - 1; i >= 0; i--)
            {
                var op = openingOps[i];
                if (!op.locked && (force || op.config.Closable) && (!hasExclude || !exclude.Contains(op.config.ID)))
                {
                    CloseUI(op);
                    openingOps.RemoveAt(i);
                }
            }

            for (var i = openedOps.Count - 1; i >= 0; i--)
            {
                var op = openedOps[i];
                if (!op.locked && (force || op.config.Closable) && (!hasExclude || !exclude.Contains(op.config.ID)))
                {
                    CloseUI(op);
                    openedOps.RemoveAt(i);
                }
            }
        }
        
        private void CloseUI(UIOperation op)
        {
            OnUIClosed(op);
            var id = op.id;
            op.Close();
            GameApplication.events.Dispatch(UIEventType.OnUIClosed, id);
        }

        private void OnUIOpened(UIOperation op)
        {
            openedOps.Add(op);

            currentSortingOrder += 100;
            op.ui.SetSortingOrder(currentSortingOrder);

            SetUIOffset(op);

            if (onUIOpenedEvent != null)
            {
                onUIOpenedEvent.Invoke(this, op);
            }
            
            op.Complete();
            GameApplication.events.Dispatch(UIEventType.OnUIOpened, op.id);
        }

        private void OnUIClosed(UIOperation op)
        {
            var count = openedOps.Count;
            if (count > 0)
            {
                var last = openedOps[count - 1];
                if (last == op)
                {
                    if (count > 1)
                    {
                        last = openedOps[count - 2];
                        currentSortingOrder = last.ui.GetSortingOrder();
                    }
                    else
                    {
                        currentSortingOrder = canvasSortingOrder;
                    }
                }
            }
            else
            {
                currentSortingOrder = canvasSortingOrder;
            }
            
            if (onUIClosedEvent != null)
            {
                onUIClosedEvent.Invoke(this, op);
            }
        }
        
        public UIOperation GetUIOperation(int id)
        {
            for (var i = openedOps.Count - 1; i >= 0; i--)
            {
                var op = openedOps[i];
                if (op.id == id)
                {
                    return op;
                }
            }

            return null;
        }
        
        public bool IsExistUI(int id)
        {
            foreach (var op in openedOps)
            {
                if (op.id == id)
                {
                    return true;
                }
            }
            
            return false;
        }
        
        public bool IsOpeningUI()
        {
            return openingOps.Count > 0;
        }

        public Transform GetTransform()
        {
            return rectTransform;
        }

#if UNITY_EDITOR
        public void ToString(System.Text.StringBuilder builder)
        {
            builder.AppendFormat("{0}:\n", config.Layer);
            
            builder.AppendFormat("Opened Panels({0}):\n", openedOps.Count);
            foreach (var op in openedOps)
            {
                builder.AppendFormat("id:{0}   asset:{1}\n", op.id, op.config.Asset);
            }

            builder.Append('\n');

            builder.AppendFormat("Opening Panels({0}):\n", openingOps.Count);
            foreach (var op in openingOps)
            {
                builder.AppendFormat("id:{0}   state:{1}\n", op.id, op.state);
            }

            builder.Append('\n');
        }
#endif
    }
}