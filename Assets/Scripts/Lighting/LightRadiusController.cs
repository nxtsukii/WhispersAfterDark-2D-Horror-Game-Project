
using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(100)]
public class LightRadiusController : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Material lightingMaterial;

    [Header("Multiple Light Sources")]
    [SerializeField] private Image darknessOverlay;
    [SerializeField] private Transform lampPosts;

    [Header("Cutscene Lighting")]
    [SerializeField] private CutsceneManager cutsceneManager;

    private const int MaxLamps = 32;

    private LampLightSource[] lamps;
    private Material runtimeMaterial;
    private PlayerMovement playerMovement;

    private Vector4[] lampData = new Vector4[MaxLamps];

    private bool lampLightsEnabled = true;

    private void Awake()
    {
        if (player == null ||
            mainCamera == null ||
            lightingMaterial == null ||
            darknessOverlay == null ||
            lampPosts == null)
        {
            Debug.LogError("Lighting system is not configured.");
            enabled = false;
            return;
        }

        playerMovement = player.GetComponent<PlayerMovement>();

        if (playerMovement == null || cutsceneManager == null)
        {
            Debug.LogError("Player or cutscene lighting is not configured.");
            enabled = false;
            return;
        }
        // Create a runtime copy of the original material.
        runtimeMaterial = new Material(lightingMaterial);

        darknessOverlay.material = runtimeMaterial;

        // Automatically find every lamp source.
        lamps = lampPosts.GetComponentsInChildren<LampLightSource>(true);

        if (lamps.Length > MaxLamps)
        {
            Debug.LogWarning("Maximum supported lamp count is 32.");
        }
    }

    private void LateUpdate()
    {
        // Determine whether a group cutscene is active.
        bool useGroupLight =
            cutsceneManager.TryGetGroupLightCenter(
                out Vector3 groupCenter
            );

        // Select the appropriate light center.
        Vector3 lightCenter = useGroupLight
            ? groupCenter
            : player.position;

        // Convert the world position into viewport coordinates.
        Vector3 viewportCenter =
            mainCamera.WorldToViewportPoint(lightCenter);

        runtimeMaterial.SetVector(
            "_LightCenter",
            new Vector4(
                viewportCenter.x,
                viewportCenter.y,
                0f,
                0f
            )
        );

        // Select circular or flashlight lighting.
        runtimeMaterial.SetFloat(
            "_GroupLightMode",
            useGroupLight ? 1f : 0f
        );

        // Update the flashlight direction.
        Vector2 facing = playerMovement.FacingDirection;

        Vector3 cameraDirection =
            mainCamera.transform.InverseTransformDirection(
                new Vector3(facing.x, facing.y, 0f)
            );

        runtimeMaterial.SetVector(
            "_LightDirection",
            new Vector4(
                cameraDirection.x,
                cameraDirection.y,
                0f,
                0f
            )
        );

        if (!lampLightsEnabled)
        {
            runtimeMaterial.SetFloat("_LampCount", 0f);
            return;
        }
        
        // Convert world-space radius into viewport units.
        float viewHeight =
            mainCamera.orthographicSize * 2f;

        int lampCount = 0;

        foreach (LampLightSource lamp in lamps)
        {
            if (lamp == null ||
                !lamp.isActiveAndEnabled ||
                lamp.Intensity <= 0f)
            {
                continue;
            }

            if (lampCount >= MaxLamps)
            {
                break;
            }

            Vector3 viewportPosition =
                mainCamera.WorldToViewportPoint(lamp.Position);

            float viewportRadius =
                lamp.Radius / viewHeight;

            lampData[lampCount] = new Vector4(
                viewportPosition.x,
                viewportPosition.y,
                viewportRadius,
                lamp.Intensity
            );

            lampCount++;
        }

        // Send all stationary light data to the shader.
        runtimeMaterial.SetVectorArray(
            "_LampLights",
            lampData
        );

        runtimeMaterial.SetFloat(
            "_LampCount",
            lampCount
        );
    }

    public void SetLampLightsEnabled(bool value)
    {
        lampLightsEnabled = value;
    }

    public void SetBlinnPhongEnabled(bool value)
    {
        if (runtimeMaterial != null)
        {
            runtimeMaterial.SetFloat(
                "_UseBlinnPhong",
                value ? 1f : 0f
            );
        }
    }

    private void OnDestroy()
    {
        if (runtimeMaterial != null)
        {
            Destroy(runtimeMaterial);
        }
    }
}