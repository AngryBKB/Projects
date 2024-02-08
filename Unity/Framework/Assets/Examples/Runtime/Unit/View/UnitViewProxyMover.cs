using UnityEngine;

namespace Examples
{
    public class UnitViewProxyMover : UnitViewMover
    {
        private Vector3 lastPos;
        private Vector3 currPos;

        private Quaternion lastQua;
        private Quaternion currQua;

        private float t;

        public override void OnMoveSetup(Unit u)
        {
            base.OnMoveSetup(u);
            
            t = 0;
            lastPos = currPos = unit.transform.position.ToVector3();
            lastQua = currQua = Quaternion.identity;

            cachedTransform.SetPositionAndRotation(currPos, currQua);
        }

        public override void OnUnitMove()
        {
            lastPos = currPos;
            currPos = unit.transform.position.ToVector3();

            lastQua = currQua;
            var dir = currPos - lastPos;
            if (Vector3.SqrMagnitude(dir) > 0)
            {
                var rotation = Quaternion.LookRotation(dir, Vector3.up);
                rotation = Quaternion.RotateTowards(cachedTransform.rotation, rotation, 540 * Time.deltaTime);
                currQua = rotation;
            }

            t = 0;
        }

        public override void OnMoveUpdate()
        {
            t += Time.deltaTime;
            var p = t / lerpDeltaTime;
            var targetPos = Vector3.Lerp(lastPos, currPos, p);
            targetPos = Vector3.LerpUnclamped(cachedTransform.position, targetPos, 0.85f);

            var targetQua = Quaternion.Lerp(lastQua, currQua, p);
            targetQua = Quaternion.LerpUnclamped(cachedTransform.rotation, targetQua, 0.85f);

            cachedTransform.SetPositionAndRotation(targetPos, targetQua);
        }
    }
}