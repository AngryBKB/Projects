using UnityEngine;

namespace Platformer.Gameplay
{
    public class GameModeBase: MonoBehaviour
    {
        public Controller playerControllerClass;
        public Pawn pawnClass;

        private void Awake()
        {
            PlayerStart.LevelStart();
        }

        private void Start()
        {
            var controller = Instantiate(playerControllerClass.gameObject).GetComponent<PlayerController>();

            var pawn = Instantiate(pawnClass.gameObject).GetComponent<Pawn>();
            var playerStart = PlayerStart.FindPlayerStart(pawn.PlayerID);
            if (playerStart)
            {
                pawn.transform.position = playerStart.Position;
                pawn.SetSpawnDirection(playerStart.direction);
            }
            else
            {
                pawn.transform.position = Vector3.zero;
                pawn.SetSpawnDirection(Vector2.zero);
            }

            controller.OnPossess(pawn);
            pawn.PossessedBy(controller);
        }
    }
}