using UnityEngine;

namespace Examples
{
    public class AttributesUI : MonoBehaviour
    {
        public AttributeUI attackPowerAttribute;
        public AttributeUI defensePowerAttribute;
        public AttributeUI movementSpeedAttribute;

        public void Show(RPGCharacter character)
        {
            gameObject.SetActive(true);
            OnCharacterChange(character);
        }

        public void OnCharacterChange(RPGCharacter newCharacter)
        {
            if (!gameObject.activeInHierarchy)
            {
                return;
            }

            attackPowerAttribute.OnCharacterChange(newCharacter);
            defensePowerAttribute.OnCharacterChange(newCharacter);
            movementSpeedAttribute.OnCharacterChange(newCharacter);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}