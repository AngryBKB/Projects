using Framework.Core;
using Framework.EntityComponent;
using UnityEngine;

namespace Examples
{
    [DefaultExecutionOrder(-1)]
    public class EntitySystemUpdater : MonoBehaviour
    {
        private EntitySystem entitySystem;

        private void Awake()
        {
            entitySystem = EntitySystem.current;
            if (GameApplication.hasInstance)
            {
                GameApplication.quittingAction.Add(OnQuitting);
            }
        }

        private void Update()
        {
            entitySystem.Update();
        }

        private void LateUpdate()
        {
            entitySystem.LateUpdate();
        }

        private void FixedUpdate()
        {
            entitySystem.FixedUpdate();
        }

        private void OnQuitting()
        {
            entitySystem.Destroy();
        }
        
        private void OnDestroy()
        {
            if (GameApplication.hasInstance)
            {
                GameApplication.quittingAction.Remove(OnQuitting);
            }
            
            OnQuitting();
        }
    }
}