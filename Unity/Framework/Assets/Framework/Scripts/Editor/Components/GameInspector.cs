using Framework.Core;
using UnityEditor;
using UnityEngine;

namespace Framework.Editor
{
    public class GameInspector : UnityEditor.Editor
    {
        [MenuItem("Tools/Creat Game Root")]
        private static void CreateGameRoot()
        {
            var gameObject = new GameObject(nameof(GameApplication));
            var game = gameObject.AddComponent<GameApplication>();

            var transform = game.transform;
            var assets = new GameObject(nameof(Assets)).AddComponent<Assets>();
            assets.SetParent(transform);
            
            var downloader = new GameObject(nameof(Downloader)).AddComponent<Downloader>();
            downloader.SetParent(transform);

            var logFile = new GameObject(nameof(LogFile)).AddComponent<LogFile>();
            logFile.SetParent(transform);

            Selection.activeGameObject = gameObject;
            Undo.RegisterCreatedObjectUndo(gameObject, $"Create {gameObject.name}");
        }
    }
}