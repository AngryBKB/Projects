using Framework.Core;
using Framework.Core.Game;
using UnityEditor;
using UnityEngine;

namespace Framework.Editor
{
    public class GameEntryCreateEditor
    {
        [MenuItem("Tools/Create Game Entry")]
        private static void CreateGameEntry()
        {
            var gameObject = new GameObject(nameof(GameEntry));
            var entry = gameObject.AddComponent<GameEntry>();

            var transform = entry.transform;
            var config = new GameObject("Config").AddComponent<ConfigManager>();
            config.SetParent(transform);

            var pool = new GameObject("Pool").AddComponent<PoolManager>();
            pool.SetParent(transform);

            var localization = new GameObject("Localization").AddComponent<LocalizationManager>();
            localization.SetParent(transform);

            var timer = new GameObject("Timer").AddComponent<TimerManager>();
            timer.SetParent(transform);

            var sound = new GameObject("Sound").AddComponent<SoundManager>();
            sound.SetParent(transform);

            var ui = new GameObject("UI").AddComponent<UIManager>();
            ui.SetParent(transform);

            var procedure = new GameObject("Procedure").AddComponent<ProcedureManager>();
            procedure.SetParent(transform);

            var settings = new GameObject("Settings").AddComponent<SettingsManager>();
            settings.SetParent(transform);

            var file = new GameObject("File").AddComponent<FileManager>();
            file.SetParent(transform);

            var net = new GameObject("Net").AddComponent<NetManager>();
            net.SetParent(transform);

            Selection.activeGameObject = gameObject;
            Undo.RegisterCreatedObjectUndo(gameObject, $"Create {gameObject.name}");
        }
    }
}