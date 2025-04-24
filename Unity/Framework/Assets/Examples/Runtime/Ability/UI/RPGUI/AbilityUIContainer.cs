using System.Collections.Generic;
using UnityEngine;

namespace Examples
{
    public class AbilityUIContainer : MonoBehaviour
    {
        public Transform abilityParent;
        public AbilityUI abilityUIPref;

        private readonly List<AbilityUI> abilityUIs = new List<AbilityUI>(4);

        private void Awake()
        {
            abilityUIPref.gameObject.SetActive(false);
        }

        public void OnCharacterChange(RPGCharacter character)
        {
            //var abilitySystemComponent = character.GetAbilitySystemComponent();

            var abilityHandles = character.GetAbilityHandles();
            //var abilities = ListPool<GameplayAbilitySpec>.Get();
            //abilitySystemComponent.FindAllAbilitiesWithTag(abilities, RPGGameplayTags.Instance.Ability, false);

            var count = abilityHandles.Length;
            for (var i = 0; i < count; i++)
            {
                var handle = abilityHandles[i];
                AbilityUI abilityUI;
                if (abilityUIs.Count > i)
                {
                    abilityUI = abilityUIs[i];
                }
                else
                {
                    abilityUI = Instantiate(abilityUIPref, abilityParent, false);
                    abilityUIs.Add(abilityUI);
                }

                abilityUI.gameObject.SetActive(true);
                var spec = character.GetAbilitySystemComponent().FindAbilitySpecFromHandle(handle);
                abilityUI.InitFrom(character, spec);
            }

            //ListPool<GameplayAbilitySpec>.Release(abilities);

            var count2 = abilityUIs.Count;
            for (var j = count; j < count2; j++)
            {
                var abilityUI = abilityUIs[j];
                abilityUI.Clear();
                abilityUI.gameObject.SetActive(false);
            }
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var abilityUI in abilityUIs)
            {
                if (abilityUI.IsShowing())
                {
                    abilityUI.OnUpdate(deltaTime);
                }
            }
        }
    }
}