using System;
using UnityEngine.Events;

namespace Platformer
{
    public class PlayerState : GameBehaviour
    {
        private string playerName;
        private int score;

        public PlayerNameChanged onPlayerNameChanged = new PlayerNameChanged();
        public ScoreChangedEvent onScoreChanged = new ScoreChangedEvent();
        
        [Serializable]
        public class ScoreChangedEvent : UnityEvent<int>
        {
            
        }

        [Serializable]
        public class PlayerNameChanged : UnityEvent<string>
        {
            
        }

        public string GetPlayerName()
        {
            return playerName;
        }

        public void SetPlayerName(string value)
        {
            if (value == playerName)
            {
                return;
            }
            
            playerName = value;
            onPlayerNameChanged?.Invoke(playerName);
        }
        
        public int GetScore()
        {
            return score;
        }
        
        public void SetScore(int value)
        {
            if (value == score)
            {
                return;
            }
            
            score = value;
            onScoreChanged?.Invoke(score);
        }

        public void AddScore(int value)
        {
            if (value == 0)
            {
                return;
            }
            
            score += value;
            onScoreChanged?.Invoke(score);
        }
    }
}