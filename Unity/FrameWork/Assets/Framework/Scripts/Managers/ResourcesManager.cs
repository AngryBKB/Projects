using UnityEngine;

public class ResourcesManager : Singleton<ResourcesManager> {

    private ResourcesManager() {
        
    }
    
    public static Object Load(string path)
    {
        return Resources.Load(path);
    }

    public static T Load<T>(string path) where T : Object
    {
        return Resources.Load<T>(path);
    }
    
    public static Object[] LoadAll(string path)
    {
        return Resources.LoadAll(path);
    }

    public static T[] LoadAll<T>(string path) where T : Object
    {
        return Resources.LoadAll<T>(path);
    }
    
    public static ResourceRequest LoadAsync(string path)
    {
        return Resources.LoadAsync(path);
    }

    public static ResourceRequest LoadAsync<T>(string path) where T : Object
    {
        return Resources.LoadAsync<T>(path);
    }
}