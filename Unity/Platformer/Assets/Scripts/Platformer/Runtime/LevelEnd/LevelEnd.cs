using UnityEngine;

namespace Platformer
{
    public class LevelEnd : Volume
    {
        [SerializeField]
        protected string scene;

        protected override void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out Pawn pawn))
            {
                var controller = pawn.GetController();
                if (controller != null)
                {
                    GameMode.Get().OnLevelEnd(controller, this);
                }
            }
        }

        public string GetScene()
        {
            return scene;
        }
    }
}