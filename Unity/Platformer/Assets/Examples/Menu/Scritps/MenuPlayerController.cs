namespace Platformer.Example.Menu
{
    public class MenuPlayerController : PlayerController
    {
        protected override void Start()
        {
            base.Start();
            GameMode.Get().GetUISystem().CreateUI<MainMenuUI>(this, nameof(MainMenuUI));
        }
    }
}