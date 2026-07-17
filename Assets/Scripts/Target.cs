using UnityEngine;

public class Target : MonoBehaviour
{
    private Rigidbody targetRb;
    private GameManager gameManager;
    public int pointValue;
    public ParticleSystem explosionParticle;
    private float minSpeed = 12;
    private float maxSpeed = 16;
    private float maxTorque = 10;
    private float xRange =4;
    private float ySpawnPos = -2;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {   
        // Acá se agrega lanzamiento de objetos con fuerza, torción y posición aleatoria
        targetRb = GetComponent<Rigidbody>();
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
        targetRb.AddForce(RandomForce(), ForceMode.Impulse);
        targetRb.AddTorque(RandomTorque(), RandomTorque(), RandomTorque(), ForceMode.Impulse);
        transform.position = RandomSpawnPos();
        
    }

    // Update is called once per frame
    void Update()
        {
            
        }
    // Este método destruye el gameObject que tiene este script
    // Solo se activa con el clic del mouse
    private void OnMouseDown()
    {
        if (gameManager.isGameActive)
        {
            Debug.Log("¡Me hicieron clic!");
            Destroy(gameObject);
            //Crea una copia de la explosión, en mi posición, con la rotación original del prefab.
            Instantiate(explosionParticle, transform.position, explosionParticle.transform.rotation);
            // De esta manera llamamos un método de otro script, en este caso del script GameManager
            gameManager.UpdateScore(pointValue);
        }

    }

    // Se activa con una colisión fisica entre objetos
    private void OnTriggerEnter(Collider other) 
    {
        Destroy(gameObject);
        if (!gameObject.CompareTag("Bad"))
        {
            gameManager.GameOver();
        }
        
    }

    Vector3 RandomForce()
    {
        return Vector3.up * Random.Range(minSpeed, maxSpeed); 
    }

    float RandomTorque()
    {
        return Random.Range(-maxTorque, maxTorque);
    }

    Vector3 RandomSpawnPos()
    {
        return new Vector3(Random.Range(-xRange, xRange), ySpawnPos);
    }    
}
