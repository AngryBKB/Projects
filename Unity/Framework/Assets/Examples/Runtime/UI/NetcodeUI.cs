using System.Collections.Generic;
using Framework.Core;
using Framework.Netcode;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class NetcodeUI : UIBase
    {
        public Text text;
        public NetworkObject prefab;

        private readonly List<NetworkObject> networkObjects = new List<NetworkObject>();

        protected override void OnInit()
        {
            var btn = transform.Find("Close").GetComponent<Button>();
            btn.AddListener(CloseUI);
        }

        public void StartServer()
        {
            NetworkManager.Instance.StartServer();
        }
        
        public void StartHost()
        {
            NetworkManager.Instance.StartHost();
        }

        public void StartClient()
        {
            NetworkManager.Instance.StartClient();
        }

        public void Shutdown()
        {
            NetworkManager.Instance.Shutdown();
        }
        
        private void Update()
        {
            var serverTime = NetworkManager.Instance.serverTime;
            text.text = string.Format("{0},  {1:F}", serverTime.tick, serverTime.time);
            
            if (Input.GetKeyDown(KeyCode.Space))
            {
                NetworkManager.Instance.DisconnectClient(1, "666");
            }
            else if (Input.GetKeyDown(KeyCode.A))
            {
                var networkObject = Instantiate(prefab);
                networkObject.Spawn();

                networkObjects.Add(networkObject);
            }
            else if (Input.GetKeyDown(KeyCode.B))
            {
                foreach (var networkObject in networkObjects)
                {
                    networkObject.Despawn(true);
                }
            }
        }

        private void OnDestroy()
        {
            NetworkManager.Instance.Shutdown();
            foreach (var networkObject in networkObjects)
            {
                Destroy(networkObject);
            }
        }
    }
}