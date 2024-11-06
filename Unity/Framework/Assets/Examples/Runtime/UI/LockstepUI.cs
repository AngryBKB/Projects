using Examples.Lockstep;
using Framework.Core;

namespace Examples
{
    public class LockstepUI : UI
    {
        public XButton closeBtn;
        public XText frameTxt;
        public XText timeTxt;

        private LockstepWorld world;
        
        protected override void OnInit()
        {
            closeBtn.AddListener(LockstepProcedure.ExitGame);
            world = LockstepManager.instance.world;
            world.onAfterTick += OnTick;
            GameEntry.timer.AddTimer(OnTimer, 0, 1);
        }

        private void OnTick()
        {
            frameTxt.text = StringUtility.ToString(world.frame);
        }

        private void OnTimer()
        {
            timeTxt.text = TimeUtility.GetDisplayTime(world.time);
        }

        protected override void OnClose()
        {
            world.onAfterTick -= OnTick;
            world = null;
            
            GameEntry.timer.RemoveTimer(OnTimer);
        }
    }
}