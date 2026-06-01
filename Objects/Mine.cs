using UnityEngine;

public class Mine : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Knife"))
        {
            Debug.Log("Mayın vuruldu! Portakallar sıfırlandı!");
            PlayerPrefs.SetInt("Oranges", 0);
            PlayerPrefs.Save();
            Destroy(gameObject);
        }
    }
}