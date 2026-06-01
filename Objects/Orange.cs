using UnityEngine;

public class Orange : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Knife"))
        {
            GameManager.instance.AddOrange();
            Destroy(gameObject);
        }
    }
}