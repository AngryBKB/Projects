using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Framework.Core
{
    internal sealed class ClassPool : IPool
    {
        private Type type;
        private ConstructorInfo constructorInfo;

        public string name { get; private set; }

        public int count
        {
            get { return allReusables.Count; }
        }

        private readonly List<ReusableClass> allReusables = new List<ReusableClass>();
        private readonly Stack<ReusableClass> inactiveReusables = new Stack<ReusableClass>();

        public ClassPool(string name, Type type)
        {
            constructorInfo = type.GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
                .FirstOrDefault(ctr => ctr.GetParameters().Length == 0);
            if (constructorInfo == null)
            {
                throw new Exception($"[Class Pool:ClassPool] Constructor() not found in {type}");
            }

            this.name = name;
            this.type = type;
        }

        public ReusableClass Get(params object[] args)
        {
            ReusableClass reusable;
            if (inactiveReusables.Count > 0)
            {
                reusable = inactiveReusables.Pop();
            }
            else
            {
                reusable = constructorInfo.Invoke(null) as ReusableClass;
                if (reusable == null)
                {
                    Debug.LogError($"[Class Pool:Get] Create reusable class failed! type:{type}");
                    return null;
                }

                reusable.Init(this);
                allReusables.Add(reusable);
            }

            reusable.Spawn(args);
            return reusable;
        }

        public void Release(ReusableClass reusable)
        {
            if (reusable.pool != this)
            {
                Debug.LogError($"[Class Pool:Release] {reusable} not belonging to this class pool({name})");
                return;
            }

            if (!reusable.isActive)
            {
                Debug.LogWarning($"[Object Pool:Release] {reusable} already released!");
                return;
            }

            ResetReusable(reusable);
        }

        public void ReleaseAll()
        {
            inactiveReusables.Clear();
            allReusables.ForEach(reusable =>
            {
                if (reusable.isActive)
                {
                    ResetReusable(reusable);
                }
                else
                {
                    inactiveReusables.Push(reusable);
                }
            });
        }

        public void ClearPool()
        {
            ReleaseAll();

            name = "";
            type = null;
            constructorInfo = null;
            allReusables.Clear();
            inactiveReusables.Clear();
        }

        private void ResetReusable(ReusableClass reusable)
        {
            reusable.Unspawn();
            inactiveReusables.Push(reusable);
        }

#if UNITY_EDITOR
        public override string ToString()
        {
            return $"name:{name.Split('.').Last()}   all:{count}   inactive:{inactiveReusables.Count}";
        }
#endif
    }
}