using Framework.Logger;
using UnityEngine;

namespace Framework.Core.Game
{
    public class UIOperation : Operation
    {
        public int id
        {
            get
            {
                if (config == null)
                {
                    return 0;
                }
                
                return config.ID;
            }
        }

        public UIConfig config { get; private set; }
        public Asset asset { get; private set; }
        public object[] args { get; internal set; }
        internal UIState state { get; private set; }
        public UI ui { get; private set; }
        public bool locked { get; set; }
        public Transform parent { get; internal set; }

        public UIOperation(UIConfig config)
        {
            this.config = config;
        }

        public T Cast<T>() where T : UI
        {
            return ui as T;
        }

        internal void Waiting()
        {
            state = UIState.Waiting;
        }

        internal void Open()
        {
            if (state != UIState.Waiting)
            {
                return;
            }

            state = UIState.Loading;
            asset = Assets.current.LoadAssetAsync<GameObject>(config.Asset);
            asset.OnComplete += OnLoadComplete;
        }

        private void OnLoadComplete(Asset _)
        {
            if (state == UIState.Loading)
            {
                isDone = true;
                state = UIState.Show;
                if (asset.isError)
                {
                    isError = true;
                }
                else
                {
                    var prefab = asset.gameObject;
                    if (prefab == null)
                    {
                        Log.ErrorFormat("asset is not GameObject {0}", asset.name);
                        isError = true;
                    }
                    else
                    {
                        var originalUI = prefab.GetComponent<UI>();
                        if (originalUI != null)
                        {
                            ui = Object.Instantiate(originalUI, parent);
                            ui.name = prefab.name;
                            ui.Init(this);
                            ui.Show();
                        }
                        else
                        {
                            Log.ErrorFormat("no ui component on {0}", asset.name);
                            isError = true;
                        }
                    }
                }

                if (isError)
                {
                    ClearAsset();
                }
                
                InvokeComplete();
            }
            else
            {
                ClearAsset();
            }
        }

        private void ClearAsset()
        {
            if (asset != null)
            {
                asset.OnComplete -= OnLoadComplete;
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
            
            args = null;
            isError = false;
            config = null;
            state = UIState.None;
        }
    }

    internal enum UIState
    {
        None = 0,
        Waiting = 1,
        Loading = 2,
        Show = 3,
    }
}