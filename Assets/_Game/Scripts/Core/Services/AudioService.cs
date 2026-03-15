using UnityEngine;
using Modules.Audio;
using Core.Data;

namespace Core.Services
{
    public class AudioService : MonoBehaviour, IService
    {
        // --- Serialized Fields ---
        [Header("Sources")]
        [SerializeField] private AudioSource _musicSource;
        [SerializeField] private AudioSource _sfxSource;

        [Header("Config")]
        [SerializeField] private AudioConfigSO _config;

        // --- Public Methods ---
        public void PlayMusic(SoundID id)
        {
            var data = _config.GetData(id);
            if (data == null || data.Clip == null) return;

            if (_musicSource.clip == data.Clip) return; 

            _musicSource.clip = data.Clip;
            _musicSource.volume = data.Volume;
            _musicSource.loop = true;
            _musicSource.Play();
        }

        public void PlaySFX(SoundID id)
        {
            var data = _config.GetData(id);
            if (data == null || data.Clip == null) return;

            float pitch = 1f + Random.Range(-data.PitchRandomness, data.PitchRandomness);
            _sfxSource.pitch = pitch;
            _sfxSource.PlayOneShot(data.Clip, data.Volume);
            _sfxSource.pitch = 1f; 
        }

        public void SetMusicVolume(float volume) => _musicSource.volume = volume;
    }
}