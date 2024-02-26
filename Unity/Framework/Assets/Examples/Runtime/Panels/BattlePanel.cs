using Framework.Core;
using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    public class BattlePanel : UI
    {
        public XButton closeBtn;
        
        protected override void OnInit()
        {
            closeBtn.AddListener(() => GameEntry.procedure.Change<MainProcedure>());

            var abilitySystemComponent = GameObject.Find("Hero").GetComponent<AbilitySystemComponent>();

            var skillUI = transform.Find("SkillUI").GetComponent<SkillUI>();
            skillUI.abilitySystemComponent = abilitySystemComponent;
            
            abilitySystemComponent = GameObject.Find("Enemy").GetComponent<AbilitySystemComponent>();

            var attributeUIBar = transform.Find("AttributeUIBar").GetComponent<AttributeUIBar>();
            attributeUIBar.abilitySystemComponent = abilitySystemComponent;
        }
    }
}