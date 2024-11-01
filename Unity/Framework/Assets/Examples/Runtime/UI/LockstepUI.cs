using Examples.Lockstep;
using Framework.Core;

namespace Examples
{
    public class LockstepUI : UI
    {
        public XButton closeBtn;
        public XText frameTxt;

        protected override void OnInit()
        {
            closeBtn.AddListener(LockstepProcedure.ExitGame);
        }

        private void Update()
        {
            frameTxt.text = StringUtility.ToString(LockstepManager.instance.world.frame);
        }
    }
}