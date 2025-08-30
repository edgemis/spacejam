using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private const string HIGH_SCORE_PREF = "high_score";
    private const string GAME_SCENE = "Game";
    private const string SCORE_TEXT = "HIGH SCORE: {0}";

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private Button playButton;
    //[SerializeField] private Button infoButton;
    //[SerializeField] private Button infoObject;

    private int highScore;

    private void Awake()
    {
        highScore = PlayerPrefs.GetInt(HIGH_SCORE_PREF);
        scoreText.text = string.Format(SCORE_TEXT, highScore);
        playButton.onClick.AddListener(HandlePlayClicked);
        // infoButton.onClick.AddListener(HandleInfoClicked);
        // infoObject.gameObject.SetActive(false);
        // infoObject.onClick.AddListener(CloseInfo);
    }

    private void OnDestroy()
    {
        playButton.onClick.RemoveListener(HandlePlayClicked);
        //infoButton.onClick.RemoveListener(HandleInfoClicked);
    }

    private void HandlePlayClicked()
    {
        playButton.GetComponent<AudioSource>().Play();
        StartCoroutine(ChangeScene(GAME_SCENE));
    }

    // private void HandleInfoClicked()
    // {
    //     infoObject.gameObject.SetActive(true);
    // }

    // private void CloseInfo()
    // {
    //     infoObject.gameObject.SetActive(false);
    // }
    
    private IEnumerator ChangeScene(string scene)
    {
        SceneChanger.Instance.ScreenFade(true);
        yield return new WaitForSeconds(0.1f);
        SceneManager.LoadScene(scene);
        SceneChanger.Instance.ScreenFade(false);
    }
}