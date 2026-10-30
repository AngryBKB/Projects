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
		private Dictionary<string, UIGroup> groups;// = new Dictionary<string, UIGroup>();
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
				if (groups != null)
				{
					foreach (var group in groups.Values)
					{
						group.OnOffsetChange();
					}
				}
			}
		}

		public static CustomCreateUIOperationDelegate defaultCustomCreateUIOperation;
		private static readonly Dictionary<int, CustomCreateUIOperationDelegate> customCreateUIOperationDelegates = new Dictionary<int, CustomCreateUIOperationDelegate>();
		
		private void Awake()
		{
			uiRoot = FindObjectOfType<UIRoot>();
		}

		protected internal override IEnumerator OnStart()
		{
			//yield return base.Entry();
			uiRoot.GetUICamera().allowMSAA = true;
			var configs = GameEntry.config.GetAll<UIGroupConfig>();
			groups = new Dictionary<string, UIGroup>(configs.Length);
			var uiLayers = uiRoot.GetUILayers();
			foreach (var config in configs)
			{
				if (groups.ContainsKey(config.Layer))
				{
					Log.ErrorFormat("duplicated ui layer: {0}", config.Layer);
					continue;
				}
				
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
				
				groups.Add(config.Layer, group);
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
			var config = GameEntry.config.Get<UIGroupConfig>(id);
			if (config != null)
			{
				return groups.TryGetValue(config.Layer, out group);
			}

			group = null;
			return false;
		}

		public void CloseUI(int id, UICloseFlag flag = UICloseFlag.Normal)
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
			
			group.CloseUI(id, flag);
		}

		public void CloseUI(UIOperation operation, UICloseFlag flag = UICloseFlag.Normal)
		{
			if (!TryGetGroup(operation.config.GroupId, out var group))
			{
				Log.ErrorFormat("not exist ui group for: {0}", operation.id);
				return;
			}
			
			group.CloseUI(operation, flag);
		}
		
		public void CloseAllUI(UICloseFlag type = UICloseFlag.Normal, List<int> exclude = null)
		{
			foreach (var group in groups.Values)
			{
				group.CloseAllUI(type, exclude);
			}
		}
		
		[System.Diagnostics.Conditional("ENABLE_ESCAPE")]
		private void OnEscape()
		{
			if (!enableEscape)
			{
				return;
			}

			var layers = UIRoot.DesignLayers;
			for (var i = layers.Count - 1; i >= 0; i--)
			{
				if (groups.TryGetValue(layers[i].name, out var group))
				{
					var handled = group.OnEscape();
					if (handled)
					{
						return;
					}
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

			var fullscreenBelow = FindFullscreenBelow(group, op);
			if (fullscreenBelow != null)
			{
				fullscreenBelow.ui.Hide();
			}
		}

		private void OnUIClosed(UIGroup group, UIOperation op)
		{
			if (op.config.Style != UIStyle.Fullscreen)
			{
				return;
			}

			if (HasFullscreenAbove(group, op))
			{
				return;
			}
			
			var fullscreenBelow = FindFullscreenBelow(group, op);
			if (fullscreenBelow != null)
			{
				fullscreenBelow.ui.Show();
			}
		}

		private bool HasFullscreenAbove(UIGroup group, UIOperation operation)
		{
			return FindFullscreenAbove(group, operation) != null;
		}
		
		private UIOperation FindFullscreenAbove(UIGroup group, UIOperation operation)
		{
			var index = UIRoot.FindLayerIndex(group.GetConfig().Layer);
			for (var i = index; i < UIRoot.DesignLayers.Count; i++)
			{
				var layerName = UIRoot.GetLayerNameByIndex(i);
				if (!string.IsNullOrEmpty(layerName) && groups.TryGetValue(layerName, out var aboveGroup))
				{
					var openedOps = aboveGroup.OpenedOps;
					var startIndex = openedOps.Count;
					if (aboveGroup == group)
					{
						for (var j = 0; j < openedOps.Count; j++)
						{
							var aboveOperation = openedOps[j];
							if (aboveOperation == operation)
							{
								startIndex = j + 1;
								break;
							}
						}
					}
					else
					{
						startIndex = 0;
					}
					
					for (var j = startIndex; j < openedOps.Count; j++)
					{
						var aboveOperation = openedOps[j];
						if (aboveOperation.config.Style == UIStyle.Fullscreen)
						{
							return aboveOperation;
						}
					}
				}
			}
			return null;
		}
		
		private UIOperation FindFullscreenBelow(UIGroup group, UIOperation operation)
		{
			var index = UIRoot.FindLayerIndex(group.GetConfig().Layer);
			for (var i = index; i >= 0; i--)
			{
				var layerName = UIRoot.GetLayerNameByIndex(i);
				if (!string.IsNullOrEmpty(layerName) && groups.TryGetValue(layerName, out var belowGroup))
				{
					var openedOps = belowGroup.OpenedOps;
					var startIndex = -1;

					if (belowGroup == group)
					{
						for (var j = openedOps.Count - 1; j >= 0; j--)
						{
							var belowOperation = openedOps[j];
							if (belowOperation == operation)
							{
								startIndex = j - 1;
								break;
							}
						}
					}
					else
					{
						startIndex = openedOps.Count - 1;
					}
					
					for (var j = startIndex; j >= 0; j--)
					{
						var belowOperation = openedOps[j];
						if (belowOperation.config.Style == UIStyle.Fullscreen)
						{
							return belowOperation;
						}
					}
				}
			}
			
			return null;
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
		
		public bool GetUI(int id, out UI ui )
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
			if (GetUIOperation(config, out var uiOperation))
			{
				ui = uiOperation.ui;
				return true;
			}

			ui = null;
			return false;
		}

		public bool GetUIOperation(int id, out UIOperation uiOperation, bool onlyOpened = true)
		{
			uiOperation = null;
			var config = GameEntry.config.Get<UIConfig>(id);
			if (config == null)
			{
				Log.ErrorFormat("not exist UIConfig for type({0})", id);
				return false;
			}

			return GetUIOperation(config, out uiOperation, onlyOpened);
		}

		public bool GetUIOperation(UIConfig config, out UIOperation uiOperation, bool onlyOpened = true)
		{
			uiOperation = null;
			if (!TryGetGroup(config.GroupId, out var group))
			{
				Log.ErrorFormat("not exist ui group for: {0}", config.ID);
				return false;
			}

			uiOperation = group.GetUIOperation(config.ID, onlyOpened);
			return uiOperation != null;
		}
		
		public UISnapshot CreateSnapshot(int groupId = 0)
		{
			var snapshot = new UISnapshot();
			if (groupId != 0)
			{
				if (TryGetGroup(groupId, out var group))
				{
					CreateSnapshot(snapshot, group);
				}
			}
			else
			{
				for (var i = 0; i < UIRoot.DesignLayers.Count; i++)
				{
					var layerName = UIRoot.DesignLayers[i].name;
					if (groups.TryGetValue(layerName, out var group))
					{
						CreateSnapshot(snapshot, group);
					}
				}
			}
			
			return snapshot;
		}
		
		private static void CreateSnapshot(UISnapshot snapshot, UIGroup group)
		{
			if (group != null)
			{
				var ops = group.OpenedOps;
				foreach (var op in ops)
				{
					var node = new UISnapshotNode(op.id, op.args);
					snapshot.nodes.Add(node);
				}
			}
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
		
		public bool IsExistUI(int id, bool onlyOpened = true)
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
			
			return group.IsExistUI(id, onlyOpened);
		}

		public bool IsOpeningUI()
		{
			foreach (var group in groups.Values)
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
			maskEscapeCount += count;
		}

		public void RemoveMaskEscapeCount(int count = 1)
		{
			maskEscapeCount -= count;
			if (maskEscapeCount < 0)
			{
				maskEscapeCount = 0;
				Log.Error("mask escape count less than 0!");
			}
		}

		protected internal override void OnShutdown()
		{
			CloseAllUI(UICloseFlag.All);
		}

		protected internal override void OnDispose()
		{
			uiRoot = null;
			groups = null;
			maskEscapeCount = 0;
		}

#if UNITY_EDITOR
		public override void ToString(System.Text.StringBuilder builder)
		{
			if (groups == null)
			{
				return;
			}

			builder.AppendLine("UI Manager:");
			foreach (var group in groups.Values)
			{
				group.ToString(builder);
			}
		}
#endif
	}

	[System.Flags]
	public enum UICloseFlag
	{
		Normal = 1 << 0,
		IgnoreClosable = 1 << 1,
		NormalAndIgnoreClosable = Normal | IgnoreClosable,
		IgnoreLocked = 1 << 2,
		NormalAndIgnoreLocked = Normal | IgnoreLocked,
		All = Normal | IgnoreClosable | IgnoreLocked
	}
}
