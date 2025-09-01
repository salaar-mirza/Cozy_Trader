using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Clips")]
    public AudioClip bgMusic;
    public AudioClip clickSfx;
    public AudioClip successSfx;
    public AudioClip failureSfx;

    [Header("Volumes")]
    [Range(0f, 1f)] public float musicVolume = 0.5f;
    [Range(0f, 1f)] public float sfxVolume = 1f;

    private void Awake()
    {
        if (musicSource != null)
        {
            musicSource.loop = true;
            musicSource.volume = musicVolume;
            if (bgMusic != null) musicSource.clip = bgMusic;
        }
        if (sfxSource != null) sfxSource.volume = sfxVolume;
    }

    public void PlayMusic()
    {
        if (musicSource == null || bgMusic == null) return;
        if (musicSource.clip != bgMusic) musicSource.clip = bgMusic;
        if (!musicSource.isPlaying) musicSource.Play();
    }

    public void StopMusic()
    {
        if (musicSource == null) return;
        musicSource.Stop();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource == null || clip == null) return;
        sfxSource.PlayOneShot(clip, sfxVolume);
    }

    public void PlayClick() => PlaySFX(clickSfx);
    public void PlaySuccess() => PlaySFX(successSfx);
    public void PlayFailure() => PlaySFX(failureSfx);
}