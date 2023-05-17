using UnityEngine;

namespace Platformer.Example.ThirdPerson
{
    public class ThirdPersonUI : UI
    {
        [SerializeField]
        private ThirdPersonMenu menu;

        protected override void Start()
        {
            base.Start();
            menu.SetOwner(owner);
            menu.Hide();
        }

        public void ShowMenu()
        {
            menu.Show();
        }

        public void HideMenu()
        {
            menu.Hide();
        }
    }
}