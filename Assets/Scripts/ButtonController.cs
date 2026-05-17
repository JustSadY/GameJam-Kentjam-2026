using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;
using TMPro;

public class ButtonController : MonoBehaviour
{
    [SerializeField] public GameObject creditsPanel;

    public void playbutton()
    {
        int mevcutSahneIndex = SceneManager.GetActiveScene().buildIndex;


        int sonrakiSahneIndex = mevcutSahneIndex + 1;


        if (sonrakiSahneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(sonrakiSahneIndex);
        }
        else
        {
            SceneManager.LoadScene(0);
        }
    }

    public void exitbutton()
    {
        Application.Quit();
    }

    public void credits()
    {
        if (creditsPanel != null)
        {
            bool currentStatus = creditsPanel.activeSelf;
            creditsPanel.SetActive(!currentStatus);
        }
    }
}