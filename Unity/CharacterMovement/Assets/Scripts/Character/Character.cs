using UnityEngine;

[DefaultExecutionOrder(-101)]
[DisallowMultipleComponent]
[RequireComponent(typeof(CharacterMovement))]
public class Character : Pawn
{
    protected CharacterMovement characterMovement;

    protected virtual void Awake()
    {
        characterMovement = GetComponent<CharacterMovement>();
    }

    protected virtual void Update()
    {
        
    }

    protected virtual void FixedUpdate()
    {
    
    }

    public CharacterMovement GetCharacterMovement()
    {
        return characterMovement;
    }

    protected virtual void OnDestroy()
    {
  
    }
}