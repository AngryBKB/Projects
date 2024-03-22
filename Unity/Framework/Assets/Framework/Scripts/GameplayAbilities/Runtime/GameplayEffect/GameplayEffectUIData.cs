using UnityEngine;

namespace Framework.GameplayAbilities
{
    public abstract class GameplayEffectUIData : ScriptableObject
    {

    }
    
    [CreateAssetMenu(menuName = "GameplayAbilities/GameplayEffectUIData_Text", fileName = nameof(GameplayEffectUIData_Text))]
    public class GameplayEffectUIData_Text : GameplayEffectUIData
    {
        public string description;
    }
}
