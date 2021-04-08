using UnityEngine.UI;
using Framework.Core;

namespace Framework.Battle
{
    public class UnitFloatBar : FloatTracker
    {
        private UnitBase unit;
        private Slider slider;

        private void Awake()
        {
            slider = transform.Find("Slider").GetComponent<Slider>();
        }

        public void SetUnit(UnitBase unit)
        {
            this.unit = unit;
            unit.events.Add(Constants.Unit_Event_Death, OnUnitDeath);
            unit.events.Add(Constants.Unit_Event_Respawn, OnUnitRespawn);
        }

        private void OnUnitDeath(params object[] args)
        {
            gameObject.SetActive(false);
        }
        
        private void OnUnitRespawn(params object[] args)
        {
            gameObject.SetActive(true);
        }

        protected override void Update()
        {
            base.Update();
            float value = 0;
            if (unit.maxHp > 0)
            {
                value = unit.curHp / unit.maxHp;
            }

            slider.value = value;
        }

        private void OnDestroy()
        {
            unit.events.Remove(Constants.Unit_Event_Death, OnUnitDeath);
            unit.events.Remove(Constants.Unit_Event_Respawn, OnUnitRespawn);
        }
    }
}