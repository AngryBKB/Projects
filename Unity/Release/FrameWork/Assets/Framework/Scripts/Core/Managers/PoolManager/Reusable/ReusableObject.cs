using UnityEngine;

namespace Framework.Core
{
    [DisallowMultipleComponent]
    public abstract class ReusableObject : MonoBehaviour, IReusable
    {
        public bool isDirty { get; set; }

        public IPool pool { get; private set; }

        public bool isActive { get; private set; }

        public void Init(IPool pool)
        {
            this.pool = pool;
        }

        public void Spawn(params object[] args)
        {
            gameObject.SetActive(true);
            isActive = true;
            OnSpawn(args);
        }

        protected virtual void OnSpawn(params object[] args)
        {
        }

        public void Unspawn()
        {
            OnUnspawn();
            gameObject.SetActive(false);
            isActive = false;
        }

        protected virtual void OnUnspawn()
        {
        }
    }
}