using System.Collections;
using Examples.Lockstep;
using Framework.Core;
using UnityEngine;
using UnityEngine.UI;
using Framework.Core.Game;

namespace Examples
{
    public class LockstepUI : UI
    {
        public XButton closeBtn;
        public XTextMeshProUGUI frameTxt;
        public XTextMeshProUGUI timeTxt;
        public Slider slider;
        public Joystick joystick;
        public XButton speedBtn;

        private XTextMeshProUGUI speedTxt;
        private Coroutine updateCoroutine;
        private float targetSliderValue;

        private LockstepWorld world;
        
        protected override void OnInit()
        {
            closeBtn.AddListener(LockstepProcedure.ExitGame);
            speedBtn.AddListener(ChangeSpeed);
            speedTxt = speedBtn.transform.Find("XText").GetComponent<XTextMeshProUGUI>();
            world = LockstepManager.Instance.world;
            world.onAfterTick += OnTick;

            if (world.isReplay)
            {
                speedBtn.gameObject.SetActive(true);
                slider.gameObject.SetActive(true);
                updateCoroutine = StartCoroutine(UpdateCoroutine());
                world.onAfterTick += OnTickSlider;

                joystick.gameObject.SetActive(false);
            }
            else
            {
                speedBtn.gameObject.SetActive(false);
                slider.gameObject.SetActive(false);
                joystick.gameObject.SetActive(true);
                joystick.SetTargetCamera(GameContext.ui.uiRoot.GetUICamera());
            }
        }

        private void OnTick()
        {
            frameTxt.text = string.Format("{0}   {1}", StringUtility.ToString(world.frame), StringUtility.ToString(world.serverFrame));
            timeTxt.text = TimeUtility.GetDisplayTime(world.time);
        }

        private void OnTickSlider()
        {
            targetSliderValue = (float) world.frame / world.serverFrame;
        }

        private IEnumerator UpdateCoroutine()
        {
            slider.value = 0;
            while (true)
            {
                var deltaTime = Time.deltaTime;
                var currentValue = slider.value;
                var value = currentValue + (targetSliderValue - currentValue) * deltaTime;
                slider.value = value;

                if (value >= 1)
                {
                    break;
                }
                
                yield return null;
            }
        }

        private void ChangeSpeed()
        {
            world.ChangeSpeed();
            speedTxt.text = StringUtility.Format("x{0}", world.speed);
        }

        protected override void OnClose()
        {
            if (updateCoroutine != null)
            {
                StopCoroutine(updateCoroutine);
                updateCoroutine = null;
            }
            
            world.onAfterTick -= OnTick;
            world.onAfterTick -= OnTickSlider;
            world = null;
        }
    }
}
