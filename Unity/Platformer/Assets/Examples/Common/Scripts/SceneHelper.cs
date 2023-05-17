namespace Platformer.Example
{
    public static class SceneHelper
    {
        public const string menuScene = "Assets/Examples/Menu/Scene.unity";

        public static string GetSceneSavePath(string path)
        {
            return path.Replace('/', '_').Replace('\\', '_');
        }
    }
}