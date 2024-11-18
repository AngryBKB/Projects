using Examples.Lockstep;
using Framework.Core;
using UnityEngine.UI;

namespace Examples
{
    public class LockstepUI : UI
    {
        public XButton closeBtn;
        public XText frameTxt;
        public XText timeTxt;
        public Slider slider;

        private LockstepWorld world;
        
        protected override void OnInit()
        {
            closeBtn.AddListener(LockstepProcedure.ExitGame);
            world = LockstepManager.Instance.world;
            world.onAfterTick += OnTick;

            if (world.isReplay)
            {
                //slider.gameObject.SetActive(true);
                world.onAfterTick += TickSlider;
            }
        }

        private void OnTick()
        {
            frameTxt.text = StringUtility.ToString(world.frame);
            timeTxt.text = TimeUtility.GetDisplayTime(world.time);
        }

        private void TickSlider()
        {
            //slider.value = (float) world.frame / world.serverFrame;
        }

        protected override void OnClose()
        {
            world.onAfterTick -= OnTick;
            world.onAfterTick -= TickSlider;
            world = null;
        }
    }
}