using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class TypeWriter : BaseMeshEffect
    {
        public float typingSpeed = 2;
        public bool playOnAwake;
        public LoopMethod loopMethod = LoopMethod.Once;
        public Text targetText;

        private bool isTyping;
        private float typingIndex;

        protected override void Awake()
        {
            base.Awake();
            if (targetText == null)
            {
                targetText = GetComponent<Text>();
            }
            
            if (playOnAwake && targetText != null)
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
            var vertCount = vh.currentVertCount;
            var index = (int)typingIndex * 4;
            for (var i = 0; i < vertCount; i++)
            {
                UIVertex vertex = new UIVertex();
                vh.PopulateUIVertex(ref vertex, i);

                var color = vertex.color;
                color.a = i < index ? (byte)255 : (byte)0;
                vertex.color = color;
                vh.SetUIVertex(vertex, i);
            }

            if (index >= vertCount)
            {
                if (loopMethod == LoopMethod.Once)
                {
                    isTyping = false;
                }
                else if (loopMethod == LoopMethod.Loop)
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
            
            var _index = (int)typingIndex;
            typingIndex += Time.deltaTime * typingSpeed;
            if (_index != (int)typingIndex)
            {
                targetText.SetVerticesDirty();
            }
        }

        public void Play(string txt)
        {
            if (targetText == null)
            {
                return;
            }
            
            targetText.text = txt;
            typingIndex = 0;
            targetText.SetVerticesDirty();
            isTyping = true;
        }
    }
}