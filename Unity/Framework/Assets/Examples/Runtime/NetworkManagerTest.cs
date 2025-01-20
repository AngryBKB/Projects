using System;
using Framework.Netcode;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class NetworkManagerTest : MonoBehaviour
    {
        public Text text;
        

        private void Awake()
        {
            MessageTypeHelper.Init();

            // byte bitField = 0;
            // ByteUtility.SetBit(ref bitField, 2, true);
            //
            // var a = Convert.ToString(bitField, 2);
            // print(a);
            //
            // var c = ByteUtility.GetBit(bitField, 2);
            // print(c);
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
        }
    }
}