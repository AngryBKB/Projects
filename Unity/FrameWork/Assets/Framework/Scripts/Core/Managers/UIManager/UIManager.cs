using System;
using System.Linq;
using UnityEngine;
using System.Collections.Generic;
using Object = UnityEngine.Object;

public class UIManager : Manager<UIManager> {
	private readonly List<string> types = new List<string>();
	private readonly Dictionary<string, IPanel> panels = new Dictionary<string, IPanel>();
	private readonly Dictionary<string, PanelConfig> panelConfigs = new Dictionary<string, PanelConfig>();
	private readonly Dictionary<string, Transform> panelParents = new Dictionary<string, Transform>();

	private UIManager() {

	}

	public override void Init() {
		base.Init();
		
		PanelConfig[] configs = ConfigManager.Instance.GetConfigs<PanelConfig>();
		foreach (var config in configs) {
			panelConfigs.Add(config.UIType, config);
		}

		Transform uiRoot = GameObject.Find("UIRoot").transform;
		for (int i = 0; i < uiRoot.childCount; i++) {
			panelParents.Add(uiRoot.GetChild(i).name, uiRoot.GetChild(i));
		}
	}

	public void OpenUI(Enum type) {
		OpenUI(type.ToString());
	}

	private void OpenUI(string type) {
		if (panels.ContainsKey(type)) {
			panels[type].Show();
			return;
		}

		if (panelConfigs.TryGetValue(type, out var panelConfig)) {
			GetPrefab(panelConfig.Path, panelConfig.Cache, prefab => {
				IPanel panel = InstantiatePanel(prefab, panelParents[panelConfig.Parent]);
				panel.Show();
				types.Add(type);
				panels.Add(type, panel);
				EventManager.DispatchEvent(EventType.OnPanelOpened, type);
			});
		}
	}

	public void CloseUI(Enum type) {
		CloseUI(type.ToString());
	}

	private void CloseUI(string type) {
		if (panels.TryGetValue(type, out var panel)) {
			panel.Close();
			panels.Remove(type);
			types.Remove(type);
			EventManager.DispatchEvent(EventType.OnPanelClosed, type);
		}
	}

	public void CloseAllUI(bool closeFull = false) {
		if (closeFull) {
			foreach (var kv in panels) {
				kv.Value.Close();
				EventManager.DispatchEvent(EventType.OnPanelClosed, kv.Key);
			}
			
			panels.Clear();
			types.Clear();
		}
		else {
			List<string> closeUITypes = new List<string>();
			for (int i = types.Count - 1; i >= 0; i--) {
				if (panelConfigs.TryGetValue(types[i], out var panelConfig) &&
				    panelConfig.WindowType == WindowType.Popup) {
					closeUITypes.Add(types[i]);
				}

				types.RemoveAt(i);
			}

			foreach (var uiType in closeUITypes) {
				CloseUI(uiType);
			}
		}
	}
	
	public void ShowUI(Enum type) {
		ShowUI(type.ToString());
	}

	private void ShowUI(string type) {
		if (panels.TryGetValue(type, out var panel)) {
			panel.transform.SetAsLastSibling();
			types.Add(type);
			panel.Show();
			EventManager.DispatchEvent(EventType.OnPanelShowed, type);
		}
	}

	public void HideUI(Enum type) {
		HideUI(type.ToString());
	}

	private void HideUI(string type) {
		if (panels.TryGetValue(type, out var panel)) {
			panel.transform.SetAsFirstSibling();
			types.Remove(type);
			panel.Hide();
			EventManager.DispatchEvent(EventType.OnPanelHided, type);
		}
	}

	public void OnEscape() {
		if (types.Count == 0) {
			EventManager.DispatchEvent(EventType.OnEscape);
			return;
		}

		string type = types.Last();
		if (panelConfigs.TryGetValue(type, out var panelConfig)
		    && panelConfig.WindowType == WindowType.Popup) {
			if (panels.TryGetValue(type, out var panel) && panel.Escape()) {
				CloseUI(type);
			}
		}
		else {
			EventManager.DispatchEvent(EventType.OnEscape);
		}
	}

	private static void GetPrefab(string path, bool cache, Callback<GameObject> callback) {
		if (cache) {
			GameObject prefab = PoolManager.Instance.GetFromCache<GameObject>(path);
			if (prefab != null) {
				callback(prefab);
				return;
			}

			ResourcesManager.Load<GameObject>(path, obj => {
				callback((GameObject) obj);
				PoolManager.Instance.CacheToPool(path, obj);
			});
		}
		else {
			ResourcesManager.Load<GameObject>(path, obj => callback((GameObject) obj));
		}
	}

	private static IPanel InstantiatePanel(GameObject prefab, Transform parent) {
		GameObject gameObject = Object.Instantiate(prefab, parent);
		gameObject.name = prefab.name;

		var panel = gameObject.GetComponent<IPanel>();
		panel.Init();

		return panel;
	}

	public override void Dispose() {
		CloseAllUI(true);
		panelConfigs.Clear();
		panelParents.Clear();
		
		base.Dispose();
	}
}
