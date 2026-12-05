using System.Text;
using Framework.Netcode;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using TMPro;

namespace Examples.Netcode
{
    [DefaultExecutionOrder(1000)]
    public class NetworkManagerUGUI : MonoBehaviour
    {
        public NetworkManager networkManager;
        public TMP_InputField ipInputField;
        public TMP_InputField portInputField;
        public Button startHostBtn;
        public Button startServerBtn;
        public Button startClientBtn;
        public Button shutdownBtn;
        public TextMeshProUGUI labelTxt;

        private readonly StringBuilder stringBuilder = new StringBuilder(1024);
        private bool isRunning;
        
        private void Awake()
        {
            if (networkManager == null)
            {
                networkManager = NetworkManager.Instance;
            }
            
            startHostBtn.onClick.AddListener(StartHost);
            startServerBtn.onClick.AddListener(StartServer);
            startClientBtn.onClick.AddListener(StartClient);
            shutdownBtn.onClick.AddListener(ShutdownBtn);
            
            var eventSystem = FindObjectOfType<EventSystem>();
            if (eventSystem == null)
            {
                var go = new GameObject(nameof(EventSystem));
                go.AddComponent<EventSystem>();
                go.AddComponent<InputSystemUIInputModule>();
            }
        }

        private void OnEnable()
        {
            networkManager.onStartServerEvent += OnStartServer;
            networkManager.onStopServerEvent += OnStopServer;
            networkManager.onStartHostEvent += OnStartHost;
            networkManager.onStopHostEvent += OnStopHost;
            networkManager.onStartClientEvent += OnStartClient;
            networkManager.onStopClientEvent += OnStopClient;
            OnRunningChange();
        }

        private void Update()
        {
            if (isRunning)
            {
#if UNITY_EDITOR || NETCODE_DEBUG
                stringBuilder.Clear();
                NetworkDebug.ToString(stringBuilder);
                labelTxt.text = stringBuilder.ToString();
#endif
            }
        }

        private (string, int) GetIPPort()
        {
            var ip = ipInputField.text;
            int.TryParse(portInputField.text, out var port);
            return (ip, port);
        }

        private void StartHost()
        {
            var (ip, port) = GetIPPort();
            if (!string.IsNullOrEmpty(ip) && port > 0)
            {
                networkManager.StartHost(ip, port);
            }
            else
            {
                networkManager.StartHost();
            }
        }
        
        private void StartServer()
        {
            var (ip, port) = GetIPPort();
            if (!string.IsNullOrEmpty(ip) && port > 0)
            {
                networkManager.StartServer(ip, port);
            }
            else
            {
                networkManager.StartServer();
            }
        }
        
        private void StartClient()
        {
            var (ip, port) = GetIPPort();
            if (!string.IsNullOrEmpty(ip) && port > 0)
            {
                networkManager.StartClient(ip, port);
            }
            else
            {
                networkManager.StartClient();
            }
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
                ipInputField.gameObject.SetActive(false);
                portInputField.gameObject.SetActive(false);
                startHostBtn.gameObject.SetActive(false);
                startServerBtn.gameObject.SetActive(false);
                startClientBtn.gameObject.SetActive(false);
                shutdownBtn.gameObject.SetActive(true);
                labelTxt.gameObject.SetActive(true);
            }
            else
            {
                ipInputField.gameObject.SetActive(true);
                portInputField.gameObject.SetActive(true);
                startHostBtn.gameObject.SetActive(true);
                startServerBtn.gameObject.SetActive(true);
                startClientBtn.gameObject.SetActive(true);
                shutdownBtn.gameObject.SetActive(false);
                labelTxt.gameObject.SetActive(false);
            }
        }

        private void OnDisable()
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