using UnityEngine;

namespace Platformer.Common
{
    public class GameModeBase: MonoBehaviour
    {
        public CharacterBase defaultCharacter;

        private void Awake()
        {
            PlayerStart.LevelStart();
        }

        private void Start()
        {
            var player = Instantiate(defaultCharacter.gameObject).GetComponent<CharacterBase>();
            var playerStart = PlayerStart.FindPlayerStart(player.PlayerID);
            if (playerStart)
            {
                player.transform.position = playerStart.Position;
                player.SetSpawnDirection(playerStart.direction);
            }
            else
            {
                player.transform.position = Vector3.zero;
                player.SetSpawnDirection(Vector2.zero);
            }
        }
    }
}