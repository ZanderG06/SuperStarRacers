using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public GameObject mainMenu;
    public GameObject characterSelect;
    public GameObject trackSelect;
    public GameObject credits;
    public GameObject controls;
    public GameObject pauseMenu;

    public bool canPause = true;

    public void OnPause()
    {
        if (canPause)
        {
            if(Time.timeScale == 1f) Time.timeScale = 0f;
            else Time.timeScale = 1f;
            
            pauseMenu.SetActive(!pauseMenu.activeSelf);
        }
    }

    public void ChangeUI(int uiIndex)
    {
        ResetUI();
        switch (uiIndex)
        {
            case 0:
                mainMenu.SetActive(true);
                break;
            case 1:
                characterSelect.SetActive(true);
                break;
            case 2:
                trackSelect.SetActive(true);
                break;
            case 3:
                credits.SetActive(true);
                break;
            default:
                controls.SetActive(true);
                break;
        }
    }

    public void ChangeScene(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

    public void ChangeCharacter(int playerIndex)
    {
        PlayerController.playerIndex = playerIndex;
    }

    public void Quit()
    {
        Application.Quit();
    }

    private void ResetUI()
    {
        mainMenu.SetActive(false);
        characterSelect.SetActive(false);
        trackSelect.SetActive(false);
        credits.SetActive(false);
        controls.SetActive(false);
    }

    public void OnRestart()
    {
        SceneManager.LoadScene(1);
    }
}