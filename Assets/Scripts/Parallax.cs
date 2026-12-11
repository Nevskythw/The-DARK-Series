using UnityEngine;

public class Parallax : MonoBehaviour
{
    [System.Serializable]
    public class ParallaxLayer
    {
        public Transform layer;
        [Range(0, 1)] public float parallaxFactor;
    }

    public ParallaxLayer[] layers;

    public Transform camTransform;
    private Vector3 lastCameraPosition;

    public void Initialize(Transform camera)
    {
        camTransform = camera;
        lastCameraPosition = camTransform.position;
    }

    void LateUpdate()
    {
        if (!camTransform)
            return;
        Vector3 cameraDelta = camTransform.position - lastCameraPosition;

        foreach(ParallaxLayer layer in layers)
        {
            float moveX = cameraDelta.x * layer.parallaxFactor;
            float moveY = cameraDelta.y * layer.parallaxFactor;

            layer.layer.position += new Vector3(moveX, moveY, 0);
        }

        lastCameraPosition = camTransform.position;
    }
}
