using Unity.Cinemachine;
using UnityEngine;

public class ScreenShakeActivation : MonoBehaviour
{
    private CinemachineImpulseSource screenShake;

    [Header("Shake Settings")]
    [SerializeField] private float shakeInterval = 0.15f; // Intervalo entre os impulsos (quanto menor, mais constante)
    private float timer;

    private void Awake()
    {
        screenShake = GetComponent<CinemachineImpulseSource>();
    }

    private void Update()
    {

        timer += Time.deltaTime;

        if (timer >= shakeInterval)
        {
            timer = 0f;
            if (screenShake != null)
            {
                screenShake.GenerateImpulse();
            }
        }
    }

    private void OnEnable()
    {
        timer = shakeInterval;
    }


}
