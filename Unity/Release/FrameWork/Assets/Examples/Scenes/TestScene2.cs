using Cysharp.Threading.Tasks;
using Framework.Core;

namespace Examples {
    public class TestScene2 : Scene {
        public override async UniTask Enter() {
            await base.Enter();
            Log.Debug("enter test scene2");
        }

        public override async UniTask Leave() {
            Log.Debug("Leave test scene2");
            await base.Leave();
        }
    }
}