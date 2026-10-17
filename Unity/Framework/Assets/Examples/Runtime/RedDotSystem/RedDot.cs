using Framework.Core;
using Framework.GameplayTags;
using Framework.Logger;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class RedDot : MonoBehaviour
    {
        [SerializeField]
        private GameplayTag redTag;

        [SerializeField]
        private GameObject img;

        [SerializeField]
        private Text text;

        private RedDotNode redDotNode;
        private int lastValue;

        private void Awake()
        {
            if (!RedDotSystem.Instance.TryFindRedDotNode(redTag, out redDotNode))
            {
                Log.ErrorFormat("can not find RedDotNode: {0}", redTag.ToString());
            }
        }

        private void OnEnable()
        {
            if (redDotNode != null)
            {
                redDotNode.onValueChanged += OnValueChanged;
                var value = redDotNode.GetValue();
                lastValue = value > 0 ? 0 : 1;
                OnValueChanged(value);
            }
            else
            {
                img.SetActive(false);
                text.gameObject.SetActive(false);
            }
        }

        private void OnValueChanged(int value)
        {
            if (value > 0)
            {
                if (lastValue <= 0)
                {
                    img.SetActive(true);
                    text.gameObject.SetActive(true);
                }

                text.text = value > 1 ? StringUtility.ToString(value) : "";
            }
            else if (lastValue > 0)
            {
                img.SetActive(false);
                text.gameObject.SetActive(false);
            }

            lastValue = value;
        }

        private void OnDisable()
        {
            if (redDotNode != null)
            {
                redDotNode.onValueChanged -= OnValueChanged;
            }
        }
    }
}
