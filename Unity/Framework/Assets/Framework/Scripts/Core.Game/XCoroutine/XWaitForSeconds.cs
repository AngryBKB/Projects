namespace Framework.Core.Game
{
    public sealed class XWaitForSeconds
    {
        public readonly float seconds;

        public XWaitForSeconds(float seconds)
        {
            this.seconds = seconds;
        }
    }

    internal sealed class XWaitForSecondsInfo : XYieldInstInfo
    {
        public readonly XWaitForSeconds waitForSeconds;
        private float time;

        public XWaitForSecondsInfo(XWaitForSeconds waitForSeconds)
        {
            this.waitForSeconds = waitForSeconds;
        }

        public override bool Update(float deltaTime)
        {
            time += deltaTime;
            if (time < waitForSeconds.seconds)
            {
                return true;
            }

            return false;
        }
    }
}