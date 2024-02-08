using UnityEngine;

namespace Examples
{
    // public class UnitViewSimulateMover : UnitViewMover
    // {
    //     private Vector3 lastPos;
    //     private Vector3 currPos;
    //
    //     private Quaternion lastQua;
    //     private Quaternion currQua;
    //     private float t;
    //
    //     public override void OnMoveSetup(Unit u)
    //     {
    //         base.OnMoveSetup(u);
    //
    //         t = 0;
    //         lastPos = currPos = unit.transform.position.ToVector3();
    //         lastQua = currQua = Quaternion.identity;
    //         cachedTransform.SetPositionAndRotation(currPos, currQua);
    //
    //         unit.onStateSync += OnStateSync;
    //     }
    //
    //     private void OnStateSync()
    //     {
    //         lastPos = currPos;
    //         currPos = unit.transform.position.ToVector3();
    //
    //         lastQua = currQua;
    //         var dir = currPos - lastPos;
    //         if (Vector3.SqrMagnitude(dir) > 0)
    //         {
    //             var rotation = Quaternion.LookRotation(dir, Vector3.up);
    //             rotation = Quaternion.RotateTowards(cachedTransform.rotation, rotation, 540 * Time.deltaTime);
    //             currQua = rotation;
    //         }
    //
    //         t = 0;
    //     }
    //
    //     public override void OnMoveUpdate()
    //     {
    //         t += Time.deltaTime;
    //         var p = t / Lobby.deltaTime;
    //         var targetPos = Vector3.Lerp(lastPos, currPos, p);
    //         targetPos = Vector3.LerpUnclamped(cachedTransform.position, targetPos, 0.85f);
    //
    //         var targetQua = Quaternion.Lerp(lastQua, currQua, p);
    //         targetQua = Quaternion.LerpUnclamped(cachedTransform.rotation, targetQua, 0.85f);
    //
    //         cachedTransform.SetPositionAndRotation(targetPos, targetQua);
    //     }
    //
    //     public override void Dispose()
    //     {
    //         unit.onStateSync -= OnStateSync;
    //         base.Dispose();
    //     }
    // }
    
    public class UnitViewSimulateMover : UnitViewMover
    {
        [SerializeField, Min(0)]
        private int lerpCacheCount = 3;

        [SerializeField, Min(0)]
        private float maxLerpWaitTime = 0.1f;
        
        private float t;
        private bool isLerp;
        private float lerpWaitTime;
        private readonly System.Collections.Generic.List<CachedTransform> cachedTransforms = new System.Collections.Generic.List<CachedTransform>();
    
        public override void OnMoveSetup(Unit u)
        {
            base.OnMoveSetup(u);
            
            StopLerp();
            var pos = unit.transform.position.ToVector3();
            var rot = Quaternion.identity;
            cachedTransform.SetPositionAndRotation(pos, rot);
            
            cachedTransforms.Add(new CachedTransform()
            {
                position = pos,
                rotation = rot,
            });
    
            unit.onStateSync += OnStateSync;
        }
    
        private void OnStateSync()
        {
            var pos = unit.transform.position.ToVector3();
            Quaternion rot;
            var count = cachedTransforms.Count;
            if (count > 0)
            {
                var cachedTrans = cachedTransforms[count - 1];
                var dir = pos - cachedTrans.position;
                if (Vector3.SqrMagnitude(dir) > 0)
                {
                    var rotation = Quaternion.LookRotation(dir, Vector3.up);
                    rotation = Quaternion.RotateTowards(cachedTrans.rotation, rotation, 540 * Time.deltaTime);
                    rot = rotation;
                    if (pos == cachedTrans.position && rot == cachedTrans.rotation)
                    {
                        return;
                    }
                }
                else
                {
                    if (pos == cachedTrans.position)
                    {
                        return;
                    }
    
                    rot = cachedTrans.rotation;
                }
            }
            else
            {
                rot = Quaternion.identity;
            }

            count += 1;
            cachedTransforms.Add(new CachedTransform()
            {
                position = pos,
                rotation = rot,
            });

            if (!isLerp && count >= lerpCacheCount)
            {
                StartLerp();
            }
        }
    
        public override void OnMoveUpdate()
        {
            var count = cachedTransforms.Count;
            if (!isLerp)
            {
                if (count >= 2)
                {
                    lerpWaitTime -= Time.deltaTime;
                    if (lerpWaitTime <= 0)
                    {
                        StartLerp();
                    }
                    else
                    {
                        return;
                    }
                }
                else
                {
                    return;
                }
            }
            
            if (count == 0)
            {
                StopLerp();
            }
            else if (count == 1)
            {
                StopLerp();
                var cachedTrans = cachedTransforms[0];
                cachedTransform.SetPositionAndRotation(cachedTrans.position, cachedTrans.rotation);
            }
            else
            {
                t += Time.deltaTime;
                var p = t / lerpDeltaTime;

                LerpTransform(p, out var pos, out var rot);
                
                if (p > 1)
                {
                    cachedTransforms.RemoveAt(0);
                    count -= 1;

                    t -= lerpDeltaTime;
                    if (count > 1)
                    {
                        LerpTransform(p - 1, out pos, out rot);
                    }
                }
                
                pos = Vector3.LerpUnclamped(cachedTransform.position, pos, 0.85f);
                rot = Quaternion.LerpUnclamped(cachedTransform.rotation, rot, 0.85f);
                cachedTransform.SetPositionAndRotation(pos, rot);
            }
        }

        private void StartLerp()
        {
            isLerp = true;
            lerpWaitTime = 0;
        }

        private void StopLerp()
        {
            t = 0;
            isLerp = false;
            lerpWaitTime = maxLerpWaitTime;
        }

        private void LerpTransform(float p, out Vector3 pos, out Quaternion rot)
        {
            var cachedTrans0 = cachedTransforms[0];
            var cachedTrans1 = cachedTransforms[1];
            
            pos = Vector3.Lerp(cachedTrans0.position, cachedTrans1.position, p);
            rot = Quaternion.Lerp(cachedTrans0.rotation, cachedTrans1.rotation, p);
        }
    
        public override void Dispose()
        {
            unit.onStateSync -= OnStateSync;
            base.Dispose();
        }
    
        private struct CachedTransform
        {
            public Vector3 position;
            public Quaternion rotation;
        }
    }
}