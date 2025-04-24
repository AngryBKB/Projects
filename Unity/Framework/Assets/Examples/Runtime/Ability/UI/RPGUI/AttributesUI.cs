using UnityEngine;

namespace Examples
{
    public class AttributesUI : MonoBehaviour
    {
        public AttributeUI attackDamageAttribute;
        public AttributeUI armorAttribute;
        public AttributeUI movementSpeedAttribute;

        public void Show(RPGCharacter character)
        {
            gameObject.SetActive(true);
            OnCharacterChangeInternal(character);
        }

        public void OnCharacterChange(RPGCharacter newCharacter)
        {
            if (!gameObject.activeInHierarchy)
            {
                return;
            }

            OnCharacterChangeInternal(newCharacter);
        }

        private void OnCharacterChangeInternal(RPGCharacter newCharacter)
        {
            attackDamageAttribute.OnCharacterChange(newCharacter);
            armorAttribute.OnCharacterChange(newCharacter);
            movementSpeedAttribute.OnCharacterChange(newCharacter);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
            OnCharacterChangeInternal(null);
        }
    }
}