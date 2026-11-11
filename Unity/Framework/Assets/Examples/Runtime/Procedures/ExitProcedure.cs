using System.Collections;
using Framework.EntityComponent;
using Framework.Core.Game;
using Framework.GameplayTags;

namespace Examples
{
    public class ExitProcedure : ExampleProcedure
    {
        public override IEnumerator Enter()
        {
            yield return base.Enter();
            if (Player.current != null)
            {
                ObjectBase.Destroy(Player.current);
                Player.current = null;
            }
            
            GameContext.net.Close();
            
            GameEntry.ClearPool();
            GameplayTagQueryPool.Clear();
            GameplayTagQueryExpressionPool.Clear();
            GameplayTagContainerPool.Clear();
        }
    }
}