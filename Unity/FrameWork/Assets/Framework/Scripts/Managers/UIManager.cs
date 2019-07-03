using System.Linq;
using UnityEngine;
using System.Collections.Generic;
using Object = UnityEngine.Object;

public class UIManager : Singleton<UIManager> {
	private readonly List<UIType> types = new List<UIType>();
	private readonly Dictionary<UIType, IPanel> panels = new Dictionary<UIType, IPanel>();
	private readonly Dictionary<UIType, PanelConfig> panelConfigs = new Dictionary<UIType, PanelConfig>();
	private readonly Dictionary<string, Transform> panelParents = new Dictionary<string, Transform>();

	private UIManager() {

	}

	public override void OnSingletonInit() {
		base.OnSingletonInit();
		
		PanelConfig[] configs = ConfigManager.Instance.GetConfigs<PanelConfig>();
		foreach (var config in configs) {
			panelConfigs.Add(config.UIType, config);
		}

		Transform canvas = GameObject.Find("Canvas").transform;
		for (int i = 0; i < canvas.childCount; i++) {
			panelParents.Add(canvas.GetChild(i).name, canvas.GetChild(i));
		}
	}

	public void OpenUI(UIType type) {
		if (!panels.TryGetValue(type, out var panel)) {
			if (panelConfigs.TryGetValue(type, out var panelConfig) && InstantiatePanel(panelConfig, out panel)) {
				types.Add(type);
				panels.Add(type, panel);
				EventSystem.DispatchEvent(EventType.OnPanelOpened, type);
			}
		}

		if (panel != null) {
			panel.Show();
		}
	}

	public void CloseUI(UIType type) {
		if (panels.TryGetValue(type, out var panel)) {
			panel.Close();
			panels.Remove(type);
			types.Remove(type);
			EventSystem.DispatchEvent(EventType.OnPanelClosed, type);
		}
	}

	public void CloseAllUI(bool closeFull = false) {
		if (closeFull) {
			foreach (var kv in panels) {
				kv.Value.Close();
				EventSystem.DispatchEvent(EventType.OnPanelClosed, kv.Key);
			}
			
			panels.Clear();
			types.Clear();
		}
		else {
			List<UIType> closeUITypes = new List<UIType>();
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
	
	public void ShowUI(UIType type, bool sibling = true) {
		if (panels.TryGetValue(type, out var panel)) {
			if (sibling) {
				panel.transform.SetAsLastSibling();
			}

			types.Add(type);
			panel.Show();
			EventSystem.DispatchEvent(EventType.OnPanelShowed, type);
		}
	}

	public void HideUI(UIType type, bool sibling = true) {
		if (panels.TryGetValue(type, out var panel)) {
			if (sibling) {
				panel.transform.SetAsFirstSibling();
			}

			types.Remove(type);
			panel.Hide();
			EventSystem.DispatchEvent(EventType.OnPanelHided, type);
		}
	}

	public void OnEscape() {
		if (types.Count == 0) {
			OpenUI(UIType.QuitApp);
			return;
		}

		UIType type = types.Last();
		if (panelConfigs.TryGetValue(type, out var panelConfig) && panelConfig.WindowType == WindowType.Popup) {
			if (panels.TryGetValue(type, out var panel) && panel.Escape()) {
				CloseUI(type);
			}
		}
		else {
			OpenUI(UIType.QuitApp);
		}
	}

	private bool InstantiatePanel(PanelConfig panelConfig, out IPanel panel) {
		panel = null;
		if (!panels.TryGetValue(panelConfig.UIType, out panel)) {
			GameObject prefab = ResourcesManager.Load<GameObject>(panelConfig.Path);
			if (prefab != null && panelParents.TryGetValue(panelConfig.Parent, out var parent)) {
				GameObject gameObject = Object.Instantiate(prefab, parent, false);
				gameObject.name = prefab.name;

				panel = gameObject.GetComponent<IPanel>();
				if (panel != null) {
					panel.Init();
					return true;
				}
			}
		}

		return false;
	}
}
