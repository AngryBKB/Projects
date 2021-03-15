using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Core
{
	public class UIManager : Manager<UIManager>
	{
		public UIRoot uiRoot { get; private set; }
		public bool isLoadingPanel { get; private set; }
		private readonly List<int> ids = new List<int>();
		private readonly Queue<int> waitingLoadPanel = new Queue<int>();
		private readonly Dictionary<int, PanelData> panelDatas = new Dictionary<int, PanelData>();
		
		public List<int> curOpenedPanels
		{
			get
			{
				var temp = new List<int>();
				temp.AddRange(ids);
				return temp;
			}
		}

		public List<KeyValuePair<int, object[]>> curOpenedPanelsWithArgs
		{
			get
			{
				var temp = new List<KeyValuePair<int, object[]>>();
				foreach (var id in ids)
				{
					var panel = panelDatas[id];
					temp.Add(new KeyValuePair<int, object[]>(panel.id, panel.args));
				}
				
				return temp;
			}
		}

		private UIManager()
		{
		}

		public override void Start()
		{
			var configs = ConfigManager.Instance.GetConfigs<PanelConfig>();
			foreach (var config in configs)
			{
				var id = config.ID;
				if (!panelDatas.ContainsKey(id))
				{
					panelDatas.Add(id, new PanelData(config));
				}
				else
				{
					Debug.LogWarning($"[UI Manager:Start] already exist same panel({id}) in panels");
				}
			}

			ConfigManager.Instance.UnloadConfig<PanelConfig>();
			uiRoot = Object.FindObjectOfType<UIRoot>();
			isLoadingPanel = false;
		}

		public override void Update()
		{
			if (Input.GetKeyDown(KeyCode.Escape))
			{
				OnEscape();
			}
		}

		public void OpenUI(Enum type, params object[] args)
		{
			OpenUI(type.GetHashCode(), args);
		}

		public void OpenUI(int id, params object[] args)
		{
			DoOpenUI(id, args);
		}

		public async UniTask OpenUITask(Enum type, params object[] args)
		{
			await OpenUITask(type.GetHashCode(), args);
		}
		
		public async UniTask OpenUITask(int id, params object[] args)
		{
			var panelData = DoOpenUI(id, args);
			if (panelData == null)
			{
				return;
			}
			
			await panelData;
		}

		private PanelData DoOpenUI(int id, params object[] args)
		{
			if (panelDatas.TryGetValue(id, out var panelData))
			{
				if (panelData.state == PanelState.None)
				{
					panelData.Waite(args);
					waitingLoadPanel.Enqueue(id);
					DoOpenUI().Forget();
				}
				else
				{
					Debug.LogWarning($"[UI Manager:DoOpenUI] panel({id}) is {panelData.state}");
				}

				return panelData;
			}

			Debug.LogError($"[UI Manager:DoOpenUI] not exist PanelConfig for type({id}) to open");
			return null;
		}

		private async UniTaskVoid DoOpenUI()
		{
			if (isLoadingPanel || waitingLoadPanel.Count == 0)
			{
				return;
			}

			isLoadingPanel = true;
			var id = waitingLoadPanel.Dequeue();
			var panelData = panelDatas[id];

			var parent = uiRoot.GetPanel(panelData.config.Parent);
			await panelData.Load(parent);

			ids.Add(id);
			EventManager.Dispatch(EventType.OnPanelOpened, id);

			isLoadingPanel = false;
			DoOpenUI().Forget();
		}

		public void CloseUI(Enum type)
		{
			CloseUI(type.GetHashCode());
		}

		public void CloseUI(int id)
		{
			if (panelDatas.TryGetValue(id, out var panelData) && panelData.state == PanelState.Show)
			{
				CloseUI(panelData);
			}
		}

		private void CloseUI(PanelData panelData)
		{
			panelData.Close();
			ids.Remove(panelData.id);
			EventManager.Dispatch(EventType.OnPanelClosed, panelData.id);
		}

		public void CloseAllUI(bool closeFull = false)
		{
			foreach (var panelData in panelDatas.Values)
			{
				if (panelData.state == PanelState.Show && (closeFull || panelData.config.WindowType == WindowType.Popup))
				{
					CloseUI(panelData);
				}
			}
		}

//		public void ShowUI(Enum type)
//		{
//			ShowUI(type.GetHashCode());
//		}
//
//		private void ShowUI(int id)
//		{
//			if (panelDatas.TryGetValue(id, out var panelData) && panelData.state == PanelState.Hide)
//			{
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
//		public void HideUI(Enum type)
//		{
//			HideUI(type.GetHashCode());
//		}
//
//		private void HideUI(int id)
//		{
//			if (panelDatas.TryGetValue(id, out var panelData) && panelData.state == PanelState.Show)
//			{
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

		[System.Diagnostics.Conditional("ENABLE_ESCAPE")]
		internal void OnEscape()
		{
			if (isLoadingPanel)
			{
				return;
			}

			if (ids.Count > 0 && panelDatas.TryGetValue(ids.Last(), out var panelData) &&
			    panelData.state == PanelState.Show && panelData.config.WindowType == WindowType.Popup)
			{
				if (panelData.panel.Escape())
				{
					CloseUI(panelData);
				}
			}
			else
			{
				EventManager.Dispatch(EventType.OnEscape);
			}
		}

		public void SendMessage(Enum to, object arg, Enum from = null)
		{
			var id = to.GetHashCode();
			if (IsExistPanel(id))
			{
				panelDatas[id].panel.AcceptMessage(from, arg);
			}
			else
			{
				Debug.LogWarning($"[UI Manager:SendMessage] the panel({to}) accept message not opened!");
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

		public void EnableEventSystem(bool enable)
		{
			uiRoot.eventSystem.enabled = enable;
		}

		public override void Dispose()
		{
			isLoadingPanel = true;
			CloseAllUI(true);
			uiRoot = null;
			ids.Clear();
			panelDatas.Clear();
			waitingLoadPanel.Clear();

			base.Dispose();
		}

#if UNITY_EDITOR
		public override string ToString()
		{
			var builder = new System.Text.StringBuilder();
			builder.AppendLine($"[UI Manager]------------------------------------------------");
			builder.AppendLine($"Opened Panels({ids.Count}):");
			var temps = Array.ConvertAll(ids.ToArray(), id => id.ToString());
			var line = temps.Aggregate("", (cur, nxt) => $"{cur}{nxt} ").TrimEnd(' ');
			builder.AppendLine($"ids:{line}");

			builder.AppendLine($"\nOpening Panels({waitingLoadPanel.Count}):");
			foreach (var panel in waitingLoadPanel)
			{
				var panelData = panelDatas[panel];
				builder.AppendLine($"id:{panelData.id}   state:{panelData.state}");
			}

			return builder.ToString().TrimEnd('\n', '\r');
		}
#endif
	}
}
