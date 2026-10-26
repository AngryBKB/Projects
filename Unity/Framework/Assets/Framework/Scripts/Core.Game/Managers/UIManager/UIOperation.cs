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
            state = UIState.Waiting;
        }

        public T Cast<T>() where T : UI
        {
            return ui as T;
        }

        internal void Open()
        {
            if (state != UIState.Waiting)
            {
                return;
            }

            state = UIState.Loading;
            Start();
        }

        protected virtual void Start()
        {
            LoadAsset();
            asset.OnComplete += LoadComplete;
        }

        protected void LoadAsset()
        {
            asset = Assets.current.LoadAssetAsync<GameObject>(config.Asset);
        }

        private void LoadComplete(Asset _)
        {
            CheckAsset();
            Instantiate();
            InitUI();
            OnLoadComplete();
        }

        protected void OnLoadComplete()
        {
            state = UIState.LoadComplete;
        }
        
        protected void CheckAsset()
        {
            if (asset == null || asset.isError)
            {
                isError = true;
            }
        }

        protected virtual void InitUI()
        {
            if (isError)
            {
                return;
            }

            InvokeUIInit();
            InvokeUIShow();
        }

        protected void InvokeUIInit()
        {
            ui.Init();
        }

        protected void InvokeUIShow()
        {
            ui.Show();
        }
        
        protected virtual void Instantiate()
        {
            if (isError)
            {
                return;
            }
            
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
                    ui.op = this;
                }
                else
                {
                    Log.ErrorFormat("no ui component on {0}", asset.name);
                    isError = true;
                }
            }
        }
        
        protected override void OnComplete()
        {
            state = UIState.Show;
        }

        private void ClearAsset()
        {
            if (asset != null)
            {
                asset.OnComplete -= LoadComplete;
                asset.Release();
                asset = null;
            }
        }

        internal void Close()
        {
            Clear();
            isError = false;
        }

        internal void Clear()
        {
            if (ui != null)
            {
                ui.Close();
                ui = null;
            }

            ClearAsset();
            
            args = null;
            config = null;
            state = UIState.None;
        }
    }

    internal enum UIState
    {
        None = 0,
        Waiting = 1,
        Loading = 2,
        LoadComplete = 3,
        Show = 4,
    }
}