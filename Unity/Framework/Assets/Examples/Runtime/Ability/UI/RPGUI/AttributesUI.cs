using UnityEngine;

namespace Examples
{
    public class AttributesUI : MonoBehaviour
    {
        public AttributeUI attackDamageAttribute;
        public AttributeUI armorAttribute;
        public AttributeUI movementSpeedAttribute;

        public void Show(RPGUnit unit)
        {
            gameObject.SetActive(true);
            OnUnitChangeInternal(unit);
        }

        public void OnUnitChange(RPGUnit newUnit)
        {
            if (!gameObject.activeInHierarchy)
            {
                return;
            }

            OnUnitChangeInternal(newUnit);
        }

        private void OnUnitChangeInternal(RPGUnit newUnit)
        {
            attackDamageAttribute.OnUnitChange(newUnit);
            armorAttribute.OnUnitChange(newUnit);
            movementSpeedAttribute.OnUnitChange(newUnit);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
            OnUnitChangeInternal(null);
        }
    }
}