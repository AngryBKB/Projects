using System.Collections;
using UnityEngine;

namespace Platformer.Example {
    public class Teleporter2 : Interactable {
        public Teleporter2 target;

        public float fadeTime = 1;

        public Transform startPos;
        public Transform endPos;
        
        public override void OnAction(IInteractor interactor, ref InputContext context)
        {
            base.OnAction(interactor, ref context);
            StartCoroutine(DoTeleport(interactor));
            context.Use();
        }

        private IEnumerator DoTeleport(IInteractor interactor) {
            var character = (Character)interactor;
            if (character == null) {
                yield break;
            }

            character.enabled = false;
            
            var playerController = (PlayerController)character.GetController();
            if (playerController != null) {
                playerController.DisableInput();
            }

            var direction = Vector3.Normalize(startPos.position - endPos.position);
            
            var rotation = character.GetRotation();
            var forward = rotation * Vector3.forward;
            var right = Vector3.Cross(direction, forward);
            forward = Vector3.Cross(right, direction);
            rotation = Quaternion.LookRotation(forward, direction);
            
            var time = 0f;
            while (time <= fadeTime) {
                var newPosition = Vector3.Lerp(startPos.position, endPos.position, time / fadeTime);
                character.SetPositionAndRotationImmediate(newPosition, rotation);
                
                time += Time.deltaTime;
                yield return null;
            }

            var position = target.endPos.position;
            direction = Vector3.Normalize(target.startPos.position - position);
            
            right = Vector3.Cross(direction, forward);
            forward = Vector3.Cross(right, direction);
            rotation = Quaternion.LookRotation(forward, direction);
            
            time = 0f;
            while (time <= target.fadeTime) {
                var newPosition = Vector3.Lerp(endPos.position, startPos.position, time / fadeTime);
                character.SetPositionAndRotationImmediate(newPosition, rotation);
                
                time += Time.deltaTime;
                yield return null;
            }

            character.SetPositionAndRotationImmediate(startPos.position, rotation);

            if (playerController != null) {
                playerController.EnableInput();
            }
            
            character.enabled = true;
        }
    }
}