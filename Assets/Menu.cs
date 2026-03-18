using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public GameObject menupanel;
    public GameObject settingpanel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        menupanel.SetActive(true);
        settingpanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void StartButton(string scenename)
        {
        SceneManager.LoadScene(scenename);
        }
    public void SettingButton()
    {
        menupanel.SetActive(false);
        settingpanel.SetActive(true);
    }
    public void BackButton()
    {
        menupanel.SetActive(true);
        settingpanel.SetActive(false);
    }
    public void QuitButton()
    {
        Application.Quit();
    }
}
