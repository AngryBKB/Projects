using UnityEngine;
using UnityEngine.AI;

public class AIMoveToBehaviour : AIBehaviour
{
    private Vector3 destination;
    private Transform target;
    private readonly NavMeshPath navMeshPath;
    private readonly Character character;

    public AIMoveToBehaviour(AIBrain aiBrain) : base(aiBrain)
    {
        updateMode = UpdateMode.FixedUpdate;
        navMeshPath = new NavMeshPath();
        character = aiBrain.GetPawn() as Character;
    }
    
    public override void Performance(float deltaTime)
    {
        base.Performance(deltaTime);
        var direction = Vector3.zero;
        var characterMovement = character.GetCharacterMovement();
        var nowPosition = characterMovement.GetPosition();
        var targetPosition = GetTargetPosition(); 
        if (Vector3.Distance(targetPosition, nowPosition) > 0.01f)
        {
            if (NavMesh.CalculatePath(nowPosition, targetPosition, NavMesh.AllAreas, navMeshPath))
            {
                if (navMeshPath.corners.Length > 1)
                {
                    direction = Vector3.Normalize(navMeshPath.corners[1] - navMeshPath.corners[0]);
                }
            }
        }

        character.GetCharacterMovement().SetMovementInput(direction);
    }

    public void SetDestination(Vector3 newDestination)
    {
        destination = newDestination;
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    public Vector3 GetTargetPosition()
    {
        return target != null ? target.position : destination;
    }
}