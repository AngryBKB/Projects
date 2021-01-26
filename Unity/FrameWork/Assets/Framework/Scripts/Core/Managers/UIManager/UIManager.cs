using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Core {
	public class UIManager : Manager<UIManager> {
		public UIRoot uiRoot { get; private set; }
		public bool isLoadingPanel { get; private set; }
		private readonly HashSet<int> ids = new HashSet<int>();
		private readonly Queue<int> waitingLoadPanel = new Queue<int>();
		private readonly Dictionary<int, PanelData> panelDatas = new Dictionary<int, PanelData>();

		private UIManager() {

		}

		public override void Start() {
			PanelConfig[] configs = ConfigManager.Instance.GetConfigs<PanelConfig>();
			foreach (var config in configs)
			{
				var id = config.ID;
				if (!panelDatas.ContainsKey(id)) {
					panelDatas.Add(id, new PanelData {id = id, config = config});
				}
				else {
					Log.Debug($"[UI Manager:Start] already exist same panel({id}) in panels");
				}
			}
		
			ConfigManager.Instance.UnloadConfig<PanelConfig>();
			uiRoot = Object.FindObjectOfType<UIRoot>();
			isLoadingPanel = false;
		}

		public void OpenUI(Enum type, params object[] args) {
			OpenUI(type.GetHashCode(), args);
		}

		public void OpenUI(int id, params object[] args) {
			if (panelDatas.TryGetValue(id, out var panelData)) {
				if (panelData.state == PanelState.None)
				{
					panelData.Waite(args);
					waitingLoadPanel.Enqueue(id);
					DoOpenUI();
				}
				else {
					Log.Warning($"[UI Manager:OpenUI] panel({id}) is {panelData.state}");
				}

				return;
			}
		
			Log.Error($"[UI Manager:OpenUI] not exist PanelConfig for type({id}) to open");
		}

		private void DoOpenUI() {
			if (isLoadingPanel || waitingLoadPanel.Count == 0) {
				return;
			}

			isLoadingPanel = true;
			var id = waitingLoadPanel.Dequeue();
			var panelData = panelDatas[id];
			panelData.state = PanelState.Loading;
			if (panelData.prefab != null) {
				DoCreatePanel(panelData);
			}
			else
			{
				ResourceManager.Instance.LoadAssetAsync<GameObject>(panelData.config.Path, prefab =>
				{
					panelData.prefab = (GameObject) prefab;
					DoCreatePanel(panelData);
				});
			}
		}

		private void DoCreatePanel(PanelData panelData)
		{
			panelData.panel = InstantiatePanel(panelData.prefab, uiRoot.GetPanel(panelData.config.Parent), panelData.args);
			panelData.Show();
			ids.Add(panelData.id);
			EventManager.Dispatch(EventType.OnPanelOpened, panelData.id);
			
			isLoadingPanel = false;
			DoOpenUI();
		}

		public void CloseUI(Enum type)
		{
			CloseUI(type.GetHashCode());
		}

		public void CloseUI(int id)
		{
			if (panelDatas.TryGetValue(id, out var panelData) && panelData.state == PanelState.Show) {
				CloseUI(panelData);
			}
		}

		private void CloseUI(PanelData panelData, bool clearCache = false) {
			panelData.Close();
			ids.Remove(panelData.id);
			EventManager.Dispatch(EventType.OnPanelClosed, panelData.id);

			if (clearCache || !panelData.config.Cache)
			{
				ResourceManager.Instance.UnloadAsset(panelData.prefab);
				panelData.prefab = null;
			}
		}

		public void CloseAllUI(bool closeFull = false, bool clearCache = false) {
			foreach (var panelData in panelDatas.Values) {
				if (panelData.state == PanelState.Show && (closeFull || panelData.config.WindowType == WindowType.Popup)) {
					CloseUI(panelData, clearCache);
				}
			}
		}
	
//		public void ShowUI(Enum type) {
//			ShowUI(type.GetHashCode());
//		}
//
//		private void ShowUI(int id) {
//			if (panelDatas.TryGetValue(id, out var panelData) && panelData.state == PanelState.Hide) {
//				ids.Add(id);
//				panelData.Show();
//				panelData.panel.transform.SetParent(uiRoot.GetPanel(panelData.config.Parent));
//				panelData.panel.transform.SetAsLastSibling();
//				EventManager.Dispatch(EventType.OnPanelShowed, id);
//
//				return;
//			}
//		
//			Log.Error($"[UI Manager:ShowUI] not exist hiding panel({id}) to show");
//		}
//
//		public void HideUI(Enum type) {
//			HideUI(type.GetHashCode());
//		}
//
//		private void HideUI(int id) {
//			if (panelDatas.TryGetValue(id, out var panelData) && panelData.state == PanelState.Show) {
//				ids.Remove(id);
//				panelData.Hide();
//				panelData.panel.transform.SetParent(uiRoot.GetPanel("Hide"));
//				EventManager.Dispatch(EventType.OnPanelHided, id);
//
//				return;
//			}
//		
//			Log.Error($"[UI Manager:OpenUI] not exist showing panel({id}) to hide");
//		}

		public void OnEscape() {
			if (isLoadingPanel)
			{
				return;
			}
			
			if (ids.Count == 0) {
				EventManager.Dispatch(EventType.OnEscape);
				return;
			}
			
			int id = ids.Last();
			if (panelDatas.TryGetValue(id, out var panelData) && panelData.state == PanelState.Show &&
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
			if (IsExistPanel(to)) {
				if (panelDatas.TryGetValue(to.GetHashCode(), out var panelData)) {
					panelData.panel.AcceptMessage(from, arg);
				}
			}
			else {
				Log.Warning($"[UI Manager:SendMessage] the panel({to}) accept message not opened!");
			}
		}

		public bool IsExistPanel(Enum type)
		{
			return IsExistPanel(type.GetHashCode());
		}

		public bool IsExistPanel(int id)
		{
			return ids.Contains(id);
		}

//		private static void LoadPrefab(PanelConfig config, Callback<Object> onLoadedPrefab) {
//			if (config.Cache) {
//				GameObject prefab = PoolManager.Instance.GetFromCache<GameObject>(config.Path);
//				if (prefab != null) {
//					onLoadedPrefab(prefab);
//				}
//				else {
//					ResourceManager.Instance.LoadAssetAsync<GameObject>(config.Path, obj => {
//						PoolManager.Instance.CacheToPool(config.Path, obj);
//						onLoadedPrefab(obj);
//					});
//				}
//			}
//			else {
//				ResourceManager.Instance.LoadAssetAsync<GameObject>(config.Path, onLoadedPrefab);
//			}
//		}

		private static IPanel InstantiatePanel(GameObject prefab, Transform parent, object[] args) {
			GameObject gameObject = Object.Instantiate(prefab, parent);
#if UNITY_EDITOR
			gameObject.name = prefab.name;
#endif
			var panel = gameObject.GetComponent<IPanel>();
			panel.Init(args);

			return panel;
		}

		public void EnableEventSystem(bool enable)
		{
			uiRoot.eventSystem.enabled = enable;
		}

		public override void Dispose() {
			isLoadingPanel = true;
			CloseAllUI(true, true);
			uiRoot = null;
			ids.Clear();
			panelDatas.Clear();
			waitingLoadPanel.Clear();

			base.Dispose();
		}
	}
}
