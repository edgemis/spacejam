using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tomato : MonoBehaviour
{
    [SerializeField] private Rigidbody body;
    // Start is called before the first frame update
    void Start()
    {
        transform.position = new Vector3(Random.Range(-4f, 4f), Random.Range(0f,7f), Random.Range(-4f, 4f));
        body.AddForce(new Vector3(Random.Range(0,1f), 0, Random.Range(0,1f)), ForceMode.Impulse);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(this.gameObject);
            GameLoop.Instance.AddScore();
            collision.gameObject.GetComponent<Robo>().ResetOrientation();
        }

        else
        {
            body.AddForce(body.velocity.normalized * -2, ForceMode.Impulse);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
