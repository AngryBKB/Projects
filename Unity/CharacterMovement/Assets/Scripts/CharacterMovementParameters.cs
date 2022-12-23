using System;
using UnityEngine;

[Serializable]
public struct CharacterMovementParameters
{
    [SerializeField]
    private LayerMask platformLayer;

    [SerializeField]
    private LayerMask onewayPlatformLayer;

    [SerializeField]
    [Min(0)]
    private float castDistance;

    [SerializeField]
    private Vector3 gravity;

    [SerializeField]
    [Min(0)]
    private float jumpVelocity;

    [SerializeField]
    private float maxWalkSpeed;

    [SerializeField]
    private float acceleration;

    [SerializeField]
    private float deceleration;
}