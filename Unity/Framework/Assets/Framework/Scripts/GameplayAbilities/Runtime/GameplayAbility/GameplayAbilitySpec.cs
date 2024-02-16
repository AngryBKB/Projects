using System.Collections.Generic;
using Framework.GameplayTags;

namespace Framework.GameplayAbilities
{
    public class GameplayAbilitySpec
    {
        public readonly GameplayAbility ability;
        public readonly GameplayAbilitySpecHandle handle;
        public readonly Actor source;
        public int level;
        public int activeCount;
        public bool activateOnce;
        public bool isPendingRemove;
        public bool removeAfterActivation;
        public GameplayTagContainer dynamicAbilityTags;
        public List<GameplayAbility> abilityInstances;

        private Dictionary<GameplayTag, float> setByCallerTagMagnitudes;
        private ActiveGameplayEffectHandle gameplayEffectHandle;

        public GameplayAbilitySpec(GameplayAbility ability, int level, Actor source)
        {
            this.ability = ability;
            this.level = level;
            this.source = source;
            handle = GameplayAbilitySpecHandle.GenerateNew();
        }

        public GameplayAbility GetPrimaryInstance()
        {
            if (ability != null && ability.instancingPolicy == GameplayAbilityInstancingPolicy.InstancedPerActor)
            {
                if (abilityInstances != null && abilityInstances.Count > 0)
                {
                    return abilityInstances[0];
                }
            }
        
            return null;
        }

        public void GetAbilityInstances(List<GameplayAbility> outInstances)
        {
            if (outInstances != null && abilityInstances != null)
            {
                outInstances.AddRange(abilityInstances);
            }
        }

        public void AddAbilityInstance(GameplayAbility gameplayAbility)
        {
            if (abilityInstances == null)
            {
                abilityInstances = new List<GameplayAbility>();
            }

            abilityInstances.Add(gameplayAbility);
        }

        public void RemoveAbilityInstance(GameplayAbility instance)
        {
            if (abilityInstances != null)
            {
                abilityInstances.Remove(instance);
            }
        }

        public void ClearAbilityInstances()
        {
            if (abilityInstances != null)
            {
                abilityInstances.Clear();
            }
        }

        public List<GameplayAbility> GetAbilityInstances()
        {
            return abilityInstances;
        }

        public int GetAbilityInstanceCount()
        {
            return abilityInstances != null ? abilityInstances.Count : 0;
        }

        public bool IsActive()
        {
            return ability != null && activeCount > 0;
        }

        public ActiveGameplayEffectHandle GetGameplayEffectHandle()
        {
            return gameplayEffectHandle;
        }
        
        public void SetGameplayEffectHandle(ActiveGameplayEffectHandle inHandle)
        {
            gameplayEffectHandle = inHandle;
        }

        public Dictionary<GameplayTag, float> GetSetByCallerTagMagnitudes()
        {
            return setByCallerTagMagnitudes;
        }

        public float GetSetByCallerTagMagnitude(GameplayTag gameplayTag)
        {
            var magnitude = 0f;
            if (setByCallerTagMagnitudes != null)
            {
                setByCallerTagMagnitudes.TryGetValue(gameplayTag, out magnitude);
            }
            
            return magnitude;
        }
        
        public void SetSetByCallerTagMagnitude(GameplayTag gameplayTag, float magnitude)
        {
            if (setByCallerTagMagnitudes == null)
            {
                setByCallerTagMagnitudes = new Dictionary<GameplayTag, float>(GameplayTag.comparer);
            }

            setByCallerTagMagnitudes[gameplayTag] = magnitude;
        }
        
        public void MergeSetByCallerMagnitudes(Dictionary<GameplayTag, float> magnitudes)
        {
            if (magnitudes == null)
            {
                return;
            }

            if (setByCallerTagMagnitudes == null)
            {
                setByCallerTagMagnitudes = new Dictionary<GameplayTag, float>(GameplayTag.comparer);
            }

            foreach (var magnitude in magnitudes)
            {
                if (!setByCallerTagMagnitudes.ContainsKey(magnitude.Key))
                {
                    setByCallerTagMagnitudes[magnitude.Key] = magnitude.Value;
                }
            }
        }

        public void RemoveSetByCallerTagMagnitude(GameplayTag gameplayTag)
        {
            if (setByCallerTagMagnitudes != null)
            {
                setByCallerTagMagnitudes.Remove(gameplayTag);
            }
        }
    }
}