using System.Collections;
using Framework.Core;
using Framework.Extention;

namespace Examples
{
    public class InitProcedure : ExampleProcedure
    {
        public override IEnumerator Enter()
        {
            var op = GameEntry.ui.OpenUI(UIType.Init);
            yield return op;

            var initPanel = op.Cast<InitPanel>();
            
            op = GameEntry.ui.OpenUI(UIType.Fading);
            op.locked = true;
            yield return op;

            op = GameEntry.ui.OpenUI(UIType.Confirm);
            op.locked = true;
            yield return op;

            initPanel.SetProgress(0.1f);

            for (var i = 1; i < 100; i += 2)
            {
                initPanel.SetProgress(i / 100f);
                yield return null;
            }

            var player = new Player();
            player.AddComponent<PlayerComponent>();
            player.AddComponent<NetComponent>();
            Player.current = player;
            
            GameEntry.ui.CloseUI(UIType.Init, true);
        }
    }
}