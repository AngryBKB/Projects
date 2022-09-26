using System.Collections.Generic;
using UnityEngine;

namespace BattleSystem
{
    [CreateAssetMenu(menuName = "Battle/Battle")]
    public class BattleScriptableObject : ScriptableObject
    {
        public string Name;
        public List<CharacterScriptableObject> characters;
    }
}