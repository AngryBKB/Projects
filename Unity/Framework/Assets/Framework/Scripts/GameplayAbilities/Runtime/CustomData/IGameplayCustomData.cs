using System;

namespace Framework.GameplayAbilities
{
    public interface IGameplayCustomData : IDisposable
    {
        IGameplayCustomData Copy();
        void Clear();
    }
}