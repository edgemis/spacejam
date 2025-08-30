using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tomato : MonoBehaviour
{
    private const string PLAYER_TAG = "Player";

    [SerializeField] private Rigidbody body;
    [SerializeField] private ParticleSystem particles;

    void Start()
    {
        transform.position = new Vector3(Random.Range(-4f, 4f), Random.Range(0f, 7f), Random.Range(-4f, 4f));
        body.AddForce(new Vector3(Random.Range(0, 1f), 0, Random.Range(0, 1f)), ForceMode.Impulse);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag(PLAYER_TAG))
        {
            //particles.Play();
            Destroy(this.gameObject);
            // body.isKinematic = false;
            // GetComponent<Collider>().enabled = false;
            // StartCoroutine(DestroySelf());
            GameLoop.Instance.AddScore();
            var robo = collision.gameObject.GetComponentInParent<Robo>();
            robo.ResetOrientation();
            robo.PlayMeowSFX();
        }

        else
        {
            body.AddForce(body.velocity.normalized * -2f, ForceMode.Impulse);
        }
    }

    // private IEnumerator DestroySelf()
    // {
    //     yield return new WaitForSeconds(1);
    //     Destroy(this.gameObject);
    // }
}
