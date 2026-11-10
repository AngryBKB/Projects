using System.Collections;
using Framework.Core.Game;

namespace Examples
{
    public class ExampleEntry : GameEntry
    {
        protected override IEnumerator Start()
        {
            yield return base.Start();
            yield return GameContext.procedure.Change<InitProcedure>();
        }
    }
}