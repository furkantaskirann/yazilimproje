using UnityEngine;
using UnityEngine.SceneManagement;

public class ContinueManager : MonoBehaviour
{
    public void OnClickAttack()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void OnClickRestart()
    {
        PlayerPrefs.SetInt("CurrentLevel", 1);
        PlayerPrefs.Save();
        SceneManager.LoadScene("SampleScene");
    }
}