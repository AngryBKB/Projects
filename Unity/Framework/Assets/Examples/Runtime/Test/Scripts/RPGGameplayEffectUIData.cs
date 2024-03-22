using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    [CreateAssetMenu(menuName = "GameplayAbilities/Custom/GameplayEffectUIData/RPGGameplayEffectUIData", fileName = nameof(RPGGameplayEffectUIData))]
    public class RPGGameplayEffectUIData : GameplayEffectUIData
    {
        public string description;
        public Sprite sprite;
    }
}