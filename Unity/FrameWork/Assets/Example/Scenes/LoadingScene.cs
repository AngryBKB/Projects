public class LoadingScene : Scene {
    public override void Enter() {
        UIManager.Instance.OpenUI(UIType.Loading);
    }
}