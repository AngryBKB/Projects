using Framework.Logger;
using UnityEngine;

namespace Framework.Core.Game
{
    public class UIOperation : Operation
    {
        public readonly UIConfig config;

        public int id
        {
            get
            {
                return config.ID;
            }
        }
        
        public Asset asset { get; private set; }
        public object[] args { get; internal set; }
        internal UIState state { get; private set; }
        public UI ui { get; private set; }
        public bool locked { get; set; }
        public Transform parent { get; internal set; }
        public float openTime { get; internal set; }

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
            openTime = Time.realtimeSinceStartup;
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
            if (state == UIState.Loading)
            {
                state = UIState.LoadComplete;
            }
        }

        internal void LoadTimeout()
        {
            isError = true;
            OnLoadComplete();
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
            if (ui != null)
            {
                ui.Init();
            }
        }

        protected void InvokeUIShow()
        {
            if (ui != null)
            {
                ui.Show();
            }
        }
        
        protected virtual void Instantiate()
        {
            if (isError || state != UIState.Loading)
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
            if (ui != null)
            {
                ui.Close();
                ui = null;
            }

            ClearAsset();

            openTime = 0;
            args = null;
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