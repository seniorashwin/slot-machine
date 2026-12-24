using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SlotMachine
{
    /// <summary>
    /// Clickable lever (New Input System only): clicking the lever (mouse
    /// position tested against this GameObject's Collider2D) or pressing Space
    /// starts a spin and plays a short pull animation (down sprite shown
    /// briefly, then back up). Renderers are toggled via .enabled, never
    /// SetActive, so the lever stays clickable while pulled.
    /// </summary>
    public class LeverHandle : MonoBehaviour
    {
        [SerializeField] private SlotMachineController controller;
        [SerializeField] private SpriteRenderer leverUp;
        [SerializeField] private SpriteRenderer leverDown;
        [SerializeField] private float pullDuration = 0.3f;

        private bool _isPulling;
        private Collider2D _collider;
        private Camera _camera;

        private void Awake()
        {
            _collider = GetComponent<Collider2D>();
            _camera = Camera.main;
            if (controller == null || leverUp == null || leverDown == null || _collider == null || _camera == null)
            {
                Debug.LogError($"{name}: LeverHandle is not wired correctly (controller, leverUp, leverDown, Collider2D, Main Camera required).", this);
                enabled = false;
            }
        }

        // New Input System only: Space always pulls; mouse pulls only when the
        // click lands on this lever's collider.
        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                TryPull();
                return;
            }

            if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame) return;
            Vector3 worldPoint = _camera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            if (Physics2D.OverlapPoint(worldPoint) == _collider) TryPull();
        }

        private void TryPull()
        {
            if (_isPulling || !controller.TrySpin()) return;
            StartCoroutine(PullRoutine());
        }

        private IEnumerator PullRoutine()
        {
            _isPulling = true;
            leverUp.enabled = false;
            leverDown.enabled = true;
            yield return new WaitForSeconds(pullDuration);
            leverUp.enabled = true;
            leverDown.enabled = false;
            _isPulling = false;
        }
    }
}
