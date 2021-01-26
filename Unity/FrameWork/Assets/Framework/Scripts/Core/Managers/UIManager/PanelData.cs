using UnityEngine;

namespace Framework.Core {
    internal class PanelData {
        public int id;
        public IPanel panel;
        public PanelState state;
        public PanelConfig config;
        public GameObject prefab;
        public object[] args;

        public void Waite(params object[] args)
        {
            this.args = args;
            state = PanelState.Waiting;
        }
        
        public void Show()
        {
            panel.Show();
            state = PanelState.Show;
        }

        public void Close()
        {
            panel.Close();
            args = null;
            panel = null;
            state = PanelState.None;
        }

//        public void Hide()
//        {
//            panel.Hide();
//            state = PanelState.Hide;
//        }
    }
    
    internal enum PanelState {
        None = 0,
        Waiting = 1,
        Loading = 2,
        Show = 3,
        //Hide = 4,
    }
}