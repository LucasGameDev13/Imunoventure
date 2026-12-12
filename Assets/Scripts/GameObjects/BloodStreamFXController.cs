using UnityEngine;

public class BloodStreamFXController : MonoBehaviour
{
    [SerializeField] private ParticleSystem bloodStreamFX;
    [SerializeField] private bool activateOnAwake = false;
    [SerializeField] private float offsetX = 0f;
    private Transform cam;

    private void Awake()
    {
        bloodStreamFX.playOnAwake =  activateOnAwake;
        cam = Camera.main.transform;
    }

    private void Update()
    {
        transform.position = new Vector3(cam.position.x + offsetX, cam.position.y, 0f);
    }
}
