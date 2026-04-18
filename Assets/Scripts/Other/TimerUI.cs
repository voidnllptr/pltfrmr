using UnityEngine;
using UnityEngine.UIElements;

public class TimerUI : MonoBehaviour
{
    private Label timerLabel;
    private UIDocument uiDocument;
    private float lastTime = -1f;

    void Start()
    {
        uiDocument = GetComponent<UIDocument>();

        if (uiDocument != null)
        {
            var root = uiDocument.rootVisualElement;
            timerLabel = root?.Q<Label>("TimerLabel");

            if (timerLabel != null)
            {
                Debug.Log("TimerLabel found.");
                timerLabel.text = "Time: 60";
            }
            else
            {
                Debug.LogError("TimerLabel not found. Check the name in UI Builder. The name must be exactly 'TimerLabel'");
            }
        }
        else
        {
            Debug.LogError("UIDocument component not found");
        }
    }

    void Update()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogWarning("GameManager.Instance is null");
            return;
        }

        if (GameManager.Instance.gameData == null)
        {
            Debug.LogWarning("GameData is null");
            return;
        }

        if (timerLabel == null)
        {
            return;
        }

        float currentTime = GameManager.Instance.gameData.CurrentTime;
        int seconds = Mathf.CeilToInt(currentTime);

        if (Mathf.Abs(currentTime - lastTime) > 0.1f)
        {
            lastTime = currentTime;
            timerLabel.text = $"Time: {seconds}";

            if (seconds <= 10)
                timerLabel.style.color = Color.red;
            else if (seconds <= 20)
                timerLabel.style.color = Color.yellow;
            else
                timerLabel.style.color = Color.white;
        }
    }
}