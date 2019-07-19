using System;

public interface IReferenceCounter {
    int Count { get; }
    
    void Retain();
    
    bool Release();
}

public abstract class ReferenceCounter : IReferenceCounter {
    public int Count { get; private set; }
    
    public void Retain() {
        Count++;
    }
    
    public bool Release() {
        if (Count == 0) {
            throw new Exception($"release ref failed! Count: {Count}!");
        }

        Count--;
        if (Count == 0) {
            OnZeroReference();
            return true;
        }

        return false;
    }
    
    protected virtual void OnZeroReference() {
        
    }
}

public abstract class ReusableReferenceCounter : ReusableClass, IReferenceCounter {
    public int Count { get; private set; }
    
    public void Retain() {
        Count++;
    }
    
    public bool Release() {
        if (Count == 0) {
            throw new Exception($"release ref failed! Count: {Count}!");
        }

        Count--;
        if (Count == 0) {
            OnZeroReference();
            return true;
        }

        return false;
    }

    protected override void OnSpawn(params object[] args) {
        Count = 0;
    }

    protected virtual void OnZeroReference() {
        
    }
}