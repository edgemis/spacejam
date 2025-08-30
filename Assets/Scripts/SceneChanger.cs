using UnityEngine;

public class SceneChanger : MonoBehaviour
{
    private const string FADE_IN_ANIM = "fade_in";
    private const string FADE_OUT_ANIM = "fade_out";

    [SerializeField] private Animator fade;

    public static SceneChanger Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }

    public void ScreenFade(bool fadeIn = true)
    {
        gameObject.SetActive(true);
        if (fadeIn) fade.Play(FADE_IN_ANIM, 0, 0);
        else fade.Play(FADE_OUT_ANIM, 0, 0);
    }
}

