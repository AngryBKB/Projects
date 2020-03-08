using UnityEngine;

namespace Framework.Core {
    internal class PanelData {
        public string type;
        public IPanel panel;
        public PanelConfig config;
        public GameObject prefab;
    }
}