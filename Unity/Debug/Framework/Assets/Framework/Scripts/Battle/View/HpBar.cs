using System;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.Battle
{
    public class HpBar : FloatingTracker
    {
        private UnitBase unitBase;
        private Slider slider;

        private void Awake()
        {
            slider = transform.Find("Slider").GetComponent<Slider>();
        }

        protected override void Update()
        {
            base.Update();
//            slider.value = unitBase;
        }
    }
}