using UnityEngine;

namespace Platformer.Example
{
    public class PathPiping : Interactable
    {
        [SerializeField]
        private PathSystem pathSystem;

        [SerializeField, Min(0)]
        private float maxSpeed = 5;
        
        protected override void Start()
        {
            base.Start();
            if (pathSystem == null)
            {
                pathSystem = GetComponent<PathSystem>();
            }

            var s = 2.495548f;
            var index = 1;
            // for (var i = 0f; i <= 1f; i += 0.001f)
            // {
            //     pathSystem.Evaluate(index, i, out float l);
            //     if (l > s - 0.1 && l < s + 0.1f)
            //     {
            //         Debug.Log(i + "   " + l);
            //     }
            // }
            
            pathSystem.Evaluate(index, 1, out var l1);
            var a = s / l1;
            for (var i = 0; i < 50; i++)
            {
                pathSystem.Evaluate(index, a, out var la);
                pathSystem.Evaluate2(index, a, out var la_);
                a -= (la - s) / la_;
            }
            
            pathSystem.Evaluate(index, a, out float sss);
            //Debug.LogError(a + " " + sss);
        }

        public override void OnAction(IInteractor interactor, ref InputContext context)
        {
            base.OnAction(interactor, ref context);
            var isInteractWith = interactor.IsInteractWith(this);
            if (context.context.started && !isInteractWith)
            {
                interactor.OnInteract(this);
            }
        }

        // protected override void OnTriggerEnter(Collider other)
        // {
        //     base.OnTriggerEnter(other);
        //     if (other.TryGetComponent(out IInteractor interactor) && interactor.IsInteractWith(this))
        //     {
        //         interactor.CancelInteract(this);
        //     }
        // }

        public bool IsReacheEnd(int index)
        {
            if (pathSystem.GetIsLoop())
            {
                return false;
            }

            return index >= pathSystem.GetCount();
        }

        public PathSystem GetPathSystem()
        {
            return pathSystem;
        }
        
        public float GetMaxSpeed()
        {
            return maxSpeed;
        }
    }
}