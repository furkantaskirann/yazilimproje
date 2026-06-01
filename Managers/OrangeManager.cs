using UnityEngine;
using TMPro; 

public class OrangeManager : MonoBehaviour
{
    public static OrangeManager instance;

    public int orangeCount;     
    public TMP_Text orangeText; 

    private void Awake()
    {
        if (instance == null)
        {
            instance = this; 
            DontDestroyOnLoad(gameObject); 
            orangeCount = PlayerPrefs.GetInt("Oranges", 0);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (!PlayerPrefs.HasKey("Oranges"))
        {
            PlayerPrefs.SetInt("Oranges", 25);
        }
    }

    private void Update()
    {
        if (orangeText != null)
            orangeText.text = "METEOR: " + orangeCount;
    }

    public void AddOranges(int amount)
    {
        orangeCount += amount; 
        PlayerPrefs.SetInt("Oranges", orangeCount); 
    }

    public bool SpendOranges(int amount)
    {
        if (orangeCount >= amount)
        {
            orangeCount -= amount; 
            PlayerPrefs.SetInt("Oranges", orangeCount); 
            return true; 
        }
        return false;
    }
}