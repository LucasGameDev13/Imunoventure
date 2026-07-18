using System;
using UnityEngine;

public class ParallaxEffectController : MonoBehaviour
{
    [SerializeField] private ParallaxLayer[] backgroundLayers;
    private Camera mainCamera;
    private float cameraHalfWidth;

    private void Awake()
    {
        mainCamera = Camera.main;

        cameraHalfWidth = mainCamera.orthographicSize * mainCamera.aspect;

        foreach (ParallaxLayer layer in backgroundLayers)
        {
            layer.Init();
        }
    }

    private void Update()
    {
        float currentCameraPositionX = mainCamera.transform.position.x;

        float cameraLeftEdge = currentCameraPositionX - cameraHalfWidth;

        float cameraRightEdge = currentCameraPositionX + cameraHalfWidth;

        foreach (ParallaxLayer layer in backgroundLayers)
        {
            layer.Move();
            layer.CheckWrap(cameraLeftEdge, cameraRightEdge);
        }
    }

    [Serializable]
    public class ParallaxLayer
    {
        [SerializeField] private Transform[] textures;
        [SerializeField][Range(0,2)] private float autoScrollSpeedLeft;
        private float textureWidth;
        private float halfWidth;

        public void Init()
        {
            textureWidth = textures[0].GetComponent<SpriteRenderer>().bounds.size.x;
            halfWidth = textureWidth / 2f;
        }

        public void Move()
        {
            float movement = -autoScrollSpeedLeft * Time.deltaTime;

            foreach (Transform texture in textures)
            {
                texture.position += Vector3.right * movement;
            }
        }

        public void CheckWrap(float cameraLeftEdge, float cameraRightEdge)
        {
            foreach (Transform texture in textures)
            {
                if (texture.position.x + halfWidth < cameraLeftEdge)
                {
                    texture.position += Vector3.right * (textureWidth * textures.Length);
                }
                else if (texture.position.x - halfWidth > cameraRightEdge)
                {
                    texture.position -= Vector3.right * (textureWidth * textures.Length);
                }
            }
        }
    }
}