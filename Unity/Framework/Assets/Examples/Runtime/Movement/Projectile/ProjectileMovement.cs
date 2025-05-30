using UnityEngine;

namespace Examples
{
    public class ProjectileMovement : MonoBehaviour
    {
        private ProjectileState state = ProjectileState.None;
        private float destroyingTime;
        private Projectile projectile;

        public event OnReachedMaxTimeDelegate onReachedMaxTimeEvent;
        public event OnReachedMaxDistanceDelegate onReachedMaxDistanceEvent;
        public event OnCollisionEnterDelegate onCollisionEnterEvent;
        public event OnTriggerEnterDelegate OnTriggerEnterEvent;
        public event OnHitDelegate onHitEvent;

        public void InitLinear(Vector3 initVelocity, float maxSpeed, float acceleration)
        {
            projectile = new Projectile();
            projectile.InitLinear(initVelocity, maxSpeed, acceleration);

            state = ProjectileState.Init;
        }

        public void InitTrackingTarget(Transform targetComponent, Vector3 initVelocity, float maxSpeed, float acceleration, float initAngular, float angularAcceleration, float maxAngularSpeed = 0)
        {
            projectile = new Projectile();
            projectile.InitTrackingTarget(targetComponent, initVelocity, maxSpeed, acceleration, initAngular, angularAcceleration, maxAngularSpeed);
            
            state = ProjectileState.Init;
        }

        public void InitTrackingPosition(Vector3 targetPosition, Vector3 initVelocity, float maxSpeed, float acceleration, float initAngular, float angularAcceleration, float maxAngularSpeed = 0)
        {
            projectile = new Projectile();
            projectile.InitTrackingPosition(targetPosition, initVelocity, maxSpeed, acceleration, initAngular, angularAcceleration, maxAngularSpeed);
            
            state = ProjectileState.Init;
        }

        public void InitHomingTarget(Transform targetComponent, Vector3 initVelocity, float maxSpeed, float acceleration, float homingAcceleration)
        {
            projectile = new Projectile();
            projectile.InitHomingTarget(targetComponent, initVelocity, maxSpeed, acceleration, homingAcceleration);
            
            state = ProjectileState.Init;
        }

        public void InitHomingPosition(Vector3 targetPosition, Vector3 initVelocity, float maxSpeed, float acceleration, float homingAcceleration)
        {
            projectile = new Projectile();
            projectile.InitHomingPosition(targetPosition, initVelocity, maxSpeed, acceleration, homingAcceleration);
            
            state = ProjectileState.Init;
        }

        public void Launch()
        {
            if (state == ProjectileState.Init)
            {
                projectile.Launch();
                state = ProjectileState.Running;
            }
        }

        public void Update()
        {
            if (state == ProjectileState.Running)
            {
                projectile.OnUpdate(Time.deltaTime);
                transform.SetPositionAndRotation(projectile.GetPosition(), projectile.GetRotation());

                if (projectile.CheckMaxTime())
                {
                    if (onReachedMaxTimeEvent != null)
                    {
                        onReachedMaxTimeEvent.Invoke();
                    }
                }

                if (projectile.CheckMaxDistance())
                {
                    if (onReachedMaxDistanceEvent != null)
                    {
                        onReachedMaxDistanceEvent.Invoke();
                    }
                }

                if (projectile.IsHit())
                {
                    if (onHitEvent != null)
                    {
                        onHitEvent.Invoke();
                    }
                }
            }
            else if (state == ProjectileState.Destroying)
            {
                destroyingTime -= Time.deltaTime;
                if (destroyingTime <= 0)
                {
                    DestroyInternal();
                }
            }
        }

        public void Pause()
        {
            if (state == ProjectileState.Running)
            {
                state = ProjectileState.Paused;
            }
        }

        public void UnPause()
        {
            if (state == ProjectileState.Paused)
            {
                state = ProjectileState.Running;
            }
        }

        public void SetInitPosition(Vector3 position)
        {
            if (state == ProjectileState.Init)
            {
                projectile.SetInitPosition(position);
            }
        }
        
        public Vector3 GetInitPosition()
        {
            return projectile.GetInitPosition();
        }
        
        public void SetInitRotation(Quaternion initRotation)
        {
            if (state == ProjectileState.Init)
            {
                projectile.SetInitRotation(initRotation);
            }
        }
        
        public Quaternion GetInitRotation()
        {
            return projectile.GetInitRotation();
        }
        
        public void SetInitVelocity(Vector3 initVelocity)
        {
            if (state == ProjectileState.Init)
            {
                projectile.SetInitVelocity(initVelocity);
            }
        }
        
        public Vector3 GetInitVelocity()
        {
            return projectile.GetInitVelocity();
        }
        
        public void SetMaxSpeed(float maxSpeed)
        {
            if (state >= ProjectileState.Init && state < ProjectileState.Destroyed)
            {
                projectile.SetMaxSpeed(maxSpeed);
            }
        }
        
        public float GetMaxSpeed()
        {
            return projectile.GetMaxSpeed();
        }

        public void SetAcceleration(float acceleration)
        {
            if (state >= ProjectileState.Init && state < ProjectileState.Destroyed)
            {
                projectile.SetAcceleration(acceleration);
            }
        }
        
        public float GetAcceleration()
        {
            return projectile.GetAcceleration();
        }

        public void SetInitAngular(float initAngular)
        {
            if (state == ProjectileState.Init)
            {
                projectile.SetInitAngular(initAngular);
            }
        }
        
        public float GetInitAngular()
        {
            return projectile.GetInitAngular();
        }
        
        public void SetAngularAcceleration(float angularAcceleration)
        {
            if (state >= ProjectileState.Init && state < ProjectileState.Destroyed)
            {
                projectile.SetAngularAcceleration(angularAcceleration);
            }
        }
        
        public float GetAngularAcceleration()
        {
            return projectile.GetAngularAcceleration();
        }

        public void SetMaxAngularSpeed(float maxAngularSpeed)
        {
            if (state >= ProjectileState.Init && state < ProjectileState.Destroyed)
            {
                projectile.SetMaxAngularSpeed(maxAngularSpeed);
            }
        }
        
        public float GetMaxAngularSpeed()
        {
            return projectile.GetMaxAngularSpeed();
        }

        public void SetHomingAcceleration(float homingAcceleration)
        {
            if (state >= ProjectileState.Init && state < ProjectileState.Destroyed)
            {
                projectile.SetHomingAcceleration(homingAcceleration);
            }
        }
        
        public float GetHomingAcceleration()
        {
            return projectile.GetHomingAcceleration();
        }
        
        public void SetUseGravity(bool useGravity)
        {
            if (state >= ProjectileState.Init && state < ProjectileState.Destroyed)
            {
                projectile.SetUseGravity(useGravity);
            }
        }
        
        public bool GetUseGravity()
        {
            return projectile.GetUseGravity();
        }

        public void SetGravity(Vector3 gravity)
        {
            if (state >= ProjectileState.Init && state < ProjectileState.Destroyed)
            {
                projectile.SetGravity(gravity);
            }
        }
        
        public Vector3 GetGravity()
        {
            return projectile.GetGravity();
        }

        public void SetGravityScale(float gravityScale)
        {
            if (state >= ProjectileState.Init && state < ProjectileState.Destroyed)
            {
                projectile.SetGravityScale(gravityScale);
            }
        }

        public float GetGravityScale()
        {
            return projectile.GetGravityScale();
        }
        
        public void SetRadius(float radius)
        {
            projectile.SetRadius(radius);
        }

        public float GetRadius()
        {
            return projectile.GetRadius();
        }
        
        public void SetMaxTime(float maxTime)
        {
            if (state >= ProjectileState.Init && state < ProjectileState.Destroyed)
            {
                projectile.SetMaxTime(maxTime);
            }
        }
        
        public float GetMaxTime()
        {
            return projectile.GetMaxTime();
        }

        public void SetMaxDistance(float distance)
        {
            projectile.SetMaxDistance(distance);
        }

        public float GetMaxDistance()
        {
            return projectile.GetMaxDistance();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (state != ProjectileState.Running)
            {
                return;
            }

            if (OnTriggerEnterEvent != null)
            {
                OnTriggerEnterEvent.Invoke(other);
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (state != ProjectileState.Running)
            {
                return;
            }
            
            if (onCollisionEnterEvent != null)
            {
                onCollisionEnterEvent.Invoke(collision);
            }
        }

        public void Destroy()
        {
            Destroy(0);
        }
        
        public void Destroy(float delay)
        {
            if (state >= ProjectileState.Destroying)
            {
                return;
            }

            if (delay > 0)
            {
                state = ProjectileState.Destroying;
                destroyingTime = delay;
            }
            else
            {
                DestroyInternal();
            }
        }

        private void DestroyInternal()
        {
            state = ProjectileState.Destroyed;
            Destroy(gameObject);
        }
    }

    public enum ProjectileState
    {
        None,
        Init,
        Running,
        Paused,
        Destroying,
        Destroyed,
    }
}