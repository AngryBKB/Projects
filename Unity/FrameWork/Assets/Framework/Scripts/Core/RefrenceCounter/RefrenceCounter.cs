using System;

public interface IReferenceCounter {
    int Ref { get; }
    
    void Retain();
    
    bool Release();
}

public abstract class ReferenceCounter : ReusableClass, IReferenceCounter {
    public int Ref { get; private set; }
    
    public void Retain() {
        Ref++;
    }
    
    public bool Release() {
        if (Ref == 0) {
            throw new Exception($"release ref failed! Count: {Ref}!");
        }

        Ref--;
        if (Ref == 0) {
            OnZeroReference();
            return true;
        }

        return false;
    }

    protected override void OnSpawn(params object[] args) {
        Ref = 0;
    }

    protected virtual void OnZeroReference() {
        
    }
}