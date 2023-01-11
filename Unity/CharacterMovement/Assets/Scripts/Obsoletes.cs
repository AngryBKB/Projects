public class Obsoletes
{
    // CharacterMovement.cs
    // private void ClampMovementUnstableGroundVelocity(ref Vector3 desiredVelocity)
    // {
    //     // if (Vector3.Dot(velocity, characterUp) < 0)
    //     // {
    //     //     return;
    //     // }
    //     
    //     var hitRight = Vector3.Cross(characterUp, movementHitInfo.normal);
    //     var obstructionNormal = Vector3.Cross(hitRight, characterUp).normalized;
    //     var obstructionVelocity = Vector3.Project(desiredVelocity, obstructionNormal);
    //     var targetVelocity = obstructionVelocity + Vector3.Project(velocity, characterUp);
    //     if (Vector3.Dot(targetVelocity, movementHitInfo.normal) < 0)
    //     {
    //         targetVelocity = Vector3.ProjectOnPlane(targetVelocity, movementHitInfo.normal);
    //         targetVelocity = Vector3.Project(targetVelocity, obstructionNormal);
    //         desiredVelocity = targetVelocity + desiredVelocity - obstructionVelocity;
    //     }
    // }

    // CharacterMovement.cs
    // private void CharacterMove(float deltaTime)
    // {
    //     if (velocity.sqrMagnitude <= 0)
    //     {
    //         return;
    //     }
    //
    //     var originPosition = cachedRigidbody.position;
    //     var targetPosition = originPosition;
    //     var rotation = cachedRigidbody.rotation;
    //     var remainingDistance = (velocity * deltaTime).magnitude;
    //     const float collisionOffset = ContactOffset * 2;
    //     var iteration = 0;
    //     while (iteration < MaxCollisionsIteration)
    //     {
    //         var movementDirection = Vector3.Normalize(velocity);
    //         if (movementDirection.sqrMagnitude <= 0)
    //         {
    //             break;
    //         }
    //
    //         var isHit = CollisionsSweep(targetPosition, rotation, movementDirection, remainingDistance + collisionOffset, out var hit);
    //         if (isHit)
    //         {
    //             var validHit = true;
    //             var tempMovementPosition = movementDirection * Mathf.Max(0, hit.distance - collisionOffset);
    //             var nextPosition = targetPosition + tempMovementPosition;
    //             if (CheckIsOnewayPlatform(hit.collider))
    //             {
    //                 var bottomCenter = nextPosition + rotation * capsuleBottomHemi;
    //                 if (!CheckIsValidOnewayPlatform(hit, bottomCenter))
    //                 {
    //                     ignoreCollisionsCache.Add(hit.collider);
    //                     targetPosition += tempMovementPosition;
    //                     remainingDistance -= tempMovementPosition.magnitude;
    //                     validHit = false;
    //                 }
    //             }
    //
    //             if (validHit)
    //             {
    //                 targetPosition = nextPosition;
    //                 remainingDistance -= tempMovementPosition.magnitude;
    //                 movementHitInfo.SetFrom(in hit);
    //                 DetectLedge(in hit, out var info);
    //                 DetectStep(in hit, ref info, targetPosition, rotation, movementDirection);
    //                 movementHitInfo.SetStepLedgeInfo(in info);
    //
    //                 var obstructionNormal = ProcessObstructionNormal(hit.normal, movementHitInfo.isStableGround);
    //                 var factor = ProjectionMovementVelocity(obstructionNormal);
    //                 remainingDistance *= factor;
    //
    //                 if (info.isOnStep)
    //                 {
    //                     //snap to ledge
    //                     var position = targetPosition;
    //                     position += characterUp * info.stepHeight;
    //                     var positionToPointDirection = (info.stepPoint - position).normalized;
    //                     position += positionToPointDirection * (capsuleRadius - maxLedgeStableDistance + ContactOffset * 2);
    //                     cachedRigidbody.MovePosition(position);
    //                     remainingDistance = 0;
    //                     break;
    //                 }
    //             }
    //         }
    //         else
    //         {
    //             targetPosition += movementDirection * remainingDistance;
    //             remainingDistance = 0;
    //             break;
    //         }
    //
    //         ++iteration;
    //     }
    //
    //     if (iteration == MaxCollisionsIteration)
    //     {
    //         Debug.LogWarning("Max Iteration");
    //     }
    //
    //     ignoreCollisionsCache.Clear();
    //     if (remainingDistance > 0)
    //     {
    //         targetPosition += Vector3.Normalize(velocity) * remainingDistance;
    //     }
    //
    //     velocity = (targetPosition - originPosition) / deltaTime;
    // }
    
    // CharacterMovement.cs
    // private void CharacterMove()
    // {
    //     if (velocity.sqrMagnitude <= 0)
    //     {
    //         return;
    //     }
    //
    //     var position = cachedRigidbody.position;
    //     var rotation = cachedRigidbody.rotation;
    //     var remainingDistance = (velocity * deltaTime).magnitude;
    //     const float collisionOffset = ContactOffset * 2;
    //     var leftDeltaTime = deltaTime;
    //     var iteration = 0;
    //     while (iteration < MaxCollisionsIteration)
    //     {
    //         var movementDirection = Vector3.Normalize(velocity);
    //         if (movementDirection.sqrMagnitude == 0)
    //         {
    //             break;
    //         }
    //
    //         var isHit = CollisionsSweep(position, rotation, movementDirection, remainingDistance + collisionOffset, out var hit);
    //         if (isHit)
    //         {
    //             var validHit = true;
    //             var movementPosition = movementDirection * Mathf.Max(0, hit.distance - collisionOffset);
    //             position += movementPosition;
    //             var currentDistance = movementPosition.magnitude;
    //             remainingDistance -= currentDistance;
    //             leftDeltaTime -= currentDistance / velocity.magnitude;
    //
    //             if (CheckIsOnewayPlatform(hit.collider))
    //             {
    //                 var bottomCenter = position + rotation * capsuleBottomHemi;
    //                 if (!CheckIsValidOnewayPlatform(hit, bottomCenter))
    //                 {
    //                     ignoreCollisionsCache.Add(hit.collider);
    //                     validHit = false;
    //                 }
    //             }
    //             else if (CheckCanPushablePlatform(hit.collider))
    //             {
    //                 break;
    //             }
    //
    //             if (validHit)
    //             {
    //                 movementHitInfo.SetFrom(in hit);
    //                 DetectLedge(in hit, out var info);
    //                 DetectStep(in hit, ref info, position, rotation, movementDirection);
    //                 movementHitInfo.SetStepLedgeInfo(in info);
    //
    //                 var obstructionNormal = ProcessObstructionNormal(hit.normal, movementHitInfo.isStableGround);
    //                 var factor = ProjectionMovementVelocity(obstructionNormal);
    //                 remainingDistance *= factor;
    //
    //                 if (info.isOnStep)
    //                 {
    //                     //snap to step point
    //                     position += characterUp * info.stepHeight;
    //                     var positionToPointDirection = (info.stepPoint - position).normalized;
    //                     position += positionToPointDirection * (capsuleRadius - maxLedgeStableDistance + collisionOffset);
    //                     var downOffset = Mathf.Sqrt(capsuleRadius * capsuleRadius - maxLedgeStableDistance * maxLedgeStableDistance);
    //                     var downDistance = Mathf.Max(0, capsuleRadius - downOffset - ContactOffset);
    //                     position += characterDown * downDistance;
    //                 }
    //             }
    //         }
    //         else
    //         {
    //             break;
    //         }
    //
    //         ++iteration;
    //     }
    //
    //     if (iteration == MaxCollisionsIteration)
    //     {
    //         Debug.LogWarning("Max Iteration");
    //     }
    //
    //     ignoreCollisionsCache.Clear();
    //
    //     cachedRigidbody.MovePosition(position);
    //     velocity *= leftDeltaTime / deltaTime;
    // }
}