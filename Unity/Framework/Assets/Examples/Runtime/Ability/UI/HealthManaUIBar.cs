using Framework.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class HealthManaUIBar : MonoBehaviour
    {
        public AttributeUIBar hpUIBar;
        public AttributeUI hpRegen;
        public AttributeUIBar manaUIBar;
        public AttributeUI manaRegen;

        private void Awake()
        {
            hpRegen.attributeUICustomFormatEvent += OnAttributeUICustomFormat;
            manaRegen.attributeUICustomFormatEvent += OnAttributeUICustomFormat;
        }

        public void OnUpdate(float deltaTime)
        {
            hpUIBar.OnUpdate(deltaTime);
            manaUIBar.OnUpdate(deltaTime);
        }
        
        public void OnCharacterChange(RPGCharacter newCharacter)
        {
            hpUIBar.OnCharacterChange(newCharacter);
            hpRegen.OnCharacterChange(newCharacter);
            manaUIBar.OnCharacterChange(newCharacter);
            manaRegen.OnCharacterChange(newCharacter);
        }

        private static void OnAttributeUICustomFormat(Text text, float value)
        {
            var sign = value < 0 ? "-" : "+";
            text.text = StringUtility.Format("{0}{1:F2}/s", sign, value);
        }

        private void OnDestroy()
        {
            hpRegen.attributeUICustomFormatEvent -= OnAttributeUICustomFormat;
            manaRegen.attributeUICustomFormatEvent -= OnAttributeUICustomFormat;
        }
    }
}