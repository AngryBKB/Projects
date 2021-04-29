using UnityEngine;

namespace BattleSystem
{
    public class BattleManager : MonoBehaviour
    {
        public BattleScriptableObject battle;

        private void Awake()
        {
            foreach (var character in battle.characters)
            {
                var model = Instantiate(character.model);
                model.name = character.Name;
                var characterSystem = model.GetComponent<CharacterSystem>();
                characterSystem.Initialise(character);
            }
        }
    }
}