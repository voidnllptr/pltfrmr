using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class CoinFlipManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Button headsButton;
    [SerializeField] private Button tailsButton;
    [SerializeField] private Text resultText;

    [Header("Audio")]
    [SerializeField] private AudioClip flipSound;
    [SerializeField] private float flipSoundVolume;
    [SerializeField] private AudioClip successSound;
    [SerializeField] private float successSoundVolume;
    [SerializeField] private AudioClip failSound;
    [SerializeField] private float failSoundVolume;


    private bool hasChosen = false;

    void Start()
    {
        if (headsButton != null)
            headsButton.onClick.AddListener(() => StartFlip(true));

        if (tailsButton != null)
            tailsButton.onClick.AddListener(() => StartFlip(false));

        if (resultText != null)
            resultText.text = "Heads or Tails";
    }

    private void StartFlip(bool playerChoseHeads)
    {
        if (hasChosen) return;
        hasChosen = true;

        StartCoroutine(FlipCoinCoroutine(playerChoseHeads));
    }

    private IEnumerator FlipCoinCoroutine(bool playerChoseHeads)
    {
        if (resultText != null)
            resultText.text = "Flipping...";

        if (flipSound != null && AudioManager.Instance != null)
            AudioManager.Instance.PlayEffect(flipSound, flipSoundVolume);

        float flipDelay = flipSound != null ? flipSound.length : 0.5f;
        yield return new WaitForSeconds(flipDelay);

        bool resultIsHeads = Random.Range(0, 2) == 0;
        bool isWin = (playerChoseHeads && resultIsHeads) || (!playerChoseHeads && !resultIsHeads);

        string resultString = resultIsHeads ? "HEADS" : "TAILS";

        if (resultText != null)
        {
            if (isWin)
            {
                resultText.text = resultString + "\nWIN";
                resultText.color = Color.green;
            }
            else
            {
                resultText.text = resultString + "\nLOSE";
                resultText.color = Color.red;
            }
        }

        if (isWin)
        {
            if (successSound != null && AudioManager.Instance != null)
                AudioManager.Instance.PlayEffect(successSound, successSoundVolume);

            float successDelay = successSound != null ? successSound.length : 1f;
            yield return new WaitForSeconds(successDelay);
        }
        else
        {
            if (failSound != null && AudioManager.Instance != null)
                AudioManager.Instance.PlayEffect(failSound, failSoundVolume);

            if (GameManager.Instance != null && GameManager.Instance.gameData != null)
            {
                GameManager.Instance.gameData.ReduceTime();
            }

            float failDelay = failSound != null ? failSound.length : 1f;
            yield return new WaitForSeconds(failDelay);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnCoinFlipComplete();
        }
        else
        {
            SceneManager.LoadScene("FinalBoss");
        }
    }
}