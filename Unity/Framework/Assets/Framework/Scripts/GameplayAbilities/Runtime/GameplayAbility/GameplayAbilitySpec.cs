using System.Collections.Generic;
using Framework.GameplayTags;

namespace Framework.GameplayAbilities
{
    public class GameplayAbilitySpec
    {
        public readonly GameplayAbility ability;
        public readonly GameplayAbilitySpecHandle handle;
        public readonly object source;
        public int level;
        public int activeCount;
        public bool activateOnce;
        public bool isPendingRemove;
        public bool removeAfterActivation;
        public GameplayTagContainer dynamicAbilityTags;
        private List<GameplayAbility> abilityInstances;

        private Dictionary<GameplayTag, float> setByCallerTagMagnitudes;
        private ActiveGameplayEffectHandle gameplayEffectHandle;

        public GameplayAbilitySpec(GameplayAbility ability, int level, object source)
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
            EnsureSetByCallerTagMagnitudes();
            setByCallerTagMagnitudes[gameplayTag] = magnitude;
        }
        
        public void MergeSetByCallerMagnitudes(Dictionary<GameplayTag, float> magnitudes, bool updateExist = true)
        {
            if (magnitudes == null)
            {
                return;
            }

            EnsureSetByCallerTagMagnitudes();
            foreach (var magnitude in magnitudes)
            {
                var key = magnitude.Key;
                if (updateExist || !setByCallerTagMagnitudes.ContainsKey(key))
                {
                    setByCallerTagMagnitudes[key] = magnitude.Value;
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

        private void EnsureSetByCallerTagMagnitudes()
        {
            if (setByCallerTagMagnitudes == null)
            {
                setByCallerTagMagnitudes = new Dictionary<GameplayTag, float>(4, GameplayTag.comparer);
            }
        }

        public void SetLevel(int newLevel)
        {
            level = newLevel;
        }
    }
}