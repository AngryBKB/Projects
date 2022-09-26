using System;

namespace BattleSystem
{
    [Serializable]
    public class EffectSpec
    {
        public EffectScriptableObject effect;

        public CharacterSystem source;
        public CharacterSystem target;

        public EffectSpec(EffectScriptableObject effect, CharacterSystem source)
        {
            this.effect = effect;
            this.source = source;
        }

        public virtual void OnStart()
        {

        }

        public virtual void Tick()
        {
            
        }

        public virtual void OnEnd()
        {
            
        }
    }
}