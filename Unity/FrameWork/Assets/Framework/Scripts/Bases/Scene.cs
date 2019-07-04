public interface IScene {
    void Enter();
    
    void Pause();
    
    void Update();

    void Resume();
    
    void Leave();
}

public abstract class Scene : IScene {
    public virtual void Enter() {
        
    }

    public virtual void Pause() {
        
    }

    public virtual void Update() {
        
    }

    public virtual void Resume() {
        
    }

    public virtual void Leave() {
        
    }
}