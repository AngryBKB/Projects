using UnityEngine;

namespace Examples
{
    public class Projectile
    {
        private ProjectileType projectileType = ProjectileType.None;
        private ProjectileData projectileData = new ProjectileData() { gravityScale = 1, radius = 0.25f};
        private float timeActivated;

        private float distanceSqrMoved;

        //private Vector3 prevVelocity;
        private bool isHit;
        private float speed;
        private float angularSpeed;
        private Vector3 position = Vector3.zero;
        private Quaternion rotation = Quaternion.identity;

        public void InitLinear(Vector3 initVelocity, float maxSpeed, float acceleration)
        {
            projectileType = ProjectileType.Linear;
            projectileData.initVelocity = initVelocity;
            projectileData.maxSpeed = maxSpeed;
            projectileData.acceleration = acceleration;
        }

        public void InitTrackingTarget(Transform targetComponent, Vector3 initVelocity, float maxSpeed, float acceleration, float initAngular, float angularAcceleration, float maxAngularSpeed)
        {
            projectileType = ProjectileType.TrackingTarget;
            projectileData.targetComponent = targetComponent;
            projectileData.initVelocity = initVelocity;
            projectileData.maxSpeed = maxSpeed;
            projectileData.acceleration = acceleration;
            projectileData.initAngular = initAngular;
            projectileData.angularAcceleration = angularAcceleration;
            projectileData.maxAngularSpeed = maxAngularSpeed;
        }

        public void InitTrackingPosition(Vector3 targetPosition, Vector3 initVelocity, float maxSpeed, float acceleration, float initAngular, float angularAcceleration, float maxAngularSpeed)
        {
            projectileType = ProjectileType.TrackingPosition;
            projectileData.targetPosition = targetPosition;
            projectileData.initVelocity = initVelocity;
            projectileData.maxSpeed = maxSpeed;
            projectileData.acceleration = acceleration;
            projectileData.initAngular = initAngular;
            projectileData.angularAcceleration = angularAcceleration;
            projectileData.maxAngularSpeed = maxAngularSpeed;
        }

        public void InitHomingTarget(Transform targetComponent, Vector3 initVelocity, float maxSpeed, float acceleration, float homingAcceleration)
        {
            projectileType = ProjectileType.HomingTarget;
            projectileData.targetComponent = targetComponent;
            projectileData.initVelocity = initVelocity;
            projectileData.maxSpeed = maxSpeed;
            projectileData.acceleration = acceleration;
            projectileData.homingAcceleration = homingAcceleration;
        }

        public void InitHomingPosition(Vector3 targetPosition, Vector3 initVelocity, float maxSpeed, float acceleration, float homingAcceleration)
        {
            projectileType = ProjectileType.HomingPosition;
            projectileData.targetPosition = targetPosition;
            projectileData.initVelocity = initVelocity;
            projectileData.maxSpeed = maxSpeed;
            projectileData.acceleration = acceleration;
            projectileData.homingAcceleration = homingAcceleration;
        }

        public void Launch()
        {
            Init();
        }

        private void Init()
        {
            position = projectileData.initPosition;
            rotation = projectileData.initRotation;

            var initVelocity = projectileData.initVelocity;
            speed = Vector3.Magnitude(initVelocity);

            if (speed > 0)
            {
                var direction = Vector3.Normalize(projectileData.initVelocity);
                rotation = Quaternion.LookRotation(direction);
            }

            angularSpeed = projectileData.initAngular;
        }

        public void OnUpdate(float deltaTime)
        {
            //var direction = rotation * Vector3.forward;
            //prevVelocity = direction * speed;
            isHit = false;

            timeActivated += deltaTime;
            switch (projectileType)
            {
                case ProjectileType.Linear:
                    MoveLinear(deltaTime);
                    break;
                case ProjectileType.TrackingTarget:
                    MoveTrackingTarget(deltaTime);
                    break;
                case ProjectileType.TrackingPosition:
                    MoveTrackingPosition(deltaTime);
                    break;
                case ProjectileType.HomingTarget:
                    MoveHomingTarget(deltaTime);
                    break;
                case ProjectileType.HomingPosition:
                    MoveHomingPosition(deltaTime);
                    break;
            }
        }

        private void MoveLinear(float deltaTime)
        {
            CalcGravity(deltaTime);
            CalcSpeed(deltaTime);

            var move = CalcMovePosition(deltaTime);
            MovePosition(move);
        }

        private void MoveTrackingTarget(float deltaTime)
        {
            MoveTracking(projectileData.targetComponent.position, deltaTime);
        }

        private void MoveTrackingPosition(float deltaTime)
        {
            MoveTracking(projectileData.targetPosition, deltaTime);
        }

        private void MoveTracking(Vector3 trackingPosition, float deltaTime)
        {
            CalcAngularSpeed(deltaTime);

            var target = trackingPosition - position;
            var direction = Vector3.Normalize(target);
            var lookRotation = Quaternion.LookRotation(direction, rotation * Vector3.up);
            // float rate = angularSpeed / Vector3.Distance(lookRotation.eulerAngles, rotation.eulerAngles);
            // rotation = Quaternion.Lerp(rotation, lookRotation, rate * deltaTime);

            rotation = Quaternion.RotateTowards(rotation, lookRotation, angularSpeed * deltaTime);

            CalcGravity(deltaTime);
            CalcSpeed(deltaTime);

            var move = CalcMovePosition(deltaTime);
            // if (Vector3.Dot(rotation * Vector3.forward, direction) >= 0.95f)
            // {
            //     var moveSqr = Vector3.SqrMagnitude(move);
            //     var distanceSqr = Vector3.SqrMagnitude(target);
            //     if (moveSqr >= distanceSqr)
            //     {
            //         move = Vector3.ClampMagnitude(move, Mathf.Sqrt(distanceSqr));
            //         isHit = true;
            //     }
            // }
            
            MovePosition(move);
            
            if (projectileData.radius > 0)
            {
                var distance = Vector3.SqrMagnitude(position + move - trackingPosition);
                if (distance <= projectileData.radius * projectileData.radius)
                {
                    isHit = true;
                }
            }
        }

        private void MoveHomingTarget(float deltaTime)
        {
            MoveHoming(projectileData.targetComponent.position, deltaTime);
        }

        private void MoveHomingPosition(float deltaTime)
        {
            MoveHoming(projectileData.targetPosition, deltaTime);
        }

        private void MoveHoming(Vector3 homingPosition, float deltaTime)
        {
            var homingDirection = Vector3.Normalize(homingPosition - position);
            MoveRotation(homingDirection * deltaTime);

            CalcGravity(deltaTime);
            CalcSpeed(deltaTime);

            var move = CalcMovePosition(deltaTime);
            MovePosition(move);
        }

        private Vector3 CalcMovePosition(float deltaTime)
        {
            var direction = rotation * Vector3.forward;
            var velocity = direction * speed;
            //var move = prevVelocity * deltaTime + (velocity - prevVelocity) * (0.5f * deltaTime);
            var move = velocity * deltaTime;
            return move;
        }

        private void MovePosition(Vector3 move)
        {
            position += move;
            distanceSqrMoved += Vector3.SqrMagnitude(move);
        }

        private void CalcGravity(float deltaTime)
        {
            if (projectileData.useGravity)
            {
                var gravity = projectileData.gravity * projectileData.gravityScale;
                MoveRotation(gravity * deltaTime);
            }
        }

        private void MoveRotation(Vector3 deltaRotation)
        {
            var forward = rotation * Vector3.forward;
            var direction = Vector3.Normalize(forward + deltaRotation);

            var right = Vector3.Cross(forward, direction);
            var up = Vector3.Cross(direction, right);

            rotation = Quaternion.LookRotation(direction, up);
        }

        private void CalcSpeed(float deltaTime)
        {
            speed += projectileData.acceleration * deltaTime;
            ClampSpeed();
        }

        private void ClampSpeed()
        {
            if (projectileData.maxSpeed > 0)
            {
                speed = Mathf.Clamp(speed, 0, projectileData.maxSpeed);
            }
        }

        private void CalcAngularSpeed(float deltaTime)
        {
            angularSpeed += projectileData.angularAcceleration * deltaTime;
            ClampAngularSpeed();
        }

        private void ClampAngularSpeed()
        {
            if (projectileData.maxAngularSpeed > 0)
            {
                angularSpeed = Mathf.Clamp(angularSpeed, 0, projectileData.maxAngularSpeed);
            }
        }

        public bool CheckMaxTime()
        {
            if (projectileData.maxTime > 0 && timeActivated >= projectileData.maxTime)
            {
                return true;
            }

            return false;
        }

        public bool CheckMaxDistance()
        {
            if (projectileData.maxDistanceSqr > 0 && distanceSqrMoved > projectileData.maxDistanceSqr)
            {
                return true;
            }

            return false;
        }

        public bool CheckIsHit()
        {
            return isHit;
        }

        public void SetInitPosition(Vector3 initPosition)
        {
            projectileData.initPosition = initPosition;
        }

        public Vector3 GetInitPosition()
        {
            return projectileData.initPosition;
        }

        public void SetInitRotation(Quaternion initRotation)
        {
            projectileData.initRotation = initRotation;
        }

        public Quaternion GetInitRotation()
        {
            return projectileData.initRotation;
        }

        public void SetInitVelocity(Vector3 initVelocity)
        {
            projectileData.initVelocity = initVelocity;
        }

        public Vector3 GetInitVelocity()
        {
            return projectileData.initVelocity;
        }

        public void SetMaxSpeed(float maxSpeed)
        {
            projectileData.maxSpeed = maxSpeed;
        }

        public float GetMaxSpeed()
        {
            return projectileData.maxSpeed;
        }

        public void SetAcceleration(float acceleration)
        {
            projectileData.acceleration = acceleration;
        }

        public float GetAcceleration()
        {
            return projectileData.acceleration;
        }

        public void SetInitAngular(float initAngular)
        {
            projectileData.initAngular = initAngular;
        }

        public float GetInitAngular()
        {
            return projectileData.initAngular;
        }

        public void SetAngularAcceleration(float angularAcceleration)
        {
            projectileData.angularAcceleration = angularAcceleration;
        }

        public float GetAngularAcceleration()
        {
            return projectileData.angularAcceleration;
        }

        public void SetMaxAngularSpeed(float maxAngularSpeed)
        {
            projectileData.maxAngularSpeed = maxAngularSpeed;
        }

        public float GetMaxAngularSpeed()
        {
            return projectileData.maxAngularSpeed;
        }

        public void SetHomingAcceleration(float homingAcceleration)
        {
            projectileData.homingAcceleration = homingAcceleration;
        }

        public float GetHomingAcceleration()
        {
            return projectileData.homingAcceleration;
        }

        public void SetUseGravity(bool useGravity)
        {
            projectileData.useGravity = useGravity;
        }

        public bool GetUseGravity()
        {
            return projectileData.useGravity;
        }

        public void SetGravity(Vector3 gravity)
        {
            projectileData.gravity = gravity;
        }

        public Vector3 GetGravity()
        {
            return projectileData.gravity;
        }

        public void SetGravityScale(float gravityScale)
        {
            projectileData.gravityScale = gravityScale;
        }

        public float GetGravityScale()
        {
            return projectileData.gravityScale;
        }

        public void SetRadius(float radius)
        {
            projectileData.radius = radius;
        }

        public float GetRadius()
        {
            return projectileData.radius;
        }
        
        public void SetMaxTime(float maxTime)
        {
            projectileData.maxTime = maxTime;
        }

        public float GetMaxTime()
        {
            return projectileData.maxTime;
        }

        public void SetMaxDistance(float distance)
        {
            if (distance > 0)
            {
                projectileData.maxDistanceSqr = distance * distance;
            }
            else
            {
                projectileData.maxDistanceSqr = 0;
            }
        }

        public float GetMaxDistance()
        {
            if (projectileData.maxDistanceSqr > 0)
            {
                return Mathf.Sqrt(projectileData.maxDistanceSqr);
            }
            
            return 0;
        }

        public Vector3 GetPosition()
        {
            return position;
        }

        public Quaternion GetRotation()
        {
            return rotation;
        }
    }

    public struct ProjectileData
    {
        public Vector3 initVelocity;
        public float maxSpeed;
        public float acceleration;
        public float initAngular;
        public float angularAcceleration;
        public float maxAngularSpeed;

        public float homingAcceleration;

        public bool useGravity;
        public Vector3 gravity;
        public float gravityScale;

        public Transform targetComponent;
        public Vector3 targetPosition;

        public Vector3 initPosition;
        public Quaternion initRotation;

        public float radius;

        public float maxTime;
        public float maxDistanceSqr;
    }

    public enum ProjectileType
    {
        None,
        Linear,
        TrackingTarget,
        TrackingPosition,
        HomingTarget,
        HomingPosition,
    }
}
