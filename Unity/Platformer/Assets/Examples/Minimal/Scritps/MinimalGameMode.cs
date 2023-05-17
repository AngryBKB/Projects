using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Platformer.Example.Minimal
{
    public class MinimalGameMode : GameMode
    {
        public override void OnLevelEnd(Controller controller, LevelEnd levelEnd)
        {
            if (controller != GetFirstPlayerController())
            {
                return;
            }

            var path = SceneHelper.GetSceneSavePath(SceneManager.GetActiveScene().path);
            var saveGame = SaveSystem.Get().LoadSaveGame<MinimalSaveGame>(path);
            if (saveGame == null)
            {
                saveGame = SaveSystem.Get().CreateSaveGame<MinimalSaveGame>();
            }
            
            saveGame.time = DateTime.Now.Ticks;
            saveGame.score = Mathf.Max(controller.GetPlayerState().GetScore(), saveGame.score);
            SaveSystem.Get().SaveGameTo(path, saveGame);
            
            base.OnLevelEnd(controller, levelEnd);
        }
    }
}