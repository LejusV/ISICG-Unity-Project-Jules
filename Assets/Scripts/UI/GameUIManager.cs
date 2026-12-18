
using UnityEngine;
using TMPro;
using System.Collections;

public class GameUIManager : MonoBehaviour
{
    [Header("Main Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject deathPanel;
    [SerializeField] private GameObject gameplayUI;

    [Header("Bridge Warning")]
    [SerializeField] private GameObject bridgeWarning;
    [Tooltip("Event Channels (Input)")]
    [SerializeField] private VoidEventChannelSO _onBridgeWarningTriggeredChannel;
    [SerializeField] private int _bridgeChannelId;
    [SerializeField] private IntEventChannelSO _onScoreChangedChannel;
    [SerializeField] private int _scoreChannelId;

    [Header("Controls Tutorial")]
    [SerializeField] private GameObject controlsPanel;
    [SerializeField] private TMP_Text moveText;
    [SerializeField] private TMP_Text jumpText;
    [SerializeField] private TMP_Text crouchText;

    [Header("Score")]
    [SerializeField] private TMP_Text scoreText;

    [Header("Control Keys")]
    [SerializeField] private string moveKey = "WASD";
    [SerializeField] private string jumpKey = "SPACE";
    [SerializeField] private string crouchKey = "C";

    [Header("Warning Animation")]
    [SerializeField] private float warningBlinkSpeed = 0.5f;

    private Coroutine warningCoroutine;

    private Coroutine tutorialCoroutine;
    void OnEnable()
    {
        _onBridgeWarningTriggeredChannel.OnEventRaised += UpdateBridgeWarning;
        _onScoreChangedChannel.OnEventRaised += UpdateScoreDisplay;
    }

    private void OnDisable()
    {
        _onBridgeWarningTriggeredChannel.OnEventRaised -= UpdateBridgeWarning;
        _onScoreChangedChannel.OnEventRaised += UpdateScoreDisplay;
    }

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        pausePanel.SetActive(false);
        deathPanel.SetActive(false);
        gameplayUI.SetActive(false);
    }

    public void ShowGameplayUI()
    {
        mainMenuPanel.SetActive(false);
        pausePanel.SetActive(false);
        deathPanel.SetActive(false);
        gameplayUI.SetActive(true);
    }

    public void ShowPauseMenu()
    {
        pausePanel.SetActive(true);
        mainMenuPanel.SetActive(false);
        deathPanel.SetActive(false);
    }

    public void ShowDeathScreen()
    {
        deathPanel.SetActive(true);
        pausePanel.SetActive(false);
        mainMenuPanel.SetActive(false);
    }

    public void ShowControlsTutorial()
    {
        if (tutorialCoroutine != null)
            StopCoroutine(tutorialCoroutine);

        controlsPanel.SetActive(true);

        moveText.text = $"MOVE : {moveKey}";
        jumpText.text = $"JUMP : {jumpKey}";
        crouchText.text = $"CROUCH : {crouchKey}";

        tutorialCoroutine = StartCoroutine(
            HideControlsAfterDelay()
        );
    }

    private IEnumerator HideControlsAfterDelay()
    {
        yield return new WaitForSeconds(10f);

        controlsPanel.SetActive(false);
        tutorialCoroutine = null;
    }

    private void UpdateScoreDisplay(int id, int score)
    {
        if (id == _scoreChannelId)
        {
            scoreText.text = $"Score : {score}";
        }
    }

    private void UpdateBridgeWarning(int id)
    {
        if (id == _bridgeChannelId)
        {
            if (warningCoroutine == null)
                ShowBridgeWarning();
            else
                HideBridgeWarning();
        }
    }

    public void ShowBridgeWarning()
    {
        if (warningCoroutine != null)
            StopCoroutine(warningCoroutine);

        warningCoroutine = StartCoroutine(BlinkWarning());
    }

    public void HideBridgeWarning()
    {
        if (warningCoroutine != null)
        {
            StopCoroutine(warningCoroutine);
            warningCoroutine = null;
        }

        bridgeWarning.SetActive(false);
    }

    private IEnumerator BlinkWarning()
    {
        bridgeWarning.SetActive(true);

        while (true)
        {
            yield return new WaitForSeconds(warningBlinkSpeed);

            bridgeWarning.SetActive(
                !bridgeWarning.activeSelf
            );
        }
    }

}
