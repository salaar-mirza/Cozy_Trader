using UnityEngine;
using Modules.Audio;
using Core.Data;

namespace Core.Services
{
    public class AudioService : MonoBehaviour, IService
    {
        [Header("Sources")]
        [SerializeField] private AudioSource _musicSource;
        [SerializeField] private AudioSource _sfxSource;

        [Header("Config")]
        [SerializeField] private AudioConfigSO _config;

        public void PlayMusic(SoundID id)
        {
            Debug.Log($"[AudioService] Trying to play: {id}"); // Debugging
            var data = _config.GetData(id);
            if (data == null || data.Clip == null) return;

            if (_musicSource.clip == data.Clip) return; // Already playing

            _musicSource.clip = data.Clip;
            _musicSource.volume = data.Volume;
            _musicSource.loop = true;
            _musicSource.Play();
        }

        public void PlaySFX(SoundID id)
        {
            var data = _config.GetData(id);
            if (data == null || data.Clip == null) return;

            // Create a temp source if needed for overlapping sounds, 
            // but for now OneShot on a shared source is usually fine for UI/Gameplay
            float pitch = 1f + Random.Range(-data.PitchRandomness, data.PitchRandomness);
            _sfxSource.pitch = pitch;
            _sfxSource.PlayOneShot(data.Clip, data.Volume);
            _sfxSource.pitch = 1f; // Reset
        }

        // Optional: Methods to toggle mute, change global volume, etc.
        public void SetMusicVolume(float volume) => _musicSource.volume = volume;
    }
}