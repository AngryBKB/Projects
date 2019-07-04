using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Test : MonoBehaviour {
	//private AudioSource audioSource;
	// Use this for initialization
//	void Start () {
//		//ConfigManager.Instance.ParseConfig();
////		TestConfig testConfig = ConfigManager.Instance.GetConfigByID<TestConfig>(12);
////		if (testConfig != null) {
////			Debug.Log(testConfig.ID);
////			Debug.Log(testConfig.BYTE);
////			Debug.Log(testConfig.SBYTE);
////			Debug.Log(testConfig.BOOL);
////			Debug.Log(testConfig.CHAR);
////			Debug.Log(testConfig.SHORT);
////			Debug.Log(testConfig.USHORT);
////			Debug.Log(testConfig.INT);
////			Debug.Log(testConfig.UINT);
////			Debug.Log(testConfig.LONG);
////			Debug.Log(testConfig.ULONG);
////			Debug.Log(testConfig.FLOAT);
////			Debug.Log(testConfig.DOUBLE);
////			Debug.Log(testConfig.STRING);
////
////			string res = "";
////			foreach (var i in testConfig.INTS) {
////				res += i + "-";
////			}
////			Debug.Log(res);
////
////			res = testConfig.STRINGS.Aggregate("", (current, s) => current + s + "-");
////
////			Debug.Log(res);
////			
////			Debug.Log(testConfig.VECTOR2);
////			Debug.Log(testConfig.VECTOR3);
////		}
////
////		text.text = testConfig.STRING;
////		
////		TestConfig2 testConfig2 = ConfigManager.Instance.GetConfigByID<TestConfig2>(3);
////		if (testConfig2 != null) {
////			Debug.Log(testConfig2.ID);
////			Debug.Log(testConfig2.DESC);
////			Debug.Log(testConfig2.NUM);
////		}
////
////		ConfigManager.Instance.GetConfigs<TestConfig2>();
//		//ConfigManager.Instance.Dispose();
//		
//		EventSystem.RegisterEvent(EventType.OnPanelOpened, OnPanelOpened);
//		EventSystem.RegisterEvent(EventType.OnPanelClosed, OnPanelClosed);
//
//		UIManager.Instance.OpenUI(UIType.Test1);
//		UIManager.Instance.OpenUI(UIType.Test2);
//		
//		AudioManager.Instance.PlayEffect("Remote");
//		AudioManager.Instance.PlayEffect("Remote");
//		AudioManager.Instance.PlayEffect("Remote");
//		AudioManager.Instance.PlayBGM("City_Spring_BG");
//		AudioManager.Instance.EffectVolume = 0.2f;
//		StartCoroutine(A());
//	}
//
//	IEnumerator A() {
//		yield return new WaitForSeconds(1f);
//		AudioManager.Instance.PlayEffect("Fire", 5);
//		AudioManager.Instance.PlayEffect("Fire");
//		AudioManager.Instance.PlayEffect("Fire");
//		AudioManager.Instance.PlayEffect("Fire");
//	}
//
//	private void OnPanelClosed(EventType eventtype, object[] args) {
//		Debug.Log("ui closed: " + args[0]);
//	}
//
//	private void OnPanelOpened(EventType eventtype, object[] args) {
//		Debug.Log("ui opened: " + args[0]);
//	}
//
//	private void Update() {
//		if (Input.GetKeyDown(KeyCode.Escape)) {
//			UIManager.Instance.OnEscape();
//		}
//
//		if (Input.GetKeyDown(KeyCode.A)) {
//			UIManager.Instance.CloseUI(UIType.Test1);
//		}
//
//		if (Input.GetKeyDown(KeyCode.H)) {
//			UIManager.Instance.HideUI(UIType.Test2);
//		}
//
//		if (Input.GetKeyDown(KeyCode.S)) {
//			UIManager.Instance.ShowUI(UIType.Test2);
//		}
//	}
//
//	private void OnDestroy() {
//		EventSystem.UnregisterEvent(EventType.OnPanelClosed, OnPanelClosed);
//		EventSystem.UnregisterEvent(EventType.OnPanelOpened, OnPanelOpened);
//		ConfigManager.Instance.Dispose();
//	}
}
