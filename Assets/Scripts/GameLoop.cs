using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameLoop : MonoBehaviour
{
    private const string SCORE = "SCORE: {0}";
    private const string HIGH_SCORE = "HIGH SCORE: {0}";
    private const string TIME = "TIME: {0} s";
    private const string LATENCY = "LATENCY: {0} s";
    private const string FUEL = "FUEL: {0} %";
    private const float MAX_FUEL = 100f;
    private const string GAME_SCENE = "Game";
    private const string MENU_SCENE = "MainMenu";
    private const string HIGH_SCORE_PREF = "high_score";

    [Header("Settings")]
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

    [Header("Objects")]
    [SerializeField] private GameObject gameOverObject;
    [SerializeField] private GameObject highScoreObject;
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private TextMeshProUGUI outOfFuelText;
    [SerializeField] private Button playButton;
    [SerializeField] private Button menuButton;

    private int highScore;
    private int score;
    public int Score { get { return score; } }
    private float timer;
    public float Timer { get { return timer; } }
    private float latency;
    public float Latency { get { return latency; } }
    private int moves;
    public int Moves { get { return moves; } }
    private float fuel;
    public float Fuel { get { return fuel; } }
    private bool gameActive;
    public bool GameActive { get { return gameActive; } }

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
        gameActive = true;
        gameOverObject.SetActive(false);
        score = 0;
        timer = 0;
        latency = 0;
        moves = 0;
        fuel = MAX_FUEL;
        Instantiate(tomatoPrefab, this.transform);
        Instantiate(tomatoPrefab, this.transform);
        Instantiate(tomatoPrefab, this.transform);
    }

    void Update()
    {
        if (gameActive)
        {
            timer += Time.deltaTime;
            latency += Time.deltaTime * latencyFactor;
            fuel -= Time.deltaTime * idleFuelCost;
        }

        scoreText.text = string.Format(SCORE, score);
        timerText.text = string.Format(TIME, (int)timer);
        latencyText.text = string.Format(LATENCY, latency.ToString("#0.00"));
        fuelBar.SetFill(fuel, MAX_FUEL);
    }

    public void AddScore()
    {
        if (!gameActive) return;
        score++;
        Instantiate(tomatoPrefab, this.transform);
        Instantiate(tomatoPrefab, this.transform);
        //latency += 0.1f;
    }

    public void AddMoves()
    {
        moves++;
        //latency += 0.01f;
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
        highScoreText.text = string.Format(HIGH_SCORE, highScore);
    }

    private void HandlePlayClick()
    {
        playButton.GetComponent<AudioSource>().Play();
        StartCoroutine(ChangeScene(GAME_SCENE));
    }

    private void HandleMenuClick()
    {
        menuButton.GetComponent<AudioSource>().Play();
        StartCoroutine(ChangeScene(MENU_SCENE));
    }

    private void HandleQuitClick()
    {
        quitButton.GetComponent<AudioSource>().Play();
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
