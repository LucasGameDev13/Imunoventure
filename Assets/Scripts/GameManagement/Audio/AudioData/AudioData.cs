using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum AudioType
{
    Music,
    SFX,
}

[CreateAssetMenu(fileName = "NewAudioData", menuName = "Game Data/Audio Data")]
public class AudioData : ScriptableObject
{
    [SerializeField] private List<SoundData> playerSoundData = new List<SoundData>();
    [SerializeField] private List<SoundData> gameSoundData = new List<SoundData>();
    [SerializeField] private List<SoundData> enemySoundData = new List<SoundData>();
    [SerializeField] private List<SoundData> bossSoundData = new List<SoundData>();

    private Dictionary<string, SoundData> soundDataDictionary = new Dictionary<string, SoundData>();

    private void OnEnable()
    {
        soundDataDictionary.Clear();

        InitializeDictionary(soundDataDictionary, playerSoundData);
        InitializeDictionary(soundDataDictionary, gameSoundData);
        InitializeDictionary(soundDataDictionary, enemySoundData);
        InitializeDictionary(soundDataDictionary, bossSoundData);
    }

    private void InitializeDictionary(Dictionary<string, SoundData> _soundDataDictionary, List<SoundData> _soundDatas)
    {
        foreach(var sound in _soundDatas)
        {
            if(!_soundDataDictionary.ContainsKey(sound.soundNameId))
            {
                _soundDataDictionary.Add(sound.soundNameId, sound);
            }
        }
    }

    public bool TryGetAudio(string _soundNameId, out SoundData _soundData)
    { 
        return soundDataDictionary.TryGetValue(_soundNameId, out _soundData);
    }

    [Serializable]
    public class SoundData
    {
        public string soundNameId;
        public AudioClip soundClip;
        public AudioType audioType;
        [Range(0, 1)] public float soundVolume = 1;
        public bool playOnAwake;
        public bool playInLoop;
    }
}
