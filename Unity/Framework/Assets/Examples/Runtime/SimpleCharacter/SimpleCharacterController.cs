using System;
using Framework.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Examples
{
    [RequireComponent(typeof(CharacterController))]
    public class SimpleCharacterController : MonoBehaviour
    {
        [Header("地面移动")]
        [Tooltip("走路速度（米/秒）")]
        public float walkSpeed = 3.5f;

        [Tooltip("冲刺速度（米/秒）")]
        public float sprintSpeed = 7f;

        [Tooltip("转身速度（越大转得越快）")]
        public float rotationSpeed = 12f;

        [Header("跳跃与重力")]
        [Tooltip("跳跃初速度（越大跳越高）")]
        public float jumpForce = 9f;

        [Tooltip("重力加速度（负值，向下）")]
        public float gravity = -25f;

        [Tooltip("离地后仍可跳跃的宽容时间（秒，避免边缘跳失败）")]
        public float coyoteTime = 0.12f;

        [Header("滑翔")]
        [Tooltip("滑翔时的重力（比正常小，让玩家缓慢下落）")]
        public float glideGravity = -4f;

        [Tooltip("滑翔时最大下落速度（限制不能无限加速）")]
        public float glideMaxFallSpeed = -5f;

        [Header("游泳")]
        [Tooltip("水中移动速度")]
        public float swimSpeed = 3f;

        [Tooltip("浮力（向上，必须大于 |gravity| 才能浮起，例如 30 > 25）")]
        public float buoyancy = 100f;

        [Tooltip("水中阻力（让移动更柔和）")]
        public float waterDrag = 2f;

        [Header("地面检测")]
        [Tooltip("地面检测射线长度（从角色脚底向下）")]
        public float groundCheckDistance = 0.15f;

        [Tooltip("地面层（用于地面检测射线）")]
        public LayerMask groundMask = ~0;
        
        // 空中控制速度（比地面慢，避免空中乱飞）
        public float AirControlSpeed => walkSpeed * 0.8f;

        // ====== 物理状态 ======
        public Vector3 Velocity { get; private set; }   // 当前速度（含垂直分量）
        public bool IsGrounded { get; private set; }
        
        public Transform cameraTransform;  // 第三人称相机（决定移动方向）
        private CharacterController cc;
        private State state = State.Walking;
        private float coyoteTimer;        // 离地宽容计时
        private Vector2 inputMove;
        
        private enum State
        {
            Walking,
            Airborne,
        }

        private void Awake()
        {
            cc = GetComponent<CharacterController>();

            Camera cachedCamera;
            if (GameApplication.hasInstance)
            {
                cachedCamera = CameraManager.Instance.main.GetCamera();
            }
            else
            {
                cachedCamera = Camera.main;
            }

            if (cachedCamera != null)
            {
                cameraTransform = cachedCamera.transform;
            }
        }

        private void Start()
        {
            state = State.Walking;
        }

        private void Update()
        {
            // 先做地面检测（CharacterController 自带，但用射线更精确）
            CheckGround();

            inputMove.x = ExampleInput.Horizontal;
            inputMove.y = ExampleInput.Vertical;
            inputMove = Vector2.ClampMagnitude(inputMove, 1);
            
            switch (state)
            {
                case State.Walking:
                    ApplyWalkingState();
                    break;
                case State.Airborne:
                    ApplyAirborneState();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            
            // 应用最终速度到 CharacterController
            cc.Move(Velocity * Time.deltaTime);
        }
        
        private void ApplyWalkingState()
        {
            if (!IsGrounded)
            {
                state = State.Airborne;
                return;
            }

            if (ExampleInput.KeyPressed(Key.Space))
            {
                DoJump();
                state = State.Airborne;
                return;
            }

            ResetCoyoteTimer();
            ApplyGravity();
            var speed = ExampleInput.KeyHeld(Key.LeftShift) ? sprintSpeed : walkSpeed;
            MoveHorizontal(inputMove, speed);
        }
        
        private void ApplyAirborneState()
        {
            // 着地
            if (IsGrounded && Velocity.y <= 0f)
            {
                state = State.Walking;
                return;
            }

            ApplyGravity();
            MoveHorizontal(inputMove, AirControlSpeed);
        }

        // ====== 状态机调用的辅助方法 ======

        /// <summary>应用正常重力（累加到垂直速度）</summary>
        public void ApplyGravity()
        {
            Velocity = new Vector3(Velocity.x, Velocity.y + gravity * Time.deltaTime, Velocity.z);
        }

        /// <summary>应用滑翔重力（更小，并限制最大下落速度）</summary>
        public void ApplyGlideGravity()
        {
            Velocity = new Vector3(Velocity.x, Velocity.y + glideGravity * Time.deltaTime, Velocity.z);
            if (Velocity.y < glideMaxFallSpeed)
            {
                Velocity = new Vector3(Velocity.x, glideMaxFallSpeed, Velocity.z);
            }
        }

        /// <summary>水平移动：把二维输入转为相对相机的世界方向并移动</summary>
        public void MoveHorizontal(Vector2 input, float speed)
        {
            if (cameraTransform == null)
            {
                return;
            }
            
            // 相机正前方与右方（拍平到地面）
            var camFwd = cameraTransform.forward; camFwd.y = 0; camFwd.Normalize();
            var camRight = cameraTransform.right; camRight.y = 0; camRight.Normalize();
            var wishDir = (camFwd * input.y + camRight * input.x).normalized;

            // 水平速度直接由输入决定（保留垂直速度）
            Velocity = new Vector3(wishDir.x * speed, Velocity.y, wishDir.z * speed);

            // 角色朝向移动方向（平滑旋转）
            if (wishDir.sqrMagnitude > 0.01f)
                RotateTo(wishDir);
        }

        /// <summary>平滑旋转角色到目标方向</summary>
        private void RotateTo(Vector3 dir)
        {
            var target = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, rotationSpeed * Time.deltaTime);
        }

        /// <summary>执行跳跃（设置垂直速度）</summary>
        public void DoJump()
        {
            Velocity = new Vector3(Velocity.x, jumpForce, Velocity.z);
        }
        
        /// <summary>直接设置整体速度</summary>
        public void SetVelocity(Vector3 v)
        {
            Velocity = v;
        }
        
        // ====== coyote time 宽容计时 ======
        public void ResetCoyoteTimer() { coyoteTimer = coyoteTime; }
        public void TickCoyote()
        {
            if (coyoteTimer > 0f)
            {
                coyoteTimer -= Time.deltaTime;
            }
        }
        
        public bool CanCoyoteJump => coyoteTimer > 0f;

        // ====== 地面检测 ======
        private void CheckGround()
        {
            // 用 CharacterController 自带的 isGrounded（足够稳定）
            IsGrounded = cc.isGrounded;
            // 着地时清零垂直速度，避免重力无限累加
            if (IsGrounded && Velocity.y < 0f)
            {
                Velocity = new Vector3(Velocity.x, -2f, Velocity.z);
            }
        }
    }
}