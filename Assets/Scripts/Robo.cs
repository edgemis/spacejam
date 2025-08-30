using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Robo : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioSource meowSource;
    [SerializeField] private AudioClip meowClip;
    [SerializeField] private AudioClip moveClip;

    private bool moving;
    private Rigidbody body;
    private Queue<Vector3> moveQueue = new();

    private void Start()
    {
        body = GetComponent<Rigidbody>();
    }

    public void ResetOrientation()
    {
        transform.eulerAngles = new Vector3(0, 0, 0);
        body.velocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
    }

    private void Update()
    {
        if (!moving && moveQueue.Count > 0 && GameLoop.Instance.GameActive)
        {
            StartCoroutine(Move(moveQueue.Dequeue()));
        }

        if (moving && audioSource.isPlaying == false)
        {
            audioSource.Play();
        }
        else if (!moving)
        {
            audioSource.Stop();
        }
    }

    public void AddMoves(Queue<Vector3> moveValues)
    {
        while (moveValues.Count > 0)
        {
            moveQueue.Enqueue(moveValues.Dequeue());
        }
    }

    private IEnumerator Move(Vector3 direction)
    {
        ResetOrientation();
        speed *= direction.normalized.magnitude / direction.magnitude;
        moving = true;
        var dist = 0f;
        var magn = direction.magnitude;
        while (dist < magn)
        {
            var dt = Time.deltaTime;
            transform.Translate(direction * dt * speed);
            dist += magn * dt * speed;
            yield return new WaitForSeconds(dt);
        }
        ResetOrientation();
        GameLoop.Instance.AddMoves();
        moving = false;
    }

    public void PlayMeowSFX()
    {
        meowSource.Play();
    }
}
