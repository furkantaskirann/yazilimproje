using UnityEngine;
using UnityEngine.SceneManagement;

public class KnifeCollision : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // 🟥 Bıçağa çarptıysa (önceden saplanmış)
        if (other.CompareTag("StuckKnife"))
        {
            Debug.Log("Bıçağa çarptın! Oyun sıfırlanıyor...");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        // 🔴 Yasak bölgeye saplandıysa
        if (other.CompareTag("Forbidden"))
        {
            Debug.Log("Yasak bölgeye saplandı! Level yeniden başlatılıyor...");
            GameManager.instance.RestartLevel();
        }

        // 💣 Mayına saplandıysa
        if (other.CompareTag("Mine"))
        {
            Debug.Log("Mayın vuruldu! Tüm portakallar sıfırlandı.");
            PlayerPrefs.SetInt("Oranges", 0);
            PlayerPrefs.Save();
            Destroy(other.gameObject);
        }

        // 🍊 Portakala saplandıysa
        if (other.CompareTag("Orange"))
        {
            OrangeManager.instance.AddOranges(1);
            Destroy(other.gameObject);
        }
    }
}