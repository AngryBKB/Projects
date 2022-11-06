using UnityEngine;

namespace Platformer.Gameplay
{
    public class Pawn : MonoBehaviour
    {
        [SerializeField] private PlayerID playerID;
        public PlayerID PlayerID => playerID;

        protected Controller controller;

        protected virtual void Awake()
        {
            
        }

        protected virtual void Start()
        {
            
        }

        protected virtual void Update()
        {
            
        }

        protected virtual void FixedUpdate()
        {
            
        }

        public virtual Transform cameraTarget
        {
            get
            {
                var target = GetComponentInChildren<CameraTarget>();
                if (target)
                {
                    return target.transform;
                }

                return transform;
            }
        }
        
        public virtual void SetSpawnDirection(Vector2 direction)
        {

        }
        
        public virtual void PossessedBy(Controller newController)
        {
            controller = newController;
        }
    }
}