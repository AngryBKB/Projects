using UnityEngine;

public class Pawn : Actor
{
    [SerializeField]
    protected PlayerID playerID;

    [SerializeField]
    private AIController aiControllerClass;

    protected Controller controller;

    public virtual void PossessedBy(Controller newController)
    {
        controller = newController;
    }

    public virtual void UnPossessed()
    {
        controller = null;
    }

    public virtual void UnPossessController()
    {
        if (controller != null)
        {
            controller.UnPossess();
        }
    }

    public Controller GetController(bool createAIController = true)
    {
        if (controller == null && createAIController && aiControllerClass != null)
        {
            var aiController = Instantiate(aiControllerClass).GetComponent<AIController>();
            aiController.Possess(this);
        }

        return controller;
    }

    public PlayerID GetPlayerID()
    {
        return playerID;
    }

    public void SetPositionAndDirection(Vector3 position, Vector3 direction)
    {
        var up = transform.up;
        direction = Vector3.ProjectOnPlane(direction, up);
        var rotation = Quaternion.LookRotation(direction, up);
        transform.SetPositionAndRotation(position, rotation);
    }
}