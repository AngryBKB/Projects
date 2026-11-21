using System.Collections;
using System.Collections.Generic;
using Framework.Logger;

namespace Framework.Core.Game
{
    public class XCoroutineManager : Singleton<XCoroutineManager>
    {
        private int scopeLockCount;
        private readonly List<XCoroutine> coroutines = new List<XCoroutine>(32);
        private readonly List<XCoroutine> pendingAddCoroutines = new List<XCoroutine>(32);
        private int pendingRemoves;

        public XCoroutine StartCoroutine(IEnumerator routine)
        {
            if (routine == null)
            {
                return null;
            }
            
            var coroutine = new XCoroutine(routine);
            if (IsScopeLocked())
            {
                coroutine.state = XCoroutineState.PendingStart;
                pendingAddCoroutines.Add(coroutine);
            }
            else
            {
                StartCoroutineInternal(coroutine);
            }
            
            return coroutine;
        }

        private void StartCoroutineInternal(XCoroutine coroutine)
        {
            coroutine.Start();
            if (coroutine.state == XCoroutineState.Running)
            {
                coroutines.Add(coroutine);
            }
        }

        public void StopCoroutine(XCoroutine coroutine)
        {
            coroutine.Stop();
            if (!IsScopeLocked())
            {
                coroutine.End();
                coroutines.Remove(coroutine);
            }
            else
            {
                pendingRemoves += 1;
            }
        }
        
        public void Update(float deltaTime)
        {
            ScopeLock();
            
            for (var i = 0; i < coroutines.Count; i++)
            {
                var coroutine = coroutines[i];
                if (!coroutine.Update(deltaTime))
                {
                    coroutines.RemoveAt(i);
                    coroutine.End();
                    i -= 1;
                }
            }

            ScopeUnLock();
        }

        private bool IsScopeLocked()
        {
            return scopeLockCount > 0;
        }

        private void ScopeLock()
        {
            scopeLockCount += 1;
        }

        private void ScopeUnLock()
        {
            scopeLockCount -= 1;
            if (scopeLockCount == 0)
            {
                var count = pendingAddCoroutines.Count;
                if (count > 0)
                {
                    for (var i = 0; i < count; i++)
                    {
                        var coroutine = pendingAddCoroutines[i];
                        if (coroutine.state == XCoroutineState.PendingStart)
                        {
                            StartCoroutineInternal(coroutine);
                        }
                        else if (coroutine.state == XCoroutineState.PendingStop)
                        {
                            pendingRemoves -= 1;
                            coroutine.End();
                        }
                    }
                    
                    pendingAddCoroutines.Clear();
                }

                if (pendingRemoves > 0)
                {
                    for (var i = coroutines.Count - 1; i >= 0 && pendingRemoves > 0; i--)
                    {
                        var coroutine = coroutines[i];
                        if (coroutine.state == XCoroutineState.PendingStop)
                        {
                            pendingRemoves -= 1;
                            coroutines.RemoveAt(i);
                            coroutine.End();
                        }
                    }
                }

                if (pendingRemoves != 0)
                {
                    Log.ErrorFormat("XCoroutineManager has {0} pending removes after a scope lock removal", pendingRemoves);
                    pendingRemoves = 0;
                }
            }
        }
    }
}