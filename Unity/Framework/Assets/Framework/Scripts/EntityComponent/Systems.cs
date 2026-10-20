
namespace Framework.EntityComponent
{
    public interface IAwakeSystem
    {
        void Awake();
    }

    public interface IEnableSystem
    {
        void OnEnable();
    }

    public interface IDisableSystem
    {
        void OnDisable();
    }

    public interface IUpdateSystem
    {
        void Update();
    }
    
    public interface ILateUpdateSystem
    {
        void LateUpdate();
    }
    
    public interface IFixedUpdateSystem
    {
        void FixedUpdate();
    }
    
    public interface IDestroySystem
    {
        void OnDestroy();
    }
}