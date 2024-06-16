using Framework.Core;
using UnityEngine.UI;

namespace Examples
{   
    public class InitPanel : UIBase
    {
        private Slider slider;

        protected override void OnInit()
        {
            base.OnInit();
            slider = transform.Find("slider").GetComponent<Slider>();
            slider.value = 0;
        }

        public void SetProgress(float progress)
        {
            slider.value = progress;
        }
    }
}