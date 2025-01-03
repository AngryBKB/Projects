using UnityEngine;

namespace Framework.Core.Game
{
    [DisallowMultipleComponent]
    public abstract class ReusableObject : MonoBehaviour, IReusable
    {
        public bool isDirty { get; set; }

        public IPool pool { get; private set; }

        public bool inUse { get; private set; }

        public void Init(IPool inPool)
        {
            pool = inPool;
        }

        public void Spawn(params object[] args)
        {
            gameObject.SetActive(true);
            inUse = true;
            OnSpawn(args);
        }

        protected virtual void OnSpawn(params object[] args)
        {
        }

        public void Unspawn()
        {
            if (this != null)
            {
                OnUnspawn();
                gameObject.SetActive(false);
                inUse = false;
            }
        }

        protected virtual void OnUnspawn()
        {
        }
    }
}