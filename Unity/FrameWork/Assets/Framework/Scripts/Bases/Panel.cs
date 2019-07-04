using System.Diagnostics;
using UnityEngine;

public interface IPanel {
	Transform transform { get; }
	
	void Init();

	void Show();
	
	void Hide();

	void Close(bool destroyGameObject = true);
	
	bool Escape();
}

public abstract class Panel : MonoBehaviour, IPanel {
	public void Init() {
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

	public void Close(bool destroyGameObject = true) {
		OnClose();

		if (destroyGameObject && this != null && gameObject != null) {
			Destroy(gameObject);
		}
	}

	protected virtual void OnClose() {
		
	}

	public bool Escape() {
		return OnEscape();
	}

	protected virtual bool OnEscape() {
		return true;
	}
}
