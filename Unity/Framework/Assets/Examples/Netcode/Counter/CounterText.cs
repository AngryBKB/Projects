using System.Collections;
using TMPro;
using Framework.Netcode;
using UnityEngine;
using UnityEngine.UI;

namespace Examples.Netcode.Counter
{
    public class CounterText : NetworkBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI autoText;
        
        [SerializeField]
        private TextMeshProUGUI manualText;

        private readonly NetworkVariable<int> autoValue = new NetworkVariable<int>(0);
        private readonly NetworkVariable<int> manualValue = new NetworkVariable<int>(0);

        private Coroutine autoAddValueCoroutine;

        private void Start()
        {
            manualValue.onValueChanged += OnManualValueChanged;
            UpdateText(manualText, manualValue.value);

            autoValue.onValueChanged += OnAutoValueChanged;
            UpdateText(autoText, autoValue.value);
        }

        protected override void OnStartServer()
        {
            autoAddValueCoroutine = StartCoroutine(AutoAddValue());
        }

        protected override void OnStopServer()
        {
            if (autoAddValueCoroutine != null)
            {
                StopCoroutine(autoAddValueCoroutine);
                autoAddValueCoroutine = null;
            }
        }

        private IEnumerator AutoAddValue()
        {
            var wait = new WaitForSeconds(1);
            while (true)
            {
                if (!enabled)
                {
                    break;
                }

                var random = Random.Range(sbyte.MinValue, sbyte.MaxValue);
                autoValue.value += random;
                yield return wait;
            }
        }

        public void OnBtnAdd()
        {
            AddValue(1);
        }

        public void OnBtnRemove()
        {
            AddValue(-1);
        }

        [ServerRpc]
        private void AddValue(int delta)
        {
            manualValue.value += delta;
        }

        private void OnManualValueChanged(in int newValue, in int oldValue)
        {
            UpdateText(manualText, newValue);
        }
        
        private void OnAutoValueChanged(in int newValue, in int oldValue)
        {
            UpdateText(autoText, newValue);
        }

        private static void UpdateText(TextMeshProUGUI text, int value)
        {
            text.text = value.ToString();
        }
    }
}