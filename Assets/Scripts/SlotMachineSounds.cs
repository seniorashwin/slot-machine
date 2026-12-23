using System;
using UnityEngine;

namespace SlotMachine
{
    /// <summary>
    /// Procedural sound effects generated in code (no audio files needed):
    /// lever click, reel-stop thock and a win arpeggio. Clips are synthesized
    /// once in Awake; playback is via PlayOneShot on the assigned AudioSource.
    /// </summary>
    public class SlotMachineSounds : MonoBehaviour
    {
        private const int SampleRate = 44100;
        private static readonly float[] WinNotes = { 523.25f, 659.25f, 783.99f, 1046.50f }; // C5 E5 G5 C6

        [SerializeField] private AudioSource audioSource;

        private AudioClip _clickClip;
        private AudioClip _stopClip;
        private AudioClip _winClip;

        private void Awake()
        {
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
            _clickClip = CreateClip("LeverClick", 0.08f, t => (UnityEngine.Random.value * 2f - 1f) * Mathf.Exp(-t * 60f) * 0.5f);
            _stopClip = CreateClip("ReelStop", 0.14f, t =>
                (Mathf.Sin(2f * Mathf.PI * 160f * t) * 0.7f + (UnityEngine.Random.value * 2f - 1f) * 0.3f) * Mathf.Exp(-t * 25f));
            _winClip = CreateClip("Win", 0.5f, WinSample);
        }

        public void PlayLeverClick() => Play(_clickClip);
        public void PlayReelStop() => Play(_stopClip);
        public void PlayWin() => Play(_winClip);

        private void Play(AudioClip clip)
        {
            if (audioSource != null && clip != null) audioSource.PlayOneShot(clip);
        }

        // Rising arpeggio: one sine note every 0.11s, each with its own decay.
        private static float WinSample(float t)
        {
            int index = Mathf.Min((int)(t / 0.11f), WinNotes.Length - 1);
            float local = t - index * 0.11f;
            return Mathf.Sin(2f * Mathf.PI * WinNotes[index] * local) * Mathf.Exp(-local * 6f) * 0.5f;
        }

        private static AudioClip CreateClip(string name, float duration, Func<float, float> sampleAt)
        {
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[count];
            for (int i = 0; i < count; i++)
                data[i] = Mathf.Clamp(sampleAt(i / (float)SampleRate), -1f, 1f);

            AudioClip clip = AudioClip.Create(name, count, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
