using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float movementSpeed = 1.0f;
    // Update is called once per frame
    void Update()
    {
        Vector3 horizontalMovement = Input.GetAxis("Horizontal") * Vector3.right;
        transform.position += horizontalMovement * movementSpeed * Time.deltaTime;
    }
}
