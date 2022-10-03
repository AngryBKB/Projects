using System;
using UnityEngine;

namespace Platformer.Common
{
    [Serializable]
    public class CharacterControllerParameters
    {
        public float gravity = -30;
        public Vector2 maxVelocity = new Vector2(100, 100);
        [Range(0, 90)][HideInInspector] public float slopLimit = 45; 
        public AnimationCurve slopeAngleSpeedFactor = new AnimationCurve(new Keyframe(-90f,1f),new Keyframe(0f,1f),new Keyframe(90f,1f));
        [HideInInspector] public float minMoveDistance = 0.0001f;
        [Range(0, 1000)] public float raycastGroundedLength = 100;
    }
}