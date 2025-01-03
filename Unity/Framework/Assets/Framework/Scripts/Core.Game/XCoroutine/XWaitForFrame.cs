namespace Framework.Core.Game
{
    public sealed class XWaitForFrames
    {
        public readonly int frame;

        public XWaitForFrames(int frame)
        {
            this.frame = frame;
        }
    }

    internal sealed class XWaitForFramesInfo : XYieldInstInfo
    {
        public readonly XWaitForFrames waitForFrames;
        private int frame;

        public XWaitForFramesInfo(XWaitForFrames waitForFrames)
        {
            this.waitForFrames = waitForFrames;
        }
        
        public override bool Update(float deltaTime)
        {
            frame += 1;
            if (frame < waitForFrames.frame)
            {
                return true;
            }
            
            return false;
        }
    }
}