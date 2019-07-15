using System.Collections.Generic;
using UnityEngine;

public class ClassPool<T> where T : ReusableClass, new() {
    private readonly Stack<T> m_Stack = new Stack<T>();

    public int countAll { get; private set; }
    public int countActive { get { return countAll - countInactive; } }
    public int countInactive { get { return m_Stack.Count; } }
    

    public T Get()
    {
        T element;
        if (m_Stack.Count == 0)
        {
            element = new T();
            countAll++;
        }
        else
        {
            element = m_Stack.Pop();
        }
        
        element.OnSpawn();
        return element;
    }

    public void Release(T element)
    {
        if (m_Stack.Count > 0 && ReferenceEquals(m_Stack.Peek(), element))
            Debug.LogError("Internal error. Trying to destroy object that is already released to pool.");
        element.OnUnspawn();
        m_Stack.Push(element);
    }
}