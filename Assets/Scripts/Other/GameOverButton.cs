using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameOverButton : MonoBehaviour
{
    [SerializeField] private Button restartButton;
    [SerializeField] private AudioSource backgroundMusic;

    private bool hasRestarted = false;

    void Start()
    {
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(() => {
                hasRestarted = true;
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.RestartFromLastLevel();
                }
                else
                {
                    SceneManager.LoadScene("LevelOne");
                }
            });
        }

        if (backgroundMusic != null && backgroundMusic.clip != null)
        {
            StartCoroutine(WaitForMusicToEnd());
        }
        else
        {
            Debug.Log("No background music, auto-load disabled");
        }
    }

    private IEnumerator WaitForMusicToEnd()
    {
        float musicLength = backgroundMusic.clip.length;
        Debug.Log($"Music length: {musicLength} seconds. Will auto-load after that if no restart pressed.");
        yield return new WaitForSeconds(musicLength);

        if (!hasRestarted)
        {
            Debug.Log("Auto-loading LevelOne (no restart pressed)");
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RestartFromLevelOne();
            }
            else
            {
                SceneManager.LoadScene("LevelOne");
            }
        }
    }
}