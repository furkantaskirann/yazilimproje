using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject[] knifePrefabs;
    public static GameManager instance;
    public int orangeScore = 0;

    public GameObject knifePrefab;
    public Transform spawnPoint;
    public Text levelText;

    public int level = 1;
    public int knifeCount;
    public int knivesThrown;

    private GameObject currentKnife;
    private bool isLevelComplete = false; 

    void Awake()
    {
        instance = this;
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void Start()
    {
        level = PlayerPrefs.GetInt("CurrentLevel", 1);
        knifeCount = 5 + level;
        knivesThrown = 0;
        isLevelComplete = false; 

        UpdateLevelText();
        SpawnKnife();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && currentKnife != null)
        {
            currentKnife.GetComponent<KnifeMovement>().enabled = true;
            currentKnife = null;
        }
    }

    public void SpawnKnife()
    {
        if (knivesThrown >= knifeCount) return;

        int selectedKnife = PlayerPrefs.GetInt("SelectedKnife", 0);

        if (selectedKnife < 0 || selectedKnife >= knifePrefabs.Length)
        {
            Debug.LogError("SEÇİLEN BIÇAK DİZİ DIŞINDA! Index: " + selectedKnife);
            return;
        }

        currentKnife = Instantiate(knifePrefabs[selectedKnife], spawnPoint.position, Quaternion.identity);
        currentKnife.GetComponent<KnifeMovement>().enabled = false;
        knivesThrown++;
    }

    public void OnKnifeStuck()
    {
        if (isLevelComplete) return; 

        if (knivesThrown >= knifeCount)
        {
            isLevelComplete = true; 
            level++;
            PlayerPrefs.SetInt("CurrentLevel", level);
            PlayerPrefs.Save();

            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        else
        {
            SpawnKnife();
        }
    }

    void UpdateLevelText()
    {
        if (levelText != null)
        {
            levelText.text = "LEVEL " + level;
        }
    }

    public void AddOrange()
    {
        orangeScore++;
        Debug.Log("Toplam Meteor: " + orangeScore); 
    }
}