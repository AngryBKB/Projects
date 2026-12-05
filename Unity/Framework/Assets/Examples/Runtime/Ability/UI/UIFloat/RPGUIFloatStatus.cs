using Framework.Core.Game;
using TMPro;
using Framework.GameplayTags;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class RPGUIFloatStatus : MonoBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI text;

        private readonly SortedList<GameplayTag> statusTags = new SortedList<GameplayTag>(GetGameplayTagSort, (value1, value2) => value1 >= value2);

        public void Init(RPGUnit unit)
        {
            Clear();
            if (unit != null)
            {
                var abilitySystemComponent = unit.GetAbilitySystemComponent();

                var gameplayTagContainer = GameplayTagContainerPool.Get();
                abilitySystemComponent.GetOwnedGameplayTags(ref gameplayTagContainer);

                var resultContainer = GameplayTagContainerPool.Get();
                gameplayTagContainer.Filter(RPGGameplayTags.Status, ref resultContainer);
                GameplayTagContainerPool.Release(gameplayTagContainer);

                foreach (var gameplayTag in resultContainer)
                {
                    statusTags.Add(gameplayTag);
                }
                
                GameplayTagContainerPool.Release(resultContainer);
            }
            
            UpdateView();
        }
        
        public void OnGameplayTagChange(GameplayTag gameplayTag, int count)
        {
            if (!gameplayTag.MatchesTag(RPGGameplayTags.Status))
            {
                return;
            }
            
            if (count == 0)
            {
                statusTags.Remove(gameplayTag);
            }
            else
            {
                statusTags.Add(gameplayTag);
            }
            
            UpdateView();
        }

        private void UpdateView()
        {
            if (statusTags.Count > 0)
            {
                var gameplayTag = statusTags[0];
                var gameplayTagUI = RPGSystemGlobals.Get().GetGameplayTagUI(gameplayTag);
                text.text = gameplayTagUI.name;
            }
            else
            {
                text.text = "";
            }
        }

        private static int GetGameplayTagSort(GameplayTag gameplayTag)
        {
            var gameplayTagUI = RPGSystemGlobals.Get().GetGameplayTagUI(gameplayTag);
            return gameplayTagUI.sort;
        }

        private void Clear()
        {
            statusTags.Clear();
        }
    }
}