using Framework.Core;

namespace Framework.Battle
{
    public class BattleManager : MonoSingleton<BattleManager>
    {
        public void Init(int id)
        {
            name = nameof(BattleManager);
            Battle.Init(id);
        }

        private void FixedUpdate()
        {
            Battle.Update();
        }

        public override void Dispose()
        {
            Battle.Dispose();
            base.Dispose();
        }
    }
}