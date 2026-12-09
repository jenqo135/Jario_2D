using System;
using System.Collections.Generic;
using UnityEngine;

public class LocalizationManager : MonoBehaviour
{
    public static LocalizationManager Instance { get; private set; }
    public event Action OnLanguageChanged;

    // 0 = EN, 1 = RU, 2 = KZ
    public int CurrentLanguage { get; private set; }

    private readonly Dictionary<string, string[]> translations = new Dictionary<string, string[]>
    {
        // Главное меню
        { "play",       new[] { "PLAY", "ИГРАТЬ", "ОЙНАУ" } },
        { "settings",   new[] { "SETTINGS", "НАСТРОЙКИ", "БАПТАУЛАР" } },
        { "quit",       new[] { "QUIT", "ВЫХОД", "ШЫҒУ" } },
        { "language",   new[] { "LANGUAGE: EN", "ЯЗЫК: РУС", "ТІЛ: ҚАЗ" } },
        { "sound",      new[] { "SOUND", "ЗВУК", "ДЫБЫС" } },
        { "back",       new[] { "BACK", "НАЗАД", "АРТҚА" } },

        // Игровой HUD и окна
        { "score",      new[] { "SCORE", "СЧЁТ", "ҰПАЙ" } },
        { "level_1",      new[] { "LEVEL 1", "УРОВЕНЬ 1", "ДЕҢГЕЙ 1" } },
        { "level_2",      new[] { "LEVEL 2", "УРОВЕНЬ 2", "ДЕҢГЕЙ 2" } },
        { "level_3",      new[] { "LEVEL 3", "УРОВЕНЬ 3", "ДЕҢГЕЙ 3" } },
        { "pause",      new[] { "PAUSE", "ПАУЗА", "КІДІРІС" } },
        { "resume",     new[] { "RESUME", "ПРОДОЛЖИТЬ", "ЖАЛҒАСТЫРУ" } },
        { "restart",    new[] { "RESTART", "ЗАНОВО", "ҚАЙТА БАСТАУ" } },
        { "menu",       new[] { "MAIN MENU", "В МЕНЮ", "БАСТЫ МӘЗІР" } },
        { "gameover",   new[] { "GAME OVER", "ИГРА ОКОНЧЕНА", "ОЙЫН АЯҚТАЛДЫ" } },
        { "victory",    new[] { "VICTORY!", "ПОБЕДА!", "ЖЕҢІС!" } },
        { "next_level", new[] { "NEXT LEVEL", "СЛЕД. УРОВЕНЬ", "КЕЛЕСІ ДЕҢГЕЙ" } },
        { "how_to_play", new[] { "HOW TO PLAY", "КАК ИГРАТЬ", "ҚАЛАЙ ОЙНАУ КЕРЕК" } },

        // Реклама за награду (Rewarded Ad)
        { "revive_ad",  new[] { "REVIVE (AD)", "ВОЗРОДИТЬСЯ (РЕКЛАМА)", "ҚАЙТА ТІРІЛУ (ЖАРНАМА)" } },
        { "bonus_ad",   new[] { "+50 COINS (AD)", "+50 МОНЕТ (РЕКЛАМА)", "+50 ТИЫН (ЖАРНАМА)" } }
    };

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        CurrentLanguage = PlayerPrefs.GetInt("Language", 0);
    }

    public void CycleLanguage()
    {
        SetLanguage((CurrentLanguage + 1) % 3);
    }

    public void SetLanguage(int langIndex)
    {
        CurrentLanguage = Mathf.Clamp(langIndex, 0, 2);
        PlayerPrefs.SetInt("Language", CurrentLanguage);
        PlayerPrefs.Save();
        OnLanguageChanged?.Invoke();
    }

    public string GetText(string key)
    {
        if (translations.TryGetValue(key, out string[] values))
        {
            return values[CurrentLanguage];
        }
        return key;
    }
}