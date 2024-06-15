using System.Collections.Generic;
using Framework.Logger;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core
{
    public class UIGroup : MonoBehaviour
    {
        private Canvas canvas;
        private GraphicRaycaster raycaster;
        private UIGroupConfig config;
        private int canvasSortingOrder;
        private int currentSortingOrder;
        
        public readonly Dictionary<string, RectTransform> panels = new Dictionary<string, RectTransform>();
        private readonly List<UIOperation> openedOps = new List<UIOperation>();
        private readonly List<UIOperation> openingOps = new List<UIOperation>();

        public IReadOnlyList<UIOperation> OpenedOps
        {
            get
            {
                return openedOps;
            }
        }

        public void Init(UIGroupConfig inConfig)
        {
            config = inConfig;
            canvas = GetComponent<Canvas>();
            raycaster = GetComponent<GraphicRaycaster>();
            raycaster.enabled = config.Raycast;
            canvasSortingOrder = canvas.sortingOrder;
            currentSortingOrder = canvasSortingOrder;
            
            foreach (var panel in config.Panels)
            {
                var p = transform.Find(panel);
                if (p == null)
                {
                    Log.Error($"not exist panel for {panel}");
                    continue;
                }

                var rect = p.GetComponent<RectTransform>();
                if (rect == null)
                {
                    Log.Error($"{panel} has not RectTransform component");
                    continue;
                }
                
                panels.Add(panel, rect);
            }
        }

        public void SetOffset(Vector4 offset)
        {
            foreach (var panel in panels.Values)
            {
                panel.offsetMin = new Vector2(offset.x, offset.z);
                panel.offsetMax = new Vector2(-offset.y, -offset.w);
            }
        }

        public UIGroupConfig GetConfig()
        {
            return config;
        }

        public UIOperation OpenUI(UIConfig uiConfig, object[] args)
        {
            var op = FindOperation(uiConfig.ID);
            if (op == null)
            {
                op = new UIOperation(uiConfig)
                {
                    args = args
                };
                
                op.Waiting();
                openingOps.Add(op);
            }
            // else
            // {
            //     Log.Warning($"panel({panelConfig.ID}) is {op.state}");
            // }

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
                op.parent = FindPanel(op.config.Layer);
                op.Open();
            }
            else if (op.state != UIState.Loading)
            {
                if (op.state == UIState.Show)
                {
                    openedOps.Add(op);
                    OnUIOpened(op);
                    Game.events.Dispatch(EventType.OnPanelOpened, op.id);
                }
                else
                {
                    Log.Error($"open panel error: {op.id}");
                    op.Close();
                }

                openingOps.RemoveAt(0);
            }
        }

        public Transform FindPanel(string panel)
        {
            if (panels.TryGetValue(panel, out var p))
            {
                return p;
            }

            Log.Error($"not exist layer for {panel}");
            return transform;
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
            for (var i = 0; i < openingOps.Count; i++)
            {
                var op = openingOps[i];
                if (!op.locked && id == op.id && (force || op.config.Closable))
                {
                    CloseUI(op);
                    openingOps.RemoveAt(i);
                    break;
                }
            }
            
            for (var i = 0; i < openedOps.Count; i++)
            {
                var op = openedOps[i];
                if (!op.locked && id == op.id && (force || op.config.Closable))
                {
                    CloseUI(op);
                    openedOps.RemoveAt(i);
                    break;
                }
            }
        }
        
        private void CloseUI(UIOperation op)
        {
            OnUIClosed(op);
            var id = op.id;
            op.Close();
            Game.events.Dispatch(EventType.OnPanelClosed, id);
        }

        public void CloseAllUI(bool force)
        {
            for (var i = openingOps.Count - 1; i >= 0; i--)
            {
                var op = openingOps[i];
                if (!op.locked && (force || op.config.Closable))
                {
                    CloseUI(op);
                    openingOps.RemoveAt(i);
                }
            }

            for (var i = openedOps.Count - 1; i >= 0; i--)
            {
                var op = openedOps[i];
                if (!op.locked && (force || op.config.Closable))
                {
                    CloseUI(op);
                    openedOps.RemoveAt(i);
                }
            }
        }

        public void CloseAllUI(bool force, List<int> exclude)
        {
            for (var i = openingOps.Count - 1; i >= 0; i--)
            {
                var op = openingOps[i];
                if (!exclude.Contains(op.config.ID) && (force || op.config.Closable))
                {
                    CloseUI(op);
                    openingOps.RemoveAt(i);
                }
            }

            for (var i = openedOps.Count - 1; i >= 0; i--)
            {
                var op = openedOps[i];
                if (!exclude.Contains(op.config.ID) && (force || op.config.Closable))
                {
                    CloseUI(op);
                    openedOps.RemoveAt(i);
                }
            }
        }

        private void OnUIOpened(UIOperation op)
        {
            currentSortingOrder += 100;
            op.ui.canvas.sortingOrder = currentSortingOrder;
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
                        currentSortingOrder = last.ui.canvas.sortingOrder;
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
        }
        
        public UI GetUI(int id)
        {
            foreach (var op in openedOps)
            {
                if (op.id == id)
                {
                    return op.ui;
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
        
        public bool IsOpeningWindow()
        {
            return openingOps.Count > 0;
        }

#if UNITY_EDITOR
        public void ToString(System.Text.StringBuilder builder)
        {
            builder.AppendFormat("{0}:\n", config.Canvas);
            
            builder.AppendFormat("Opened Panels({0}):\n", openedOps.Count);
            for (var i = 0; i < openedOps.Count; i++)
            {
                var op = openedOps[i];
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