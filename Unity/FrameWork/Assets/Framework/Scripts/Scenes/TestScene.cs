public class TestScene : Scene {
    public override void Enter() {
        base.Enter();
        
        AudioManager.Instance.PlayEffect("Remote");
        AudioManager.Instance.PlayEffect("Remote");
        AudioManager.Instance.PlayEffect("Remote");
        AudioManager.Instance.PlayBGM("City_Spring_BG");
        AudioManager.Instance.EffectVolume = 0.2f;
    }
}