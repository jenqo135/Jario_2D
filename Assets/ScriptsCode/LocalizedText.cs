using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    [SerializeField] private string localizationKey;
    private TMP_Text textComponent;

    private void Awake()
    {
        textComponent = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        if (LocalizationManager.Instance != null)
        {
            LocalizationManager.Instance.OnLanguageChanged += UpdateText;
            UpdateText();
        }
    }

    private void OnDisable()
    {
        if (LocalizationManager.Instance != null)
            LocalizationManager.Instance.OnLanguageChanged -= UpdateText;
    }

    private void Start()
{
    if (LocalizationManager.Instance != null)
    {
        LocalizationManager.Instance.OnLanguageChanged -= UpdateText;
        LocalizationManager.Instance.OnLanguageChanged += UpdateText;
        UpdateText();
    }
}

    public void UpdateText()
    {
        if (textComponent != null && LocalizationManager.Instance != null && !string.IsNullOrEmpty(localizationKey))
        {
            textComponent.text = LocalizationManager.Instance.GetText(localizationKey);
        }
    }
}       