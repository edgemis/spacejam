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
    [SerializeField] private Rigidbody body;


    private bool moving;
    private Queue<Vector3> moveQueue = new();

    public void ResetVelocity()
    {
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
            if (GameLoop.Instance.SoundOn) audioSource.Play();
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
        ResetVelocity();
        speed *= direction.normalized.magnitude / direction.magnitude;
        moving = true;
        var dist = 0f;
        var magn = direction.magnitude;
        while (dist < magn)
        {
            var dt = Time.deltaTime;
            transform.Translate(direction * dt * speed);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, new Quaternion(0,0,0,1), 1);
            dist += magn * dt * speed;
            yield return new WaitForSeconds(dt);
        }
        ResetVelocity();
        GameLoop.Instance.AddMoves();
        moving = false;
    }

    public void PlayMeowSFX()
    {
        if (GameLoop.Instance.SoundOn && GameLoop.Instance.GameActive) meowSource.Play();
    }
}
