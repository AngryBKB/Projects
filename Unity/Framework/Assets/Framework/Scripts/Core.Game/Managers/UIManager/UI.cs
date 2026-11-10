using Framework.Pool;
using UnityEngine;

namespace Framework.Core.Game
{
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
			GameContext.ui.CloseUI(op);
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
			GameContext.ui.SendMessage(to, arg, op.id);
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
	}
}