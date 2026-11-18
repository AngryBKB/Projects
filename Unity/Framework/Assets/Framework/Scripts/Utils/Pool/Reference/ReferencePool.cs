using System;
using System.Collections.Generic;
using Framework.Logger;

namespace Framework.Pool
{
    public static class ReferencePool
    {
        private static readonly Dictionary<Type, IReferenceList> referenceLists = new Dictionary<Type, IReferenceList>();

        public static T Get<T>() where T : class, IReference, new()
        {
            var referenceList = GetReferenceList<T>(true);
            return (T)referenceList.Get();
        }
        
        public static ReferenceScope<T> Get<T>(out T reference) where T : class, IReference, new()
        {
            reference = Get<T>();
            return new ReferenceScope<T>(reference);
        }

        public static void Release<T>(T reference) where T : class, IReference, new()
        {
            if (reference == null)
            {
                return;
            }
            
            var referenceList = GetReferenceList<T>(true);
            if (referenceList != null)
            {
                referenceList.Release(reference);
            }
        }

        public static void Precache<T>(int count) where T : class, IReference, new()
        {
            var referenceList = GetReferenceList<T>(true);
            referenceList.Precache(count);
        }

        public static void Remove<T>(int count) where T : class, IReference, new()
        {
            var referenceList = GetReferenceList<T>();
            if (referenceList != null)
            {
                referenceList.Remove(count);
            }
        }

        private static ReferenceList<T> GetReferenceList<T>(bool createIfNotExist = false) where T : class, IReference, new()
        {
            var type = typeof(T);
            if (!referenceLists.TryGetValue(type, out var referenceList))
            {
                if (createIfNotExist)
                {
                    referenceList = new ReferenceList<T>();
                    referenceLists[type] = referenceList;
                }
            }

            return (ReferenceList<T>)referenceList;
        }

        public static void Clear()
        {
            foreach (var referenceList in referenceLists.Values)
            {
                referenceList.Clear();
            }
        }
        
#if UNITY_EDITOR
        public static void ToString(StringBuilderEx stringBuilder)
        {
            foreach (var referenceList in referenceLists.Values)
            {
                referenceList.ToString(stringBuilder);
            }
        }
#endif
    }

    internal interface IReferenceList
    {
        void Clear();
#if UNITY_EDITOR
        void ToString(StringBuilderEx stringBuilder);
#endif
    }
    
    internal class ReferenceList<T> : IReferenceList where T : class, IReference, new()
    {
        private readonly ObjectPool<IReference> pool;
        
#if UNITY_EDITOR
        private int getCallCount;
        private int releaseCallCount;
#endif
        
        public ReferenceList(int maxSize = 1000)
        {
            pool = new ObjectPool<IReference>(CreateReference, releaseFunc: ReleaseReference, maxSize: maxSize);
        }

        public IReference Get()
        {
#if UNITY_EDITOR
            getCallCount += 1;
#endif

            return pool.Get();
        }

        public void Release(IReference reference)
        {
#if UNITY_EDITOR
            releaseCallCount += 1;
#endif

            pool.Release(reference);
        }

        public void Precache(int count)
        {
            pool.Precache(count);
        }

        public void Remove(int count)
        {
            pool.Remove(count);
        }

        private static IReference CreateReference()
        {
            return new T();
        }

        private static void ReleaseReference(IReference reference)
        {
            try
            {
                reference.Clear();
            }
            catch (Exception e)
            {
                Log.Exception(e);
            }
        }

        public void Clear()
        {
            pool.Clear();
        }

#if UNITY_EDITOR
        public void ToString(StringBuilderEx stringBuilder)
        {
            stringBuilder.AppendFormat("type:{0}   count:{1}   maxSize:{2}   getCallCount:{3}   releaseCallCount:{4}", typeof(T), pool.objectCount, pool.poolMaxSize, getCallCount, releaseCallCount);
            stringBuilder.Append(Environment.NewLine);
        }
#endif
    }
}