using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverSwitchScene : MonoBehaviour
{

    public void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Collision Detected", collision.gameObject);
        if (collision.gameObject.tag == "Player")
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}
