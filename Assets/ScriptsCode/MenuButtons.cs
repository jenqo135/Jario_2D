using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MenuButtons : MonoBehaviour
{
    [SerializeField] private TMP_Text coinsText;
    public GameObject settingsPanel;
    public AudioSource bgSound;

    private void Start()
    {
        UpdateCoinsUI();
    }

    public void Play()
    {
        SceneManager.LoadScene("2D 1st");
    }

    public void Quit()
    {
        Application.Quit();
        Debug.Log("Quitting the game");
    }

    public void Settings()
    {
        settingsPanel.SetActive(true);
    }

    public void Back()
    {
        settingsPanel.SetActive(false);
    }

    public void SetVolume(float value)
    {
        bgSound.volume = value;
    }

    public void OpenPanel(GameObject panel)
    {
        panel.SetActive(true);
    }

    public void ClosePanel(GameObject panel)
    {
        panel.SetActive(false);
    }

    public void SwitchLanguage()
    {
        if (LocalizationManager.Instance != null)
            LocalizationManager.Instance.CycleLanguage();
    }

    public void WatchAdForCoins()
    {
        if (AdManager.Instance == null) return;

        AdManager.Instance.ShowRewarded(() =>
        {
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.AddCoins(50);
                Debug.Log($"Награда получена! +50 монет. Всего: {SaveManager.Instance.Data.totalCoins}");
            }

            UpdateCoinsUI();
        });
    }

    public void UpdateCoinsUI()
    {
        if (coinsText != null && SaveManager.Instance != null && SaveManager.Instance.Data != null)
        {
            coinsText.text = SaveManager.Instance.Data.totalCoins.ToString();
        }
    }
}