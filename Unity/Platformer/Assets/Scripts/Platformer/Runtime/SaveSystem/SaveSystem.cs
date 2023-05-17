using System.IO;
using System.Text;
using LitJson;

namespace Platformer
{
    public sealed class SaveSystem
    {
        private static readonly SaveSystem instance = new SaveSystem();
        private string rootPath;

        private SaveSystem()
        {
            rootPath = UnityEngine.Application.persistentDataPath;
        }

        public static SaveSystem Get()
        {
            return instance;
        }

        public T CreateSaveGame<T>() where T : SaveGame, new()
        {
            var t = new T();
            t.OnCreate();
            return t;
        }

        public void SaveGameTo(string path, SaveGame saveGame)
        {
            saveGame.OnSerialize();
            var str = JsonMapper.ToJson(saveGame);
            var savePath = GetFinalPath(path);
            var bytes = Encoding.UTF8.GetBytes(str);
            File.WriteAllBytes(savePath, bytes);
        }

        public T LoadSaveGame<T>(string path) where T : SaveGame
        {
            var loadPath = GetFinalPath(path);
            if (!File.Exists(loadPath))
            {
                return null;
            }
            
            var bytes = File.ReadAllBytes(loadPath);
            var str = Encoding.UTF8.GetString(bytes);
            var saveGame = JsonMapper.ToObject<T>(str);
            saveGame.OnDeserialize();
            return saveGame;
        }

        public string GetRootPath()
        {
            return rootPath;
        }

        public void SetRootPath(string value)
        {
            rootPath = value;
        }

        private string GetFinalPath(string path)
        {
            return Path.Combine(rootPath, path) + ".sav";
        }
    }
}