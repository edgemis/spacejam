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
    [SerializeField] private Button resetButton;

    private Robo player;
    private Queue<Vector3> moveQueue = new();

    void Start()
    {
        player = FindObjectOfType<Robo>();
        backLeftButton.onClick.AddListener(() => Trigger(new Vector3(0, 0, -1)));
        backRightButton.onClick.AddListener(() => Trigger(new Vector3(-1, 0, 0)));
        frontLeftButton.onClick.AddListener(() => Trigger(new Vector3(1, 0, 0)));
        frontRightButton.onClick.AddListener(() => Trigger(new Vector3(0, 0, 1)));
        upButton.onClick.AddListener(() => Trigger(new Vector3(0, 1, 0)));
        downButton.onClick.AddListener(() => Trigger(new Vector3(0, -1, 0)));
        resetButton.onClick.AddListener(() => player.ResetOrientation());
        // backLeftButton.onClick.AddListener(() => moveQueue.Enqueue(new Vector3(0, 0, -1)));
        // backRightButton.onClick.AddListener(() => moveQueue.Enqueue(new Vector3(-1, 0, 0)));
        // frontLeftButton.onClick.AddListener(() => moveQueue.Enqueue(new Vector3(1, 0, 0)));
        // frontRightButton.onClick.AddListener(() => moveQueue.Enqueue(new Vector3(0, 0, 1)));
        // upButton.onClick.AddListener(() => moveQueue.Enqueue(new Vector3(0, 1, 0)));
        // downButton.onClick.AddListener(() => moveQueue.Enqueue(new Vector3(0, -1, 0)));
        // resetButton.onClick.AddListener(Trigger);
    }

    private void Trigger(Vector3 vector)
    {
        player.TryMove(vector);
    }

    private void Trigger()
    {
        player.TryMove(moveQueue);
        moveQueue.Clear();
    }
}
