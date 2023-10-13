using UnityEngine;

namespace Framework.Core
{
	// public interface IUI
	// {
	// 	int id { get; }
	//
	// 	object[] args { get; }
	//
	// 	Transform transform { get; }
	//
	// 	void Init(int inId, object[] inArgs);
	//
	// 	void Show();
	//
	// 	void Hide();
	//
	// 	void Close();
	//
	// 	bool Escape();
	//
	// 	void CloseSelf();
	//
	// 	void SendMessage(int to, object arg, int from);
	//
	// 	void AcceptMessage(int from, object arg);
	// }

	[DisallowMultipleComponent]
	public abstract class UI : MonoBehaviour//, IUI
	{
		public UIOperation op;

		public int id
		{
			get
			{
				return op.id;
			}
		}

		//private readonly List<KeyValuePair<Enum, OnEvent>> eventRecords = new List<KeyValuePair<Enum, OnEvent>>();

		internal void Init(UIOperation op)
		{
			this.op = op;
			//eventRecords.Clear();
			OnInit();
		}

		protected virtual void OnInit()
		{
		}

		internal void Show()
		{
			gameObject.SetActive(true);
			OnShow();
		}

		protected virtual void OnShow()
		{
		}

		internal void Hide()
		{
			OnHide();
			gameObject.SetActive(false);
		}

		protected virtual void OnHide()
		{
		}

		internal void Close()
		{
			if (this != null)
			{
				OnClose();
				
				//ClearEvents();
				Destroy(gameObject);
			}
		}

		protected void CloseSelf()
		{
			GameEntry.ui.CloseUI(op.id);
		}

		protected virtual void OnClose()
		{
		}

		internal bool Escape()
		{
			return OnEscape();
		}

		protected virtual bool OnEscape()
		{
			return true;
		}

		protected void SendMessage(int to, object arg)
		{
			GameEntry.ui.SendMessage(to, arg, op.id);
		}

		public virtual void AcceptMessage(int from, object arg)
		{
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