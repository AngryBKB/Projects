using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class TypeWriter : BaseMeshEffect
    {
        [SerializeField]
        private float typingSpeed = 5;
        
        [SerializeField]
        private bool playOnAwake;
        
        [SerializeField]
        private LoopMethod loopMethod = LoopMethod.Once;
        
        [SerializeField]
        private Text targetText;

        private bool isTyping;
        private float typingIndex;
        private int lastIndex;
        private int visibleCharacterCount;

        protected override void Awake()
        {
            base.Awake();
            if (targetText == null)
            {
                targetText = GetComponent<Text>();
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

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive())
            {
                return;
            }

            var vertCount = vh.currentVertCount;
            visibleCharacterCount = vertCount / 4;
            var revealCount = Mathf.Clamp((int)typingIndex, 0, visibleCharacterCount);
            var index = revealCount * 4;
            for (var i = 0; i < vertCount; i++)
            {
                var vertex = new UIVertex();
                vh.PopulateUIVertex(ref vertex, i);

                var color = vertex.color;
                color.a = i < index ? (byte)255 : (byte)0;
                vertex.color = color;
                vh.SetUIVertex(vertex, i);
            }
        }

        private void Update()
        {
            if (!isTyping)
            {
                return;
            }

            typingIndex += Time.deltaTime * typingSpeed;
            var index = (int)typingIndex;
            if (lastIndex != index)
            {
                lastIndex = index;
                targetText.SetVerticesDirty();
            }

            if (visibleCharacterCount <= 0 || typingIndex < visibleCharacterCount)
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
                lastIndex = -1;
                targetText.SetVerticesDirty();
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
            visibleCharacterCount = 0;
            targetText.text = txt;
            isTyping = !string.IsNullOrEmpty(txt);
        }
    }
}
