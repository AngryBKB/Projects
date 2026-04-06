using Framework.Pool;
using UnityEngine;

namespace Framework.Core.Game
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
	// 	void CloseUI();
	//
	// 	void SendMessage(int to, object arg, int from);
	//
	// 	void AcceptMessage(int from, object arg);
	// }

	[DisallowMultipleComponent]
	public abstract class UI : MonoBehaviour//, IUI
	{
		public UIOperation op { get; internal set; }

		public int id
		{
			get
			{
				return op.id;
			}
		}

		public Canvas canvas { get; private set; }
		//private readonly List<KeyValuePair<Enum, OnEvent>> eventRecords = new List<KeyValuePair<Enum, OnEvent>>();

		private protected void Awake()
		{
			canvas = gameObject.RequireComponent<Canvas>();
			canvas.overrideSorting = true;
			OnAwake();
		}

		protected virtual void OnAwake()
		{
			
		}

		internal void Init()
		{
			//eventRecords.Clear();
			OnInit();
		}

		protected virtual void OnInit()
		{
			
		}

		internal void Show()
		{
			canvas.enabled = true;
			var adders = ListPool<XCanvasOrderAdder>.Get();
			transform.GetComponentsInChildren(true, adders);
			foreach (var adder in adders)
			{
				adder.Show();
			}

			ListPool<XCanvasOrderAdder>.Release(adders);
			
			OnShow();
		}

		protected virtual void OnShow()
		{
			
		}

		internal void Hide()
		{
			OnHide();
			canvas.enabled = false;
			var adders = ListPool<XCanvasOrderAdder>.Get();
			transform.GetComponentsInChildren(true, adders);
			foreach (var adder in adders)
			{
				adder.Hide();
			}

			ListPool<XCanvasOrderAdder>.Release(adders);
		}

		protected virtual void OnHide()
		{
		}

		internal void Close()
		{
			OnClose();
			//ClearEvents();
			Destroy(gameObject);
		}

		protected virtual void OnClose()
		{
			
		}

		protected void CloseUI()
		{
			GameEntry.ui.CloseUI(op.id);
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

		internal void SetSortingOrder(int sortingOrder)
		{
			canvas.sortingOrder = sortingOrder;
			var adders = ListPool<XCanvasOrderAdder>.Get();
			transform.GetComponentsInChildren(true, adders);
			foreach (var adder in adders)
			{
				adder.SetOrder(sortingOrder);
			}

			ListPool<XCanvasOrderAdder>.Release(adders);

			OnSortingOrderChange(sortingOrder);
		}

		protected virtual void OnSortingOrderChange(int sortingOrder)
		{
			
		}
		
		public virtual int GetSortingOrder()
		{
			return canvas.sortingOrder;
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