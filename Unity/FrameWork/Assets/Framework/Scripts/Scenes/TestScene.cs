using UnityEngine;

public class TestScene : Scene {
    public override void Enter() {
        base.Enter();
        Debug.Log("enter scene");
        AudioManager.Instance.PlayEffect("Remote");
        AudioManager.Instance.PlayEffect("Remote");
        AudioManager.Instance.PlayEffect("Remote");
        AudioManager.Instance.PlayBGM("City_Spring_BG");
        AudioManager.Instance.EffectVolume = 0.2f;
    }

    public override void Leave() {
        Debug.Log("leave scene");
        
        base.Leave();
    }
}