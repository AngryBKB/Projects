using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    [RequireComponent(typeof(Toggle))]
    [RequireComponent(typeof(Animator))]
    public class ToggleAnimation : MonoBehaviour
    {
        private Toggle toggle;
        private Animator animator;
        public string onTrigger;
        public string offTrigger;

        private int onTriggerInt;
        private int offTriggerInt;

        private void Awake()
        {
            toggle = GetComponent<Toggle>();
            animator = GetComponent<Animator>();

            onTriggerInt = Animator.StringToHash(onTrigger);
            offTriggerInt = Animator.StringToHash(offTrigger);

            PlayAnimation(toggle.isOn);
            toggle.transition = Selectable.Transition.None;
            toggle.onValueChanged.AddListener(PlayAnimation);
        }
        
        private void PlayAnimation(bool isOn)
        {
            var trigger = onTriggerInt;
            if (!isOn)
            {
                trigger = offTriggerInt;
            }

            animator.Play(trigger);
        }
    }
}