using UnityEngine;

public class DropPlatformManager : MonoBehaviour
{
    
    public void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Collision Detected " + collision.gameObject.name + " " + collision.gameObject.tag);
        if (collision.gameObject.CompareTag("Platform"))
        {
            Destroy(gameObject);
        }
    }
}
