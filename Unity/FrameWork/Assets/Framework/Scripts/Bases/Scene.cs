public interface IScene {
    void Enter();
    void Pause();
    void Resume();
    void Leave();
}

public class Scene : IScene {
    public virtual void Enter() {
        
    }

    public virtual void Pause() {
        
    }

    public virtual void Resume() {
        
    }

    public virtual void Leave() {
        
    }
}