/// <summary>
/// Russian UI copy for menu screens.
/// </summary>
public static class MenuRu
{
    public const string Play = "Играть";
    public const string Settings = "Настройки";
    public const string Quit = "Выход";
    public const string About = "О игре";
    public const string Achievements = "Достижения";
    public const string Statistics = "Статистика";
    public const string SelectLevel = "Выбор уровня";
    public const string Back = "Назад";
    public const string Locked = "Закрыто";
    public const string Cleared = "Пройден";
    public const string NotCleared = "Не пройден";
    public const string On = "Вкл";
    public const string Off = "Выкл";
    public const string Sound = "Звук в игре";
    public const string Volume = "Громкость";
    public const string Vibration = "Вибрация";
    public const string Difficulty = "Сложность";
    public const string Easy = "Легко";
    public const string Medium = "Средне";
    public const string Hard = "Сложно";
    public const string GameTitle = "Конфетная мудрость";
    public const string Skip = "Пропустить";
    public const string Confirm = "Готово";
    public const string EnterNameTitle = "Как вас зовут?";
    public const string EnterNamePlaceholder = "Имя (необязательно)";
    public const string TutorialSwipe = "Свайпни две соседние конфеты";
    public const string TutorialTapToContinue = "Нажми, чтобы продолжить";

    public static readonly string[] VibrationModeLabels =
    {
        "Выкл",
        "Вкл",
        "1 секунда",
        "2 секунды"
    };

    public static string BuildAboutText(string version)
    {
        return GameTitle +
               "\n\nСпокойная игра «три в ряд» со сладостями и мудрыми цитатами." +
               "\nКороткие партии, без рекламы." +
               "\n\nВерсия: " + version;
    }

    public static string LevelLabel(int levelNumber, bool unlocked, bool cleared)
    {
        string baseLabel = "Уровень " + levelNumber;
        if (!unlocked)
        {
            return baseLabel + "  ·  " + Locked;
        }

        if (cleared)
        {
            return baseLabel + "  ·  " + Cleared;
        }

        return baseLabel + "  ·  Открыт";
    }

    public static string TranslateTitle(string title)
    {
        if (string.IsNullOrEmpty(title))
        {
            return title;
        }

        switch (title.Trim().ToUpperInvariant())
        {
            case "SELECT LEVEL": return SelectLevel;
            case "SETTINGS": return Settings;
            case "ABOUT": return About;
            case "ACHIEVEMENTS": return Achievements;
            case "STATISTICS": return Statistics;
            case "MENU": return GameTitle;
            default: return title;
        }
    }

    public static string TranslateButtonLabel(string label)
    {
        if (string.IsNullOrEmpty(label))
        {
            return label;
        }

        switch (label.Trim().ToUpperInvariant())
        {
            case "PLAY": return Play;
            case "SETTINGS": return Settings;
            case "QUIT": return Quit;
            case "ABOUT": return About;
            case "ACHIEVEMENTS": return Achievements;
            case "STATISTICS": return Statistics;
            case "BACK": return Back;
            case "ON": return On;
            case "OFF": return Off;
            case "EASY": return Easy;
            case "MEDIUM": return Medium;
            case "HARD": return Hard;
            default: return label;
        }
    }
}
