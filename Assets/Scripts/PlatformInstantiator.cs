using UnityEngine;

public class PlatformInstantiator : MonoBehaviour
{
    public GameObject platformPrefab;
    public float movementSpeed = 0.5f;
    public float maxMovementSpeed = 4.0f;
    public int increaseSpeedAfter = 3;
    public float speedIncreaseAmount = 0.1f;
    public float invokeTime = 3.0f;
    public int resetIntervalAfter = 30;
    public float invokeTimeDecreaseAmount = 0.5f;

    private int spawnCount = 1;

    public void Start()
    {
        InvokeRepeating("SpawnPlatform", 3.0f, 3.0f);
    }

    public void SpawnPlatform()
    {
        float positionX = Random.Range(-2.2f, 2.2f);
        Vector3 position = new Vector3(positionX, -5.5f, 0);
        GameObject platform = Instantiate(platformPrefab, position, Quaternion.identity);

        if (movementSpeed <= maxMovementSpeed)
        {
            spawnCount++;
            IncreaseSpeed();
        }
        platform.GetComponent<PlatformManager>().movementSpeed = movementSpeed;
        checkForInvokeReset();
    }

    public void IncreaseSpeed()
    {
        if (spawnCount % increaseSpeedAfter == 0)
        {
            movementSpeed += speedIncreaseAmount;
            UpdateExistedPlatformsSpeed();
        }
    }

    public void UpdateExistedPlatformsSpeed()
    {
        
        GameObject[] platforms = GameObject.FindGameObjectsWithTag("Platform");
        foreach (GameObject platform in platforms)
        {
            PlatformManager platformManager = platform.GetComponent<PlatformManager>();
            if (platformManager != null)
            {
                platformManager.movementSpeed = movementSpeed;
            }
        }
    }

    public void checkForInvokeReset()
    {
        if (invokeTime <= 0.5f) return;
        if (spawnCount % resetIntervalAfter == 0)
        {
            invokeTime -= invokeTimeDecreaseAmount;
            CancelInvoke("SpawnPlatform");
            InvokeRepeating("SpawnPlatform", invokeTime, invokeTime);
        }
    }

}
