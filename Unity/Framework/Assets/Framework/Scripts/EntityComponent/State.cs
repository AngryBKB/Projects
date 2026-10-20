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
        Awaked,
        Enabled,
        Disabled,
        Destroyed,
    }
}