using System;
using UnityEngine;

[Serializable]
public class AudioContainerController
{
    [SerializeField] private string audioNameId;

    [SerializeField] private AudioSource audioSource;

    public string AudioNameId { get { return audioNameId; } }
    public AudioSource AudioSource { get { return audioSource; } }
}
