using Cysharp.Threading.Tasks;
using Framework.Core;

namespace Examples
{
    public abstract class ExampleScene : Scene
    {
        public override async UniTask Enter()
        {
            await base.Enter();
            EventManager.Register(EventType.OnEscape, OnEscape);
        }
        
        private static void OnEscape(object[] args)
        {
            UIManager.Instance.OpenUI(UIType.QuitApp);
        }

        public override async UniTask Leave()
        {
            EventManager.Unregister(EventType.OnEscape, OnEscape);
            await base.Leave();
        }
    }
}