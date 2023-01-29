using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Profiling;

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
        if (instance != null)
        {
            return;
        }
        
        if (instance == null)
        {
            instance = FindObjectOfType<PhysicsSimulateSystem>();
        }

        if (instance == null)
        {
            var system = new GameObject(nameof(PhysicsSimulateSystem))
            {
                hideFlags = HideFlags.NotEditable
            };

            system.AddComponent<PhysicsSimulateSystem>();
        }
    }
    
    public static void RegisterPhysicsSimulator(PhysicsSimulator simulator)
    {
        EnsureCreation();
        var index = FindInsertIndex(simulator.priority);
        simulators.Insert(index, simulator);
    }
    
    public static void UnregisterPhysicsSimulator(PhysicsSimulator simulator)
    {
        var index = FindInsertIndex(simulator.priority);
        while (--index >= 0)
        {
            if (simulators[index] == simulator)
            {
                simulators.RemoveAt(index);
                break;
            }
        }
        
        if (simulators.Count == 0 && instance != null)
        {
            Destroy(instance.gameObject);
            instance = null;
        }
    }

    private void FixedUpdate()
    {
        Profiler.BeginSample("Simulate");
        var deltaTime = Time.deltaTime;
        foreach (var simulator in simulators)
        {
            simulator.SetDeltaTime(deltaTime);
            simulator.Simulate();
        }

        Profiler.EndSample();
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
            
            Profiler.BeginSample("Late Simulate");

            var deltaTime = Time.deltaTime;
            foreach (var simulator in simulators)
            {
                simulator.SetDeltaTime(deltaTime);
                simulator.LateSimulate();
            }
            
            Profiler.EndSample();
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