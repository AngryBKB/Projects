using UnityEngine;

namespace Examples
{
    public delegate void OnReachedMaxTimeDelegate();

    public delegate void OnReachedMaxDistanceDelegate();

    public delegate void OnCollisionEnterDelegate(Collision collision);

    public delegate void OnTriggerEnterDelegate(Collider other);

    public delegate void OnHitDelegate();
}