using System;

public interface IRefCounter {
    int Ref { get; }
    
    void Retain(int count = 1);
    
    bool Release();
}

public abstract class RefCounter : ReusableClass, IRefCounter {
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

    protected override void OnUnspawn() {
        Ref = 0;
    }

    protected virtual void OnZeroReference() {
        
    }
}