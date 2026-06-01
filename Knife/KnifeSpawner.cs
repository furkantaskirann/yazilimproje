using UnityEngine;
using UnityEngine.InputSystem;

public class KnifeSpawner : MonoBehaviour
{
    public GameObject[] knifePrefabs; 
    public AudioClip[] knifeThrowSounds; 
    public Transform spawnPoint;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            int selectedKnife = PlayerPrefs.GetInt("SelectedKnife", 0);

            if (selectedKnife >= 0 && selectedKnife < knifePrefabs.Length)
            {
                Instantiate(knifePrefabs[selectedKnife], spawnPoint.position, Quaternion.identity);

                if (selectedKnife < knifeThrowSounds.Length)
                {
                    audioSource.PlayOneShot(knifeThrowSounds[selectedKnife]);
                }
            }
            else
            {
                Debug.LogWarning("Seçilen bıçak indeksi geçersiz!");
            }
        }
    }
}