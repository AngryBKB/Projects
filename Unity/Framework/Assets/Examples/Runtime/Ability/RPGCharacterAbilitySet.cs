using System;
using Framework.GameplayAbilities;

namespace Examples
{
    [Serializable]
    public class RPGCharacterAbilitySet
    {
        public RPGGameplayAbilitySet[] giveAbilities;
        public RPGGameplayAbilitySet[] passiveAbilities;
        public RPGGameplayEffectSet[] effects;

        public void InitializeFor(AbilitySystemComponent target, out GameplayAbilitySpecHandle[] giveAbilityHandles, out GameplayAbilitySpecHandle[] passiveAbilityHandles, out ActiveGameplayEffectHandle[] effectHandles)
        {
            InitAbilities(target, giveAbilities, out giveAbilityHandles);
            InitAbilities(target, passiveAbilities, out passiveAbilityHandles);
            InitEffects(target, effects, out effectHandles);
        }

        private static void InitAbilities(AbilitySystemComponent target, RPGGameplayAbilitySet[] abilities, out GameplayAbilitySpecHandle[] handles)
        {
            handles = Array.Empty<GameplayAbilitySpecHandle>();
            if (abilities != null)
            {
                var count = abilities.Length;
                if (count > 0)
                {
                    handles = new GameplayAbilitySpecHandle[count];
                    for (var i = 0; i < count; i++)
                    {
                        var ability = abilities[i];
                        var handle = target.GiveAbility(new GameplayAbilitySpec(ability.ability, ability.level, target));
                        if (ability.autoActive)
                        {
                            target.TryActivateAbility(handle);
                        }

                        handles[i] = handle;
                    }
                }
            }
        }

        private static void InitEffects(AbilitySystemComponent target, RPGGameplayEffectSet[] effects, out ActiveGameplayEffectHandle[] handles)
        {
            handles = Array.Empty<ActiveGameplayEffectHandle>();
            if (effects != null)
            {
                var count = effects.Length;
                if (count > 0)
                {
                    handles = new ActiveGameplayEffectHandle[effects.Length];
                    for (var i = 0; i < count; i++)
                    {
                        var effect = effects[i];
                        handles[i] = target.ApplyGameplayEffectToSelf(effect.effect, effect.level, effect.stacks);
                    }
                }
            }
        }
    }

    [Serializable]
    public struct RPGGameplayAbilitySet
    {
        public GameplayAbility ability;
        public int level;
        public bool autoActive;
    }

    [Serializable]
    public struct RPGGameplayEffectSet
    {
        public GameplayEffect effect;
        public int level;
        public int stacks;
    }
}