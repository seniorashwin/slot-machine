using TMPro;
using UnityEngine;

namespace SlotMachine
{
    /// <summary>
    /// Binds HUD text to the controller: coin balance updates on every
    /// bet/payout, and the message line announces each spin's result.
    /// </summary>
    public class SlotMachineUI : MonoBehaviour
    {
        [SerializeField] private SlotMachineController controller;
        [SerializeField] private TMP_Text balanceText;
        [SerializeField] private TMP_Text betText;
        [SerializeField] private TMP_Text messageText; // optional

        private static readonly Color WinColor = new Color(1f, 0.79f, 0.24f);   // gold
        private static readonly Color LoseColor = new Color(0.9f, 0.9f, 0.95f); // soft white
        private static readonly Color EmptyColor = new Color(1f, 0.45f, 0.3f);  // orange-red

        private void Awake()
        {
            if (controller == null || balanceText == null || betText == null)
            {
                Debug.LogError($"{name}: SlotMachineUI refs not assigned (controller, balanceText, betText).", this);
                enabled = false;
                return;
            }
            controller.OnBalanceChanged += HandleBalanceChanged;
            controller.OnSpinResult += HandleSpinResult;
            controller.OnOutOfFunds += HandleOutOfFunds;
            balanceText.text = $"Coins: {controller.Balance}";
            betText.text = $"Bet: {controller.CurrentBet}";
            if (messageText != null) messageText.text = "Pull the lever!";
        }

        private void OnDestroy()
        {
            if (controller == null) return;
            controller.OnBalanceChanged -= HandleBalanceChanged;
            controller.OnSpinResult -= HandleSpinResult;
            controller.OnOutOfFunds -= HandleOutOfFunds;
        }

        private void HandleOutOfFunds()
        {
            if (messageText == null) return;
            messageText.color = EmptyColor;
            messageText.text = $"Out of coins! Balance reset to {controller.Balance}.";
        }

        private void HandleBalanceChanged(int balance) => balanceText.text = $"Coins: {balance}";

        private void HandleSpinResult(SlotSymbol[] symbols, bool isWin, int payout)
        {
            if (messageText == null) return;
            messageText.color = isWin ? WinColor : LoseColor;
            messageText.text = isWin
                ? $"YOU WIN! Three {symbols[0]}s: +{payout} coins"
                : "No win — pull again!";
        }
    }
}
