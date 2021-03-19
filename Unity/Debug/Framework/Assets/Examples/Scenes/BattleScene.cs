using Cysharp.Threading.Tasks;
using Framework.Battle;
using Framework.Core;
using UnityEngine;

namespace Examples
{
    public class BattleScene : ExampleScene
    {
        //private SceneAsset sceneAsset;
        private Hero hero;

        public override async UniTask Enter()
        {
            await base.Enter();
            Debug.Log("enter battle scene");
            //sceneAsset = (SceneAsset) await Assets.LoadSceneTask("Scenes/Scene1");
            
            hero = UnitCreator.Create<Hero>();

            var ability1 = AbilityCreator.Create<Ability1001>();
            ability1.id = 1001;
            hero.AttachAbility(ability1);
            
            var attackPower = new Numeric();
            attackPower.SetValue(Constants.Numeric_Base, 100);
            hero.property.AddNumeric(Constants.Property_AttackPower, attackPower);
        }

        public override void Update()
        {
            base.Update();
            Debug.LogError(hero.property.GetValue(Constants.Property_AttackPower));

            if (Input.GetKeyDown(KeyCode.L))
            {
                var ability = hero.GetAbilityById(1001);
                if (ability != null)
                {
                    var level = ability.GetLevel();
                    Debug.LogError($"set ability level: {level}  {level + 1}");
                    ability.SetLevel(level + 1);
                }
            }

            if (Input.GetKeyDown(KeyCode.S))
            {
                var ability = hero.GetAbilityById(1001);
                if (ability != null)
                {
                    Debug.LogError($"spell ability");
                    ability.OnSpellStart();
                }
            }

//            if (Input.GetKeyDown(KeyCode.T))
//            {
//                Debug.LogError("attach ability1");
//                hero.AttachAbility(ability1);
//            }
//            
//            if (Input.GetKeyDown(KeyCode.Y))
//            {
//                Debug.LogError("detach ability1");
//                hero.DetachAbility(ability1);
//            }
        }

        public override async UniTask Leave()
        {
            Debug.Log("Leave battle scene");
            //await sceneAsset.Unload();
            await base.Leave();
        }

        public override void Dispose()
        {
            //sceneAsset.Unload();
            base.Dispose();
        }
    }
}