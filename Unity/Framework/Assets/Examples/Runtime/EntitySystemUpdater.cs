using System;
using Framework.Core;
using Framework.Logger;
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
            try
            {
                entitySystem.Update();
            }
            catch (Exception e)
            {
                Log.Exception(e);
            }
        }

        private void LateUpdate()
        {
            try
            {
                entitySystem.LateUpdate();
            }
            catch (Exception e)
            {
                Log.Exception(e);
            }
        }

        private void FixedUpdate()
        {
            try
            {
                entitySystem.FixedUpdate();
            }
            catch (Exception e)
            {
                Log.Exception(e);
            }
        }

        private void OnQuitting()
        {
            try
            {
                entitySystem.Destroy();
            }
            catch (Exception e)
            {
                Log.Exception(e);
            }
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