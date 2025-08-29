using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameLoop : MonoBehaviour
{
    private const string SCORE = "SCORE: {0}";
    private const string TIME = "TIME: {0}";

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private Tomato tomatoPrefab;

    private int score;
    public int Score { get { return score; } }
    private float timer;
    public float Timer { get { return timer; } }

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
        Instantiate(tomatoPrefab, this.transform);
        Instantiate(tomatoPrefab, this.transform);
        Instantiate(tomatoPrefab, this.transform);
    }

    void Update()
    {
        timer += Time.deltaTime;
        scoreText.text = string.Format(SCORE, score);
        timerText.text = string.Format(TIME, (int)timer);
    }

    public void AddScore()
    {
        score++;
        Instantiate(tomatoPrefab, this.transform);
        Instantiate(tomatoPrefab, this.transform);
    }
}
