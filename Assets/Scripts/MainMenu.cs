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
    private const string SOUND_ON_PREF = "sound_on";
    private const string MUSIC_ON_PREF = "music_on";
    private const string GAME_SCENE = "Game";
    private const string SCORE_TEXT = "HIGH SCORE: {0}";
    private const string BGM_TEXT = "BGM";
    private const string SFX_TEXT = "SFX";
    private const string ON_TEXT = " ON";
    private const string OFF_TEXT = " <color=#ED816E>OFF</color>";

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private Button playButton;
    [SerializeField] private Button bgmButton;
    [SerializeField] private Button sfxButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private AudioSource bgm;
    //[SerializeField] private Button infoButton;
    //[SerializeField] private Button infoObject;

    private int highScore;
    private bool soundOn;
    private bool musicOn;

    private void Awake()
    {
        highScore = PlayerPrefs.GetInt(HIGH_SCORE_PREF);
        var soundOnStr = PlayerPrefs.GetString(SOUND_ON_PREF);
        soundOn = soundOnStr != "false" ? true : false;
        if (!soundOn)
        {
            //bgm.Stop();
            sfxButton.GetComponentInChildren<TextMeshProUGUI>().text = SFX_TEXT + OFF_TEXT;
        }
        else
        {
            sfxButton.GetComponentInChildren<TextMeshProUGUI>().text = SFX_TEXT + ON_TEXT;
        }

        var musicOnStr = PlayerPrefs.GetString(MUSIC_ON_PREF);
        musicOn = musicOnStr != "false" ? true : false;
        if (!musicOn)
        {
            bgm.Stop();
            bgmButton.GetComponentInChildren<TextMeshProUGUI>().text = BGM_TEXT + OFF_TEXT;
        }
        else
        {
            bgmButton.GetComponentInChildren<TextMeshProUGUI>().text = BGM_TEXT + ON_TEXT;
        }

        scoreText.text = string.Format(SCORE_TEXT, highScore);
        playButton.onClick.AddListener(HandlePlayClicked);
        bgmButton.onClick.AddListener(HandleBgmClicked);
        sfxButton.onClick.AddListener(HandleSfxClicked);
#if UNITY_WEBGL
        quitButton.gameObject.SetActive(false);
#else
        quitButton.onClick.AddListener(() => Application.Quit());
#endif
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
        if (soundOn) playButton.GetComponent<AudioSource>().Play();
        StartCoroutine(ChangeScene(GAME_SCENE));
    }

    private void HandleBgmClicked()
    {
        if (soundOn) bgmButton.GetComponent<AudioSource>().Play();
        musicOn = !musicOn;
        if (musicOn)
        { 
            PlayerPrefs.SetString(MUSIC_ON_PREF, "true");
            bgm.Play();
            bgmButton.GetComponentInChildren<TextMeshProUGUI>().text = BGM_TEXT + ON_TEXT;
        }
        else
        {
            PlayerPrefs.SetString(MUSIC_ON_PREF, "false");
            bgm.Stop();
            bgmButton.GetComponentInChildren<TextMeshProUGUI>().text = BGM_TEXT + OFF_TEXT;
        }    
    }

    private void HandleSfxClicked()
    {
        soundOn = !soundOn;
        if (soundOn)
        {
            sfxButton.GetComponent<AudioSource>().Play();
            PlayerPrefs.SetString(SOUND_ON_PREF, "true");
            //bgm.Play();
            sfxButton.GetComponentInChildren<TextMeshProUGUI>().text = SFX_TEXT + ON_TEXT;
        }
        else
        {
            PlayerPrefs.SetString(SOUND_ON_PREF, "false");
            //bgm.Stop();
            sfxButton.GetComponentInChildren<TextMeshProUGUI>().text = SFX_TEXT + OFF_TEXT;
        }    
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