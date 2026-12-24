using UnityEngine;

/// <summary>
/// Plays the background music and the sound effects.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioClip music;
    [SerializeField] private AudioClip catchSound;
    [SerializeField] private AudioClip hurtSound;
    [SerializeField] private AudioClip gameOverSound;
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.4f;

    private AudioSource musicSource;
    private AudioSource effectsSource;

    private void Awake()
    {
        Instance = this;

        // Two sources, so stopping the music never cuts a sound effect.
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = music;
        musicSource.loop = true;
        musicSource.volume = musicVolume;
        musicSource.Play();

        effectsSource = gameObject.AddComponent<AudioSource>();
    }

    public void PlayCatch() => effectsSource.PlayOneShot(catchSound);

    public void PlayHurt() => effectsSource.PlayOneShot(hurtSound);

    public void PlayGameOver()
    {
        musicSource.Stop();
        effectsSource.PlayOneShot(gameOverSound);
    }
}