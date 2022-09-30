using UnityEngine;

namespace Platformer.Common
{
    [RequireComponent(typeof(CharacterBase))]
    public abstract class CharacterAbilityBase : MonoBehaviour
    {
        protected CharacterBase character;

        private void Awake()
        {
            character = GetComponent<CharacterBase>();
        }

        private void OnEnable()
        {
            character.RegisterAbility(this);
        }

        private void OnDisable()
        {
            character.UnregisterAbility(this);
        }
    }
}