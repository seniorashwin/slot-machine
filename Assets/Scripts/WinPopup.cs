using System.Collections;
using TMPro;
using UnityEngine;

namespace SlotMachine
{
    /// <summary>
    /// Bonus feature: a popup panel appears on a win showing the payout,
    /// then auto-hides. Wire a close (✕) button's OnClick to HidePopup().
    /// </summary>
    public class WinPopup : MonoBehaviour
    {
        [SerializeField] private SlotMachineController controller;
        [SerializeField] private GameObject popupRoot;
        [SerializeField] private TMP_Text messageText; // optional
        [SerializeField] private float autoHideDelay = 2.5f;
        [SerializeField] private float showDuration = 0.25f;

        private Coroutine _hideRoutine;
        private Coroutine _showRoutine;

        private void Awake()
        {
            if (controller == null || popupRoot == null)
            {
                Debug.LogError($"{name}: WinPopup refs not assigned (controller, popupRoot).", this);
                enabled = false;
                return;
            }
            controller.OnSpinResult += HandleSpinResult;
            popupRoot.SetActive(false);
        }

        private void OnDestroy()
        {
            if (controller != null) controller.OnSpinResult -= HandleSpinResult;
        }

        /// <summary>Close button target: hides the popup immediately.</summary>
        public void HidePopup()
        {
            if (popupRoot == null) return;
            if (_hideRoutine != null) StopCoroutine(_hideRoutine);
            if (_showRoutine != null) StopCoroutine(_showRoutine);
            popupRoot.transform.localScale = Vector3.one;
            popupRoot.SetActive(false);
        }

        private void HandleSpinResult(SlotSymbol[] symbols, bool isWin, int payout)
        {
            if (!isWin) return;

            popupRoot.SetActive(true);
            if (messageText != null)
                messageText.text = $"Three {symbols[0]}s!\nYOU WIN +{payout} coins";
            if (_showRoutine != null) StopCoroutine(_showRoutine);
            _showRoutine = StartCoroutine(ShowRoutine());
            if (_hideRoutine != null) StopCoroutine(_hideRoutine);
            _hideRoutine = StartCoroutine(AutoHideRoutine());
        }

        // Panel scales in with an eased overshoot (ease-out-back) for a satisfying reveal.
        private IEnumerator ShowRoutine()
        {
            Transform root = popupRoot.transform;
            float elapsed = 0f;

            while (elapsed < showDuration)
            {
                elapsed += Time.deltaTime;
                float x = Mathf.Clamp01(elapsed / showDuration);
                float eased = 1f + 2.70158f * Mathf.Pow(x - 1f, 3f) + 1.70158f * Mathf.Pow(x - 1f, 2f);
                float scale = 0.7f + 0.3f * eased;
                root.localScale = new Vector3(scale, scale, 1f);
                yield return null;
            }
            root.localScale = Vector3.one;
        }

        private IEnumerator AutoHideRoutine()
        {
            yield return new WaitForSeconds(autoHideDelay);
            popupRoot.SetActive(false);
        }
    }
}
