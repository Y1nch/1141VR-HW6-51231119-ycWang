using UnityEngine;

public class CaptureTarget : MonoBehaviour
{
    public GameObject effect;

    public void Capture()
    {
        Instantiate(effect, transform.position, Quaternion.identity);
        gameObject.SetActive(false);
    }
}
