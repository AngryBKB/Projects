using Cysharp.Threading.Tasks;
using Framework.Core;

public class TestScene2 : Scene {
    public override async UniTask Enter() {
        await base.Enter();
        Log.Debug("enter test scene2");
    }

    public override void Update() {
        base.Update();
    }

    public override async UniTask Leave() {
        Log.Debug("Leave test scene2");
        await base.Leave();
    }
}