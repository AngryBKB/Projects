using UnityEngine;

namespace Platformer
{
    public class CharacterModel : MonoBehaviour
    {
        [SerializeField]
        private CharacterRootMotion characterRootMotion;

        [SerializeField]
        private Transform follow;
        
        private Character character;

        public void Init(Character owner)
        {
            DisposeOwner();
            character = owner;
            InitOwner();
        }

        private void InitOwner()
        {
            if (character != null)
            {
                character.GetCharacterMovement().SetCharacterRootMotion(characterRootMotion);
            }
        }

        private void DisposeOwner()
        {
            if (character != null)
            {
                character.GetCharacterMovement().SetCharacterRootMotion(null);
            }
        }

        private void OnDestroy()
        {
            DisposeOwner();
        }

        public Transform GetFollow()
        {
            return follow;
        }
    }
}