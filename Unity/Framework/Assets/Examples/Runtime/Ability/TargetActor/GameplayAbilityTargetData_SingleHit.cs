using System.Collections.Generic;
using Framework.Gameplay;
using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples.TargetActor
{
    public class GameplayAbilityTargetData_SingleHit : GameplayAbilityTargetData
    {
        private bool hasHitResult;
        private RaycastHit raycastHit;
        private Actor actor;
        
        public void AddHitResult(RaycastHit inRaycastHit)
        {
            if (hasHitResult)
            {
                return;
            }
            
            hasHitResult = true;
            raycastHit = inRaycastHit;

            actor = raycastHit.collider.GetComponent<Actor>();
        }

        public override bool HasHitResult()
        {
            return hasHitResult;
        }
        
        public override RaycastHit GetHitResult()
        {
            return raycastHit;
        }

        public override List<Actor> GetActors()
        {
            return new List<Actor>() { actor };
        }

        public override Actor GetActor(int index)
        {
            if (index == 0)
            {
                return actor;
            }

            return null;
        }
    }
}