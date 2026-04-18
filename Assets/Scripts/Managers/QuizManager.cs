using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

[System.Serializable]
public class QuizQuestion
{
    public string questionText;
    public bool isCorrect;
}

public class QuizManager : MonoBehaviour
{
    [Header("Questions")]
    [SerializeField] private QuizQuestion[] questions;

    [Header("UI")]
    [SerializeField] private Text questionText;
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;

    [Header("Audio")]
    [SerializeField] private AudioClip correctSound;
    [SerializeField] private float correctSoundVolume;
    [SerializeField] private AudioClip wrongSound;
    [SerializeField] private float wrongSoundVolume;

    private QuizQuestion currentQuestion;
    private bool hasAnswered = false;

    void Start()
    {

        if (questionText == null)
            Debug.LogError("Question Text is not assigned");

        if (yesButton == null)
            Debug.LogError("Yes Button is not assigned");
        else
            yesButton.onClick.AddListener(() => OnAnswer(true));

        if (noButton == null)
            Debug.LogError("No Button is not assigned");
        else
            noButton.onClick.AddListener(() => OnAnswer(false));

        SelectRandomQuestion();
    }

    private void SelectRandomQuestion()
    {
        if (questions == null || questions.Length == 0)
        {
            Debug.LogError("No questions assigned.");
            return;
        }

        int randomIndex = Random.Range(0, questions.Length);
        currentQuestion = questions[randomIndex];

        if (questionText != null)
        {
            questionText.text = currentQuestion.questionText;
            questionText.color = Color.white;
        }
    }

    private void OnAnswer(bool answer)
    {
        if (hasAnswered) return;
        hasAnswered = true;

        bool isCorrect = (answer == currentQuestion.isCorrect);

        if (isCorrect)
        {
            if (correctSound != null && AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayEffect(correctSound, correctSoundVolume);
                StartCoroutine(DelayedCorrectTransition(correctSound.length));
            }
            else
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.OnQuizComplete();
                }
                else
                {
                    SceneManager.LoadScene("LevelTwo");
                }
            }
        }
        else
        {
            if (wrongSound != null && AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayEffect(wrongSound, wrongSoundVolume);
                StartCoroutine(DelayedWrongTransition(wrongSound.length));
            }
            else
            {
                if (GameManager.Instance != null && GameManager.Instance.gameData != null)
                {
                    GameManager.Instance.gameData.ReduceTime();
                }
                SceneManager.LoadScene("LevelTwo");
            }
        }
    }

    private IEnumerator DelayedCorrectTransition(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnQuizComplete();
        }
        else
        {
            SceneManager.LoadScene("LevelTwo");
        }
    }

    private IEnumerator DelayedWrongTransition(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (GameManager.Instance != null && GameManager.Instance.gameData != null)
        {
            GameManager.Instance.gameData.ReduceTime();
        }
        SceneManager.LoadScene("LevelTwo");
    }
}