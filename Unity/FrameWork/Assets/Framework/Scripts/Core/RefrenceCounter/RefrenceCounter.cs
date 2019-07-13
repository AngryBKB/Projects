using System;

public interface IReferenceCounter {
    int Count { get; }
    
    void Retain();
    
    void Release();
}

public abstract class ReferenceCounter : IReferenceCounter {
    public int Count { get; private set; }
    
    public void Retain() {
        Count++;
    }
    
    public void Release() {
        if (Count == 0) {
            throw new Exception($"release ref failed! Count: {Count}!");
        }

        Count--;
        if (Count == 0) {
            OnZeroReference();
        }
    }
    
    protected virtual void OnZeroReference() {
        
    }
}