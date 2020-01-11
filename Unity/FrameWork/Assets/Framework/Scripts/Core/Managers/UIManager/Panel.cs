using System;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core {
	public interface IPanel {
		object[] args { get; }
	
		Transform transform { get; }
	
		void Init(object[] args);

		void Show();
	
		void Hide();

		void Close();
	
		bool Escape();

		void SendMessage(Enum type, object arg, Enum from);

		void AcceptMessage(Enum from, object arg);
	}

	public abstract class Panel : MonoBehaviour, IPanel {
		public object[] args { get; private set; }
	
		private readonly List<KeyValuePair<Enum, OnEvent>> eventRecord = new List<KeyValuePair<Enum, OnEvent>>();

		public void Init(object[] args) {
			eventRecord.Clear();
			this.args = args;
			OnInit();
		}

		protected virtual void OnInit() {
		
		}

		public void Show() {
			gameObject.SetActive(true);
			OnShow();
		}

		protected virtual void OnShow() {
		
		}

		public void Hide() {
			OnHide();
			gameObject.SetActive(false);
		}

		protected virtual void OnHide() {
		
		}

		public void Close() {
			OnClose();

			args = null;
			ClearEvents();
			Destroy(gameObject);
		}

		protected virtual void OnClose() {
		
		}

		public bool Escape() {
			return OnEscape();
		}

		public void SendMessage(Enum to, object arg, Enum from = null) {
			UIManager.Instance.SendMessage(to, arg, from);
		}

		public virtual void AcceptMessage(Enum from,  object arg) {
		
		}

		protected virtual bool OnEscape() {
			return true;
		}
	
		protected void RegisterEvent(Enum key, OnEvent onEvent) {
			if (EventManager.Register(key, onEvent)) {
				eventRecord.Add(new KeyValuePair<Enum, OnEvent>(key, onEvent));
			}
		}

		protected void UnregisterEvent(Enum key, OnEvent onEvent) {
			EventManager.Unregister(key, onEvent);
			eventRecord.RemoveAll(kv => Equals(kv.Key, key) && kv.Value == onEvent);
		}

		protected void DispatchEvent(Enum key, params object[] args) {
			EventManager.Dispatch(key, args);
		}

		private void ClearEvents() {
			foreach (var _event in eventRecord) {
				EventManager.Unregister(_event.Key, _event.Value);
			}

			eventRecord.Clear();
		}
	}
}