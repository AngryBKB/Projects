using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using UnityEngine;

public class PanelWrap {
	public readonly PanelConfig Config;
	public GameObject Prefab;
	public Transform Parent;

	public PanelWrap([NotNull]PanelConfig config, GameObject prefab = null, Transform parent = null) {
		Config = config;
		Prefab = prefab;
		Parent = parent;
	}
}

public class UIManager : Singleton<UIManager> {
	private readonly List<UIType> types = new List<UIType>();
	private readonly Dictionary<UIType, IPanel> panels = new Dictionary<UIType, IPanel>();
	private readonly Dictionary<UIType, PanelWrap> panelWraps = new Dictionary<UIType, PanelWrap>();
	private readonly Dictionary<string, Transform> panelParents = new Dictionary<string, Transform>();

	private UIManager() {
		PanelConfig[] configs = ConfigManager.Instance.GetConfigs<PanelConfig>();
		foreach (var config in configs) {
			panelWraps.Add(config.UIType, new PanelWrap(config));
		}

		Transform canvas = GameObject.Find("Canvas").transform;
		for (int i = 0; i < canvas.childCount; i++) {
			panelParents.Add(canvas.GetChild(i).name, canvas.GetChild(i));
		}
	}

	public void OpenUI(UIType type) {
		IPanel panel;
		if (!panels.TryGetValue(type, out panel)) {
			PanelWrap panelWrap;
			if (panelWraps.TryGetValue(type, out panelWrap) && InstantiatePanel(panelWrap, out panel)) {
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
		IPanel panel;
		if (panels.TryGetValue(type, out panel)) {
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
			foreach (var type in types) {
				CloseUI(type);
			}
		}
	}
	
	public void ShowUI(UIType type, bool sibling = true) {
		IPanel panel;
		if (panels.TryGetValue(type, out panel)) {
			if (sibling) {
				panel.transform.SetAsLastSibling();
			}

			types.Add(type);
			panel.Show();
			EventSystem.DispatchEvent(EventType.OnPanelShowed, type);
		}
	}

	public void HideUI(UIType type, bool sibling = true) {
		IPanel panel;
		if (panels.TryGetValue(type, out panel)) {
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
			return;
		}

		UIType type = types.Last();
		PanelWrap panelWrap;
		if (panelWraps.TryGetValue(type, out panelWrap) && panelWrap.Config.WindowType == WindowType.Popup) {
			IPanel panel;
			if (panels.TryGetValue(type, out panel) && panel.Escape()) {
				CloseUI(type);
			}
		}
	}

	private bool InstantiatePanel(PanelWrap panelWrap, out IPanel panel) {
		panel = null;
		if (panelWrap.Prefab == null) {
			panelWrap.Prefab = Resources.Load<GameObject>(panelWrap.Config.Path);
		}
		
		if (panelWrap.Prefab == null) {
			return false;
		}

		if (panelWrap.Parent == null) {
			panelParents.TryGetValue(panelWrap.Config.Parent, out panelWrap.Parent);
		}

		if (panelWrap.Parent == null) {
			return false;
		}

		GameObject gameObject = Object.Instantiate(panelWrap.Prefab, panelWrap.Parent, false);
		gameObject.name = panelWrap.Prefab.name;

		panel = gameObject.GetComponent<IPanel>();
		if (panel == null) {
			return false;
		}
		
		panel.Init();
		return true;
	}
}
