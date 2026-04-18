using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class CreateEmergencyButton : MonoBehaviour
{
    [SerializeField] private string buttonText = "Start Game";
    [SerializeField] private ButtonAction buttonAction = ButtonAction.StartGame;
    [SerializeField] private Vector2 buttonSize = new Vector2(300, 100);
    [SerializeField] private Color buttonColor = Color.white;
    [SerializeField] private Color textColor = Color.black;

    private enum ButtonAction
    {
        StartGame,
        RestartFromLastLevel,
        RestartFromLevelOne,
        LoadLevelOne,
        LoadSpecificScene
    }

    [SerializeField] private string specificSceneName = "";

    void Start()
    {
        CreateButton();
    }

    void CreateButton()
    {
        EventSystem oldEventSystem = FindObjectOfType<EventSystem>();
        if (oldEventSystem != null)
        {
            Destroy(oldEventSystem.gameObject);
        }

        GameObject eventGO = new GameObject("EventSystem");
        eventGO.AddComponent<EventSystem>();
        eventGO.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();

        GameObject canvasGO = new GameObject("EmergencyCanvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        canvasGO.AddComponent<GraphicRaycaster>();

        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        GameObject btnGO = new GameObject("EmergencyButton");
        btnGO.transform.SetParent(canvasGO.transform);

        RectTransform rect = btnGO.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = buttonSize;
        rect.anchoredPosition = Vector2.zero;

        Image image = btnGO.AddComponent<Image>();
        image.color = buttonColor;

        Button button = btnGO.AddComponent<Button>();

        ColorBlock colors = button.colors;
        colors.normalColor = buttonColor;
        colors.highlightedColor = new Color(0.9f, 0.9f, 0.9f, 1f);
        colors.pressedColor = new Color(0.7f, 0.7f, 0.7f, 1f);
        colors.selectedColor = buttonColor;
        button.colors = colors;

        GameObject textGO = new GameObject("Text");
        textGO.transform.SetParent(btnGO.transform);

        RectTransform textRect = textGO.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        Text text = textGO.AddComponent<Text>();
        text.text = buttonText;
        text.fontSize = 36;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = textColor;
        text.font = CreateDefaultFont();

        button.onClick.AddListener(() => {
            ExecuteButtonAction();
        });
    }

    private void ExecuteButtonAction()
    {
        try
        {
            switch (buttonAction)
            {
                case ButtonAction.StartGame:
                    if (GameManager.Instance != null)
                    {
                        GameManager.Instance.StartGame();
                    }
                    else
                    {
                        SceneManager.LoadScene("LevelOne");
                    }
                    break;

                case ButtonAction.RestartFromLastLevel:
                    if (GameManager.Instance != null)
                    {
                        GameManager.Instance.RestartFromLastLevel();
                    }
                    else
                    {
                        SceneManager.LoadScene("LevelOne");
                    }
                    break;

                case ButtonAction.RestartFromLevelOne:
                    if (GameManager.Instance != null)
                    {
                        GameManager.Instance.RestartFromLevelOne();
                    }
                    else
                    {
                        SceneManager.LoadScene("LevelOne");
                    }
                    break;

                case ButtonAction.LoadLevelOne:
                    SceneManager.LoadScene("LevelOne");
                    break;

                case ButtonAction.LoadSpecificScene:
                    if (!string.IsNullOrEmpty(specificSceneName))
                    {
                        SceneManager.LoadScene(specificSceneName);
                    }
                    else
                    {
                        Debug.LogError("Specific scene name is not set");
                    }
                    break;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to load scene: {e.Message}\n");
        }
    }

    private Font CreateDefaultFont()
    {
        Font defaultFont = Font.CreateDynamicFontFromOSFont("Arial", 14);

        if (defaultFont == null)
        {
            defaultFont = new Font("Arial");
        }

        return defaultFont;
    }
}