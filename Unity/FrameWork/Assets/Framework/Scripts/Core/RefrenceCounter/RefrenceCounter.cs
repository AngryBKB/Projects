using System;

public interface IReferenceCounter {
    int Ref { get; }
    
    void Retain(int count = 1);
    
    bool Release();
}

public abstract class ReferenceCounter : ReusableClass, IReferenceCounter {
    public int Ref { get; private set; }
    
    public void Retain(int count = 1) {
        Ref += count;
    }
    
    public bool Release() {
        if (Ref == 0) {
            throw new Exception($"release ref failed! Ref: {Ref}!");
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