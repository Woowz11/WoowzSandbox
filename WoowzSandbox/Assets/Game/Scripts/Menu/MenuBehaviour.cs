using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class MenuBehaviour : MonoBehaviour
{
    public GameObject Background;
    public GameObject OpenPanel = null;
    public GameObject C = null;
    private void Awake()
    {
        C = transform.gameObject;
    }

    public void Button_Back()
    {
        OpenPanel.SetActive(false);
        Background.SetActive(false);
    }

    public void Button_Singleplayer()
    {
        SceneManager.LoadScene(1);
    }

    public void Button_Multiplayer()
    {
        SceneManager.LoadScene(1);
    }

    public void Button_Play()
    {
        Background.SetActive(true);
        OpenPanel = C.transform.Find("Play_Panel").gameObject;
        OpenPanel.SetActive(true);
    }

    public void Button_Settings()
    {
        Background.SetActive(true);

        Background.SetActive(false);
    }

    public void Button_About()
    {
        Background.SetActive(true);

        Background.SetActive(false);
    }

    public void Button_Exit()
    {
        Application.Quit();
    }
}
