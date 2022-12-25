using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class PhysicsSimulateSystem : MonoBehaviour
{
    private static PhysicsSimulateSystem instance;

    private static readonly List<PhysicsSimulator> simulators = new List<PhysicsSimulator>();

    private Coroutine lateFixedUpdateCoroutine;
    
    private void Awake()
    {
        instance = this;
        DontDestroyOnLoad(this);
    }

    private void OnEnable()
    {
        if (lateFixedUpdateCoroutine == null)
        {
            lateFixedUpdateCoroutine = StartCoroutine(LateFixedUpdate());
        }
    }

    public static void EnsureCreation()
    {
        if (instance == null)
        {
            instance = FindObjectOfType<PhysicsSimulateSystem>();
        }
        
        if (instance != null)
        {
            return;
        }
        
        var system = new GameObject(nameof(PhysicsSimulateSystem))
        {
            hideFlags = HideFlags.NotEditable
        };

        system.AddComponent<PhysicsSimulateSystem>();
    }
    
    public static void RegisterPhysicsSimulator(PhysicsSimulator simulator)
    {
        simulators.Add(simulator);
    }
    
    public static void UnregisterPhysicsSimulator(PhysicsSimulator simulator)
    {
        simulators.Remove(simulator);
        if (simulators.Count == 0 && instance != null)
        {
            Destroy(instance.gameObject);
        }
    }

    private void FixedUpdate()
    {
        var deltaTime = Time.deltaTime;
        foreach (var simulator in simulators)
        {
            simulator.Simulate(deltaTime);
        }
    }

    private IEnumerator LateFixedUpdate()
    {
        var wait = new WaitForFixedUpdate();
        while (true)
        {
            yield return wait;

            if (!enabled)
            {
                yield break;
            }
            
            var deltaTime = Time.deltaTime;
            foreach (var simulator in simulators)
            {
                simulator.LateSimulate(deltaTime);
            }
        }
    }

    private void OnDisable()
    {
        if (lateFixedUpdateCoroutine != null)
        {
            StopCoroutine(lateFixedUpdateCoroutine);
            lateFixedUpdateCoroutine = null;
        }
    }

    private void OnDestroy()
    {
        instance = null;
        simulators.Clear();
    }
}