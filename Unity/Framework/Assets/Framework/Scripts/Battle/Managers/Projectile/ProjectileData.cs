using Framework.Core;
using UnityEngine;

namespace Framework.Battle
{
    public class ProjectileData
    {
        public static float threshold = 0.25f;

        public IProjectileHandler handler;
        public ProjectileMode mode;
        public UnitBase source;
        public UnitBase target;
        public float speed;

        public Vector3 destPos;
        public Vector3 direction;
        public string path;
        public Transform transform;
        
        public Vector3 currPos
        {
            get { return transform.position; }
        }
        
        public bool isDestroyed { get; private set; }

        public void Init()
        {
            var asset = GameEntry.assets.LoadAsset(path, typeof(GameObject), false);
            transform = asset.Instantiate().transform;
            asset.Release();
            transform.localPosition = source.viewer.transform.position;
            
            destPos = target.viewer.transform.position;
            direction = (destPos - currPos).normalized;
            transform.LookAt(destPos);
        }
        
        public void Update()
        {
            switch (mode)
            {
                case ProjectileMode.Linear:
                    break;
                case ProjectileMode.Tracking:
                    destPos = target.viewer.transform.position;
                    direction = (destPos - currPos).normalized;
                    transform.LookAt(destPos);
                    break;
                default:
                    throw new BattleException($"Argument Out Of Range: {mode}");
            }

            transform.Translate(Time.deltaTime * speed * direction, Space.World);
            isDestroyed = Vector3.SqrMagnitude(destPos - currPos) < threshold;
            handler.OnProjectileThink(currPos);
            if (isDestroyed)
            {
                handler.OnProjectileHit(target, currPos);
            }
        }

        public void Destory()
        {
            UnityEngine.Object.Destroy(transform.gameObject);
        }
    }
}