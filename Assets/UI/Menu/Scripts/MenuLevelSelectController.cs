using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuLevelSelectController : MonoBehaviour
{
    static readonly Color LockedColor = new Color(0.55f, 0.55f, 0.58f, 0.9f);
    static readonly Color ClearedColor = new Color(1f, 0.95f, 0.75f, 1f);
    static readonly Color OpenColor = Color.white;
    static readonly Color ClearedButtonColor = new Color(0.85f, 0.72f, 0.28f, 1f);
    static readonly Color OpenButtonColor = new Color(0.95f, 0.8f, 0.28f, 1f);
    static readonly Color LockedButtonColor = new Color(0.45f, 0.45f, 0.5f, 0.85f);

    [SerializeField] Button[] levelButtons = new Button[5];
    [SerializeField] CanvasGroup[] levelButtonGroups = new CanvasGroup[5];

    void Start()
    {
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int levelIndex = i;
            Button button = levelButtons[i];
            if (button == null)
            {
                continue;
            }

            button.onClick.AddListener(() => MenuNavigation.StartLevel(levelIndex));
            RefreshLevelButton(i);
        }
    }

    void OnEnable()
    {
        for (int i = 0; i < levelButtons.Length; i++)
        {
            RefreshLevelButton(i);
        }
    }

    void RefreshLevelButton(int index)
    {
        if (index < 0 || index >= levelButtons.Length || levelButtons[index] == null)
        {
            return;
        }

        bool unlocked = GameProgress.IsLevelUnlocked(index);
        bool cleared = GameProgress.IsLevelCleared(index);
        levelButtons[index].interactable = unlocked;

        if (index < levelButtonGroups.Length && levelButtonGroups[index] != null)
        {
            levelButtonGroups[index].alpha = unlocked ? 1f : 0.55f;
            levelButtonGroups[index].interactable = unlocked;
            levelButtonGroups[index].blocksRaycasts = unlocked;
        }

        Image image = levelButtons[index].GetComponent<Image>();
        if (image != null)
        {
            if (!unlocked)
            {
                image.color = LockedButtonColor;
            }
            else if (cleared)
            {
                image.color = ClearedButtonColor;
            }
            else
            {
                image.color = OpenButtonColor;
            }
        }

        TMP_Text label = levelButtons[index].GetComponentInChildren<TMP_Text>();
        if (label != null)
        {
            label.text = MenuRu.LevelLabel(index + 1, unlocked, cleared);
            label.color = !unlocked ? LockedColor : (cleared ? ClearedColor : OpenColor);
            label.fontSize = 32f;
            label.alignment = TextAlignmentOptions.Center;
            MenuUiFonts.ApplyToText(label);
        }
    }
}
