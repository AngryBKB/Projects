using Examples.Lockstep;
using Framework.Core;
using UnityEngine;
using Framework.Core.Game;

namespace Examples
{
    public class LockstepLoadingItem : MonoBehaviour
    {
        public XTextMeshProUGUI nameTxt;
        public XTextMeshProUGUI percentTxt;
        public float valueSpeed = 5;

        private float currValue;
        private float targetValue;

        public void Init(in GamePlayerData data)
        {
            nameTxt.text = data.name;
            UpdateValue(data);
        }

        public void UpdateValue(in GamePlayerData data)
        {
            targetValue = data.loadingPercent;
        }

        private void Update()
        {
            if (Mathf.Approximately(currValue, targetValue))
            {
                return;
            }

            currValue += Time.deltaTime * valueSpeed;
            if (currValue > targetValue)
            {
                currValue = targetValue;
            }
            
            percentTxt.text = StringUtility.Format("{0:F1}%", currValue * 100);
        }
    }
}