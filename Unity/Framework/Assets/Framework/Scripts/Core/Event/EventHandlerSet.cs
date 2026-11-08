using System;
using System.Collections.Generic;
using Framework.Logger;

namespace Framework.Core
{
    internal interface IEventHandlerSet : IDisposable
    {
        
    }

    internal class EventHandlerSet<T> : IEventHandlerSet where T : IEvent
    {
        private readonly List<EventHandler<T>> handlers = new List<EventHandler<T>>();
        private int publishDepth;
        private int tombstoneCount;

        public int handlerCount
        {
            get
            {
                return handlers.Count - tombstoneCount;
            }
        }

        public bool isPublishing
        {
            get { return publishDepth > 0; }
        }

        public bool Add(EventHandler<T> handler)
        {
            for (var i = 0; i < handlers.Count; i++)
            {
                if (handlers[i] == handler)
                {
                    Log.Warning("Event handler already added.");
                    return false;
                }
            }
            
            handlers.Add(handler);
            return true;
        }
        
        public void Remove(EventHandler<T> handler)
        {
            for (var i = 0; i < handlers.Count; i++)
            {
                if (handlers[i] == handler)
                {
                    if (isPublishing)
                    {
                        handlers[i] = null;
                        tombstoneCount += 1;
                    }
                    else
                    {
                        handlers.RemoveAt(i);
                    }
                    
                    break;
                }
            }
        }
        
        public void Publish(in T arg)
        {
            if (publishDepth >= 8)
            {
                Log.Warning("Event handler set publish depth greater than 8.");
                return;
            }
            
            publishDepth += 1;

            var count = handlers.Count;
            for (var i = 0; i < count; i++)
            {
                if (i >= handlers.Count)
                {
                    break;
                }
                
                try
                {
                    var handler = handlers[i];
                    if (handler == null)
                    {
                        continue;
                    }
                    
                    handler.Invoke(arg);
                }
                catch (Exception e)
                {
                    Log.Exception(e);
                }
            }
            
            publishDepth -= 1;
            if (publishDepth == 0 && tombstoneCount > 0)
            {
                Compact();
            }
        }
        
        private void Compact()
        {
            var writeCount = 0;
            var count = handlers.Count;
            for (var i = 0; i < count; i++)
            {
                var handler = handlers[i];
                if (handler != null)
                {
                    if (i != writeCount)
                    {
                        handlers[writeCount] = handler;
                    }
                    
                    writeCount += 1;
                }
            }

            if (writeCount < count)
            {
                handlers.RemoveRange(writeCount, count - writeCount);
            }
            
            tombstoneCount = 0;
        }

        public void Clear()
        {
            handlers.Clear();
            tombstoneCount = 0;
        }
        
        public void Dispose()
        {
            Clear();
        }
    }
}