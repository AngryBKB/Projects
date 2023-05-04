using UnityEngine;
using UnityEngine.UI;

namespace Platformer.Example.ThirdPerson
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField]
        private Text scoreTxt;

        private PlayerController playerController;

        private void Start()
        {
            playerController = GameMode.Get().GetFirstPlayerController();
            var playerState = playerController.GetPlayerState();
            playerState.onScoreChanged.AddListener(OnScoreChanged);
            OnScoreChanged(playerState.GetScore());
        }

        public void OnCapsule()
        {
            //var playerController = GameMode.Get().GetFirstPlayerController();
            //playerController.Possess(null);
        }

        public void OnYBot()
        {
            
        }

        private void OnScoreChanged(int score)
        {
            scoreTxt.text = score.ToString();
        }

        private void OnDestroy()
        {
            if (playerController != null)
            {
                var state = playerController.GetPlayerState();
                if (state != null)
                {
                    state.onScoreChanged.RemoveListener(OnScoreChanged);
                }
            }
        }
    }
}