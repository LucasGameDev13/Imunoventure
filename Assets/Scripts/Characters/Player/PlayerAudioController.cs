using System;
using UnityEngine;

public class PlayerAudioController : EntityAudioController
{
    [SerializeField] private AudioContainerController playerJumpAudio;
    [SerializeField] private AudioContainerController playerWalkAudio;
    [SerializeField] private AudioContainerController playerAttackAudio;
    [SerializeField] private AudioContainerController playerDashAudio;
    [SerializeField] private AudioContainerController playerHitAudio;


    #region JUMP STATE
    public void PlayPlayerJumpAudio()
    {
        GameManagerController.Instance?.AudioControl.PlaySound(playerJumpAudio.AudioNameId, playerJumpAudio.AudioSource);
    }
    public void StopPlayerJumpAudio()
    {
        GameManagerController.Instance?.AudioControl.StopSound(playerJumpAudio.AudioSource);
    }
    #endregion

    #region WALK STATE
    public void PlayPlayerWalkAudio()
    {
        GameManagerController.Instance?.AudioControl.PlaySound(playerWalkAudio.AudioNameId, playerWalkAudio.AudioSource);
    }

    public void StopPlayerWalkAudio()
    {
        GameManagerController.Instance?.AudioControl.StopSound(playerWalkAudio.AudioSource);
    }
    #endregion

    #region ATTACK STATE
    public void PlayPlayerAttackAudio()
    {
        GameManagerController.Instance?.AudioControl.PlaySound(playerAttackAudio.AudioNameId, playerAttackAudio.AudioSource);
    }

    public void StopPlayerAttackAudio()
    {
        GameManagerController.Instance?.AudioControl.StopSound(playerAttackAudio.AudioSource);
    }
    #endregion

    #region DASH STATE
    public void PlayPlayerDashAudio()
    {
        GameManagerController.Instance?.AudioControl.PlaySound(playerDashAudio.AudioNameId, playerDashAudio.AudioSource);
    }

    public void StopPlayerDashAudio()
    {
        GameManagerController.Instance?.AudioControl.StopSound(playerDashAudio.AudioSource);
    }
    #endregion

    #region HIT STATE
    public void PlayPlayerHitAudio()
    {
        GameManagerController.Instance?.AudioControl.PlaySound(playerHitAudio.AudioNameId, playerHitAudio.AudioSource);
    }

    public void StopPlayerHitAudio()
    {
        GameManagerController.Instance?.AudioControl.StopSound(playerHitAudio.AudioSource);
    }
    #endregion

    
}
