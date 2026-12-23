using TMPro;
using UnityEngine;

namespace SlotMachine
{
    /// <summary>
    /// Cycles the bet through fixed options (10 / 50 / 100) via the ◀ ▶ buttons.
    /// Bind button OnClick events to NextBet() / PreviousBet(). Bet changes are
    /// ignored while a spin is running so the payout can't be gamed mid-spin.
    /// betText is optional; when assigned it mirrors the current bet.
    /// </summary>
    public class BetSelector : MonoBehaviour
    {
        [SerializeField] private SlotMachineController controller;
        [SerializeField] private TMP_Text betText;
        [SerializeField] private int[] betOptions = { 10, 50, 100 };

        private int _index;

        private void Awake()
        {
            if (controller == null || betOptions.Length == 0)
            {
                Debug.LogError($"{name}: BetSelector refs not assigned (controller + at least one bet option).", this);
                enabled = false;
                return;
            }
            ApplyBet();
        }

        public void NextBet()
        {
            if (controller.IsSpinning) return;
            _index = (_index + 1) % betOptions.Length;
            ApplyBet();
        }

        public void PreviousBet()
        {
            if (controller.IsSpinning) return;
            _index = (_index - 1 + betOptions.Length) % betOptions.Length;
            ApplyBet();
        }

        private void ApplyBet()
        {
            controller.SetBet(betOptions[_index]);
            if (betText != null) betText.text = $"Bet: {betOptions[_index]}";
        }
    }
}
