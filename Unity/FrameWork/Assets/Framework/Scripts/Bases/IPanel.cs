using UnityEngine;

public abstract class IPanel : MonoBehaviour {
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
		
		if (destroyGameObject) {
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
