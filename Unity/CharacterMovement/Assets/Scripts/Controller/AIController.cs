using UnityEngine;

[RequireComponent(typeof(AIBrain))]
public class AIController : Controller
{
    private AIBrain aiBrain;

    private void Awake()
    {
        aiBrain = GetComponent<AIBrain>();
    }
}