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
            entitySystem.Update();
        }
    }
}