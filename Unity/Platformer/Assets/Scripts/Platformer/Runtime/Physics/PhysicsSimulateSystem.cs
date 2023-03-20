using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Profiling;

namespace Platformer
{
    [DefaultExecutionOrder(-100)]
    public class PhysicsSimulateSystem : MonoBehaviour
    {
        private static PhysicsSimulateSystem instance;
        private static readonly List<ISimulator> simulators = new List<ISimulator>();
        private static readonly List<ILateSimulator> lateSimulators = new List<ILateSimulator>();
    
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
        
        public static void Register(ISimulator simulator)
        {
            EnsureCreation();
            var index = FindInsertIndex(simulator.priority, simulators.Count, GetSimulatorPriorityUnsafe);
            simulators.Insert(index, simulator);
        }
        
        public static void Register(ILateSimulator simulator)
        {
            EnsureCreation();
            var index = FindInsertIndex(simulator.priority, lateSimulators.Count, GetLateSimulatorPriorityUnsafe);
            lateSimulators.Insert(index, simulator);
        }
        
        public static void Unregister(ISimulator simulator)
        {
            var index = FindInsertIndex(simulator.priority, simulators.Count, GetSimulatorPriorityUnsafe);
            while (--index >= 0)
            {
                if (simulators[index] == simulator)
                {
                    simulators.RemoveAt(index);
                    break;
                }
            }
            
            if (lateSimulators.Count == 0 && simulators.Count == 0 && instance != null)
            {
                Destroy(instance.gameObject);
                instance = null;
            }
        }
        
        public static void Unregister(ILateSimulator simulator)
        {
            var index = FindInsertIndex(simulator.priority, lateSimulators.Count, GetLateSimulatorPriorityUnsafe);
            while (--index >= 0)
            {
                if (lateSimulators[index] == simulator)
                {
                    lateSimulators.RemoveAt(index);
                    break;
                }
            }
            
            if (lateSimulators.Count == 0 && simulators.Count == 0 && instance != null)
            {
                Destroy(instance.gameObject);
                instance = null;
            }
        }

        public static bool Contains(ISimulator simulator)
        {
            return simulators.Contains(simulator);
        }
        
        public static bool Contains(ILateSimulator simulator)
        {
            return lateSimulators.Contains(simulator);
        }
    
        public static int GetSimulatorPriority(int index)
        {
            if (index >= 0 && index < simulators.Count)
            {
                return simulators[index].priority;
            }
    
            return -1;
        }
    
        public static int GetSimulatorPriorityUnsafe(int index)
        {
            return simulators[index].priority;
        }
        
        public static int GetLateSimulatorPriority(int index)
        {
            if (index >= 0 && index < lateSimulators.Count)
            {
                return lateSimulators[index].priority;
            }
    
            return 0;
        }
    
        public static int GetLateSimulatorPriorityUnsafe(int index)
        {
            return lateSimulators[index].priority;
        }
    
        private void FixedUpdate()
        {
            Profiler.BeginSample("Simulate");
            var deltaTime = Time.deltaTime;
            foreach (var simulator in simulators)
            {
                if (simulator.enabled)
                {
                    simulator.Simulate(deltaTime);
                }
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
                foreach (var simulator in lateSimulators)
                {
                    if (simulator.enabled)
                    {
                        simulator.LateSimulate(deltaTime);
                    }
                }
                
                Profiler.EndSample();
            }
        }
        
        private static int FindInsertIndex(int value, int count, Func<int, int> calc)
        {
            var start = 0;
            var end = count - 1;
            while (start <= end)
            {
                var mid = (start + end) / 2;
                var current = calc(mid);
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
            lateSimulators.Clear();
        }
    }
}
