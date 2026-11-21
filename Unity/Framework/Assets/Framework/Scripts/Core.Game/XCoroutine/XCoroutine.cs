using System;
using System.Collections;
using Framework.Logger;

namespace Framework.Core.Game
{
    public class XCoroutine
    {
        private readonly IEnumerator routine;
        internal XCoroutineState state;
        private XYieldInstInfo yieldInstInfo;
        private XCoroutine child;

        public XCoroutine(IEnumerator routine)
        {
            this.routine = routine;
        }

        public void Start()
        {
            state = XCoroutineState.Running;
            try
            {
                routine.MoveNext();
                SetYieldInstInfo();
            }
            catch (Exception e)
            {
                Log.Exception(e);
                state = XCoroutineState.Stop;
            }
        }

        public bool Update(float deltaTime)
        {
            if (state == XCoroutineState.Running)
            {
                try
                {
                    if (child != null)
                    {
                        if (child.state <= XCoroutineState.Running)
                        {
                            return true;
                        }

                        child = null;
                    }
                    else if (routine.Current is XCustomYieldInstruction customYieldInstruction)
                    {
                        if (customYieldInstruction.keepAlive)
                        {
                            return true;
                        }
                    }
                    else if (yieldInstInfo != null && yieldInstInfo.Update(deltaTime))
                    {
                        return true;
                    }

                    if (routine.MoveNext())
                    {
                        SetYieldInstInfo();
                        return true;
                    }
                }
                catch (Exception e)
                {
                    Log.Exception(e);
                }
            }

            return false;
        }

        private void SetYieldInstInfo()
        {
            yieldInstInfo = null;
            var current = routine.Current;
            if (current is XWaitForSeconds waitForSeconds)
            {
                yieldInstInfo = new XWaitForSecondsInfo(waitForSeconds);
            }
            else if (current is XWaitForFrames waitForFrames)
            {
                yieldInstInfo = new XWaitForFramesInfo(waitForFrames);
            }
            else if (current is IEnumerator enumerator)
            {
                child = XCoroutineManager.Instance.StartCoroutine(enumerator);
            }
            else if (current is XCoroutine c)
            {
                child = c;
            }
            else if (current == null)
            {
                yieldInstInfo = new XWaitForFramesInfo(new XWaitForFrames(1));
            }
        }

        public void Stop()
        {
            state = XCoroutineState.PendingStop;
            if (child != null)
            {
                XCoroutineManager.Instance.StopCoroutine(child);
                child = null;
            }
        }

        public void End()
        {
            state = XCoroutineState.Stop;
        }
    }

    public enum XCoroutineState
    {
        PendingStart,
        Running,
        PendingStop,
        Stop,
    }
}