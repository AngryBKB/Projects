public struct WaterHitInfo
{
    public float submergence;
    public float lastSubmergence;

    public void Save()
    {
        lastSubmergence = submergence;
    }
    
    public void Clear()
    {
        submergence = 0;
    }
}