using UnityEngine;
using TMPro;
using System.Collections;

public class PointSystem : MonoBehaviour
{
    int playerPoints;
    public PlayerController playerController;

    [SerializeField]private GameObject finishUi;
    [SerializeField] private TMP_Text pointsUi;
    [SerializeField] private TMP_Text startUpUi;

    void Start()
    {
        Time.timeScale = 1f; //Resets to keep consistent

        finishUi = GameObject.Find("finishUI");
        pointsUi = GameObject.Find("Points").GetComponent<TMP_Text>();
        finishUi.SetActive(false);

        StartCoroutine(StartUp());
    }

    public void CheckPoints()
    {
        if (finishUi == null)
        {
            finishUi = GameObject.Find("finishUI");
            pointsUi = GameObject.Find("Points").GetComponent<TMP_Text>();
        }

        Time.timeScale = 0f;
        finishUi.SetActive(true);
        switch (ServiceHub.Instance.CarProgress.playerPosition)
        {
            case 1: //1st
                playerPoints += 9;
                break;
            case 2: //2nd
                playerPoints += 6;
                break;
            case 3: //3rd
                playerPoints += 3;
                break;
            default: //4th or below
                playerPoints += 1;
                break;
        }

        pointsUi.text = $"{playerPoints}Pts";
        Debug.Log(playerPoints);
    }

    private IEnumerator StartUp()
    {
        ServiceHub.Instance.UIManager.canPause = false;
        Time.timeScale = 0f;

        startUpUi.text = "3";
        yield return new WaitForSecondsRealtime(1f);
        startUpUi.text = "2";
        yield return new WaitForSecondsRealtime(1f);
        startUpUi.text = "1";
        yield return new WaitForSecondsRealtime(1f);

        Time.timeScale = 1f;

        ServiceHub.Instance.UIManager.canPause = true;
        startUpUi.text = "GO!";
        yield return new WaitForSecondsRealtime(3.5f);
        Destroy(startUpUi.gameObject);
    }
}