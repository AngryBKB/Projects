using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Logger;
using UnityEngine;
using LogType = Framework.Logger.LogType;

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
            GameApplication.events.Dispatch(UIEventType.OnUICreate, op);
            return op;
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
            else if (op.state == UIState.Loading)
            {
                if (op.openTime > 0)
                {
                    var waitTime = Time.realtimeSinceStartup - op.openTime;
                    if (waitTime > 5)
                    {
                        op.LoadTimeout();
                    }
                }
            }
            else
            {
                openingOps.RemoveAt(0);
                if (op.state == UIState.LoadComplete && !op.isError)
                {
                    OnUIOpened(op);
                }
                else
                {
                    Log.ErrorFormat("open panel error: {0}", op.id);
                    GameApplication.events.Dispatch(UIEventType.OnUIClosing, op);
                    
                    op.Complete();
                    op.Close();
                    
                    GameApplication.events.Dispatch(UIEventType.OnUIClosed, op);
                }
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
            if (!CanCloseUI(op, UICloseFlag.Normal))
            {
                return false;
            }

            if (Log.IsLogTypeAllowed(LogType.Debug))
            {
                Log.DebugFormat($"handle escape: {op.id}", op.ui);
            }
            
            if (op.ui.Escape())
            {
                CloseUI(openedOps, index, op);
            }
            
            return true;
        }

        private static bool CanCloseUI(UIOperation operation, UICloseFlag type, List<int> exclude = null)
        {
            var config = operation.config;
            if (exclude != null && exclude.Contains(config.ID))
            {
                return false;
            }

            if (!config.Closable && (type & UICloseFlag.IgnoreClosable) == 0)
            {
                return false;
            }

            if (operation.locked && (type & UICloseFlag.IgnoreLocked) == 0)
            {
                return false;
            }
            
            return (type & UICloseFlag.Normal) != 0;
        }

        public void CloseUI(int id, UICloseFlag flag)
        {
            if (!CloseUIInternal(openingOps, id, flag))
            {
                CloseUIInternal(openedOps, id, flag);
            }
        }
        
        private bool CloseUIInternal(IList<UIOperation> operations, int id, UICloseFlag flag)
        {
            for (var i = operations.Count - 1; i >= 0; i--)
            {
                var op = operations[i];
                if (id == op.id && CanCloseUI(op, flag))
                {
                    CloseUI(operations, i, op);
                    return true;
                }
            }

            return false;
        }
        
        public void CloseUI(UIOperation operation, UICloseFlag flag)
        {
            if (!CloseUIInternal(openingOps, operation, flag))
            {
                CloseUIInternal(openedOps, operation, flag);
            }
        }
        
        private bool CloseUIInternal(IList<UIOperation> operations, UIOperation operation, UICloseFlag flag)
        {
            for (var i = 0; i < operations.Count; i++)
            {
                var op = operations[i];
                if (operation == op && CanCloseUI(op, flag))
                {
                    CloseUI(operations, i, op);
                    return true;
                }
            }

            return false;
        }
        
        public void CloseAllUI(UICloseFlag type, List<int> exclude = null)
        {
            CloseAllUIInternal(openingOps, type, exclude);
            CloseAllUIInternal(openedOps, type, exclude);
        }

        private void CloseAllUIInternal(IList<UIOperation> operations, UICloseFlag type, List<int> exclude)
        {
            for (var i = operations.Count - 1; i >= 0; i--)
            {
                var op = operations[i];
                if (CanCloseUI(op, type, exclude))
                {
                    CloseUI(operations, i, op);
                }
            }
        }
        
        private void CloseUI(IList<UIOperation> operations, int index, UIOperation op)
        {
            GameApplication.events.Dispatch(UIEventType.OnUIClosing, op);
            
            OnUIClosed(op);
            op.Close();
            operations.RemoveAt(index);
            
            GameApplication.events.Dispatch(UIEventType.OnUIClosed, op);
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
            GameApplication.events.Dispatch(UIEventType.OnUIOpened, op);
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
        
        public UIOperation GetUIOperation(int id, bool onlyOpened = true)
        {
            if (!onlyOpened)
            {
                var op = FindUIOperationInternal(openingOps, id);
                if (op != null)
                {
                    return op;
                }
            }
            
            return FindUIOperationInternal(openedOps, id);
        }

        private static UIOperation FindUIOperationInternal(IList<UIOperation> operations, int id)
        {
            for (var i = operations.Count - 1; i >= 0; i--)
            {
                var op = operations[i];
                if (op.id == id)
                {
                    return op;
                }
            }

            return null;
        }
        
        public bool IsExistUI(int id, bool onlyOpened = true)
        {
            if (!onlyOpened)
            {
                if (IsExistUIInternal(openingOps, id))
                {
                    return true;
                }
            }
            
            return IsExistUIInternal(openedOps, id);
        }
        
        private static bool IsExistUIInternal(IList<UIOperation> operations, int id)
        {
            foreach (var op in operations)
            {
                if (op.id == id)
                {
                    return true;
                }
            }

            return false;
        }

        internal UIOperation FindFullscreenAbove(UIGroup group, UIOperation operation)
        {
            var startIndex = openedOps.Count;
            if (this == group)
            {
                for (var j = 0; j < openedOps.Count; j++)
                {
                    var aboveOperation = openedOps[j];
                    if (aboveOperation == operation)
                    {
                        startIndex = j + 1;
                        break;
                    }
                }
            }
            else
            {
                startIndex = 0;
            }
					
            for (var j = startIndex; j < openedOps.Count; j++)
            {
                var aboveOperation = openedOps[j];
                if (aboveOperation.config.Style == UIStyle.Fullscreen)
                {
                    return aboveOperation;
                }
            }
            
            return null;
        }
        
        internal UIOperation FindFullscreenBelow(UIGroup group, UIOperation operation)
        {
            var startIndex = -1;
            if (this == group)
            {
                for (var j = openedOps.Count - 1; j >= 0; j--)
                {
                    var belowOperation = openedOps[j];
                    if (belowOperation == operation)
                    {
                        startIndex = j - 1;
                        break;
                    }
                }
            }
            else
            {
                startIndex = openedOps.Count - 1;
            }
					
            for (var j = startIndex; j >= 0; j--)
            {
                var belowOperation = openedOps[j];
                if (belowOperation.config.Style == UIStyle.Fullscreen)
                {
                    return belowOperation;
                }
            }
            
            return null;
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