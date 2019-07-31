using System;
using System.Linq;
using UnityEngine;
using System.Collections.Generic;
using Object = UnityEngine.Object;

public class UIManager : Manager<UIManager> {
	public Canvas canvas { get; private set; }
	public Camera uiCamera { get; private set; }
	
	public Transform uiRoot { get; private set; }

	private bool isLoadingPanel;
	private readonly List<string> types = new List<string>();
	private readonly Queue<PanelLoadInfo> waitingLoadPanel = new Queue<PanelLoadInfo>();
	private readonly Dictionary<string, Transform> panelParents = new Dictionary<string, Transform>();
	private readonly Dictionary<string, PanelData> panelDatas = new Dictionary<string, PanelData>();

	private UIManager() {

	}

	public override void Init() {
		PanelConfig[] configs = ConfigManager.Instance.GetConfigs<PanelConfig>();
		if (configs == null) {
			return;
		}
		
		foreach (var config in configs) {
			panelDatas.Add(config.UIType, new PanelData {type = config.UIType, panel = null, config = config});
		}
		
#if UNITY_EDITOR
		if (uiRoot == null) {
			Transform temp = GameObject.Find("UIRoot").transform;
			uiRoot = Object.Instantiate(temp);
			temp.gameObject.SetActive(false);
			uiRoot.name = temp.name;
		}
#else
		uiRoot = GameObject.Find("UIRoot").transform;
#endif
		
		canvas = uiRoot.Find("Canvas").GetComponent<Canvas>();
		uiCamera = uiRoot.Find("UI Camera").GetComponent<Camera>();

		Transform canvasT = canvas.transform;
		for (int i = 0; i < canvasT.childCount; i++) {
			panelParents.Add(canvasT.GetChild(i).name, canvasT.GetChild(i));
#if UNITY_EDITOR
			Transform child = canvasT.GetChild(i);
			for (int j = 0; j < child.childCount; j++) {
				Object.DestroyImmediate(child.GetChild(j).gameObject);
			}
#endif
		}

		isLoadingPanel = false;
	}

	public void OpenUI(Enum type, params object[] args) {
		OpenUI(type.ToString(), args);
	}

	private void OpenUI(string type, params object[] args) {
		if (panelDatas.TryGetValue(type, out var panelData)) {
			if (panelData.panel == null) {
				var loadInfo = PoolManager.Instance.GetClass<PanelLoadInfo>(type, args);
				waitingLoadPanel.Enqueue(loadInfo);
				DoOpenUI();
			}
			else {
				Log.Warning($"[UI Manager:OpenUI] panel({type}) already opened!");
				panelData.panel.Show();
			}
		}
	}

	private void DoOpenUI() {
		if (isLoadingPanel || waitingLoadPanel.Count == 0) {
			return;
		}

		isLoadingPanel = true;
		var loadInfo = waitingLoadPanel.Dequeue();
		if (panelDatas.TryGetValue(loadInfo.type, out var panelData)) {
			GetPrefab(panelData.config, prefab => {
				IPanel panel = InstantiatePanel(prefab, panelParents[panelData.config.Parent], loadInfo.args);
				panel.Show();
				types.Add(loadInfo.type);
				panelData.panel = panel;
				EventManager.DispatchEvent(EventType.OnPanelOpened, loadInfo.type);

				PoolManager.Instance.ReleaseClass(loadInfo);
				isLoadingPanel = false;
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
		EventManager.DispatchEvent(EventType.OnPanelClosed, panelData.type);
			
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
			EventManager.DispatchEvent(EventType.OnPanelShowed, type);
		}
	}

	public void HideUI(Enum type) {
		HideUI(type.ToString());
	}

	private void HideUI(string type) {
		if (panelDatas.TryGetValue(type, out var panelData) && panelData.panel != null) {
			types.RemoveAt(types.LastIndexOf(type));
			panelData.panel.Hide();
			panelData.panel.transform.SetParent(panelParents["Hide"]);
			EventManager.DispatchEvent(EventType.OnPanelHided, type);
		}
	}

	public void OnEscape() {
		if (types.Count == 0) {
			EventManager.DispatchEvent(EventType.OnEscape);
			return;
		}

		string type = types.Last();
		if (panelDatas.TryGetValue(type, out var panelData) && panelData.panel != null &&
		    panelData.config.WindowType == WindowType.Popup && panelData.panel.Escape()) {
			CloseUI(panelData);
		}
		else {
			EventManager.DispatchEvent(EventType.OnEscape);
		}
	}

	public void SendMessage(Enum type, Dictionary<string, object> arg) {
		if (isExistPanel(type)) {
			if (panelDatas.TryGetValue(type.ToString(), out var panelData)) {
				panelData.panel?.AcceptMessage(arg);
			}
		}
		else {
			Log.Warning($"[UI Manager:SendMessage] the accept panel({type}) not opened!");
		}
	}

	public bool isExistPanel(Enum type) {
		return types.Contains(type.ToString());
	}

	private static void GetPrefab(PanelConfig config, Callback<GameObject> onGetedPrefab) {
		if (config.Cache) {
			GameObject prefab = PoolManager.Instance.GetFromCache<GameObject>(config.Path);
			if (prefab != null) {
				onGetedPrefab(prefab);
			}
			else {
				ResourcesManager.LoadAssetAsync<GameObject>(config.Path, obj => {
					PoolManager.Instance.CacheToPool(config.Path, obj);
					onGetedPrefab((GameObject) obj);
				});
			}
		}
		else {
			ResourcesManager.LoadAssetAsync<GameObject>(config.Path, obj => onGetedPrefab((GameObject) obj));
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
		canvas = null;
		uiCamera = null;
#if !UNITY_EDITOR
		uiRoot = null;
#endif
		isLoadingPanel = true;
		CloseAllUI(true);
		panelDatas.Clear();
		panelParents.Clear();
		waitingLoadPanel.Clear();
		ConfigManager.Instance.UnloadConfig<PanelConfig>();
		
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
