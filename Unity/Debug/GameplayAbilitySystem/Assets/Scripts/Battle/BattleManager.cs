using System;
using UnityEngine;

namespace BattleSystem
{
    public class BattleManager : MonoBehaviour
    {
        public BattleScriptableObject battle;
        public static BattleManager instance;
        public static BattleManager Instance
        {
            get { return instance; }
        }
        
        private void Awake()
        {
            instance = this;
            foreach (var character in battle.characters)
            {
                var model = Instantiate(character.model);
                model.name = character.Name;
                var characterSystem = model.GetComponent<CharacterSystem>();
                characterSystem.Initialise(character);
            }
        }

        private void Update()
        {
            
        }
    }
}