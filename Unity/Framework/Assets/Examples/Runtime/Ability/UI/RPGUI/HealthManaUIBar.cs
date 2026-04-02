using Framework.Core;
using UnityEngine;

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
        
        public void OnUnitChange(RPGUnit newUnit)
        {
            hpUIBar.OnUnitChange(newUnit);
            hpRegen.OnUnitChange(newUnit);
            manaUIBar.OnUnitChange(newUnit);
            manaRegen.OnUnitChange(newUnit);
        }

        private static string OnAttributeUICustomFormat(float value)
        {
            var sign = value < 0 ? "-" : "+";
            return StringUtility.Format("{0}{1:F2}/s", sign, value);
        }

        private void OnDestroy()
        {
            hpRegen.attributeUICustomFormatEvent -= OnAttributeUICustomFormat;
            manaRegen.attributeUICustomFormatEvent -= OnAttributeUICustomFormat;
        }
    }
}