using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuBackButton : MonoBehaviour
{
    public Button backButton;

    void Start()
    {
        if (backButton == null)
        {
            backButton = GetComponent<Button>();
        }

        if (backButton != null)
        {
            backButton.onClick.AddListener(MenuNavigation.GoToMainMenu);
            TMP_Text label = backButton.GetComponentInChildren<TMP_Text>();
            if (label != null)
            {
                label.text = MenuRu.Back;
                MenuUiFonts.ApplyToText(label);
            }
        }
    }
}
