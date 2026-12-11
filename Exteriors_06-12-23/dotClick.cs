using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class dotClick : MonoBehaviour
{
    public GameObject player;
    public GameObject dotClicks;
    public GameObject justForShowDot;
    public GameObject playerCam;
    public GameObject gamerCam;
    public GameObject interactionText;
    public Text timerText;
    public float minSpawnDelay = 2f;
    public float maxSpawnDelay = 5f;
    public float spawnRadius = 5.0f;
    public float maxActivationDistance = 3.0f;
    public float startingTime = 10f;
    public float raycastDistance = 100f;
    private float currentTime;
    public float numberOfDots;
    private bool spawningEnabled = false;
    private bool isTimeRunning = false;
    bool playerInRange;

    // Start is called before the first frame update
    void Start()
    {
        currentTime = startingTime;
        gamerCam.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        bool playerInRange = Vector3.Distance(transform.position, player.transform.position) <= maxActivationDistance;
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            isTimeRunning = true;
            spawningEnabled = true;
            InvokeRepeating("SpawnPrefab", 0f, Random.Range(minSpawnDelay, maxSpawnDelay));
            playerCam.SetActive(false);
            player.SetActive(false);
            justForShowDot.SetActive(false);
            gamerCam.SetActive(true);
            dotClicks.SetActive(true);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            GetComponent<dotDestroy>().OnMouseDown();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            spawningEnabled = false;
            CancelInvoke("SpawnPrefab");
            player.SetActive(true);
            playerCam.SetActive(true);
            justForShowDot.SetActive(true);
            gamerCam.SetActive(false);

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (playerInRange)
        {
            interactionText.SetActive(true);
        }
        if (!playerInRange)
        {
            interactionText.SetActive(false);
        }
        if (isTimeRunning)
        {
            UpdateTime();
        }
        if (numberOfDots != 0 && currentTime == 0)
        {
            currentTime = 10;
            CancelInvoke("SpawnPrefab");
            player.SetActive(true);
            playerCam.SetActive(true);
            justForShowDot.SetActive(true);
            gamerCam.SetActive(false);
            dotClicks.SetActive(false);
            Debug.Log("You Have Failed");

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void SpawnPrefab()
    {
        if (spawningEnabled)
        {
            Vector3 randomPosition = new Vector3(Random.Range(-3.5f, -4.44f), 0.8f, Random.Range(6.782f, 7.582f));
            GameObject spawnedPrefab = Instantiate(dotClicks, randomPosition, Quaternion.identity);
            numberOfDots += 1;
        }
    }

    void UpdateTime()
    {
        currentTime -= Time.deltaTime;
        //currentTime = Mathf.Clamp(currentTime, 0f, Mathf.Infinity);
        timerText.text = currentTime.ToString("F0");

        if (currentTime <= 0)
        {
            currentTime = 0;
            isTimeRunning = false;
        }
        if (numberOfDots == 0 && currentTime == 0)
        {
            Destroy(gameObject);
            player.SetActive(true);
            playerCam.SetActive(true);
            justForShowDot.SetActive(false);
            gamerCam.SetActive(false);
            Debug.Log("You Have Won");

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        if (currentTime == 1)
        {
            CancelInvoke("SpawnPrefab");
        }
    }
}
