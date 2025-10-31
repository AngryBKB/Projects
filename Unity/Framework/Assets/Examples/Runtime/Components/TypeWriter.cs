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
            var index = (int)typingIndex * 4;
            for (var i = 0; i < vertCount; i++)
            {
                var vertex = new UIVertex();
                vh.PopulateUIVertex(ref vertex, i);

                var color = vertex.color;
                color.a = i < index ? (byte)255 : (byte)0;
                vertex.color = color;
                vh.SetUIVertex(vertex, i);
            }
            
            if (loopMethod == LoopMethod.Once)
            {
                if (index >= vertCount)
                {
                    isTyping = false;
                }
            }
            else if (loopMethod == LoopMethod.Loop)
            {
                if (index > vertCount)
                {
                    typingIndex = 0;
                }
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
        }
    }
}