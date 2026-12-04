using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;


public class CarProgress : MonoBehaviour
{
    public Transform[] racers;
    public Transform[] checkpoints;
    public int currentCheckpointIndex;
    public int playerPosition;
    public TMP_Text positionText;
    float closestDistance;

    public List<Transform> cars = new List<Transform>();

    
    public float[] racerDistances;

    private void FixedUpdate()
    {
        if (currentCheckpointIndex > 8)
        {
            currentCheckpointIndex = 0;
        }

        racerDistances = new float[racers.Length];
        for (int i = 0; i < racers.Length; i++)
        {
            racerDistances[i] = Vector3.Distance(checkpoints[currentCheckpointIndex].position, racers[i].position);

        }
        Array.Sort(racerDistances);

        int closestRacerIndex = 0;



        closestDistance = racerDistances[0];

        for (int i = 0; i < racerDistances.Length; i++)
        {
            if (racerDistances[i] == Vector3.Distance(checkpoints[currentCheckpointIndex].position, racers[3].position)) //3 is Player
            {
                playerPosition = i + 1; //+1 to account for array starting at 0

            }
            //if(playerPosition -1 < i)
            //{
            //    CPURacer[] racers = FindObjectsByType<CPURacer>(FindObjectsSortMode.None);
            //    racers[i].SetSpeed(20);
            //}
            if (playerPosition == 1 && racerDistances[i] != Vector3.Distance(checkpoints[currentCheckpointIndex].position, racers[3].position))
            {
                CPURacer[] racers = FindObjectsByType<CPURacer>(FindObjectsSortMode.None);
                racers[i].SetSpeed(20);
            }
            else
            {
                CPURacer[] racers = FindObjectsByType<CPURacer>(FindObjectsSortMode.None);
                racers[i].SetSpeed(9);
            }

            if (racerDistances[i] < closestDistance)
            {
                closestDistance = racerDistances[i];
                closestRacerIndex = i;
            }
            positionText.text = ($"{playerPosition}/4");
        }

        
    }
        

        
       // playerInFirst = racers[closestRacerIndex].gameObject;

    
    public void CheckPositon(GameObject racer)
    {
        float checkPosition = Vector3.Distance(checkpoints[currentCheckpointIndex].position, racer.transform.position);
        //for (int i = 0; i < racerDistances.Length; i++)
        //{
        if (racer.gameObject.CompareTag("Player"))
        {
            
            CharacterController player = racer.GetComponent<CharacterController>();
            PlayerController playercontroller = racer.GetComponent<PlayerController>();

            if (playercontroller.checkpoints[1] == true)
            {
                playercontroller.checkpoints[0] = true;
            }
            else if (playercontroller.checkpoints[2] == true)
            {
                playercontroller.checkpoints[0] = true;
                playercontroller.checkpoints[1] = true;
            }
            else if (playercontroller.checkpoints[3] == true)
            {
                playercontroller.checkpoints[0] = true;
                playercontroller.checkpoints[1] = true;
                playercontroller.checkpoints[2] = true;
            }
            player.enabled = false;
            racer.transform.position = checkpoints[currentCheckpointIndex].transform.position;

            player.enabled = true;
        }
        else if (racer.gameObject.CompareTag("Enemy"))
        {
            CPURacer CPURacer = racer.gameObject.GetComponent<CPURacer>();
            //CharacterController player = racer.GetComponent<CharacterController>();
            //player.enabled = false;
            racer.transform.position = checkpoints[currentCheckpointIndex].transform.position;
            CPURacer.SetNewTarget(currentCheckpointIndex);
            //player.enabled = true;
        }
        else if (checkPosition != closestDistance)
        {
            Debug.Log("made it through");
            racer.transform.position = checkpoints[currentCheckpointIndex].transform.position;
        }
        //}
        
        
    }
}
