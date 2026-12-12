using UnityEngine;

public class EnemyAudioController : EntityAudioController
{
    [SerializeField] private AudioContainerController enemyAttackAudio;
    [SerializeField] private AudioContainerController enemyWalkAudio;
    [SerializeField] private AudioContainerController enemyCoff1Audio;
    [SerializeField] private AudioContainerController enemyCoff2Audio;
    [SerializeField] private AudioContainerController enemyCoff3Audio;
    [SerializeField] private AudioContainerController enemyGrunt1Audio;
    [SerializeField] private AudioContainerController enemyGrunt2Audio;


    public AudioContainerController EnemyGrunt1Audio => enemyGrunt1Audio;
    public AudioContainerController EnemyGrunt2Audio => enemyGrunt2Audio;

    #region WALK STATE
    public void PlayEnemyWalkAudio()
    {
        GameManagerController.Instance?.AudioControl.PlaySound(enemyWalkAudio.AudioNameId, enemyWalkAudio.AudioSource);
    }

    public void StopEnemyWalkAudio()
    {
        GameManagerController.Instance?.AudioControl.StopSound(enemyWalkAudio.AudioSource);
    }
    #endregion


    #region ATTACK STATE
    public void PlayEnemyAttackAudio()
    {
        GameManagerController.Instance?.AudioControl.PlaySound(enemyAttackAudio.AudioNameId, enemyAttackAudio.AudioSource);
    }

    public void StopEnemyAttackAudio()
    {
        GameManagerController.Instance?.AudioControl.StopSound(enemyAttackAudio.AudioSource);
    }
    #endregion

    #region COFF AUDIO
    public void PlayEnemyCoff1Audio()
    {
        GameManagerController.Instance?.AudioControl.PlaySound(enemyCoff1Audio.AudioNameId, enemyCoff1Audio.AudioSource);
    }
    public void StopEnemyCoff1Audio()
    {
        GameManagerController.Instance?.AudioControl.StopSound(enemyCoff1Audio.AudioSource);
    }

    public void PlayEnemyCoff2Audio()
    {
        GameManagerController.Instance?.AudioControl.PlaySound(enemyCoff2Audio.AudioNameId, enemyCoff2Audio.AudioSource);
    }
    public void StopEnemyCoff2Audio()
    {
        GameManagerController.Instance?.AudioControl.StopSound(enemyCoff2Audio.AudioSource);
    }

    public void PlayEnemyCoff3Audio()
    {
        GameManagerController.Instance?.AudioControl.PlaySound(enemyCoff3Audio.AudioNameId, enemyCoff3Audio.AudioSource);
    }
    public void StopEnemyCoff3Audio()
    {
        GameManagerController.Instance?.AudioControl.StopSound(enemyCoff3Audio.AudioSource);
    }
    #endregion

    #region GRUNT AUDIO
    public void PlayEnemyGrunt1Audio()
    {
        GameManagerController.Instance?.AudioControl.PlaySound(enemyGrunt1Audio.AudioNameId, enemyGrunt1Audio.AudioSource);
    }
    public void StopEnemyGrunt1Audio()
    {
        GameManagerController.Instance?.AudioControl.StopSound(enemyGrunt1Audio.AudioSource);
    }

    public void PlayEnemyGrunt2Audio()
    {
        GameManagerController.Instance?.AudioControl.PlaySound(enemyGrunt2Audio.AudioNameId, enemyGrunt2Audio.AudioSource);
    }
    public void StopEnemyGrunt2Audio()
    {
        GameManagerController.Instance?.AudioControl.StopSound(enemyGrunt2Audio.AudioSource);
    }

    #endregion

    public void SetProximityVolume(AudioContainerController container, float proximity01, float minVolume = 0.15f)
    {
        var audioControl = GameManagerController.Instance?.AudioControl;

        if (container == null || audioControl == null) return;

        float baseVolume = audioControl.GetBaseVolume(container.AudioNameId);

        float curved = proximity01 > 0f ? Mathf.Lerp(minVolume, 1f, Mathf.Sqrt(proximity01)) : 0f;

        audioControl.UpdateSoundVolume(container.AudioSource, baseVolume * curved);
    }
}
