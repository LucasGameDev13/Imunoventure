using UnityEngine;

public class BossAudioController : EntityAudioController
{
    [SerializeField] private AudioContainerController bossBiteAudio;
    [SerializeField] private AudioContainerController bossHitAudio;
    [SerializeField] private AudioContainerController bossSplitAudio;
    [SerializeField] private AudioContainerController bossSummonAudio;

    #region BITE STATE
    public void PlayBossBiteAudio()
    {
        GameManagerController.Instance?.AudioControl.PlaySound(bossBiteAudio.AudioNameId, bossBiteAudio.AudioSource);
    }

    public void StopBossBiteAudio()
    {
        GameManagerController.Instance?.AudioControl.StopSound(bossBiteAudio.AudioSource);
    }
    #endregion

    #region HIT STATE
    public void PlayBossHitAudio()
    {
        GameManagerController.Instance?.AudioControl.PlaySound(bossHitAudio.AudioNameId, bossHitAudio.AudioSource);
    }

    public void StopBossHitAudio()
    {
        GameManagerController.Instance?.AudioControl.StopSound(bossHitAudio.AudioSource);
    }
    #endregion

    #region SPLIT STATE
    public void PlayBossSplitAudio()
    {
        GameManagerController.Instance?.AudioControl.PlaySound(bossSplitAudio.AudioNameId, bossSplitAudio.AudioSource);
    }

    public void StopBossSplitAudio()
    {
        GameManagerController.Instance?.AudioControl.StopSound(bossSplitAudio.AudioSource);
    }
    #endregion

    #region SUMMON STATE
    public void PlayBossSummonAudio()
    {
        GameManagerController.Instance?.AudioControl.PlaySound(bossSummonAudio.AudioNameId, bossSummonAudio.AudioSource);
    }

    public void StopBossSummonAudio()
    {
        GameManagerController.Instance?.AudioControl.StopSound(bossSummonAudio.AudioSource);
    }
    #endregion
}