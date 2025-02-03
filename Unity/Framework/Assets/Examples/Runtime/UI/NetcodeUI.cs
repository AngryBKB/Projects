using System;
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

        private NetworkManager networkManager;
        private readonly List<NetworkObject> networkObjects = new List<NetworkObject>();

        private void OnEnable()
        {
            networkManager = NetworkManager.Instance;
        }

        protected override void OnInit()
        {
            var btn = transform.Find("Close").GetComponent<Button>();
            btn.AddListener(CloseUI);
        }

        public void StartServer()
        {
            networkManager.StartServer();
        }
        
        public void StartHost()
        {
            networkManager.StartHost();
        }

        public void StartClient()
        {
            networkManager.StartClient();
        }

        public void Shutdown()
        {
            networkManager.Shutdown();
        }
        
        private void Update()
        {
            var serverTime = networkManager.serverTime;
            text.text = string.Format("{0},  {1:F}", serverTime.tick, serverTime.time);
            
            if (Input.GetKeyDown(KeyCode.Space) && networkManager.isServer)
            {
                //networkManager.DisconnectConnection();
            }
            else if (Input.GetKeyDown(KeyCode.A))
            {
                var networkObject = Instantiate(prefab);
                networkManager.Spawn(networkObject);

                networkObjects.Add(networkObject);
            }
            else if (Input.GetKeyDown(KeyCode.B))
            {
                foreach (var networkObject in networkObjects)
                {
                    networkObject.Despawn();
                }
            }
        }

        private void OnDestroy()
        {
            networkManager.Shutdown();
            foreach (var networkObject in networkObjects)
            {
                Destroy(networkObject);
            }
        }
    }
}