
using UnityEngine;

public class LampLightSource : MonoBehaviour
{
    [SerializeField, Min(0.01f)]
    private float radius = 1.8f;

    [SerializeField, Range(0f, 1f)]
    private float intensity = 0.55f;

    private Transform lightOrigin;

    public float Radius => radius;
    public float Intensity => intensity;

    public Vector3 Position =>
        lightOrigin != null
        ? lightOrigin.position
        : transform.position;

    private void Awake()
    {
        lightOrigin = transform.Find("LightOrigin");
    }
}