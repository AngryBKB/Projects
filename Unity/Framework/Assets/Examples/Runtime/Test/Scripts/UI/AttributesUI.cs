using UnityEngine;

namespace Examples
{
    public class AttributesUI : MonoBehaviour
    {
        public AttributeUI speedAttribute;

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

            speedAttribute.OnCharacterChange(newCharacter);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}