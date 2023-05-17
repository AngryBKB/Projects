using UnityEngine;

namespace Platformer.Example.Menu
{
    public class LevelItem : MonoBehaviour
    {
        public string scene;
        
        public void Enter()
        {
            var ui = GetComponentInParent<MainMenuUI>();
            ui.Enter(scene);
        }
    }
}