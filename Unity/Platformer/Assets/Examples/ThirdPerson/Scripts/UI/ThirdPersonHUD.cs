using UnityEngine;
using UnityEngine.UI;

namespace Platformer.Example.ThirdPerson
{
    public class ThirdPersonHUD : HUD
    {
        [SerializeField]
        private Text scoreTxt;

        protected override void Start()
        {
            base.Start();
            var playerState = GetPlayerState();
            playerState.onScoreChanged.AddListener(OnScoreChanged); 
            OnScoreChanged(playerState.GetScore());
        }

        private void OnScoreChanged(int score)
        {
            scoreTxt.text = score.ToString();
        }
        
        private void OnDestroy()
        {
            var playerState = GetPlayerState();
            if (playerState != null)
            {
                playerState.onScoreChanged.RemoveListener(OnScoreChanged);
            }
        }
    }
}