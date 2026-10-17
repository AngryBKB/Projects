using TMPro;
using UnityEngine;

namespace Examples
{
    [RequireComponent(typeof(TMP_Text))]
    public class TMPTypeWriter : MonoBehaviour
    {
        [SerializeField]
        private float typingSpeed = 5;
        
        [SerializeField]
        private bool playOnAwake;
        
        [SerializeField]
        private LoopMethod loopMethod = LoopMethod.Once;
        
        [SerializeField]
        private TMP_Text targetText;

        private bool isTyping;
        private float typingIndex;
        private int lastIndex;
        private int visibleIndex;
        private int visibleCount;

        protected void Awake()
        {
            if (targetText == null)
            {
                targetText = GetComponent<TMP_Text>();
            }
            
            if (playOnAwake)
            {
                Play(targetText.text);
            }
        }
        
        public enum LoopMethod
        {
            Once,
            Loop,
        }

        private void Update()
        {
            if (!isTyping)
            {
                return;
            }

            typingIndex += Time.deltaTime * typingSpeed;

            var targetVisible = (int)typingIndex;
            if (targetVisible <= visibleIndex)
            {
                return;
            }

            var characterCount = targetText.textInfo.characterCount;
            var changed = false;

            for (var i = lastIndex + 1; i < characterCount && visibleIndex < targetVisible; i++)
            {
                lastIndex = i;
                changed = true;

                if (SetSingleCharacterAlpha(i, 255))
                {
                    visibleIndex++;
                }
            }

            if (changed)
            {
                targetText.UpdateVertexData();
            }

            if (visibleIndex < visibleCount)
            {
                return;
            }

            if (loopMethod == LoopMethod.Once)
            {
                isTyping = false;
            }
            else
            {
                typingIndex = 0;
                visibleIndex = 0;
                lastIndex = -1;
                SetAllCharacterAlpha(0);
            }
        }

        public void Play(string txt)
        {
            if (targetText == null)
            {
                return;
            }

            PlayInternal(txt);
        }

        private void PlayInternal(string txt)
        {
            typingIndex = 0;
            lastIndex = -1;
            visibleIndex = 0;
            targetText.text = txt;

            visibleCount = SetAllCharacterAlpha(0);
            isTyping = visibleCount > 0;
        }

        private int SetAllCharacterAlpha(byte alpha)
        {
            targetText.ForceMeshUpdate();
            var count = 0;
            for (var i = 0; i < targetText.textInfo.characterCount; i++)
            {
                if (SetSingleCharacterAlpha(i, alpha))
                {
                    count++;
                }
            }

            targetText.UpdateVertexData();
            return count;
        }

        private bool SetSingleCharacterAlpha(int index, byte alpha)
        {
            var character = targetText.textInfo.characterInfo[index];
            if (!character.isVisible)
            {
                return false;
            }
            
            var matIndex = character.materialReferenceIndex;
            var vertexIndex = character.vertexIndex;
            for (var i = 0; i < 4; i++)
            {
                targetText.textInfo.meshInfo[matIndex].colors32[vertexIndex + i].a = alpha;
            }

            return true;
        }
    }
}
