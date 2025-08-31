using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameLoop : MonoBehaviour
{
    private const string SCORE_TEXT = "SCORE: {0}";
    private const string HIGH_SCORE_TEXT = "HIGH SCORE: {0}";
    private const string TIME_TEXT = "TIME: {0} s";
    private const string LATENCY_TEXT = "LATENCY: {0} s";
    private const string FUEL_TEXT = "FUEL: {0} %";
    private const string GAME_SCENE = "Game";
    private const string MENU_SCENE = "MainMenu";
    private const string HIGH_SCORE_PREF = "high_score";
    private const string MUSIC_ON_PREF = "music_on";
    private const string SOUND_ON_PREF = "sound_on";

    [Header("Settings")]
    [SerializeField] private float maxFuel;
    [SerializeField] private float latencyFactor;
    [SerializeField] private float fuelCost;
    [SerializeField] private float idleFuelCost;

    [Header("Objects")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI latencyText;
    [SerializeField] private TextMeshProUGUI fuelText;
    [SerializeField] private FillBar fuelBar;
    [SerializeField] private Tomato tomatoPrefab;
    [SerializeField] private Button quitButton;
    [SerializeField] private AudioSource bgm;

    [Header("Game Over")]
    [SerializeField] private GameObject gameOverObject;
    [SerializeField] private GameObject highScoreObject;
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private TextMeshProUGUI outOfFuelText;
    [SerializeField] private Button playButton;
    [SerializeField] private Button menuButton;

    private int highScore;
    private int score;
    private float timer;
    private float latency;
    private int moves;
    private float fuel;
    private bool gameActive;
    private bool musicOn;
    private bool soundOn;

    public int Score { get { return score; } }
    public float Timer { get { return timer; } } 
    public float Latency { get { return latency; } } 
    public int Moves { get { return moves; } } 
    public float Fuel { get { return fuel; } } 
    public bool GameActive { get { return gameActive; } } 
    public bool SoundOn{get{ return soundOn; }}
    public static GameLoop Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }

        highScore = PlayerPrefs.GetInt(HIGH_SCORE_PREF);

        playButton.onClick.AddListener(HandlePlayClick);
        menuButton.onClick.AddListener(HandleMenuClick);
        quitButton.onClick.AddListener(HandleQuitClick);
    }

    void Start()
    {
        var soundOnStr = PlayerPrefs.GetString(SOUND_ON_PREF);
        soundOn = soundOnStr != "false" ? true : false;
        var musicOnStr = PlayerPrefs.GetString(MUSIC_ON_PREF);
        musicOn = musicOnStr != "false" ? true : false;
        if (!musicOn)
        {
            bgm.Stop();
        }

        gameActive = true;
        gameOverObject.SetActive(false);
        score = 0;
        timer = 0;
        latency = 0;
        moves = 0;
        fuel = maxFuel;
        Instantiate(tomatoPrefab, this.transform);
        Instantiate(tomatoPrefab, this.transform);
        Instantiate(tomatoPrefab, this.transform);
    }

    void Update()
    {
        if (fuel <= 0) GameOver();

        if (gameActive)
        {
            timer += Time.deltaTime;
            latency += Time.deltaTime * latencyFactor;
            fuel -= Time.deltaTime * idleFuelCost;
        }

        scoreText.text = string.Format(SCORE_TEXT, score);
        timerText.text = string.Format(TIME_TEXT, (int)timer);
        latencyText.text = string.Format(LATENCY_TEXT, latency.ToString("#0.00"));
        fuelBar.SetFill(fuel, maxFuel);
    }

    public void AddScore()
    {
        if (!gameActive) return;
        score++;
        Instantiate(tomatoPrefab, this.transform);
        Instantiate(tomatoPrefab, this.transform);
    }

    public void AddMoves()
    {
        moves++;
        fuel -= fuelCost;
        if (fuel <= 0) GameOver();
    }

    private void GameOver(bool giveUp = false)
    {
        gameActive = false;
        gameOverObject.SetActive(true);

        if (giveUp) outOfFuelText.gameObject.SetActive(false);

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt(HIGH_SCORE_PREF, score);
            highScoreObject.SetActive(true);
        }
        highScoreText.text = string.Format(HIGH_SCORE_TEXT, highScore);
    }

    private void HandlePlayClick()
    {
        if (soundOn) playButton.GetComponent<AudioSource>().Play();
        StartCoroutine(ChangeScene(GAME_SCENE));
    }

    private void HandleMenuClick()
    {
        if (soundOn) menuButton.GetComponent<AudioSource>().Play();
        StartCoroutine(ChangeScene(MENU_SCENE));
    }

    private void HandleQuitClick()
    {
        if (soundOn) quitButton.GetComponent<AudioSource>().Play();
        GameOver(true);
    }
    
    private IEnumerator ChangeScene(string scene)
    {
        SceneChanger.Instance.ScreenFade(true);
        yield return new WaitForSeconds(0.1f);
        SceneManager.LoadScene(scene);
        SceneChanger.Instance.ScreenFade(false);
    }
}
