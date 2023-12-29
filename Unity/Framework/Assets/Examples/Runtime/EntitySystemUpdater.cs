using System;
using Framework.Core;
using Framework.ECS;
using UnityEngine;

namespace Examples
{
    public class EntitySystemUpdater : MonoBehaviour
    {
        private EntitySystem entitySystem;

        private void Awake()
        {
            entitySystem = EntitySystem.current;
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

        private void OnDestroy()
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
    }
}