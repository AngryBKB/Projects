using Cysharp.Threading.Tasks;
using Framework.Core;

namespace Examples
{
    public abstract class ExampleScene : Scene
    {
        public override async UniTask Enter()
        {
            await base.Enter();
            EventManager.Add(EventType.OnEscape, OnEscape);
        }
        
        protected virtual void OnEscape(params object[] args)
        {
            UIManager.Instance.OpenUI(UIType.QuitApp);
        }

        public override async UniTask Leave()
        {
            EventManager.Remove(EventType.OnEscape, OnEscape);
            await base.Leave();
        }
    }
}