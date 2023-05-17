namespace Platformer
{
    public static class Obsoletes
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

        // CharacterMovement.cs
        // private void UpdateVelocity()
        // {
        //     var maxSpeed = GetMaxSpeed();
        //     if (groundInfo.isStableGround)
        //     {
        //         var reorientedInput = MathLibrary.GetTangent(movementInput, groundInfo.normal, characterUp);
        //         var desiredVelocity = reorientedInput * (maxSpeed * Mathf.Clamp01(movementInput.magnitude));
        //         velocity = CalcVelocity(velocity, desiredVelocity, maxSpeed, GetFriction(), GetAcceleration(), GetDeceleration(), deltaTime, IsApplyFrictionFluid());
        //     }
        //     else
        //     {
        //         var reorientedInput =  Vector3.ProjectOnPlane(movementInput, characterUp).normalized;
        //         var desiredVelocity = reorientedInput * (maxSpeed * Mathf.Clamp01(movementInput.magnitude));
        //         var planarVelocity = Vector3.ProjectOnPlane(velocity, characterUp);
        //         var verticalVelocity = velocity - planarVelocity;
        //         planarVelocity = CalcVelocity(planarVelocity, desiredVelocity, maxSpeed, GetFriction(), GetAcceleration(), GetDeceleration(), deltaTime, IsApplyFrictionFluid());
        //         if (movementMode == MovementMode.Swimming)
        //         {
        //             verticalVelocity -= gravity * (waterBuoyancy * waterHitInfo.submergence * deltaTime);
        //         }
        //         
        //         if (CheckEnableGravity()) 
        //         {
        //             //var ledgeVelocity = Vector3.Project(velocity, movementHitInfo.ledgeDirection);
        //             verticalVelocity += gravity * deltaTime;
        //             velocity = verticalVelocity + planarVelocity;
        //
        //             // if (movementHitInfo.isOnLedgeEmptySide)
        //             // {
        //             //     var nowLedgeVelocity = Vector3.Project(velocity, movementHitInfo.ledgeDirection);
        //             //     if (ledgeVelocity.sqrMagnitude > nowLedgeVelocity.sqrMagnitude)
        //             //     {
        //             //         velocity = velocity - nowLedgeVelocity + ledgeVelocity;
        //             //     }
        //             // }
        //         }
        //         else
        //         {
        //             velocity = planarVelocity + verticalVelocity;
        //         }
        //     }
        // }

        // CharacterMovement.cs
        // private void DetectLedge(in RaycastHit hitInfo, Vector3 position, out LedgeInfo outInfo)
        // {
        //     outInfo = new LedgeInfo
        //     {
        //         isStable = IsStableGround(hitInfo.normal),
        //         normal = hitInfo.normal
        //     };
        //
        //     if (Vector3.Dot(hitInfo.normal, characterUp) <= 0)
        //     {
        //         return;
        //     }
        //
        //     var hitDirection = Vector3.ProjectOnPlane(hitInfo.normal, characterUp).normalized;
        //     if (!MathLibrary.IsZero(hitDirection))
        //     {
        //         var innerPosition = hitInfo.point + hitDirection * DetectLedgeOffset;
        //         var outerPosition = hitInfo.point - hitDirection * DetectLedgeOffset;
        //         var innerStable = CollisionRaycast(innerPosition, characterDown, capsuleRadius, out var innerHit) && IsStableGround(innerHit.normal);
        //         var outerStable = CollisionRaycast(outerPosition, characterDown, capsuleRadius, out var outerHit) && IsStableGround(outerHit.normal);
        //         if (innerStable != outerStable)
        //         {
        //             if (outerStable)
        //             {
        //                 outInfo.normal = outerHit.normal;
        //                 outInfo.ledgeDistance = Vector3.ProjectOnPlane(hitInfo.point - position, characterUp).magnitude;
        //                 outInfo.isStableInDistance = outInfo.ledgeDistance <= Mathf.Min(maxLedgeStableDistance, capsuleRadius);
        //                 outInfo.isStable = outInfo.isStableInDistance;
        //             }
        //             else
        //             {
        //                 outInfo.normal = innerHit.normal;
        //             }
        //
        //             var right = Vector3.Cross(outInfo.normal, hitInfo.normal);
        //             var forward = Vector3.Cross(right, outInfo.normal);
        //             outInfo.ledgeDirection = Vector3.ProjectOnPlane(forward, characterUp).normalized;
        //         }
        //         else if (innerStable)
        //         {
        //             outInfo.isStable = true;
        //         }
        //         else
        //         {
        //             outInfo.isStable = false;
        //         }
        //     }
        // }
        
        // CharacterMovement.cs
        // private void IgnoreOnewayPlatformCollision()
        // {
        //     if (((int)onewayPlatformIgnoreCollisionMode & (int)IgnoreCollisionMode.Layer) == 0)
        //     {
        //         return;
        //     }
        //
        //     var characterLayerBits = characterLayer.GetBits();
        //     var onewayPlatformLayerBits = onewayPlatformLayer.GetBits();
        //
        //     for (var i = 0; i < characterLayerBits.Length; i++)
        //     {
        //         var bit1 = characterLayerBits[i];
        //         for (var j = 0; j < onewayPlatformLayerBits.Length; j++)
        //         {
        //             var bit2 = onewayPlatformLayerBits[j];
        //             if (bit1 != bit2)
        //             {
        //                 Physics.IgnoreLayerCollision(bit1, bit2, true);
        //             }
        //         }
        //     }
        // }
        //
        // private void TryIgnoreOnewayPlatformCollision(Collider c)
        // {
        //     if (((int)onewayPlatformIgnoreCollisionMode & (int)IgnoreCollisionMode.Object) > 0 && CheckIsOnewayPlatform(c))
        //     {
        //         Physics.IgnoreCollision(c, capsuleCollider);
        //     }
        // }
    }
}