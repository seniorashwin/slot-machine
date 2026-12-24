using System;
using System.Collections;
using UnityEngine;

namespace SlotMachine
{
    /// <summary>
    /// Core game logic: balance, betting, RNG outcomes, staggered spins and
    /// win evaluation (all 3 reels showing the same symbol pays out).
    /// UI subscribes to events instead of reaching into this class.
    /// </summary>
    public class SlotMachineController : MonoBehaviour
    {
        private static readonly int SymbolCount = Enum.GetValues(typeof(SlotSymbol)).Length;

        [SerializeField] private Reel[] reels = new Reel[3];
        [SerializeField] private SlotMachineSounds sounds; // optional (null = silent)
        [SerializeField] private int startingBalance = 1000;
        [SerializeField] private int betAmount = 10;
        [SerializeField] private float anticipationDuration = 2.2f;

        public int Balance { get; private set; }
        public int CurrentBet => betAmount;
        public bool IsSpinning { get; private set; }

        /// <summary>Fired whenever the balance changes (bet deducted or payout added).</summary>
        public event Action<int> OnBalanceChanged;

        /// <summary>Fired when a spin is attempted with insufficient balance (balance auto-resets to starting amount).</summary>
        public event Action OnOutOfFunds;

        /// <summary>Fired after all reels stop: final symbols, win flag, payout amount.</summary>
        public event Action<SlotSymbol[], bool, int> OnSpinResult;

        private SlotSymbol[] _targets = new SlotSymbol[3];
        private int _stoppedCount;

        private void Awake()
        {
            if (reels.Length != 3 || Array.Exists(reels, r => r == null))
            {
                Debug.LogError($"{name}: SlotMachineController requires exactly 3 reels.", this);
                enabled = false;
                return;
            }
            Balance = startingBalance;
            foreach (Reel reel in reels)
                reel.OnStopped += HandleReelStopped;
        }

        private void OnDestroy()
        {
            foreach (Reel reel in reels)
                if (reel != null) reel.OnStopped -= HandleReelStopped;
        }

        public void SetBet(int amount) => betAmount = Mathf.Max(1, amount);

        /// <summary>Returns false if already spinning or the balance cannot cover the bet.</summary>
        public bool TrySpin()
        {
            if (IsSpinning) return false;
            if (Balance < betAmount)
            {
                Balance = startingBalance;
                OnBalanceChanged?.Invoke(Balance);
                OnOutOfFunds?.Invoke();
                return false;
            }

            Balance -= betAmount;
            OnBalanceChanged?.Invoke(Balance);
            if (sounds != null) sounds.PlayLeverClick();

            // RNG: one independent uniform pick per reel (fair, unpredictable).
            for (int i = 0; i < reels.Length; i++)
                _targets[i] = (SlotSymbol)UnityEngine.Random.Range(0, SymbolCount);

            _stoppedCount = 0;
            IsSpinning = true;
            StartCoroutine(SpinReelsStaggered());
            return true;
        }

        // Reel 1 stops first, then 2, then 3 — classic left-to-right slot feel.
        // Anticipation: if the first two targets match, the last reel spins longer.
        private IEnumerator SpinReelsStaggered()
        {
            for (int i = 0; i < reels.Length; i++)
            {
                float duration = i == reels.Length - 1 && _targets[0] == _targets[1]
                    ? anticipationDuration
                    : -1f;
                reels[i].Spin(_targets[i], duration);
                if (i < reels.Length - 1)
                    yield return new WaitForSeconds(0.3f);
            }
        }

        private void HandleReelStopped(SlotSymbol _)
        {
            if (sounds != null) sounds.PlayReelStop();
            if (++_stoppedCount < reels.Length) return;

            IsSpinning = false;
            bool isWin = _targets[0] == _targets[1] && _targets[1] == _targets[2];
            int payout = isWin ? betAmount * _targets[0].GetPayoutMultiplier() : 0;

            if (payout > 0)
            {
                Balance += payout;
                OnBalanceChanged?.Invoke(Balance);
            }

            foreach (Reel reel in reels) reel.SetPulse(isWin);
            if (isWin && sounds != null) sounds.PlayWin();

            OnSpinResult?.Invoke((SlotSymbol[])_targets.Clone(), isWin, payout);
        }
    }
}
