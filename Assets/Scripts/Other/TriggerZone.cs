using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TriggerZone : MonoBehaviour
{
    [Header("Trigger Settings")]
    [SerializeField] private float triggerXPosition = 10f;
    [SerializeField] private bool checkPlayerX = true;

    [Header("Music")]
    [SerializeField] private AudioClip newMusic;
    [SerializeField] private float musicVolume = 0.7f;
    [SerializeField] private AudioSource secondaryMusicSource;

    [Header("Boundary")]
    [SerializeField] private GameObject boundaryWallLeft;
    [SerializeField] private float newBoundaryXPosition = -5f;

    [Header("Spike Spawner")]
    [SerializeField] private GameObject spikePrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float spawnDelay = 5f;
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private float spikeSpeed = 1.5f;
    [SerializeField] private int maxSpikes = 10;

    [Header("Collectible Spawner")]
    [SerializeField] private GameObject collectiblePrefab;
    [SerializeField] private Transform collectibleSpawnStartPoint;
    [SerializeField] private float collectibleSpacing = 1.5f;
    [SerializeField] private float collectibleFallSpeed = 3f;
    [SerializeField] private float groundYPosition = -4f;

    [Header("Object Spawner")]
    [SerializeField] private GameObject objectToSpawn;
    [SerializeField] private Vector3 spawnPosition = new Vector3(-10f, 0f, 0f);
    [SerializeField] private int spawnSortOrder = 20;

    [Header("Screen Fade")]
    [SerializeField] private float fadeOutDuration = 0.3f;
    [SerializeField] private float fadeInDuration = 0.3f;
    [SerializeField] private float blackScreenDelay = 0.5f;

    private bool hasTriggered = false;
    private GameObject player;
    private Coroutine spawnCoroutine;
    private AudioSource primaryMusicSource;
    private int spikesDestroyed = 0;
    private List<GameObject> activeSpikes = new List<GameObject>();

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");

        GameObject musicObject = GameObject.Find("BackgroundMusicLevelTwo");
        if (musicObject != null)
        {
            primaryMusicSource = musicObject.GetComponent<AudioSource>();
        }
    }

    void Update()
    {
        if (!hasTriggered && player != null && checkPlayerX)
        {
            if (player.transform.position.x >= triggerXPosition)
            {
                TriggerEvents();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!hasTriggered && other.CompareTag("Player"))
        {
            TriggerEvents();
        }
    }

    private void TriggerEvents()
    {
        hasTriggered = true;

        if (ScreenFader.Instance != null)
        {
            ScreenFader.Instance.FadeOutIn(fadeOutDuration, blackScreenDelay, fadeInDuration, () => {
                Debug.Log("Screen fade completed");
            });
        }

        SpawnObject();

        if (primaryMusicSource != null && primaryMusicSource.isPlaying)
        {
            primaryMusicSource.Stop();
        }

        if (newMusic != null)
        {
            if (secondaryMusicSource != null)
            {
                secondaryMusicSource.clip = newMusic;
                secondaryMusicSource.volume = musicVolume;
                secondaryMusicSource.loop = true;
                secondaryMusicSource.Play();
            }
            else if (primaryMusicSource != null)
            {
                primaryMusicSource.clip = newMusic;
                primaryMusicSource.volume = musicVolume;
                primaryMusicSource.Play();
            }
        }

        StartCoroutine(MoveWallAfterDelay());

        if (spikePrefab != null && spawnPoint != null)
        {
            StartCoroutine(SpawnSpikesWithDelay());
        }
    }

    private void SpawnObject()
    {
        if (objectToSpawn != null)
        {
            GameObject spawnedObj = Instantiate(objectToSpawn, spawnPosition, Quaternion.identity);

            SpriteRenderer sr = spawnedObj.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.sortingOrder = spawnSortOrder;
            }
        }
        else
        {
            Debug.LogWarning("No object assigned to spawn");
        }
    }

    private IEnumerator MoveWallAfterDelay()
    {
        yield return new WaitForSeconds(spawnDelay);

        if (boundaryWallLeft != null)
        {
            boundaryWallLeft.transform.position = new Vector3(newBoundaryXPosition, boundaryWallLeft.transform.position.y, 0);
        }
    }

    private IEnumerator SpawnSpikesWithDelay()
    {
        yield return new WaitForSeconds(spawnDelay);

        if (spawnCoroutine != null)
            StopCoroutine(spawnCoroutine);
        spawnCoroutine = StartCoroutine(SpawnSpikes());
    }

    private IEnumerator SpawnSpikes()
    {
        int spawnedCount = 0;
        Transform playerTransform = player != null ? player.transform : null;
        spikesDestroyed = 0;

        while (spawnedCount < maxSpikes)
        {
            yield return new WaitForSeconds(spawnInterval);

            if (playerTransform == null)
            {
                playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;
                if (playerTransform == null) break;
            }

            GameObject spike = Instantiate(spikePrefab, spawnPoint.position, Quaternion.identity);
            activeSpikes.Add(spike);

            SpikeMover mover = spike.AddComponent<SpikeMover>();
            mover.Initialize(spikeSpeed, playerTransform, this);

            spawnedCount++;
        }
    }

    public void OnSpikeDestroyed()
    {
        spikesDestroyed++;

        if (spikesDestroyed >= maxSpikes)
        {
            StartCoroutine(SpawnCollectibles());
        }
    }

    private IEnumerator SpawnCollectibles()
    {
        yield return new WaitForSeconds(0.01f);

        if (collectiblePrefab != null && collectibleSpawnStartPoint != null)
        {
            float startX = collectibleSpawnStartPoint.position.x;
            float spawnY = collectibleSpawnStartPoint.position.y;

            for (int i = 0; i < 3; i++)
            {
                float xPos = startX + (i - 1) * collectibleSpacing;
                Vector3 spawnPos = new Vector3(xPos, spawnY, 0);

                GameObject collectible = Instantiate(collectiblePrefab, spawnPos, Quaternion.identity);

                SpriteRenderer sr = collectible.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    sr.sortingOrder = 5;
                }

                CollectibleFall fall = collectible.AddComponent<CollectibleFall>();
                fall.Initialize(collectibleFallSpeed, groundYPosition);
            }
        }
    }
}