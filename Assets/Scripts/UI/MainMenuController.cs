
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class MainMenuController : MonoBehaviour
{
    [Header("Menu Panels")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject creditsPanel;

    [Header("Graphics Settings")]
    [SerializeField] private Toggle lightingToggle;
    [SerializeField] private Toggle lampLightsToggle;
    [SerializeField] private Toggle blinnPhongToggle;
    [SerializeField] private Toggle fogToggle;
    [SerializeField] private Toggle cameraShakeToggle;

    [Header("Audio")]
    [SerializeField] private AudioSource menuMusicSource;

    [Header("Scene Transition")]
    [SerializeField] private ScreenFade screenFade;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float blackScreenDelay = 0.3f;

    private bool isStartingGame;

    private const string Prefix = "WAD.Graphics.";

    private void Start()
    {
        Bind(lightingToggle, "Lighting");
        Bind(lampLightsToggle, "LampLights");
        Bind(blinnPhongToggle, "BlinnPhong");
        Bind(fogToggle, "Fog");
        Bind(cameraShakeToggle, "CameraShake");

        ShowMainMenu();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (settingsPanel.activeSelf ||
                creditsPanel.activeSelf)
            {
                ShowMainMenu();
            }
        }
    }

    private void Bind(Toggle toggle, string key)
    {
        bool value =
            PlayerPrefs.GetInt(Prefix + key, 1) == 1;

        toggle.SetIsOnWithoutNotify(value);

        toggle.onValueChanged.AddListener(newValue =>
        {
            PlayerPrefs.SetInt(
                Prefix + key,
                newValue ? 1 : 0
            );
        });
    }

    public void StartGame()
    {
        if (isStartingGame)
        {
            return;
        }

        isStartingGame = true;

        StartCoroutine(StartGameTransition());
    }

    private IEnumerator StartGameTransition()
    {
        // Prevent further menu interaction.
        foreach (Button button in
            mainPanel.GetComponentsInChildren<Button>(true))
        {
            button.interactable = false;
        }

        PlayerPrefs.Save();

        // Fade out the menu music.
        StartCoroutine(
            AudioFade.To(menuMusicSource, 0f, fadeDuration)
        );

        // Gradually fade the menu to black.
        yield return screenFade.FadeTo(
            1f,
            fadeDuration
        );

        // Brief pause before loading the game.
        yield return new WaitForSecondsRealtime(
            blackScreenDelay
        );

        SceneManager.LoadScene("Courtyard");
    }

    public void ShowMainMenu()
    {
        mainPanel.SetActive(true);
        settingsPanel.SetActive(false);
        creditsPanel.SetActive(false);

        PlayerPrefs.Save();
    }

    public void ShowSettings()
    {
        mainPanel.SetActive(false);
        settingsPanel.SetActive(true);
        creditsPanel.SetActive(false);
    }

    public void ShowCredits()
    {
        mainPanel.SetActive(false);
        settingsPanel.SetActive(false);
        creditsPanel.SetActive(true);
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

    public void ExitGame()
    {
        PlayerPrefs.Save();

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}