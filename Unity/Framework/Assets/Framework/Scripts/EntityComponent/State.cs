namespace Framework.EntityComponent
{
    internal enum EntityState
    {
        None,
        Activating,
        Activated,

        Deactivating,
        Deactivated,
        
        Destroying,
        Destroyed,
    }

    internal enum ComponentState
    {
        None,
        Awake,
        Enabled,
        Disabled,
        Destroyed,
    }
}