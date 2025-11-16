using UnityEngine;

public class PokeballHit : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Target"))
        {
            collision.gameObject.GetComponent<CaptureTarget>().Capture();
            Destroy(gameObject);
        }
    }
}
