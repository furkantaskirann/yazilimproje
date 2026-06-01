using UnityEngine;

public class Knife : MonoBehaviour
{
    private bool hasHit = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return; 

        if (other.CompareTag("Target"))
        {
            hasHit = true;
            transform.SetParent(other.transform);
            gameObject.tag = "StuckKnife";

            Destroy(GetComponent<Rigidbody2D>());
            GetComponent<KnifeMovement>().enabled = false;
            this.enabled = false;

            GameManager.instance.OnKnifeStuck();
        }
        else if (other.CompareTag("StuckKnife"))
        {
            hasHit = true;
            Debug.Log("Bıçağa çarptın!");
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
            );
        }
    }
}