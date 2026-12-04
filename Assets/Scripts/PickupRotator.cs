using UnityEngine;

public class PickupRotator : MonoBehaviour, IMyIntract
{

    public PlayerController player;

    CPURacer[] instance;

    public CPURacer Racers;

    public GameObject cube;

    public GameObject objectGame;

    public GameObject blindObject;

    public float timer = 1f;

    public bool isStarted = false;

    private string item;

    public AudioSource itemSound;

    float distanceBehind = 2f;
    private MeshRenderer mesh;
    private BoxCollider collider;
    // speed boost, banaa/stop movement, switch position, blind player and slow oppents
    public int RandomItemNum;
    float wait;

    void Start()
    {
        blindObject.SetActive(false);
        mesh = gameObject.GetComponent<MeshRenderer>();
        collider = gameObject.GetComponent<BoxCollider>();
        
    }
    void Update()
    {
        Debug.Log("is Updateing");

        transform.Rotate(new Vector3(15, 30, 45) * Time.deltaTime);
        if (isStarted)
        {
            Debug.Log("is in timer");
            timer -= 1f * Time.deltaTime;
        }
        if (timer < 0f)
        {
            
            //gameObject.SetActive(true);
            isStarted = false;
            timer = 1f;
            
            CheckItem();
            
        }

        //Item color change
        wait += Time.deltaTime;

        if (wait >= 1f)
        {
            float r = Random.Range(0f, 10f);
            float g = Random.Range(0f, 10f);
            float b = Random.Range(0f, 10f);

            GetComponent<Renderer>().material.color = new Color(r, g, b, 0);
            wait = 0;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        itemSound.Play();
        Racers = other.gameObject.GetComponent<CPURacer>();
        if (other.gameObject.CompareTag("Player"))
        {
            
            //gameObject.TryGetComponent<IMyIntract>(out IMyIntract interactable);

            //interactable.MyIntract();

            player = other.gameObject.GetComponent<PlayerController>();
            player.test = gameObject.GetComponent<PickupRotator>();
            objectGame = other.gameObject;

            mesh.enabled = false;
            collider.enabled = false;
            //gameObject.SetActive(false);
        }
        if (other.gameObject.CompareTag("Enemy"))
        {

            Racers = other.gameObject.GetComponent<CPURacer>();
            Racers.test = gameObject.GetComponent<PickupRotator>();
            objectGame = other.gameObject;

            mesh.enabled = false;
            collider.enabled = false;
            //gameObject.SetActive(false);
        }
    }
    public void MyIntract()
    {
        
        RandomItemNum = Random.Range(1,5);
        if(objectGame.CompareTag("Enemy"))
        {
            Debug.Log("enemy has hit the item");
            
            switch (RandomItemNum)
            {
                case 1: 
                    Racers.SetSpeed(20);
                    timer = 2;
                    item = "Speed Boost";
                    isStarted = true;
                    break;
                case 2:
                    Vector3 spawnPosition = objectGame.transform.position -(objectGame.transform.forward * distanceBehind);
                    Instantiate(cube, spawnPosition, objectGame.transform.rotation);
                    Racers = null;
                    player = null;
                    break;
                case 3:
                    item = "Blind";
                    timer = 10;
                    isStarted = true;
                    blindObject.SetActive(true);
                    //Racers.SetSpeed(2);
                    BlindItem();
                    
                    
                    break;
                case 4:
                    ServiceHub.Instance.CarProgress.CheckPositon(objectGame);
                    Racers = null;
                    player = null;
                    break;
                default:
                   
                    break;
            }
        }
        else if (objectGame.CompareTag("Player"))
        {
            
            switch (RandomItemNum)
            { 
                case 1:
                    player.maxSpeed += 10;
                    player.speed = player.maxSpeed;
                    timer = 2;
                    item = "Speed Boost";
                    isStarted = true;
                    //SetTimerTime(2, "speedBoost");
                    break;
                case 2:
                    item = "Ice Cream";
                    Vector3 spawnPosition = objectGame.transform.position - (objectGame.transform.forward * distanceBehind);
                    Instantiate(cube, spawnPosition, objectGame.transform.rotation);
                    Racers = null;
                    player = null;
                    break;
                case 3:
                    
                    item = "Blind";
                    timer = 10;
                    isStarted = true;
                    BlindItem();

                    break;
                case 4:
                    item = "Teleport";
                    ServiceHub.Instance.CarProgress.CheckPositon(objectGame);
                    Racers = null;
                    player = null;
                    break;
                default: 
                
                    break;
            }
        }
        mesh.enabled = true;
        collider.enabled = true;
        objectGame = null;


    }

    void SetTimerTime(float time, string Item)
    {
        timer = time;
        item = Item;
        isStarted = true;
    }
    void CheckItem()
    {
        if(item == "Speed Boost")
        {
            Debug.Log("stop speed");
            if(player != null) player.maxSpeed = 10;
            if(Racers != null) Racers.SetSpeed(10);

            Racers = null;
            player = null;
        }
        else if (item == "Blind")
        {
            if(blindObject == true) blindObject.SetActive(false);
            
            if (Racers != null)
            {
                for (int i = 0; i < instance.Length; i++)
                {
                    
                    if (instance[i] != Racers)
                    {
                        Debug.Log("stop blindness");
                        instance[i].SetSpeed(10);
                    }
                }
            }
            Racers = null;
            player = null;
        }
        //mesh.enabled = true;
        //collider.enabled = true;
        //objectGame = null;
        ////gameObject.SetActive(true);
        //isStarted = false;
        //timer = 1f;
    }
    void BlindItem()
    {
         instance = FindObjectsByType<CPURacer>(FindObjectsSortMode.None);
        for (int i = 0; i < instance.Length; i++)
        {
            Debug.Log($"{item}");
            if (instance[i] != Racers)
            {
                Debug.Log("the enemy user");
                instance[i].SetSpeed(5);
            }
        }
        
    }
}