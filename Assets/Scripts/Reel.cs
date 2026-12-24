using System;
using System.Collections;
using UnityEngine;

namespace SlotMachine
{
    /// <summary>
    /// One reel: shows 3 symbols (top/middle/bottom) and spins by cycling
    /// sprites with a decelerating tick rate, stopping on a target symbol.
    /// Symbol sprites must be assigned in enum order: Cherry, Bell, Bar, Seven.
    /// </summary>
    public class Reel : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer[] visibleSlots = new SpriteRenderer[3]; // 0=top, 1=center(payline), 2=bottom
        [SerializeField] private Sprite[] symbolSprites = new Sprite[4];

        [SerializeField] private float spinDuration = 1.2f;
        [SerializeField] private float popDuration = 0.18f;
        [SerializeField] private float popScale = 1.18f;

        public SlotSymbol CurrentSymbol { get; private set; }
        public bool IsSpinning { get; private set; }

        /// <summary>Fired once when the reel has stopped on <paramref name="target"/>.</summary>
        public event Action<SlotSymbol> OnStopped;

        private int _centerIndex; // enum index currently shown in the center slot
        private Coroutine _pulseRoutine;

        // All symbols are shown at this world height so they align cleanly in the
        // window (BAR's sprite is a wide 96x32 slice and would otherwise look squished).
        private const float SymbolDisplayHeight = 0.62f;
        private float[] _slotScaleX = { 0.65f, 0.65f, 0.65f };

        private void Awake()
        {
            if (visibleSlots.Length < 3 || symbolSprites.Length < 4
                || Array.Exists(visibleSlots, s => s == null)
                || Array.Exists(symbolSprites, s => s == null))
            {
                Debug.LogError($"{name}: Reel is not wired correctly (needs 3 visible slots + 4 symbol sprites).", this);
                return;
            }
            for (int i = 0; i < visibleSlots.Length; i++)
                _slotScaleX[i] = visibleSlots[i].transform.localScale.x;
            SetSymbol(SlotSymbol.Cherry);
        }

        /// <summary>Instantly show <paramref name="symbol"/> in the center slot (no animation).</summary>
        public void SetSymbol(SlotSymbol symbol)
        {
            _centerIndex = (int)symbol;
            CurrentSymbol = symbol;
            RefreshVisibleSlots();
        }

        /// <summary>Spin with deceleration and stop on <paramref name="target"/>.
        /// Pass a custom <paramref name="duration"/> for anticipation spins (&lt;=0 uses spinDuration).</summary>
        public void Spin(SlotSymbol target, float duration = -1f)
        {
            if (IsSpinning) return;
            SetPulse(false);
            StartCoroutine(SpinRoutine(target, duration > 0f ? duration : spinDuration));
        }

        /// <summary>Start/stop the winning-symbol pulse on the center slot (scale oscillation).</summary>
        public void SetPulse(bool on)
        {
            if (visibleSlots.Length < 2 || visibleSlots[1] == null || visibleSlots[1].sprite == null) return;
            if (on)
            {
                if (_pulseRoutine == null) _pulseRoutine = StartCoroutine(PulseRoutine());
            }
            else if (_pulseRoutine != null)
            {
                StopCoroutine(_pulseRoutine);
                _pulseRoutine = null;
                AssignSlot(1, visibleSlots[1].sprite); // restore normalized scale
            }
        }

        private IEnumerator PulseRoutine()
        {
            Transform center = visibleSlots[1].transform;
            Vector3 baseScale = center.localScale;
            float elapsed = 0f;

            while (true)
            {
                elapsed += Time.deltaTime;
                float multiplier = 1f + 0.12f * Mathf.Sin(elapsed * 8f);
                center.localScale = new Vector3(baseScale.x * multiplier, baseScale.y * multiplier, baseScale.z);
                yield return null;
            }
        }

        private IEnumerator SpinRoutine(SlotSymbol target, float duration)
        {
            IsSpinning = true;
            float elapsed = 0f;
            float tickTimer = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                tickTimer += Time.deltaTime;

                // Tick interval eases 0.05s -> 0.30s: fast blur easing into a slow crawl.
                float t = Mathf.Clamp01(elapsed / duration);
                float interval = Mathf.Lerp(0.05f, 0.30f, t * t);

                if (tickTimer >= interval)
                {
                    tickTimer = 0f;
                    _centerIndex = (_centerIndex + 1) % symbolSprites.Length;
                    RefreshVisibleSlots();
                }
                yield return null;
            }

            SetSymbol(target);
            yield return PopRoutine();
            IsSpinning = false;
            OnStopped?.Invoke(target);
        }

        // Landed symbol punches up then settles — sells the mechanical stop.
        private IEnumerator PopRoutine()
        {
            Transform center = visibleSlots[1].transform;
            Vector3 finalScale = center.localScale;
            float elapsed = 0f;

            while (elapsed < popDuration)
            {
                elapsed += Time.deltaTime;
                float multiplier = Mathf.Lerp(popScale, 1f, Mathf.Clamp01(elapsed / popDuration));
                center.localScale = new Vector3(finalScale.x * multiplier, finalScale.y * multiplier, finalScale.z);
                yield return null;
            }
            center.localScale = finalScale;
        }

        // Consecutive symbols fill top/center/bottom so a stop looks like a real reel strip.
        private void RefreshVisibleSlots()
        {
            if (visibleSlots.Length < 3 || symbolSprites.Length == 0) return;

            int count = symbolSprites.Length;
            AssignSlot(0, symbolSprites[(_centerIndex + 1) % count]);
            AssignSlot(1, symbolSprites[_centerIndex]);
            AssignSlot(2, symbolSprites[(_centerIndex - 1 + count) % count]);
        }

        // Assigns a symbol and stretches its Y scale so every symbol fills the
        // same display height regardless of its source sprite's aspect ratio.
        private void AssignSlot(int slotIndex, Sprite sprite)
        {
            SpriteRenderer slot = visibleSlots[slotIndex];
            slot.sprite = sprite;
            slot.transform.localScale = new Vector3(_slotScaleX[slotIndex], SymbolDisplayHeight / sprite.bounds.size.y, 1f);
        }
    }
}
