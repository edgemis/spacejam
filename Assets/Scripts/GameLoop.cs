using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameLoop : MonoBehaviour
{
    private const string SCORE = "SCORE: {0}";
    private const string TIME = "TIME: {0} s";
    private const string LATENCY = "LATENCY: {0} s";
    private const string FUEL = "FUEL: {0} %";

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI latencyText;
    [SerializeField] private TextMeshProUGUI fuelText;
    [SerializeField] private Tomato tomatoPrefab;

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
    }

    void Start()
    {
        score = 0;
        timer = 0;
        latency = 0;
        moves = 0;
        fuel = 100f;
        Instantiate(tomatoPrefab, this.transform);
        Instantiate(tomatoPrefab, this.transform);
        Instantiate(tomatoPrefab, this.transform);
    }

    void Update()
    {
        timer += Time.deltaTime;
        scoreText.text = string.Format(SCORE, score);
        timerText.text = string.Format(TIME, (int)timer);
        latencyText.text = string.Format(LATENCY, latency.ToString("#0.00"));
        fuelText.text = string.Format(FUEL, fuel.ToString("#0"));
    }

    public void AddScore()
    {
        score++;
        Instantiate(tomatoPrefab, this.transform);
        Instantiate(tomatoPrefab, this.transform);
        //latency += 0.1f;
    }

    public void AddMoves()
    {
        moves++;
        latency += 0.01f;
        fuel -= 0.05f;
    }
}
