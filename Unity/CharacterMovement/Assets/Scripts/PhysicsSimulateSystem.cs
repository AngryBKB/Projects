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
    }

    private void OnEnable()
    {
        if (lateFixedUpdateCoroutine == null)
        {
            lateFixedUpdateCoroutine = StartCoroutine(LateFixedUpdate());
        }
    }

    private static void EnsureCreation()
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
        EnsureCreation();
        var index = FindInsertIndex(simulator.priority);
        simulators.Insert(index, simulator);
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
    
    private static int FindInsertIndex(int value)
    {
        var start = 0;
        var end = simulators.Count - 1;
        while (start <= end)
        {
            var mid = (start + end) / 2;
            var current = simulators[mid].priority;
            if (current >= value)
            {
                start = mid + 1;
            }
            else
            {
                end = mid - 1;
            }
        }
        
        return start;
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