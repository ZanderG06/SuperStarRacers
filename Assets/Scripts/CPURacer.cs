using UnityEngine;
using UnityEngine.AI;

public class CPURacer : MonoBehaviour
{
    private NavMeshAgent navMeshAgent;
    public Transform target;
    public CPURacer[] instance;
    public GameObject[] enemies;
    public PickupRotator test;

    public int currentTargetIndex = 0;
    public GameObject[] checkpoints;

    float randomUseOfItems;

    void Start()
    {
        randomUseOfItems = Random.Range(0f, 25f);
        enemies = GameObject.FindGameObjectsWithTag("Enemy");
         
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {

        navMeshAgent.SetDestination(checkpoints[currentTargetIndex].transform.position);
        if(test != null)
        {
            Debug.Log("has an item");
            randomUseOfItems -= 1f * Time.deltaTime;
            if(randomUseOfItems <= 0f)
            {
                Debug.Log("used Item");
                test.MyIntract();
                test = null;
                randomUseOfItems = Random.Range(0f, 25f);
            }
            
        }
        /*
        if(target != null)
        {
            navMeshAgent.SetDestination(target.transform.position);
        }*/
        //if(Vector3.Distance(this.transform.position, enemies[0].transform.position) <= 1)
        //{
        //    SetSpeed(15);
        //}

        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Respawn"))
        {
            Debug.Log("it works");
            currentTargetIndex += 1;
            if (currentTargetIndex > 3)
            {
                currentTargetIndex = 0;
            }
        }

        if (other.transform == ServiceHub.Instance.CarProgress.checkpoints[ServiceHub.Instance.CarProgress.currentCheckpointIndex])
        {
            ServiceHub.Instance.CarProgress.currentCheckpointIndex += 1;
        }
    }
    public void SetSpeed(float speed)
    {
        navMeshAgent.speed = speed;
    }
    public void SetNewTarget(int target)
    {
        if(target == 1 || target == 1)
        {
            currentTargetIndex = 1;
        }
        if (target == 4)
        {
            currentTargetIndex = 2;
        }
        if (target == 6)
        {
            currentTargetIndex = 3;
        }
        if (target == 8)
        {
            currentTargetIndex = 0;
        }
    }
}