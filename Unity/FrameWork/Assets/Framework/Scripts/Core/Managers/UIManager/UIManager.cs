using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Core {
	public class UIManager : Manager<UIManager> {
		public Canvas canvas { get; private set; }
		public Camera uiCamera { get; private set; }
		public Transform uiRoot { get; private set; }

		public bool isLoadingPanel { get; private set; }
		private readonly List<string> types = new List<string>();
		private readonly Queue<PanelLoadInfo> waitingLoadPanel = new Queue<PanelLoadInfo>();
		private readonly Dictionary<string, Transform> panelParents = new Dictionary<string, Transform>();
		private readonly Dictionary<string, PanelData> panelDatas = new Dictionary<string, PanelData>();

		private UIManager() {

		}

		public override void Init() {
			PanelConfig[] configs = ConfigManager.Instance.GetConfigs<PanelConfig>();
			foreach (var config in configs) {
				if (!panelDatas.ContainsKey(config.UIType)) {
					panelDatas.Add(config.UIType, new PanelData {type = config.UIType, panel = null, config = config});
				}
				else {
					Log.Debug($"[UI Manager:Init] already exist same panel({config.UIType}) in panels");
				}
			}
		
			ConfigManager.Instance.UnloadConfig<PanelConfig>();
		
			uiRoot = GameObject.Find("UI Root").transform;
			canvas = uiRoot.Find("Canvas").GetComponent<Canvas>();
			uiCamera = uiRoot.Find("UI Camera").GetComponent<Camera>();

			Transform canvasT = canvas.transform;
			for (int i = 0; i < canvasT.childCount; i++) {
				Transform child = canvasT.GetChild(i);
				panelParents.Add(child.name, child);
			}

			isLoadingPanel = false;
		}

		public void OpenUI(Enum type, params object[] args) {
			OpenUI(type.ToString(), args);
		}

		public void OpenUI(string type, params object[] args) {
			if (panelDatas.TryGetValue(type, out var panelData)) {
				if (panelData.panel == null) {
					var loadInfo = PoolManager.Instance.GetClass<PanelLoadInfo>(type, args);
					waitingLoadPanel.Enqueue(loadInfo);
					DoOpenUI();
				}
				else {
					Log.Warning($"[UI Manager:OpenUI] panel({type}) already opened!");
					//panelData.panel.Show();
				}

				return;
			}
		
			Log.Error($"[UI Manager:OpenUI] not exist PanelConfig for type({type})");
		}

		private void DoOpenUI() {
			if (isLoadingPanel || waitingLoadPanel.Count == 0) {
				return;
			}

			isLoadingPanel = true;
			var loadInfo = waitingLoadPanel.Dequeue();
			if (panelDatas.TryGetValue(loadInfo.type, out var panelData)) {
				LoadPrefab(panelData.config, prefab => {
					if (prefab != null) {
						IPanel panel = InstantiatePanel((GameObject) prefab, panelParents[panelData.config.Parent], loadInfo.args);
						panel.Show();
						types.Add(loadInfo.type);
						panelData.panel = panel;
						EventManager.Dispatch(EventType.OnPanelOpened, loadInfo.type);

						PoolManager.Instance.ReleaseClass(loadInfo);
						isLoadingPanel = false;
					}
				
					DoOpenUI();
				});
			}
		}

		public void CloseUI(Enum type) {
			if (panelDatas.TryGetValue(type.ToString(), out var panelData) && panelData.panel != null) {
				CloseUI(panelData);
			}
		}

		private void CloseUI(PanelData panelData) {
			panelData.panel.Close();
			panelData.panel = null;
			types.RemoveAt(types.LastIndexOf(panelData.type));
			EventManager.Dispatch(EventType.OnPanelClosed, panelData.type);
		
			if (!panelData.config.Cache) {
				ResourcesManager.Unload(panelData.config.Path);
			}
		}

		public void CloseAllUI(bool closeFull = false) {
			foreach (var panelData in panelDatas.Values) {
				if (panelData.panel != null && (closeFull || panelData.config.WindowType == WindowType.Popup)) {
					CloseUI(panelData);
				}
			}
		}
	
		public void ShowUI(Enum type) {
			ShowUI(type.ToString());
		}

		private void ShowUI(string type) {
			if (panelDatas.TryGetValue(type, out var panelData) && panelData.panel != null) {
				types.Add(type);
				panelData.panel.Show();
				panelData.panel.transform.SetParent(panelParents[panelData.config.Parent]);
				panelData.panel.transform.SetAsLastSibling();
				EventManager.Dispatch(EventType.OnPanelShowed, type);

				return;
			}
		
			Log.Error($"[UI Manager:OpenUI] not exist PanelConfig for type({type})");
		}

		public void HideUI(Enum type) {
			HideUI(type.ToString());
		}

		private void HideUI(string type) {
			if (panelDatas.TryGetValue(type, out var panelData) && panelData.panel != null) {
				types.RemoveAt(types.LastIndexOf(type));
				panelData.panel.Hide();
				panelData.panel.transform.SetParent(panelParents["Hide"]);
				EventManager.Dispatch(EventType.OnPanelHided, type);

				return;
			}
		
			Log.Error($"[UI Manager:OpenUI] not exist PanelConfig for type({type})");
		}

		public void OnEscape() {
			if (types.Count == 0) {
				EventManager.Dispatch(EventType.OnEscape);
				return;
			}

			string type = types.Last();
			if (panelDatas.TryGetValue(type, out var panelData) && panelData.panel != null &&
			    panelData.config.WindowType == WindowType.Popup) {
				if (panelData.panel.Escape()) {
					CloseUI(panelData);
				}
			}
			else {
				EventManager.Dispatch(EventType.OnEscape);
			}
		}

		public void SendMessage(Enum to, object arg, Enum from = null) {
			if (isExistPanel(to)) {
				if (panelDatas.TryGetValue(to.ToString(), out var panelData)) {
					panelData.panel?.AcceptMessage(from, arg);
				}
			}
			else {
				Log.Warning($"[UI Manager:SendMessage] the panel({to}) accept message not opened!");
			}
		}

		public bool isExistPanel(Enum type) {
			return types.Contains(type.ToString());
		}

		private static void LoadPrefab(PanelConfig config, Callback<Object> onLoadedPrefab) {
			if (config.Cache) {
				GameObject prefab = PoolManager.Instance.GetFromCache<GameObject>(config.Path);
				if (prefab != null) {
					onLoadedPrefab(prefab);
				}
				else {
					ResourcesManager.LoadAssetAsync<GameObject>(config.Path, obj => {
						PoolManager.Instance.CacheToPool(config.Path, obj);
						onLoadedPrefab(obj);
					});
				}
			}
			else {
				ResourcesManager.LoadAssetAsync<GameObject>(config.Path, onLoadedPrefab);
			}
		}

		private static IPanel InstantiatePanel(GameObject prefab, Transform parent, object[] args) {
			GameObject gameObject = Object.Instantiate(prefab, parent);
#if UNITY_EDITOR
			gameObject.name = prefab.name;
#endif
			var panel = gameObject.GetComponent<IPanel>();
			panel.Init(args);

			return panel;
		}

		public override void Dispose() {
			isLoadingPanel = true;
			CloseAllUI(true);
			canvas = null;
			uiCamera = null;
			uiRoot = null;
			panelDatas.Clear();
			panelParents.Clear();
			waitingLoadPanel.Clear();

			base.Dispose();
		}

		private class PanelLoadInfo : ReusableClass {
			public string type { get; private set; }
			public object[] args { get; private set; }

			protected override void OnSpawn(params object[] args) {
				type = (string) args[0];
				this.args = (object[]) args[1];
			}

			protected override void OnUnspawn() {
				type = "";
				args = null;
			}

			private PanelLoadInfo() {
			
			}
		}

		private class PanelData {
			public string type;
			public IPanel panel;
			public PanelConfig config;
		}
	}
}
