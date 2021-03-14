using System.Collections;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Framework.Core
{
    internal class PanelData : IEnumerator
    {
        public readonly int id;
        public Asset asset;
        public IPanel panel;
        public object[] args;
        public PanelState state;
        public readonly PanelConfig config;

        public PanelData(PanelConfig config)
        {
            id = config.ID;
            this.config = config;
        }

        public void Waite(params object[] args)
        {
            this.args = args;
            state = PanelState.Waiting;
        }

        public async UniTask Load(Transform parent)
        {
            state = PanelState.Loading;

            if (asset == null)
            {
                asset = await Assets.LoadAssetTask(config.Path);
            }

            var prefab = asset.prefab;
            var go = Object.Instantiate(prefab, parent);
            go.name = prefab.name;

            panel = go.GetComponent<IPanel>();
            panel.Init(id, args);
            panel.Show();

            state = PanelState.Show;
        }

        public void Close()
        {
            panel.Close();
            asset.Release();
            args = null;
            panel = null;
            asset = null;
            state = PanelState.None;
        }

//        public void Hide() {
//            panel.Hide();
//            state = PanelState.Hide;
//        }

        public bool MoveNext()
        {
            return state != PanelState.Show;
        }

        public void Reset()
        {
            
        }

        public object Current
        {
            get { return null; }
        }
    }

    internal enum PanelState
    {
        None = 0,
        Waiting = 1,
        Loading = 2,
        Show = 3,
        //Hide = 4,
    }
}