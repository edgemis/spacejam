using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


public class Robo : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private AudioSource audioSource;

    private InputAction moveAction;
    private InputAction resetAction;
    private bool moving;
    private Rigidbody body;
    private Queue<Vector3> moveQueue = new();

    private void Start()
    {
        body = GetComponent<Rigidbody>();
        //moveAction = GetComponent<PlayerInput>().actions.FindAction("Move");
        // resetAction = GetComponent<PlayerInput>().actions.FindAction("Fire");
    }

    public void ResetOrientation()
    {
        this.transform.eulerAngles = new Vector3(0, 0, 0);
        body.velocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
    }

    private void Update()
    {
        // if (resetAction.triggered)
        // {
        //     ResetOrientation();
        // }

        //Vector2 moveValue = moveAction.ReadValue<Vector2>();
        //TryMove(moveValue);

        if (!moving && moveQueue.Count > 0 && GameLoop.Instance.GameActive)
        {
            TryMove(moveQueue.Dequeue());
        }
    }

    public void TryMove(Vector3 moveValue)
    {
        if (moveValue.x >= 0.5) moveValue.x = 1;
        else if (moveValue.x <= -0.5) moveValue.x = -1;
        else moveValue.x = 0;
        if (moveValue.y >= 0.5) moveValue.y = 1;
        else if (moveValue.y <= -0.5) moveValue.y = -1;
        else moveValue.y = 0;
        if (moveValue.z >= 0.5) moveValue.z = 1;
        else if (moveValue.z <= -0.5) moveValue.z = -1;
        else moveValue.z = 0;
        if (!moving && moveValue != new Vector3(0, 0, 0)) StartCoroutine(Move(moveValue));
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

    public void PlaySFX()
    {
        audioSource.Play(); 
     }
}
