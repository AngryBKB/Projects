using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Framework.Core
{
	public interface IPanel
	{
		int id { get; }

		object[] args { get; }

		Transform transform { get; }

		void Init(int inId, object[] inArgs);

		void Show();

		void Hide();

		void Close();

		bool Escape();

		void CloseSelf();

		void SendMessage(Enum type, object arg, Enum from);

		void AcceptMessage(Enum from, object arg);
	}

	[DisallowMultipleComponent]
	public abstract class Panel : MonoBehaviour, IPanel
	{
		public int id { get; private set; }

		public object[] args { get; private set; }

//		private readonly List<KeyValuePair<Enum, OnEvent>> eventRecords = new List<KeyValuePair<Enum, OnEvent>>();

		public void Init(int inId, object[] inArgs)
		{
			id = inId;
			args = inArgs;
//			eventRecords.Clear();
			OnInit();
		}

		protected virtual void OnInit()
		{
		}

		public void Show()
		{
			gameObject.SetActive(true);
			OnShow();
		}

		protected virtual void OnShow()
		{
		}

		public void Hide()
		{
			OnHide();
			gameObject.SetActive(false);
		}

		protected virtual void OnHide()
		{
		}

		public void Close()
		{
			if (this != null)
			{
				OnClose();

				args = null;
//			ClearEvents();
				Destroy(gameObject);
			}
		}

		public void CloseSelf()
		{
			GameEntry.ui.CloseUI(id);
		}

		protected virtual void OnClose()
		{
		}

		public bool Escape()
		{
			return OnEscape();
		}

		protected virtual bool OnEscape()
		{
			return true;
		}

		public void SendMessage(Enum to, object arg, Enum from = null)
		{
			GameEntry.ui.SendMessage(to, arg, from);
		}

		public virtual void AcceptMessage(Enum from, object arg)
		{
		}

		protected async UniTask OpenUI(Enum type, bool closeSelf = false)
		{
			await GameEntry.ui.OpenUITask(type.GetHashCode());
			if (closeSelf)
			{
				GameEntry.ui.CloseUI(id);
			}
		}

//		protected void RegisterEvent(Enum key, OnEvent onEvent) {
//			if (EventManager.Register(key, onEvent)) {
//				eventRecords.Add(new KeyValuePair<Enum, OnEvent>(key, onEvent));
//			}
//		}
//
//		protected void UnregisterEvent(Enum key, OnEvent onEvent) {
//			EventManager.Unregister(key, onEvent);
//			eventRecords.RemoveAll(kv => Equals(kv.Key, key) && kv.Value == onEvent);
//		}
//
//		protected void DispatchEvent(Enum key, params object[] args) {
//			EventManager.Dispatch(key, args);
//		}

//		private void ClearEvents() {
//			foreach (var eventRecord in eventRecords) {
//				EventManager.Unregister(eventRecord.Key, eventRecord.Value);
//			}
//
//			eventRecords.Clear();
//		}
	}
}