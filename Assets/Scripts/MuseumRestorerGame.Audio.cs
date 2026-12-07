using UnityEngine;

public partial class MuseumRestorerGame : MonoBehaviour
{
    private void InitializeAudio()
    {
        AudioClip background = Resources.Load<AudioClip>("Audio/MuseumBackground");
        AudioClip fireworks = Resources.Load<AudioClip>("Audio/FireworkBurst");

        GameObject musicObject = new GameObject("MuseumBackgroundMusic");
        musicObject.transform.SetParent(transform, false);
        musicAudioSource = musicObject.AddComponent<AudioSource>();
        musicAudioSource.clip = background;
        musicAudioSource.loop = true;
        musicAudioSource.playOnAwake = false;
        musicAudioSource.ignoreListenerPause = true;
        musicAudioSource.volume = 1f;
        musicAudioSource.spatialBlend = 0f;
        musicAudioSource.pitch = 1f;
        musicAudioSource.mute = false;

        effectsAudioSource = gameObject.AddComponent<AudioSource>();
        effectsAudioSource.playOnAwake = false;
        effectsAudioSource.volume = 0.7f;

        if (background == null)
            Debug.LogWarning("Museum background music was not found in Resources/Audio.");

        if (fireworks == null)
            Debug.LogWarning("Firework sound was not found in Resources/Audio.");
    }

    private void StartBackgroundMusicForLevel()
    {
        if (musicAudioSource == null || musicAudioSource.clip == null) return;
        musicAudioSource.loop = true;
        musicAudioSource.ignoreListenerPause = true;
        musicAudioSource.mute = false;
        if (!musicAudioSource.isPlaying)
        {
            musicAudioSource.Stop();
            musicAudioSource.time = 0f;
            musicAudioSource.Play();
        }
    }

    private void KeepBackgroundMusicPlaying()
    {
        if (musicAudioSource == null || musicAudioSource.clip == null) return;
        musicAudioSource.loop = true;
        musicAudioSource.ignoreListenerPause = true;
        bool shouldPlay = screen == 7 || screen == 2 || (screen == 3 && isPaused);
        if (shouldPlay)
        {
            if (!musicAudioSource.isPlaying)
            {
                musicAudioSource.Stop();
                musicAudioSource.time = 0f;
                musicAudioSource.Play();
            }
        }
        else if (musicAudioSource.isPlaying)
        {
            musicAudioSource.Stop();
        }
    }
}
