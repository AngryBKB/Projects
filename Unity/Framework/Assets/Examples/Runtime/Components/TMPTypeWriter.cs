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

            var maxIndex  = targetText.textInfo.characterCount - 1;
            var index = (int)typingIndex;
            if (lastIndex != index)
            {
                for (var i = lastIndex + 1; i <= index && i <= maxIndex; i++)
                {
                    if (!SetSingleCharacterAlpha(i, 255))
                    {
                        typingIndex += 1;
                    }
                }
                
                targetText.UpdateVertexData();

                lastIndex = index;
                if (loopMethod == LoopMethod.Once)
                {
                    if (lastIndex >= maxIndex)
                    {
                        isTyping = false;
                    }
                }
                else if (loopMethod == LoopMethod.Loop)
                {
                    if (lastIndex > maxIndex)
                    {
                        typingIndex = 0;
                        lastIndex = -1;
                        SetAllCharacterAlpha(0);
                    }
                }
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
            isTyping = true;
            lastIndex = -1;
            targetText.text = txt;

            SetAllCharacterAlpha(0);
        }

        private void SetAllCharacterAlpha(byte alpha)
        {
            targetText.ForceMeshUpdate();
            for (var i = 0; i < targetText.textInfo.characterCount; i++)
            {
                SetSingleCharacterAlpha(i, alpha);
            }

            targetText.UpdateVertexData();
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