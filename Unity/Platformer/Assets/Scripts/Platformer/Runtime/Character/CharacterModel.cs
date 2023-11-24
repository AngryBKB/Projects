using UnityEngine;

namespace Platformer
{
    public class CharacterModel : MonoBehaviour
    {
        [SerializeField]
        private CharacterAnimator characterAnimator;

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

        private void OnCharacterMove(float deltaTime)
        {
            if (characterAnimator != null)
            {
                characterAnimator.OnCharacterMove(deltaTime);
            }
        }

        private void InitOwner()
        {
            if (character != null)
            {
                character.onMoveEvent.AddListener(OnCharacterMove);
                character.GetCharacterMovement().SetCharacterRootMotion(characterRootMotion);
            }
        }

        private void DisposeOwner()
        {
            if (character != null)
            {
                character.onMoveEvent.RemoveListener(OnCharacterMove);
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