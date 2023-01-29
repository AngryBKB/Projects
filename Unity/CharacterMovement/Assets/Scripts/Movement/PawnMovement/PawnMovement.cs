using System;
using UnityEngine;

public class PawnMovement : PhysicsSimulator
{
    protected Pawn pawn;

    protected virtual void Awake()
    {
        pawn = GetComponent<Pawn>();
        pawn.OnPhysicsVolumeChangedEvent += OnPhysicsVolumeChanged;
    }

    public PhysicsVolume GetPhysicsVolume()
    {
        return pawn.GetPhysicsVolume();
    }
    
    public Vector3 GetPendingInputVector()
    {
        return pawn.GetPendingMovementInputVector();
    }

    public Vector3 GetPrevInputVector()
    {
        return pawn.GetPrevMovementInputVector();
    }

    public Vector3 ConsumeInputVector()
    {
        return pawn.ConsumeMovementInputVector();
    }

    public Vector3 GetPendingInputVector(Vector3 normal, float scale, float clamp = 1)
    {
        var inputVector = pawn.GetPendingMovementInputVector();
        var projectInputVector = Vector3.ProjectOnPlane(inputVector, normal).normalized;
        return projectInputVector * (scale * Mathf.Clamp(inputVector.magnitude, 0, clamp));
    }
    
    public Vector3 GetPendingInputVector(float scale, float clamp = 1)
    {
        var inputVector = pawn.GetPendingMovementInputVector();
        return Vector3.Normalize(inputVector) * (scale * Mathf.Clamp(inputVector.magnitude, 0, clamp));
    }

    public Quaternion GetControllerRotation()
    {
        return pawn.GetControllerRotation();
    }
    
    protected virtual void OnPhysicsVolumeChanged(PhysicsVolume prevPhysicsVolume)
    {
        
    }
    
    protected virtual void OnDestroy()
    {
        if (pawn != null)
        {
            pawn.OnPhysicsVolumeChangedEvent -= OnPhysicsVolumeChanged;
        }
    }
    
    protected bool IsInWater()
    {
        var physicsVolume = GetPhysicsVolume();
        return physicsVolume != null && physicsVolume.GetWaterVolume();
    }
}