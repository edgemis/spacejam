using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Controls : MonoBehaviour
{
    [SerializeField] private Button backLeftButton;
    [SerializeField] private Button backRightButton;
    [SerializeField] private Button frontLeftButton;
    [SerializeField] private Button frontRightButton;
    [SerializeField] private Button upButton;
    [SerializeField] private Button downButton;
    [SerializeField] private Button goButton;
    [SerializeField] private Button resetButton;


    [SerializeField] private Transform commandArea;
    [SerializeField] private Color commandColor;

    private Robo player;
    private Queue<Vector3> moveQueue = new();

    void Start()
    {
        player = FindObjectOfType<Robo>();
        backLeftButton.onClick.AddListener(() => Enqueue(new Vector3(0, 0, -1), backLeftButton));
        backRightButton.onClick.AddListener(() => Enqueue(new Vector3(-1, 0, 0), backRightButton));
        frontLeftButton.onClick.AddListener(() => Enqueue(new Vector3(1, 0, 0), frontLeftButton));
        frontRightButton.onClick.AddListener(() => Enqueue(new Vector3(0, 0, 1), frontRightButton));
        upButton.onClick.AddListener(() => Enqueue(new Vector3(0, 1, 0), upButton));
        downButton.onClick.AddListener(() => Enqueue(new Vector3(0, -1, 0), downButton));
        goButton.onClick.AddListener(() => StartCoroutine(Trigger()));
        resetButton.onClick.AddListener(() =>ResetQueue(true));
    }

    private void Enqueue(Vector3 vector, Button button)
    {
        if (GameLoop.Instance.SoundOn) button.GetComponent<AudioSource>().Play();
        moveQueue.Enqueue(vector);
        var arrow = Instantiate(button.GetComponentsInChildren<Image>()[1], commandArea);
        arrow.color = commandColor;
    }

    private void ResetQueue(bool sound = false)
    {
        if (sound && GameLoop.Instance.SoundOn) resetButton.GetComponent<AudioSource>().Play();
        moveQueue.Clear();
        foreach (Transform child in commandArea)
        {
            Destroy(child.gameObject);
        }
    }

    private IEnumerator Trigger()
    {
        if (GameLoop.Instance.SoundOn) goButton.GetComponent<AudioSource>().Play();
        var copy = new Queue<Vector3>(moveQueue);
        ResetQueue();
        yield return new WaitForSeconds(GameLoop.Instance.Latency);
        player.AddMoves(copy);
        
    }
}
