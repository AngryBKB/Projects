using Framework.Netcode;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Examples.Netcode
{
    public class NetworkManagerUGUI : MonoBehaviour
    {
        public NetworkManager networkManager;
        public Button startHostBtn;
        public Button startServerBtn;
        public Button startClientBtn;
        public Button shutdownBtn;
        public Text labelTxt;

        private bool isRunning;
        
        private void Start()
        {
            if (networkManager == null)
            {
                networkManager = NetworkManager.Instance;
            }
            
            startHostBtn.onClick.AddListener(StartHost);
            startServerBtn.onClick.AddListener(StartServer);
            startClientBtn.onClick.AddListener(StartClient);
            shutdownBtn.onClick.AddListener(ShutdownBtn);

            networkManager.onStartServerEvent += OnStartServer;
            networkManager.onStopServerEvent += OnStopServer;
            networkManager.onStartHostEvent += OnStartHost;
            networkManager.onStopHostEvent += OnStopHost;
            networkManager.onStartClientEvent += OnStartClient;
            networkManager.onStopClientEvent += OnStopClient;
            OnRunningChange();

            var eventSystem = FindObjectOfType<EventSystem>();
            if (eventSystem == null)
            {
                var go = new GameObject(nameof(EventSystem));
                go.AddComponent<EventSystem>();
                go.AddComponent<StandaloneInputModule>();
            }
        }

        private void Update()
        {
            if (isRunning)
            {
                if (networkManager.networkManagerMode == NetworkManager.NetworkManagerMode.Host)
                {
                    labelTxt.text = "<b>Host</b>: Running";
                }
                else if (networkManager.networkManagerMode == NetworkManager.NetworkManagerMode.Server)
                {
                    labelTxt.text = "<b>Server</b>: Running";
                }
                else
                {
                    var rtt = networkManager.networkClient.rtt;
                    var label = string.Format("<b>Client</b>: Running, rtt:{0:F1}ms", rtt * 1000);
                    labelTxt.text = label;
                }
            }
        }

        private void StartHost()
        {
            networkManager.StartHost();
        }
        
        private void StartServer()
        {
            networkManager.StartServer();
        }
        
        private void StartClient()
        {
            networkManager.StartClient();
        }

        private void ShutdownBtn()
        {
            networkManager.Shutdown();
        }

        private void OnStartServer()
        {
            isRunning = true;
            OnRunningChange();
        }

        private void OnStopServer()
        {
            isRunning = false;
            OnRunningChange();
        }

        private void OnStartHost()
        {
            isRunning = true;
            OnRunningChange();
        }
        
        private void OnStopHost()
        {
            isRunning = false;
            OnRunningChange();
        }

        private void OnStartClient()
        {
            isRunning = true;
            OnRunningChange();
        }
        
        private void OnStopClient()
        {
            isRunning = false;
            OnRunningChange();
        }

        private void OnRunningChange()
        {
            if (isRunning)
            {
                startHostBtn.gameObject.SetActive(false);
                startServerBtn.gameObject.SetActive(false);
                startClientBtn.gameObject.SetActive(false);
                shutdownBtn.gameObject.SetActive(true);
                labelTxt.gameObject.SetActive(true);
            }
            else
            {
                startHostBtn.gameObject.SetActive(true);
                startServerBtn.gameObject.SetActive(true);
                startClientBtn.gameObject.SetActive(true);
                shutdownBtn.gameObject.SetActive(false);
                labelTxt.gameObject.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            if (networkManager != null)
            {
                networkManager.onStartServerEvent -= OnStartServer;
                networkManager.onStopServerEvent -= OnStopServer;
                networkManager.onStartHostEvent -= OnStartHost;
                networkManager.onStopHostEvent -= OnStopHost;
                networkManager.onStartClientEvent -= OnStartClient;
                networkManager.onStopClientEvent -= OnStopClient;
            }
        }
    }
}