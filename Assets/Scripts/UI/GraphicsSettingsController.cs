
using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GraphicsSettingsController : MonoBehaviour
{
    [Header("Menu")]
    [SerializeField] private GameObject settingsPanel;

    [Header("System References")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private DialogueUI dialogueUI;
    [SerializeField] private CutsceneManager cutsceneManager;
    [SerializeField] private LightRadiusController lightingController;
    [SerializeField] private CameraFollowShake cameraFollowShake;

    [Header("Graphics Overlays")]
    [SerializeField] private Image darknessOverlay;
    [SerializeField] private Image fogOverlay;

    [Header("Settings Toggles")]
    [SerializeField] private Toggle lightingToggle;
    [SerializeField] private Toggle lampLightsToggle;
    [SerializeField] private Toggle blinnPhongToggle;
    [SerializeField] private Toggle fogToggle;
    [SerializeField] private Toggle cameraShakeToggle;

    private const string Prefix = "WAD.Graphics.";

    public void ReturnToMainMenu()
    {
        PlayerPrefs.Save();

        SceneManager.LoadScene("MainMenu");
    }

    private void Start()
    {
        settingsPanel.SetActive(false);

        Bind(lightingToggle, "Lighting",
            value => darknessOverlay.enabled = value);

        Bind(lampLightsToggle, "LampLights",
            lightingController.SetLampLightsEnabled);

        Bind(blinnPhongToggle, "BlinnPhong",
            lightingController.SetBlinnPhongEnabled);

        Bind(fogToggle, "Fog",
            value => fogOverlay.enabled = value);

        Bind(cameraShakeToggle, "CameraShake",
            cameraFollowShake.SetShakeEnabled);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (settingsPanel.activeSelf)
            {
                CloseSettings();
            }
            else if (!cutsceneManager.IsRunning &&
                     dialogueUI.CanInteract)
            {
                OpenSettings();
            }
        }
    }

    private void Bind(
        Toggle toggle,
        string key,
        Action<bool> apply)
    {
        // Load the saved setting. Default is enabled.
        bool value =
            PlayerPrefs.GetInt(Prefix + key, 1) == 1;

        toggle.SetIsOnWithoutNotify(value);

        apply(value);

        toggle.onValueChanged.AddListener(newValue =>
        {
            apply(newValue);

            PlayerPrefs.SetInt(
                Prefix + key,
                newValue ? 1 : 0
            );
        });
    }

    private void OpenSettings()
    {
        playerMovement.SetCutsceneLocked(true);
        dialogueUI.SetInteractionLocked(true);

        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (!settingsPanel.activeSelf)
        {
            return;
        }

        settingsPanel.SetActive(false);

        playerMovement.SetCutsceneLocked(false);
        dialogueUI.SetInteractionLocked(false);

        PlayerPrefs.Save();
    }

    public void RestoreDefaults()
    {
        lightingToggle.isOn = true;
        lampLightsToggle.isOn = true;
        blinnPhongToggle.isOn = true;
        fogToggle.isOn = true;
        cameraShakeToggle.isOn = true;

        PlayerPrefs.Save();
    }
}
