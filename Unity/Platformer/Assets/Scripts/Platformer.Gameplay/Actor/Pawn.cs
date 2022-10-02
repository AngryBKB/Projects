using UnityEngine;

namespace Platformer.Gameplay
{
    public class Pawn : MonoBehaviour
    {
        [SerializeField] private PlayerID playerID;
        public PlayerID PlayerID => playerID;

        protected Controller controller;
        
        public virtual void SetSpawnDirection(Vector2 direction)
        {

        }
        
        public virtual void PossessedBy(Controller newController)
        {
            controller = newController;
        }
    }
}