using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class Spike : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private string gameOverScene = "GameOver";
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private float soundVolume = 0.7f;

    private Collider2D spikeCollider;
    private SpriteRenderer spriteRenderer;
    private bool isDead = false;

    private void Start()
    {
        spikeCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player") && !isDead)
        {
            KillPlayer();
        }
    }

    private void KillPlayer()
    {
        isDead = true;

        if (deathSound != null && AudioManager.Instance != null)
            AudioManager.Instance.PlayEffect(deathSound, soundVolume);

        float waitTime = deathSound != null ? deathSound.length : 0.3f;
        StartCoroutine(WaitAndLoadGameOver(waitTime));
    }

    private IEnumerator WaitAndLoadGameOver(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }
        else
        {
            SceneManager.LoadScene(gameOverScene);
        }
    }
}