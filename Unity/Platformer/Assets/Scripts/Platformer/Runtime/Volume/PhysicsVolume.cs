using System.Collections.Generic;
using UnityEngine;

namespace Platformer
{
    public class PhysicsVolume : Volume
    {
        [SerializeField]
        private int priority;

        [SerializeField]
        private float friction;

        [SerializeField]
        private float maxFallSpeed = 100;

        [SerializeField]
        private bool waterVolume;

        private Collider cachedCollider;

        // 计数语义：同一 Actor 的多个 collider 进入会多次 Add，Exit 按次 Remove，
        // 全部退出后 Actor.physicsVolumes 中的副本才清空
        private readonly List<Actor> actorsInside = new List<Actor>();

        protected override void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out Actor actor))
            {
                actorsInside.Add(actor);
                actor.EnterPhysicsVolume(this);
            }
        }

        protected override void OnTriggerExit(Collider other)
        {
            if (other.TryGetComponent(out Actor actor) && actorsInside.Remove(actor))
            {
                actor.ExitPhysicsVolume(this);
            }
        }

        // 触发体自身被销毁时 OnTriggerExit 不会触发，这里对称退出，
        // 避免 Actor.physicsVolumes 残留已销毁 volume 引用（消费方每帧访问会 MissingReference）
        protected virtual void OnDestroy()
        {
            for (var i = actorsInside.Count - 1; i >= 0; i--)
            {
                actorsInside[i].ExitPhysicsVolume(this);
            }

            actorsInside.Clear();
        }

        public int GetPriority()
        {
            return priority;
        }

        public float GetFriction()
        {
            return friction;
        }

        public float GetMaxFallSpeed()
        {
            return maxFallSpeed;
        }

        public bool GetWaterVolume()
        {
            return waterVolume;
        }

        public Collider GetCollider()
        {
            if (cachedCollider == null)
            {
                cachedCollider = GetComponent<Collider>();
            }

            return cachedCollider;
        }
    }
}
