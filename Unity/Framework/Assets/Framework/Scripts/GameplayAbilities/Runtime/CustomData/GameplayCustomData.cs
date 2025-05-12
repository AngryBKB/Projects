namespace Framework.GameplayAbilities
{
    public class GameplayCustomData : IGameplayCustomData
    {
        public virtual IGameplayCustomData Copy()
        {
            return null;
        }

        public virtual void Clear()
        {
            
        }
        
        public void Dispose()
        {
            GameplayCustomDataPool.Release(this);
        }
    }
}