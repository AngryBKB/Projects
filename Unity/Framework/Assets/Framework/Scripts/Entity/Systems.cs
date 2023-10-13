using System;

namespace Framework.Entity
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = true)]
    public class SystemAttribute : Attribute
    {
        
    }

    [System]
    public interface IAwakeSystem
    {
        void Awake();
    }

    [System]
    public interface IEnableSystem
    {
        void OnEnable();
    }

    [System]
    public interface IDisableSystem
    {
        void OnDisable();
    }

    [System]
    public interface IUpdateSystem
    {
        void Update(float deltaTime);
    }
    
    [System]
    public interface IDestroySystem
    {
        void OnDestroy();
    }
}