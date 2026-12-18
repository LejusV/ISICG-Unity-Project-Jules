using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Assertions.Must;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Splines;

public class GameManager : MonoBehaviour
{
    /// <summary>
    /// Score gained per completed lap
    /// </summary>
    private static readonly int SCORE_PER_LAP = 100;
    /// <summary>
    /// Train loop completion time to be removed with each completed loop
    /// </summary>
    private static readonly int TRAIN_SPLINE_DURATION_REMOVAL = 10;
    /// <summary>
    /// Wide access Singleton
    /// </summary>
    public static GameManager Instance { get; set; }
    /// <summary>
    /// Game possible states to be in
    /// </summary>
    public enum GameState { MAIN_MENU, PLAYING, PAUSED, LOST }

    /// <summary>
    /// The list of trains of the scene
    /// </summary>
    [Header("References")]
    public List<TrainController> Trains;
    /// <summary>
    /// the UI manager
    /// </summary>
    [SerializeField] private GameUIManager uiManager;
    /// <summary>
    /// the Audio controller
    /// </summary>
    [SerializeField] private AudioSource audioController;

    /// <summary>
    /// The pause action input to listen to
    /// </summary>
    [Header("Input System")]
    [SerializeField] private InputActionReference pauseAction;

    /// <summary>
    /// Score Int Event Channel
    /// </summary>
    [Header("Event System")]
    [SerializeField] private IntEventChannelSO _scoreChannel;
    /// <summary>
    /// OnDeath Void Event Channel
    /// </summary>
    [SerializeField] private VoidEventChannelSO _onDeathChannel;
    /// <summary>
    /// OnDeath Event Channel ID
    /// </summary>
    [SerializeField] private int _onDeathChannelId;

    public GameState CurrentState { get; private set; }
    /// <summary>
    /// List of game players (realistically there will be only one)
    /// </summary>
    [SerializeField] private List<PlayerController> _players;
    /// <summary>
    /// List of game enemies
    /// </summary>
    private List<EnemyController> _enemies;
    /// <summary>
    /// One of the spline animate component of a train, we only need one reference to compute what we need
    /// </summary>
    private SplineAnimate _splineAnimate;
    /// <summary>
    /// Game difficuly
    /// </summary>
    public int Difficulty { get; private set; }

    /// <summary>
    /// On object awake
    /// </summary>
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Detected multiple GameManagers, this is handled but should not happen");
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    /// <summary>
    /// On object enable
    /// </summary>
    private void OnEnable()
    {
        _onDeathChannel.OnEventRaised += PlayerDied;
        if (pauseAction != null)
            pauseAction.action.performed += OnPause;
    }

    /// <summary>
    /// On object disable
    /// </summary>
    private void OnDisable()
    {
        _onDeathChannel.OnEventRaised -= PlayerDied;
        if (pauseAction != null)
            pauseAction.action.performed -= OnPause;
    }

    /// <summary>
    /// OnStart
    /// </summary>
    private void Start()
    {
        _splineAnimate = Trains[0].GetComponent<SplineAnimate>();
        CurrentState = GameState.PLAYING;
        ShowMainMenu();
        Difficulty = 0;
        _enemies = new List<EnemyController>();
    }

    public void AddEnemy(EnemyController enemy)
    {
        this._enemies.Add(enemy);
    }

    public void RemoveEnemy(EnemyController enemy)
    {
        this._enemies.Remove(enemy);
    }

    /// <summary>
    /// Resets the game with initial values
    /// </summary>
    private void ResetGame()
    {
        Difficulty = 0;
        foreach (var player in _players)
        {
            player.Score = 0;
        }
    }

    /// <summary>
    /// Handles the input action of Pause, to pause/unpause the game
    /// </summary>
    /// <param name="context">the input action callback context</param>
    private void OnPause(InputAction.CallbackContext context)
    {
        if (CurrentState == GameState.PLAYING)
        {
            PauseGame();
        }
        else if (CurrentState == GameState.PAUSED)
        {
            ResumeGame();
        }
    }

    /// <summary>
    /// Starts the game
    /// </summary>
    public void StartGame()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        ResetGame();
        Time.timeScale = 1f;

        audioController.Play();
        CurrentState = GameState.PLAYING;

        uiManager.ShowGameplayUI();
        uiManager.ShowControlsTutorial();
    }

    /// <summary>
    /// Pauses game if playing
    /// </summary>
    public void PauseGame()
    {
        if (CurrentState != GameState.PLAYING)
            return;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        audioController.Pause();

        CurrentState = GameState.PAUSED;
        Time.timeScale = 0f;

        uiManager.ShowPauseMenu();
    }

    /// <summary>
    /// Resumes the fame if paused
    /// </summary>
    public void ResumeGame()
    {
        if (CurrentState != GameState.PAUSED)
            return;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        audioController.UnPause();

        CurrentState = GameState.PLAYING;
        Time.timeScale = 1f;

        uiManager.ShowGameplayUI();
    }

    /// <summary>
    /// Triggered when event is raised in player died channel
    /// </summary>
    /// <param name="id">triggered event channel id</param>
    private void PlayerDied(int id)
    {
        if (_onDeathChannelId == id)
        {
            if (CurrentState == GameState.LOST)
                return;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            CurrentState = GameState.LOST;

            uiManager.ShowDeathScreen();
        }
    }

    /// <summary>
    /// Resets and restarts the game
    /// </summary>
    public void RestartGame()
    {
        ResetGame();

        Time.timeScale = 1f;

        audioController.Stop();

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    /// <summary>
    /// Pauses the game and shows the game main menu
    /// </summary>
    public void ShowMainMenu()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        audioController.Pause();

        Time.timeScale = 0f;
        CurrentState = GameState.MAIN_MENU;

        uiManager.ShowMainMenu();
    }

    /// <summary>
    /// Quits the game
    /// </summary>
    public void QuitGame()
    {
        audioController.Stop();
        ResetGame();
        Application.Quit();
    }

    /// <summary>
    /// Compute difficulty to increase it with each track loop completed
    /// </summary>
    private void FixedUpdate()
    {
        // Compute score
        float elapsed = _splineAnimate.ElapsedTime / _splineAnimate.Duration;
        if (CurrentState == GameState.PLAYING)
        {
            int score = (int)(elapsed * SCORE_PER_LAP);
            // Send a player score event to all players.
            foreach (var player in _players)
            {
                _scoreChannel.RaisedEvent(player.ScoreChannelId, score);
            }
        }
        int newDifficulty = Mathf.FloorToInt(elapsed);
        if (Difficulty < newDifficulty)
        {
            Difficulty = newDifficulty;
            audioController.pitch *= 1.1f;
            // Decrease the loop completion time of trains to increase speed and overall difficulty
            foreach (var train in Trains)
            {
                SplineAnimate spline = train.GetComponent<SplineAnimate>();
                spline.Duration -= Difficulty * TRAIN_SPLINE_DURATION_REMOVAL;
                spline.Duration = Mathf.Max(spline.Duration, 20);
            }
            // Tell the enemy manager to increase difficulty
            GetComponent<EnemyManager>().IncreaseDifficulty();
        }
    }
    private void LateUpdate()
    {
        foreach (var player in _players)
        {
            player.UpdateTrainPosition();
            foreach (EnemyController enemy in _enemies)
            {
                enemy.CalcMovementInput();
            }
        }
    }
}
