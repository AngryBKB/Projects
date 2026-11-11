using System.Collections;
using Framework.Core.Game;
using Framework.GameplayTags;

namespace Examples
{
    public class ExampleEntry : GameEntry
    {
        protected override IEnumerator Start()
        {
            yield return base.Start();
            yield return GameContext.procedure.Change<InitProcedure>();
        }

        protected override void Release()
        {
            GameplayTagQueryPool.Clear();
            GameplayTagQueryExpressionPool.Clear();
            GameplayTagContainerPool.Clear();
            base.Release();
        }
    }
}