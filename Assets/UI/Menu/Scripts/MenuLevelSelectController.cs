using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuLevelSelectController : MonoBehaviour
{
    static readonly Color LockedColor = new Color(0.45f, 0.45f, 0.45f, 0.55f);

    [SerializeField] Button[] levelButtons = new Button[3];
    [SerializeField] CanvasGroup[] levelButtonGroups = new CanvasGroup[3];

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
        levelButtons[index].interactable = unlocked;

        if (index < levelButtonGroups.Length && levelButtonGroups[index] != null)
        {
            levelButtonGroups[index].alpha = unlocked ? 1f : 0.45f;
            levelButtonGroups[index].interactable = unlocked;
            levelButtonGroups[index].blocksRaycasts = unlocked;
        }

        TMP_Text label = levelButtons[index].GetComponentInChildren<TMP_Text>();
        if (label != null)
        {
            string status = unlocked ? string.Empty : " — Locked";
            label.text = "Level " + (index + 1) + status;
            label.color = unlocked ? Color.white : LockedColor;
        }
    }
}
