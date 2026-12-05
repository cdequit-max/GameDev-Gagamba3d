using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Project.Audio
{
    public class GameAudioManager : MonoBehaviour
    {
        public static GameAudioManager Instance { get; private set; }

        [Header("Volumes")]
        [SerializeField] private float musicVolume = 0.22f;
        [SerializeField] private float sfxVolume = 0.55f;

        private AudioSource _musicSource;
        private AudioSource _sfxSource;
        private AudioSource _voiceSource;

        private AudioClip _exploreMusic;
        private AudioClip _duelMusic;
        private AudioClip _uiClickClip;
        private AudioClip _pinchGoodClip;
        private AudioClip _pinchCritClip;
        private AudioClip _biteClip;
        private AudioClip _tameSuccessClip;
        private AudioClip _strikeClip;
        private AudioClip _sapotClip;
        private AudioClip _kapitClip;
        private AudioClip _victoryClip;
        private AudioClip _defeatClip;
        private AudioClip _levelUpClip;
        private AudioClip _thunderClip;
        private AudioClip[] _voiceSyllables;

        private bool _isMuted;
        private readonly HashSet<Button> _hookedButtons = new HashSet<Button>();
        private float _buttonScanTimer;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            _musicSource = gameObject.AddComponent<AudioSource>();
            _musicSource.loop = true;
            _musicSource.volume = musicVolume;
            _musicSource.playOnAwake = false;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.loop = false;
            _sfxSource.volume = sfxVolume;
            _sfxSource.playOnAwake = false;

            _voiceSource = gameObject.AddComponent<AudioSource>();
            _voiceSource.loop = false;
            _voiceSource.volume = 1f;
            _voiceSource.playOnAwake = false;

            BuildClips();
        }

        private void Start()
        {
            PlayExploreMusic();
            HookAllUiButtons();
        }

        private void Update()
        {
            _buttonScanTimer -= Time.unscaledDeltaTime;
            if (_buttonScanTimer <= 0f)
            {
                _buttonScanTimer = 1.2f;
                HookAllUiButtons();
            }

            Keyboard kb = Keyboard.current;
            if (kb != null && kb.nKey.wasPressedThisFrame)
            {
                _isMuted = !_isMuted;
                _musicSource.mute = _isMuted;
                _sfxSource.mute = _isMuted;
                if (_voiceSource != null) _voiceSource.mute = _isMuted;
            }
        }

        private void HookAllUiButtons()
        {
            Button[] buttons = Object.FindObjectsByType<Button>(FindObjectsInactive.Include);
            for (int i = 0; i < buttons.Length; i++)
            {
                Button btn = buttons[i];
                if (btn == null) continue;
                if (_hookedButtons.Add(btn))
                {
                    btn.onClick.AddListener(PlayUiClick);
                }
            }
        }

        public void PlayExploreMusic()
        {
            if (_musicSource == null || _exploreMusic == null) return;
            if (_musicSource.clip == _exploreMusic && _musicSource.isPlaying) return;
            _musicSource.clip = _exploreMusic;
            _musicSource.volume = musicVolume;
            _musicSource.Play();
        }

        public void PlayDuelMusic()
        {
            if (_musicSource == null || _duelMusic == null) return;
            if (_musicSource.clip == _duelMusic && _musicSource.isPlaying) return;
            _musicSource.clip = _duelMusic;
            _musicSource.volume = musicVolume * 1.15f;
            _musicSource.Play();
        }

        public void PlayUiClick() => PlayOneShot(_uiClickClip, 0.95f);
        public void PlayPinch(bool critical) => PlayOneShot(critical ? _pinchCritClip : _pinchGoodClip, 0.75f);
        public void PlaySpiderBite() => PlayOneShot(_biteClip, 0.75f);
        public void PlayTameSuccess() => PlayOneShot(_tameSuccessClip, 0.85f);
        public void PlayDuelStrike() => PlayOneShot(_strikeClip, 0.8f);
        public void PlayDuelSapot() => PlayOneShot(_sapotClip, 0.75f);
        public void PlayDuelKapit() => PlayOneShot(_kapitClip, 0.75f);
        public void PlayVictory() => PlayOneShot(_victoryClip, 0.85f);
        public void PlayDefeat() => PlayOneShot(_defeatClip, 0.8f);
        public void PlayLevelUp() => PlayOneShot(_levelUpClip, 0.9f);
        public void PlayKingSpawn() => PlayOneShot(_victoryClip, 0.9f);
        public void PlayThunder() => PlayOneShot(_thunderClip, 0.62f);

        public void PlayNpcVoiceSyllable(float basePitch = 1f, float volumeScale = 1f)
        {
            if (_isMuted || _voiceSource == null || _voiceSyllables == null || _voiceSyllables.Length == 0) return;
            AudioClip clip = _voiceSyllables[Random.Range(0, _voiceSyllables.Length)];
            _voiceSource.pitch = Mathf.Clamp(basePitch * Random.Range(0.92f, 1.09f), 0.72f, 1.45f);
            _voiceSource.PlayOneShot(clip, Mathf.Clamp01(sfxVolume * 1.15f * volumeScale));
        }

        private void PlayOneShot(AudioClip clip, float scale)
        {
            if (_isMuted || _sfxSource == null || clip == null) return;
            _sfxSource.PlayOneShot(clip, sfxVolume * scale);
        }

        private void BuildClips()
        {
            // Warm pentatonic exploration marimba loop (8 seconds)
            float[] exploreNotes = { 261.63f, 329.63f, 392.00f, 523.25f, 440.00f, 392.00f, 329.63f, 293.66f,
                                     261.63f, 329.63f, 392.00f, 440.00f, 523.25f, 440.00f, 392.00f, 329.63f };
            _exploreMusic = CreateMelodyClip("BGM_Explore", exploreNotes, 0.5f, 0.25f, false);

            // Energetic duel percussion/pluck loop (4 seconds)
            float[] duelNotes = { 220f, 220f, 261.63f, 329.63f, 293.66f, 261.63f, 220f, 196f,
                                  220f, 261.63f, 329.63f, 392.00f, 329.63f, 293.66f, 261.63f, 246.94f };
            _duelMusic = CreateMelodyClip("BGM_Duel", duelNotes, 0.25f, 0.35f, true);

            _uiClickClip = CreateToneClip("SFX_Click", 760f, 480f, 0.055f, 0.78f, false);
            _pinchGoodClip = CreateToneClip("SFX_Pinch", 440f, 660f, 0.11f, 0.7f, false);
            _voiceSyllables = new[]
            {
                CreateVoiceSyllableClip("Voice_A", 165f, 195f, 0.075f),
                CreateVoiceSyllableClip("Voice_E", 190f, 170f, 0.070f),
                CreateVoiceSyllableClip("Voice_O", 150f, 140f, 0.085f),
                CreateVoiceSyllableClip("Voice_I", 210f, 225f, 0.065f)
            };
            _pinchCritClip = CreateChordClip("SFX_PinchCrit", new[] { 587.33f, 880f, 1174.66f }, 0.06f, 0.18f);
            _biteClip = CreateToneClip("SFX_Bite", 190f, 75f, 0.16f, 0.8f, true);
            _tameSuccessClip = CreateChordClip("SFX_Tame", new[] { 523.25f, 659.25f, 783.99f, 1046.50f }, 0.07f, 0.26f);
            _strikeClip = CreateToneClip("SFX_Strike", 240f, 80f, 0.14f, 0.85f, true);
            _sapotClip = CreateToneClip("SFX_Sapot", 780f, 420f, 0.16f, 0.6f, false);
            _kapitClip = CreateToneClip("SFX_Kapit", 392f, 587.33f, 0.15f, 0.65f, false);
            _victoryClip = CreateChordClip("SFX_Victory", new[] { 523.25f, 659.25f, 783.99f, 1046.50f, 1318.51f }, 0.08f, 0.32f);
            _defeatClip = CreateChordClip("SFX_Defeat", new[] { 329.63f, 293.66f, 261.63f, 196.00f }, 0.11f, 0.28f);
            _levelUpClip = CreateChordClip("SFX_LevelUp", new[] { 440f, 554.37f, 659.25f, 880f }, 0.07f, 0.30f);
            _thunderClip = CreateThunderClip("SFX_Thunder", 1.75f);
        }

        private static AudioClip CreateMelodyClip(string name, float[] notes, float noteDur, float amp, bool rhythmic)
        {
            const int sr = 22050;
            int totalSamples = Mathf.RoundToInt(notes.Length * noteDur * sr);
            float[] data = new float[totalSamples];

            for (int n = 0; n < notes.Length; n++)
            {
                float freq = notes[n];
                int start = Mathf.RoundToInt(n * noteDur * sr);
                int len = Mathf.RoundToInt(noteDur * sr);
                for (int i = 0; i < len && start + i < totalSamples; i++)
                {
                    float t = (float)i / sr;
                    float env = Mathf.Exp(-t * (rhythmic ? 9f : 4.5f)) * Mathf.Clamp01(t * 45f);
                    float wave = Mathf.Sin(2f * Mathf.PI * freq * t) * 0.7f + Mathf.Sin(2f * Mathf.PI * freq * 0.5f * t) * 0.3f;
                    if (rhythmic && i % 2 == 0) wave += Mathf.Sin(2f * Mathf.PI * 110f * t) * Mathf.Exp(-t * 24f) * 0.35f;
                    data[start + i] = wave * env * amp;
                }
            }

            AudioClip clip = AudioClip.Create(name, totalSamples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateToneClip(string name, float fStart, float fEnd, float duration, float amp, bool gritty)
        {
            const int sr = 22050;
            int samples = Mathf.RoundToInt(duration * sr);
            float[] data = new float[samples];
            float phase = 0f;

            for (int i = 0; i < samples; i++)
            {
                float u = (float)i / samples;
                float freq = Mathf.Lerp(fStart, fEnd, u);
                phase += 2f * Mathf.PI * freq / sr;
                float env = (1f - u) * Mathf.Clamp01(u * 25f);
                float wave = Mathf.Sin(phase);
                if (gritty) wave = Mathf.Clamp(wave * 1.6f, -1f, 1f);
                data[i] = wave * env * amp;
            }

            AudioClip clip = AudioClip.Create(name, samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateVoiceSyllableClip(string name, float fStart, float fEnd, float duration)
        {
            const int sr = 22050;
            int samples = Mathf.RoundToInt(duration * sr);
            float[] data = new float[samples];
            float p1 = 0f;
            float p2 = 0f;
            for (int i = 0; i < samples; i++)
            {
                float u = (float)i / samples;
                float f = Mathf.Lerp(fStart, fEnd, u);
                p1 += 2f * Mathf.PI * f / sr;
                p2 += 2f * Mathf.PI * (f * 2.02f) / sr;
                float env = Mathf.Sin(u * Mathf.PI);
                float wave = Mathf.Sin(p1) * 0.7f + Mathf.Sin(p2) * 0.25f + Mathf.Sin(p1 * 3f) * 0.08f;
                data[i] = wave * env * 0.80f;
            }
            AudioClip clip = AudioClip.Create(name, samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateChordClip(string name, float[] freqs, float stepDelay, float noteDur)
        {
            const int sr = 22050;
            float totalDur = freqs.Length * stepDelay + noteDur;
            int samples = Mathf.RoundToInt(totalDur * sr);
            float[] data = new float[samples];

            for (int n = 0; n < freqs.Length; n++)
            {
                int start = Mathf.RoundToInt(n * stepDelay * sr);
                int len = Mathf.RoundToInt(noteDur * sr);
                float freq = freqs[n];
                for (int i = 0; i < len && start + i < samples; i++)
                {
                    float t = (float)i / sr;
                    float env = Mathf.Exp(-t * 6f) * Mathf.Clamp01(t * 50f);
                    data[start + i] += Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.35f;
                }
            }

            AudioClip clip = AudioClip.Create(name, samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateThunderClip(string name, float duration)
        {
            const int sr = 22050;
            int samples = Mathf.RoundToInt(duration * sr);
            float[] data = new float[samples];
            float lp1 = 0f;
            float lp2 = 0f;
            float prevSeed = 0.42f;
            for (int i = 0; i < samples; i++)
            {
                float u = (float)i / samples;
                float t = (float)i / sr;
                prevSeed = Mathf.Repeat(prevSeed * 17.31f + 0.618f, 1f);
                float white = prevSeed * 2f - 1f;
                lp1 = Mathf.Lerp(lp1, white, 0.035f);
                lp2 = Mathf.Lerp(lp2, lp1, 0.06f);
                float rumble = Mathf.Sin(2f * Mathf.PI * 52f * t) * 0.25f + lp2 * 2.4f;
                float env = Mathf.Clamp01(u * 14f) * Mathf.Exp(-u * 2.4f);
                data[i] = Mathf.Clamp(rumble * env * 0.65f, -0.95f, 0.95f);
            }

            AudioClip clip = AudioClip.Create(name, samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
