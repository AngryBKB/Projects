using System;
using UnityEngine;

[Serializable]
public class PathMovementElement
{
    public PathMovementLerpType lerpType;
    public Vector3 position;
    
    public bool overrideSpeed;
    public float moveSpeed;

    public bool overrideRotation;
    public Vector3 moveRotation;
    
    public float delay;
    public float easeInOutPercent;
    public AnimationCurve curve;

    [NonSerialized]
    public Vector3 worldPosition;
}