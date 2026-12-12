using UnityEngine;
using UnityEngine.Audio;

public class AudioController : MonoBehaviour
{
    [SerializeField] private AudioData audioData;
    [SerializeField] private AudioMixer mainMixer;
    [SerializeField] private AudioMixerGroup musicGroup;
    [SerializeField] private AudioMixerGroup sfxGroup;
    [SerializeField] private AudioContainerController buttonEntrySound;
    [SerializeField] private AudioContainerController buttonClickSound;
    [SerializeField] private AudioContainerController gameHomeBGMusic;
    [SerializeField] private AudioContainerController gameLevel1BGMusic;
    [SerializeField] private AudioContainerController gameLevel2BGMusic;
    [SerializeField] private AudioContainerController gameLevel3BGMusic;
    [SerializeField] private AudioContainerController gameBossFightBGMusic;
    [SerializeField] private AudioContainerController gameOverLoseBGMusic;
    [SerializeField] private AudioContainerController gameOverWinBGMusic;
    [SerializeField] private AudioContainerController playerPowerupBGMusic;

    [Header("Game Characters SFX")]
    [SerializeField] private AudioContainerController playerDeathAudio;
    [SerializeField] private AudioContainerController enemyDeathAudio;
    [SerializeField] private AudioContainerController bossDeathAudio;

    [Header("Game Collectables SFX")]
    [SerializeField] private AudioContainerController coinCollectAudio;
    [SerializeField] private AudioContainerController healthCollectAudio;
    [SerializeField] private AudioContainerController powerupCollectAudio;

    private AudioSource currentBGMusicSource;
    private AudioSource previousBGMusicSource;

    private const string MUSIC_PARAM = "MusicVolume";
    private const string SFX_PARAM = "SFXVolume";
    private const string MUSIC_PREF_KEY = "MusicVolumePref";
    private const string SFX_PREF_KEY = "SFXVolumePref";

    private void Start()
    {
        float musicVol = PlayerPrefs.GetFloat(MUSIC_PREF_KEY, 1f);

        float sfxVol = PlayerPrefs.GetFloat(SFX_PREF_KEY, 1f);

        ApplyMusicVolume(musicVol);

        ApplySfxVolume(sfxVol);
    }




    public void SetMusicVolume(float sliderValue)
    {
        ApplyMusicVolume(sliderValue);
        PlayerPrefs.SetFloat(MUSIC_PREF_KEY, sliderValue);
        PlayerPrefs.Save();
    }
    public void SetSfxVolume(float sliderValue)
    {
        ApplySfxVolume(sliderValue);
        PlayerPrefs.SetFloat(SFX_PREF_KEY, sliderValue);
        PlayerPrefs.Save();
    }
    public float GetSavedMusicVolume() => PlayerPrefs.GetFloat(MUSIC_PREF_KEY, 1f);
    public float GetSavedSfxVolume() => PlayerPrefs.GetFloat(SFX_PREF_KEY, 1f);
    private void ApplyMusicVolume(float sliderValue)
    {
        bool success = mainMixer.SetFloat(MUSIC_PARAM, Mathf.Log10(Mathf.Max(sliderValue, 0.0001f)) * 20);

        if (!success)
        {
            Debug.LogWarning($"Falha ao aplicar volume de música no Mixer. Verifique se '{MUSIC_PARAM}' está exposto corretamente.");
        }
    }
    private void ApplySfxVolume(float sliderValue)
    {
        bool success = mainMixer.SetFloat(SFX_PARAM, Mathf.Log10(Mathf.Max(sliderValue, 0.0001f)) * 20);

        if (!success)
        {
            Debug.LogWarning($"Falha ao aplicar volume de SFX no Mixer. Verifique se '{SFX_PARAM}' está exposto corretamente.");
        }
    }









    public void PlaySound(string _soundNameId, AudioSource _audioSource)
    {
        if(audioData == null) { return; }

        if(audioData.TryGetAudio(_soundNameId, out var _soundData))
        {
            _audioSource.outputAudioMixerGroup = _soundData.audioType == AudioType.Music ? musicGroup : sfxGroup;

            _audioSource.clip = _soundData.soundClip;
            
            _audioSource.volume = _soundData.soundVolume;

            _audioSource.spatialBlend = 0f;

            _audioSource.playOnAwake = _soundData.playOnAwake;

            _audioSource.loop = _soundData.playInLoop;

            if(_audioSource.isPlaying)
            {
                _audioSource.Stop();
            }

            _audioSource.Play();
        }
        else
        {
            Debug.LogWarning($"[Audio] ID não encontrado no AudioData: '{_soundNameId}'");
        }
    }

    public void StopSound(AudioSource _audioSource)
    {
        if(_audioSource == null) { return; }

        if(_audioSource.isPlaying) 
        { 
            _audioSource.Stop(); 
        }
    }

    public void PauseAllSounds(bool isPaused, bool resetSounds = false)
    {
        AudioListener.pause = isPaused;

        if (resetSounds)
        {
            var allSources = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);

            foreach (var source in allSources)
            {
                if (source.isPlaying)

                    source.Stop();
            }
        }
    }

    public void UpdateSoundVolume(AudioSource _audioSource, float newVolume)
    {
        if (_audioSource != null)
        {
            _audioSource.volume = Mathf.Clamp01(newVolume);
        }
    }

    public float GetBaseVolume(string _soundNameId)
    {
        if (audioData != null && audioData.TryGetAudio(_soundNameId, out var data))
            return data.soundVolume;
        return 1f;
    }

    public void PlayButtonEntryAudio()
    {
        PlaySound(buttonEntrySound.AudioNameId, buttonEntrySound.AudioSource);
    }

    public void StopPlayButtonEntryAudio()
    {
        StopSound(buttonEntrySound.AudioSource);
    }

    public void PlayButtonClickAudio()
    {
        PlaySound(buttonClickSound.AudioNameId, buttonClickSound.AudioSource);
    }

    public void StopPlayButtonClickAudio()
    {
        StopSound(buttonClickSound.AudioSource);
    }

    #region DEATH STATE
    public void PlayPlayerDeathAudio()
    {
        PlaySound(playerDeathAudio.AudioNameId, playerDeathAudio.AudioSource);
    }

    public void StopPlayerDeathAudio()
    {
        StopSound(playerDeathAudio.AudioSource);
    }

    public void PlayEnemyDeathAudio()
    {
        PlaySound(enemyDeathAudio.AudioNameId, enemyDeathAudio.AudioSource);
    }
    public void StopEnemyDeathAudio()
    {
        StopSound(enemyDeathAudio.AudioSource);
    }

    public void PlayBossDeathAudio()
    {
        PlaySound(bossDeathAudio.AudioNameId, bossDeathAudio.AudioSource);
    }
    public void StopBossDeathAudio()
    {
        StopSound(bossDeathAudio.AudioSource);
    }
    #endregion

    #region COLLECTABLES

    public void PlayCollectableCoinAudio()
    {
        PlaySound(coinCollectAudio.AudioNameId, coinCollectAudio.AudioSource);
    }

    public void StopCollectableCoinAudio()
    {
        StopSound(coinCollectAudio.AudioSource);
    }

    public void PlayCollectableHealthAudio()
    {
        PlaySound(healthCollectAudio.AudioNameId, healthCollectAudio.AudioSource);
    }

    public void StopCollectableHealthAudio()
    {
        StopSound(healthCollectAudio.AudioSource);
    }

    public void PlayCollectablePowerupAudio()
    {
        PlaySound(powerupCollectAudio.AudioNameId, powerupCollectAudio.AudioSource);
    }

    public void StopCollectablePowerupAudio()
    {
        StopSound(powerupCollectAudio.AudioSource);
    }

    public void PlayPowerupAudio()
    {
        PlaySound(playerPowerupBGMusic.AudioNameId, playerPowerupBGMusic.AudioSource);
    }

    public void StopPowerupAudio()
    {
        StopSound(playerPowerupBGMusic.AudioSource);
    }

    #endregion

    public void PlayBGMusic(SceneType sceneType)
    {
        StopCurrentBGMusic();

        AudioContainerController bgToPlay = null;

        switch (sceneType)
        {
            case SceneType.HomeSceneFirst:
                bgToPlay = gameHomeBGMusic;
                break;
            case SceneType.GameplaySceneThird:
                bgToPlay = gameLevel1BGMusic;
                break;
            case SceneType.GameplaySceneFourth:
                bgToPlay = gameLevel2BGMusic;
                break;
            case SceneType.GameplaySceneFifth:
                bgToPlay = gameLevel3BGMusic;
                break;
                case SceneType.GameplaySceneBossFight:
                bgToPlay = gameBossFightBGMusic;
                break;
            case SceneType.GameOverSceneSixth:
                bgToPlay = gameOverLoseBGMusic;
                break;
            case SceneType.GameOverSceneSeventh:
                bgToPlay = gameOverWinBGMusic;
                break;
            default:
                Debug.LogWarning($"No BG music defined for scene type: {sceneType}");
                break;
        }


        if (bgToPlay != null)
        {
            PlaySound(bgToPlay.AudioNameId, bgToPlay.AudioSource);
            currentBGMusicSource = bgToPlay.AudioSource;
        }
    }

    public void StopCurrentBGMusic()
    {
        if (currentBGMusicSource != null && currentBGMusicSource.isPlaying)
        {
            previousBGMusicSource = currentBGMusicSource;
            currentBGMusicSource.Stop();
        }
    }

    public void PlayPreviousBGMusic()
    {
        if (previousBGMusicSource != null && !previousBGMusicSource.isPlaying)
        {

            previousBGMusicSource.Play();
            currentBGMusicSource = previousBGMusicSource;
        }
    }
   
}
