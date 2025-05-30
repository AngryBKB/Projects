using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.GameplayAbilities;
using Framework.GameplayTags;
using UnityEngine;

namespace Examples
{
    [CreateAssetMenu(menuName = "RPGSystem/RPGSystemGlobals", fileName = nameof(RPGSystemGlobals))]
    public class RPGSystemGlobals : ScriptableObject
    {
        [SerializeField]
        private RPGCharacterExpTable expTable;

        [SerializeField]
        private RPGAttributeUITable attributeUITable;

        [SerializeField]
        private RPGGameplayTagUITable gameplayTagUITable;

        [SerializeField]
        private GameplayTagContainer blockAbilityActiveTags;

        [SerializeField]
        private GameplayTagContainer requireAbilityActiveTags;

        [SerializeField]
        private GameplayTagContainer blockMoveTags = new GameplayTagContainer();

        [SerializeField]
        private GameplayTagContainer blockTurnTags = new GameplayTagContainer();

        [SerializeField]
        private List<Color> teamColor;

        private static RPGSystemGlobals instance;
        private RPGMessageSystem messageSystem;

        [MethodImpl((MethodImplOptions)256)]
        public static RPGSystemGlobals Get()
        {
            return instance;
        }

        public static void Set(RPGSystemGlobals newInstance)
        {
            instance = newInstance;
            instance.Init();
        }

        public RPGMessageSystem GetMessageSystem()
        {
            return messageSystem;
        }

        private void Init()
        {
            messageSystem = new RPGMessageSystem();
        }
        
        public int ExpToLevel(float exp, int initLevel = 1)
        {
            return expTable.ExpToLevel(exp, initLevel);
        }

        public int GetMaxLevel()
        {
            return expTable.GetMaxLevel();
        }
        
        public RPGAttributeUI GetAttributeUI(in GameplayAttribute attribute)
        {
            return attributeUITable.GetAttributeUI(attribute);
        }
        
        public RPGGameplayTagUI GetGameplayTagUI(in GameplayTag gameplayTag)
        {
            gameplayTagUITable.GetGameplayTagUI(gameplayTag, out var gameplayTagUI);
            return gameplayTagUI;
        }
        
        public bool GetGameplayTagUI(in GameplayTag gameplayTag, out RPGGameplayTagUI gameplayTagUI)
        {
            return gameplayTagUITable.GetGameplayTagUI(gameplayTag, out gameplayTagUI);
        }

        public void GetExpUpgradeInfo(float exp, out float nowExp, out float maxExp)
        {
            expTable.GetExpUpgradeInfo(exp, out nowExp, out maxExp);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public GameplayTagContainer GetBlockMoveTags()
        {
            return blockMoveTags;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public GameplayTagContainer GetBlockTurnTags()
        {
            return blockTurnTags;
        }
        
        public Color GetTeamColor(uint teamID)
        {
            return teamColor[(int)teamID];
        }

        public bool DoesAbilitySatisfyTagRequirements(AbilitySystemComponent abilitySystemComponent, ref GameplayTagContainer? relevantTags)
        {
            var ownerTags = abilitySystemComponent.GetOwnedGameplayTags();
            foreach (var gameplayTag in blockAbilityActiveTags)
            {
                if (ownerTags.HasTag(gameplayTag))
                {
                    relevantTags.Add(gameplayTag);
                    return false;
                }
            }

            foreach (var gameplayTag in requireAbilityActiveTags)
            {
                if (!ownerTags.HasTag(gameplayTag))
                {
                    relevantTags.Add(gameplayTag);
                    return false;
                }
            }
            
            return true;
        }
        
        public virtual void Dispose()
        {
            instance = null;
            messageSystem.Dispose();
            messageSystem = null;
        }
    }
}