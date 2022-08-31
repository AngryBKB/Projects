using UnityEngine;

namespace Framework.Battle
{
    public interface IProjectileHandler
    {
        void OnProjectileThink(Vector3 position);
        void OnProjectileHit(UnitBase target, Vector3 position);
    }
}