using UnityEngine;

public class StopSpeed : MonoBehaviour
{
    private float time = 2f;
    private bool started = false;
    CPURacer enmey;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnTriggerEnter(Collider other)
    {
        MeshRenderer mesh = gameObject.GetComponent<MeshRenderer>();
        BoxCollider collider = gameObject.GetComponent<BoxCollider>();
        if (other.gameObject.CompareTag("Enemy"))
        {
             enmey = other.GetComponent<CPURacer>();
            enmey.SetSpeed(0);
            mesh.enabled = false;
            collider.enabled = false;
            
            started = true;
        }
        else if (other.gameObject.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            player.speed = 0;
            Destroy(gameObject);
            
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (started)
        {
            time -= 1f * Time.deltaTime;
                
        }
        if (time <= 0f)
        {

            started = false;
            enmey.SetSpeed(6);
            time = 2f;
            Destroy(gameObject);

        }
    }
    void GetObject(CPURacer racers)
    {
        
    }
}
