using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core
{
	public sealed class UIManager : Manager
	{
		public UIRoot uiRoot { get; private set; }
		private readonly List<UIGroup> groups = new List<UIGroup>();
		public bool enableEscape { get; set; } = true;
		
		private Vector4 m_Offset; //left, right, bottom, top
		public Vector4 offset
		{
			get { return m_Offset; }
			set
			{
				if (m_Offset == value)
				{
				    return;
				}
				
				m_Offset = value;
				foreach (var group in groups)
				{
					group.SetOffset(m_Offset);
				}
			}
		}

		public override void Awake()
		{
			base.Awake();
			uiRoot = FindObjectOfType<UIRoot>();
		}

		public override IEnumerator Entry()
		{
			//yield return base.Entry();
			var configs = GameEntry.config.GetAll<UIGroupConfig>();
			foreach (var config in configs)
			{
				var canvas = uiRoot.transform.Find(config.Canvas);
				if (canvas == null)
				{
					Log.Error($"not exist canvas for {config.ID}");
					continue;
				}
				
				var group = canvas.gameObject.AddComponent<UIGroup>();
				group.Init(config);
				groups.Add(group);
			}

			AdaptScreen();
			yield break;
		}

		private void AdaptScreen()
		{
			var screenAspect = (float)Screen.width / Screen.height;
			if (Mathf.Approximately(screenAspect, UIRoot.DesignAspect))
			{
				return;
			}
			
			var safeArea = Screen.safeArea;
			if (safeArea.x == 0 && safeArea.y == 0 && 
			    Mathf.Approximately(safeArea.width, Screen.width) &&
			    Mathf.Approximately(safeArea.height, Screen.height))
			{
				return;
			}
			
			var left = safeArea.x / Screen.width * UIRoot.DesignWidth;
			var right = (Screen.width - safeArea.xMax) / Screen.width * UIRoot.DesignWidth;
			var bottom = Screen.safeArea.y / Screen.height * UIRoot.DesignHeight;
			var top = (Screen.height - safeArea.yMax) / Screen.height * UIRoot.DesignHeight;
			var vec = new Vector4(left, right, bottom, top);
			Log.Error($"Default screen adapt: {vec}");
			offset = vec;
		}

		public override void Update()
		{
			if (Input.GetKeyDown(KeyCode.Escape))
			{
				OnEscape();
			}
		}

		public UIOperation OpenUI(int id, params object[] args)
		{
			var config = GameEntry.config.Get<UIConfig>(id);
			if (config == null)
			{
				Log.Error($"not exist PanelConfig for type({id}) to open");
				return null;
			}
			
			if (!GetGroup(config.GroupId, out var group))
			{
				Log.Error($"not exist ui group for: {id}");
				return null;
			}

			return group.OpenUI(config, args);
		}

		public bool  GetGroup(int id, out UIGroup group)
		{
			group = null;
			foreach (var g in groups)
			{
				if (g.GetConfig().ID == id)
				{
					group = g;
					return true;
				}
			}
			
			return false;
		}

		public void CloseUI(int id, bool force = false)
		{
			var config = GameEntry.config.Get<UIConfig>(id);
			if (config == null)
			{
				Log.Error($"not exist PanelConfig for type({id}) to open");
				return;
			}

			if (!GetGroup(config.GroupId, out var group))
			{
				Log.Error($"not exist ui group for: {id}");
				return;
			}
			
			group.CloseUI(id, force);
		}

		public void CloseAllUI(bool force = false)
		{
			foreach (var group in groups)
			{
				group.CloseAllUI(force);
			}
		}

		public void CloseAllUI(bool force, List<int> exclude)
		{
			foreach (var group in groups)
			{
				group.CloseAllUI(force, exclude);
			}
		}
		
		[System.Diagnostics.Conditional("ENABLE_ESCAPE")]
		internal void OnEscape()
		{
			if (!enableEscape)
			{
				return;
			}
			
			bool handled = false;
			for (int i = groups.Count - 1; i >= 0; i--)
			{
				handled = groups[i].OnEscape();
				if (handled)
				{
					break;
				}
			}

			if (!handled)
			{
				Game.events.Dispatch(EventType.OnEscape);
			}
		}

		public void SendMessage(int to, object arg, int from = 0)
		{
			if (GetUI(to, out var panel))
			{
				panel.AcceptMessage(from, arg);
			}
			else
			{
				Log.Warning($"the panel({to}) accept message not opened!");
			}
		}

		public bool GetUI(int id, out UI ui)
		{
			ui = null;
			var config = GameEntry.config.Get<UIConfig>(id);
			if (config == null)
			{
				Log.Error($"not exist PanelConfig for type({id})");
				return false;
			}

			return GetUI(config, out ui);
		}

		public bool GetUI(UIConfig config, out UI ui)
		{
			ui = null;
			if (GetGroup(config.ID, out var group))
			{
				Log.Error($"not exist ui group for: {config.ID}");
				return false;
			}

			ui = group.GetUI(config.ID);
			return ui != null;
		}
		
		public Transform FindPanel(int id, string panel)
		{
			if (!GetGroup(id, out var group))
			{
				Log.Error($"not exist ui group for: {id}");
				return null;
			}

			return group.FindPanel(panel);
		}

		public UISnapshot CreateSnapshot(int groupId = 0)
		{
			var snapshot = new UISnapshot();
			foreach (var group in groups)
			{
				if (groupId == 0 || group.GetConfig().ID == groupId)
				{
					var ops = group.OpenedOps;
					foreach (var op in ops)
					{
						var node = new UISnapshotNode(op.id, op.ui.args);
						snapshot.nodes.Add(node);
					}
				}
			}
			
			return snapshot;
		}

		public void OpenSnapshot(UISnapshot snapshot)
		{
			if (snapshot == null)
			{
				return;
			}

			foreach (var node in snapshot.nodes)
			{
				OpenUI(node.id, node.args);
			}
		}
		
		public bool IsExistUI(int id)
		{
			var config = GameEntry.config.Get<UIConfig>(id);
			if (config == null)
			{
				Log.Error($"not exist PanelConfig for type({id})");
				return false;
			}

			if (!GetGroup(config.GroupId, out var group))
			{
				Log.Error($"not exist ui group for: {id}");
				return false;
			}
			
			return group.IsExistUI(id);
		}

		public void EnableEventSystem(bool enable)
		{
			uiRoot.eventSystem.enabled = enable;
		}

		public override void OnDestroy()
		{
			uiRoot = null;
			groups.Clear();
			base.OnDestroy();
		}

#if UNITY_EDITOR
		public override string ToString()
		{
			var builder = new System.Text.StringBuilder();
			builder.AppendLine($"[UI Manager]------------------------------------------------");
			foreach (var group in groups)
			{
				builder.AppendLine($"{group}");
			}

			return builder.ToString().TrimEnd('\n', '\r');
		}
#endif
	}
}
