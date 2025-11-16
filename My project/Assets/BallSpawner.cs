using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    public GameObject pokeballPrefab;
    public Transform spawnPoint;
    public Transform target;

    public float throwForce = 10f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ThrowBall();
        }
    }

    void ThrowBall()
    {
        GameObject ball = Instantiate(pokeballPrefab, spawnPoint.position, Quaternion.identity);
        Rigidbody rb = ball.GetComponent<Rigidbody>();
        Vector3 dir = (target.position - spawnPoint.position).normalized;
        rb.AddForce(dir * throwForce, ForceMode.Impulse);
    }
}
