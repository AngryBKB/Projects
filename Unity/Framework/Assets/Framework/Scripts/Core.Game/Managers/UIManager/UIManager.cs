using System.Collections;
using System.Collections.Generic;
using Framework.Logger;
using UnityEngine;

namespace Framework.Core.Game
{
	public delegate UIOperation CustomCreateUIOperationDelegate(UIConfig config);

	public sealed class UIManager : Manager
	{
		public UIRoot uiRoot { get; private set; }
		private List<UIGroup> groups;// = new List<UIGroup>();
		private int maskEscapeCount;

		public bool enableEscape
		{
			get
			{
				return maskEscapeCount == 0;
			}
		}
		
		private Vector4 m_Offset; //left, right, bottom, top

		public Vector4 offset
		{
			get
			{
				return m_Offset;
			}
			set
			{
				if (m_Offset == value)
				{
					return;
				}

				m_Offset = value;
				foreach (var group in groups)
				{
					group.OnOffsetChange();
				}
			}
		}

		public static CustomCreateUIOperationDelegate defaultCustomCreateUIOperation;
		private static readonly Dictionary<int, CustomCreateUIOperationDelegate> customCreateUIOperationDelegates = new Dictionary<int, CustomCreateUIOperationDelegate>();
		
		private void Awake()
		{
			uiRoot = FindObjectOfType<UIRoot>();
		}

		public override IEnumerator Init()
		{
			//yield return base.Entry();
			uiRoot.GetUICamera().allowMSAA = true;
			var configs = GameEntry.config.GetAll<UIGroupConfig>();
			groups = new List<UIGroup>(configs.Length);
			var uiLayers = uiRoot.GetUILayers();
			foreach (var config in configs)
			{
				var layer = uiLayers.Find(config.Layer);
				if (layer == null)
				{
					Log.ErrorFormat("not exist layer for {0}", config.ID);
					continue;
				}

				var group = layer.gameObject.AddComponent<UIGroup>();
				group.Init(this, config);
				group.onUIOpenedEvent += OnUIOpened;
				group.onUIClosedEvent += OnUIClosed;

				groups.Add(group);
			}

			offset = UIRoot.GetDefaultOffset();
			yield break;
		}

		private void Update()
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
				Log.ErrorFormat("not exist UIConfig, id:{0}", id);
				return null;
			}
			
			if (!TryGetGroup(config.GroupId, out var group))
			{
				Log.ErrorFormat("not exist ui group for: {0}", id);
				return null;
			}

			return group.OpenUI(config, args);
		}

		public bool TryGetGroup(int id, out UIGroup group)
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
				Log.ErrorFormat("not exist UIConfig for type({0}) to open", id);
				return;
			}

			if (!TryGetGroup(config.GroupId, out var group))
			{
				Log.ErrorFormat("not exist ui group for: {0}", id);
				return;
			}
			
			group.CloseUI(id, force);
		}

		public void CloseAllUI(bool force = false, List<int> exclude = null)
		{
			foreach (var group in groups)
			{
				group.CloseAllUI(force, exclude);
			}
		}
		
		[System.Diagnostics.Conditional("ENABLE_ESCAPE")]
		private void OnEscape()
		{
			if (!enableEscape)
			{
				return;
			}
			
			for (var i = groups.Count - 1; i >= 0; i--)
			{
				var handled = groups[i].OnEscape();
				if (handled)
				{
					return;
				}
			}

			GameApplication.events.Dispatch(UIEventType.OnEscape);
		}

		private void OnUIOpened(UIGroup group, UIOperation op)
		{
			if (op.config.Style != UIStyle.Fullscreen)
			{
				return;
			}
			
			for (var i = group.GetConfig().ID - 1; i >= 0; i--)
			{
				var g = groups[i];
				var openedOps = g.OpenedOps;
				var c = openedOps.Count;

				UIOperation o;
				if (g == group)
				{
					if (c < 2)
					{
						continue;
					}
					
					o = openedOps[c - 2];
				}
				else
				{
					if (c == 0)
					{
						continue;
					}
					
					o = openedOps[c - 1];
				}
				
				if (o.config.Style == UIStyle.Fullscreen)
				{
					o.ui.Hide();
				}
				
				break;
			}
		}

		private void OnUIClosed(UIGroup group, UIOperation op)
		{
			if (op.config.Style != UIStyle.Fullscreen)
			{
				return;
			}

			for (var i = group.GetConfig().ID - 1; i >= 0; i--)
			{
				var g = groups[i];
				var openedOps = g.OpenedOps;
				var c = openedOps.Count;

				UIOperation o;
				if (g == group)
				{
					if (c < 2)
					{
						continue;
					}
					
					o = openedOps[c - 2];
				}
				else
				{
					if (c == 0)
					{
						continue;
					}
					
					o = openedOps[c - 1];
				}
				
				if (o.config.Style == UIStyle.Fullscreen)
				{
					o.ui.Show();
				}
				
				break;
			}
		}

		public void SendMessage(int to, object arg, int from = 0)
		{
			if (GetUI(to, out var ui))
			{
				ui.AcceptMessage(from, arg);
			}
			else
			{
				Log.WarningFormat("the ui({0}) accept message not opened!", to);
			}
		}

		public bool GetUI(int id, out UI ui)
		{
			ui = null;
			var config = GameEntry.config.Get<UIConfig>(id);
			if (config == null)
			{
				Log.ErrorFormat("not exist UIConfig for type({0})", id);
				return false;
			}

			return GetUI(config, out ui);
		}

		public bool GetUI(UIConfig config, out UI ui)
		{
			ui = null;
			if (!TryGetGroup(config.GroupId, out var group))
			{
				Log.ErrorFormat("not exist ui group for: {0}", config.ID);
				return false;
			}

			ui = group.GetUI(config.ID);
			return ui != null;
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
						var node = new UISnapshotNode(op.id, op.args);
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
				Log.ErrorFormat("not exist UIConfig for type({0})", id);
				return false;
			}

			if (!TryGetGroup(config.GroupId, out var group))
			{
				Log.ErrorFormat("not exist ui group for: {0}", id);
				return false;
			}
			
			return group.IsExistUI(id);
		}

		public bool IsOpeningUI()
		{
			foreach (var group in groups)
			{
				if (group.IsOpeningUI())
				{
					return true;
				}
			}
			
			return false;
		}

		public void EnableEventSystem(bool enable)
		{
			uiRoot.GetEventSystem().enabled = enable;
		}

		public void SetSelectedGameObject(GameObject selected)
		{
			uiRoot.GetEventSystem().SetSelectedGameObject(selected);
		}

		public static void RegisterCustomUIOperation(int id, CustomCreateUIOperationDelegate customCreateUIOperation)
		{
			if (customCreateUIOperationDelegates.ContainsKey(id))
			{
				Log.ErrorFormat("custom create ui operation delegate for id:{0} already exist!", id);
				return;
			}
			
			customCreateUIOperationDelegates.Add(id, customCreateUIOperation);
		}
		
		internal static UIOperation RequireUIOperation(UIConfig config)
		{
			if (customCreateUIOperationDelegates.TryGetValue(config.ID, out var customCreateUIOperationDelegate))
			{
				return customCreateUIOperationDelegate.Invoke(config);
			}

			if (defaultCustomCreateUIOperation != null)
			{
				return defaultCustomCreateUIOperation.Invoke(config);
			}
			
			return new UIOperation(config);
		}

		public void AddMaskEscapeCount(int count = 1)
		{
			maskEscapeCount += 1;
		}

		public void RemoveMaskEscapeCount(int count = 1)
		{
			maskEscapeCount -= 1;
		}
		
		protected override void OnCleanUp()
		{
			uiRoot = null;
			groups = null;
		}

#if UNITY_EDITOR
		public override void ToString(System.Text.StringBuilder builder)
		{
			if (groups == null)
			{
				return;
			}

			builder.AppendLine("UI Manager:");
			foreach (var group in groups)
			{
				group.ToString(builder);
			}
		}
#endif
	}
}
