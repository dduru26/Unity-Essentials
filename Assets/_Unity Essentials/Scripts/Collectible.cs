using UnityEngine;

public class Collectible : MonoBehaviour
{
    public float rotationSpeed;
    public GameObject onCollectEffect; 
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate (0, rotationSpeed, 0); // Rotate around the Y-axis at the specified speed
        
    }

    private void OnTriggerEnter(Collider other)
    {
    if (other.CompareTag("Player"))
        {
        //Destroy the collectible when the player collides with it
    Destroy(gameObject);
    // Instantiate the onCollectEffect at the collectible's position and rotation
    Instantiate(onCollectEffect, transform.position, transform.rotation);
        }
    
    }
}
