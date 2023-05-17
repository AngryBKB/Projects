using System;
using Platformer.Example.Menu;
using UnityEngine.UI;

namespace Platformer.Example.Minimal
{
    public class MinimalLevelItem : LevelItem
    {
        public Text time;
        public Text score;

        private MinimalSaveGame saveGame;
        
        protected virtual void OnEnable()
        {
            saveGame = SaveSystem.Get().LoadSaveGame<MinimalSaveGame>(SceneHelper.GetSceneSavePath(scene));
            if (saveGame == null)
            {
                saveGame = new MinimalSaveGame();
            }
            
            Show();
        }

        protected virtual void Show()
        {
            if (saveGame.time == 0)
            {
                time.text = "--/--/--";
            }
            else
            {
                var date = new DateTime(saveGame.time);
                time.text = date.ToString("MM/dd/yyyy");
            }

            score.text = saveGame.score.ToString();
        }
    }
}