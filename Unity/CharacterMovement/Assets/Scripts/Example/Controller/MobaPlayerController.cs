using UnityEngine;

public class MobaPlayerController : PlayerController
{
    [SerializeField]
    private Character characterClass;
    [SerializeField]
    private LayerMask walkableLayer;
    
    private OverheadCamera overheadCamera;
    private RaycastHit[] raycastHits;
    private Character character;
    private AIController aiController;

    private void Start()
    {
        character = Instantiate(characterClass).GetComponent<Character>();
        aiController = character.GetController() as AIController;
        overheadCamera = FindObjectOfType<OverheadCamera>();
        raycastHits = new RaycastHit[4];
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            if (overheadCamera.ScreenPointToWorld(Input.mousePosition, raycastHits, walkableLayer, out var point))
            {
                aiController.MoveTo(point);
            }
        }
    }
}