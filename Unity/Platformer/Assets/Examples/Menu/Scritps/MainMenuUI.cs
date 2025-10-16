using UnityEngine;

namespace Platformer.Example.Menu
{
    public class MainMenuUI : UI
    {
        [SerializeField]
        public GameObject menuGo;
        
        [SerializeField]
        public GameObject levelGo;
        
        private void Start()
        {
            RuntimeDeactive.valid = true;
            ShowMenu();
        }

        public void ShowLevel()
        {
            menuGo.SetActive(false);
            levelGo.SetActive(true);

            var go = levelGo.transform.Find("Levels/Content/Level1").gameObject;
            GameMode.Get().GetUISystem().SetSelectedGameObject(go);
        }

        public void ShowMenu()
        {
            menuGo.SetActive(true);
            levelGo.SetActive(false);
        }

        public void Enter(string scene)
        {
            GameMode.Get().LoadSceneAsync(scene);
        }
    }
}