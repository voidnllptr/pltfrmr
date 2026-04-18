using UnityEngine;
using UnityEngine.UI;

public class GameStartButton : MonoBehaviour
{
    [SerializeField] private Button startButton;

    void Start()
    {
        if (startButton != null)
        {
            startButton.onClick.AddListener(() => {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.StartGame();
                }
                else
                {
                    UnityEngine.SceneManagement.SceneManager.LoadScene("LevelOne");
                }
            });
        }
    }
}