using Framework.Logger;
using UnityEngine;

namespace Examples
{
    /// <summary>
    /// 【第三人称跟随相机】自定义实现，无需 Cinemachine 依赖，便于理解与调试。
    /// 作用：
    ///   1. 平滑跟随玩家；
    ///   2. 鼠标/右摇杆控制视角旋转（绕玩家 yaw + 上下 pitch）；
    ///   3. 鼠标增量自动缩放，适配不同灵敏度。
    /// 通俗理解：像摄影师扛着摄像机跟拍玩家，鼠标控制摄影师往左往右看。
    /// 使用方式：
    ///   1. 把此脚本挂在主相机 GameObject 上；
    ///   2. 在 Inspector 拖入玩家作为 Target；
    ///   3. 运行后鼠标控制视角，相机自动跟在玩家身后。
    /// </summary>
    public class ThirdPersonCamera : MonoBehaviour
    {
        [Header("目标")] [Tooltip("跟随的目标（玩家）")] public Transform Target;

        [Header("视角参数")] [Tooltip("相机与目标的距离")] public float Distance = 5f;

        [Tooltip("相机高度偏移（相对目标中心）")] public float HeightOffset = 1.5f;

        [Tooltip("水平旋转速度（鼠标左右）")] public float YawSpeed = 120f;

        [Tooltip("垂直旋转速度（鼠标上下）")] public float PitchSpeed = 80f;

        [Tooltip("俯仰角最小值（往下看的极限）")] public float PitchMin = -30f;

        [Tooltip("俯仰角最大值（往上看的极限）")] public float PitchMax = 60f;

        [Tooltip("跟随平滑度（越大跟得越紧）")] public float FollowSmooth = 10f;

        [Tooltip("鼠标灵敏度倍数")] public float MouseSensitivity = 0.1f;

        // 当前 yaw（水平角）与 pitch（俯仰角）
        private float yaw;
        private float pitch = 10f;

        private void Awake()
        {
            // 锁定鼠标光标并隐藏（FPS/TPS 视角标准做法）
            UnityEngine.Cursor.lockState = CursorLockMode.Locked;
            UnityEngine.Cursor.visible = false;
        }

        private void LateUpdate()
        {
            if (Target == null)
            {
                Log.Warning("[ThirdPersonCamera] 未设置 Target");
                return;
            }

            HandleInput();
            UpdatePosition();
        }

        /// <summary>读取视角输入并更新 yaw/pitch</summary>
        private void HandleInput()
        {
            // 旧 InputManager 的 Mouse X/Y sensitivity 为 0.1，这里用 delta 还原同样手感
            var mouseDelta = ExampleInput.MouseDelta * 0.1f;
            var lookX = mouseDelta.x * MouseSensitivity;
            var lookY = mouseDelta.y * MouseSensitivity;
            yaw += lookX * YawSpeed * Time.deltaTime;
            pitch -= lookY * PitchSpeed * Time.deltaTime;
            pitch = Mathf.Clamp(pitch, PitchMin, PitchMax);
        }

        /// <summary>根据 yaw/pitch 计算相机位置并平滑跟随</summary>
        private void UpdatePosition()
        {
            // 目标点（玩家中心 + 高度偏移）
            var targetPos = Target.position + Vector3.up * HeightOffset;

            // 用球面坐标算相机偏移
            var rot = Quaternion.Euler(pitch, yaw, 0f);
            var offset = rot * new Vector3(0f, 0f, -Distance);
            var desiredPos = targetPos + offset;

            // 平滑移动
            transform.position = Vector3.Lerp(transform.position, desiredPos, FollowSmooth * Time.deltaTime);
            // 看向目标
            transform.rotation = Quaternion.Slerp(transform.rotation, rot, FollowSmooth * Time.deltaTime);
        }

        /// <summary>获取相机水平朝向（玩家移动方向参考）</summary>
        public Vector3 GetForwardFlat()
        {
            var f = transform.forward;
            f.y = 0;
            return f.normalized;
        }

        private void OnDestroy()
        {
            // 退出时恢复鼠标
            UnityEngine.Cursor.lockState = CursorLockMode.None;
            UnityEngine.Cursor.visible = true;
        }
    }
}