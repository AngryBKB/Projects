using System.Collections;
using UnityEngine;

namespace Framework.Core
{
    public class UIOperation : Operation
    {
        public int id { get; private set; }
        public UIConfig config { get; private set; }
        public Asset asset { get; private set; }
        public object[] args { get; private set; }
        public UIState state { get; private set; }
        public UI ui { get; private set; }
        public bool locked { get; set; }

        public UIOperation(UIConfig config)
        {
            id = config.ID;
            this.config = config;
        }

        public T Cast<T>() where T : UI
        {
            if (ui is T u)
            {
                return u;
            }

            return default;
        }

        internal void Waiting(params object[] inArgs)
        {
            args = inArgs;
            state = UIState.Waiting;
        }

        internal void Open(Transform parent)
        {
            if (state != UIState.Waiting)
            {
                return;
            }

            isError = false;
            state = UIState.Loading;
            asset = GameEntry.assets.LoadAsset(config.Asset);
            asset.OnComplete += _ =>
            {
                if (state == UIState.Loading)
                {
                    isDone = true;
                    state = UIState.Show;
                    if (asset.isError)
                    {
                        isError = true;
                    }
                    else if (asset.prefab == null)
                    {
                        Log.Error($"asset is not GameObject{asset.name}");
                        isError = true;
                    }
                    else
                    {
                        var prefab = asset.prefab;
                        var go = Object.Instantiate(prefab, parent);
                        go.name = prefab.name;

                        ui = go.GetComponent<UI>();
                        if (ui == null)
                        {
                            Log.Error($"no ui component on {asset.name}");
                            isError = true;
                            Object.Destroy(go);
                        }
                        else
                        {
                            ui.Init(id, args);
                            ui.Show();
                        }
                    }
                    
                    InvokeComplete();
                }
                else
                {
                    asset.Release();
                    asset = null;
                }
            };
        }

        internal void ClearAsset()
        {
            if (asset != null)
            {
                asset.Release();
                asset = null;
            }
        }

        internal void Close()
        {
            if (ui != null)
            {
                ui.Close();
                ui = null;
            }

            ClearAsset();
            
            id = 0;
            args = null;
            isError = false;
            config = null;
            state = UIState.None;
        }
    }

    public enum UIState
    {
        None = 0,
        Waiting = 1,
        Loading = 2,
        Show = 3,
    }
}