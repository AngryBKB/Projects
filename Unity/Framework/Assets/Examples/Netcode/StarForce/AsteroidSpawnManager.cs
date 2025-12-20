using Framework.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Examples.Netcode.StarForce
{
    public class AsteroidSpawnManager : MonoBehaviour
    {
        [SerializeField]
        private float spawnInterval = 1f;

        [SerializeField]
        private NetworkObject[] asteroids;
        
        private float spawnTimer;

        private void Start()
        {
            NetworkManager.Instance.onInitializeEvent += OnInitialize;
        }

        [Server]
        private void Update()
        {
            spawnTimer += Time.deltaTime;
            if (spawnTimer >= spawnInterval)
            {
                spawnTimer -= spawnInterval;
                var count = asteroids.Length;
                var index = Random.Range(0, count);

                var networkObject = NetworkManager.Instance.spawnManager.CreateNetworkObject(asteroids[index]);
                networkObject.transform.position = new Vector3(Random.Range(-9f, 9f), Random.Range(12.25f, 13.25f), 0);

                NetworkManager.Instance.Spawn(networkObject);
            }
        }

        private void OnInitialize()
        {
            foreach (var asteroid in asteroids)
            {
                NetworkManager.Instance.prefabHandler.RegisterHandler(asteroid, new NetworkPrefabInstanceHandler(asteroid));
            }
        }
    }
}