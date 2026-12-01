
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Музика")]
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip battleMusic;

    [Header("Інтерфейс")]
    [SerializeField] private AudioClip buttonClick;

    [Header("Атаки юнітів")]
    [SerializeField] private AudioClip swordAttack;
    [SerializeField] private AudioClip arrowAttack;
    [SerializeField] private AudioClip phoenixAttack;
    [SerializeField] private AudioClip oniAttack;

    [Header("Вежі")]
    [SerializeField] private AudioClip towerShot;
    [SerializeField] private AudioClip towerDestroy;

    [Header("Закляття")]
    [SerializeField] private AudioClip fireball;
    [SerializeField] private AudioClip healing;

    [Header("Результат матчу")]
    [SerializeField] private AudioClip victory;
    [SerializeField] private AudioClip defeat;

    [Header("Гучність")]
    [Range(0f, 1f)]
    [SerializeField] private float musicVolume = 0.3f;

    [Range(0f, 1f)]
    [SerializeField] private float effectsVolume = 0.6f;

    private AudioSource musicSource;
    private AudioSource effectsSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        // Джерело музики
        musicSource = gameObject.AddComponent<AudioSource>();

        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.spatialBlend = 0f;
        musicSource.volume = musicVolume;

        // Джерело звукових ефектів
        effectsSource = gameObject.AddComponent<AudioSource>();

        effectsSource.loop = false;
        effectsSource.playOnAwake = false;
        effectsSource.spatialBlend = 0f;
        effectsSource.volume = effectsVolume;

        AudioListener.volume =
            PlayerPrefs.GetFloat("MasterVolume", 1f);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        UpdateMusic(SceneManager.GetActiveScene().name);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }

    private void OnSceneLoaded(
        Scene scene,
        LoadSceneMode mode)
    {
        effectsSource.Stop();
        UpdateMusic(scene.name);
    }

    private void UpdateMusic(string sceneName)
    {
        if (sceneName == "MainMenu")
        {
            PlayMusic(menuMusic);
        }
        else if (sceneName == "Battle_Scene")
        {
            PlayMusic(battleMusic);
        }
        else
        {
            StopMusic();
        }
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null)
        {
            StopMusic();
            return;
        }

        if (musicSource.clip == clip &&
            musicSource.isPlaying)
        {
            return;
        }

        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip == null)
            return;

        effectsSource.PlayOneShot(clip);
    }

    public void PlayButtonClick()
    {
        PlaySound(buttonClick);
    }

    public void PlaySwordAttack()
    {
        PlaySound(swordAttack);
    }

    public void PlayArrowAttack()
    {
        PlaySound(arrowAttack);
    }

    public void PlayPhoenixAttack()
    {
        PlaySound(phoenixAttack);
    }

    public void PlayOniAttack()
    {
        PlaySound(oniAttack);
    }

    public void PlayTowerShot()
    {
        PlaySound(towerShot);
    }

    public void PlayTowerDestroy()
    {
        PlaySound(towerDestroy);
    }

    public void PlayFireball()
    {
        PlaySound(fireball);
    }

    public void PlayHealing()
    {
        PlaySound(healing);
    }

    public void PlayVictory()
    {
        StopMusic();
        PlaySound(victory);
    }

    public void PlayDefeat()
    {
        StopMusic();
        PlaySound(defeat);
    }

    public void SetMasterVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);

        AudioListener.volume = volume;

        PlayerPrefs.SetFloat("MasterVolume", volume);
        PlayerPrefs.Save();
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        musicSource.volume = musicVolume;
    }

    public void SetEffectsVolume(float volume)
    {
        effectsVolume = Mathf.Clamp01(volume);
        effectsSource.volume = effectsVolume;
    }
}
