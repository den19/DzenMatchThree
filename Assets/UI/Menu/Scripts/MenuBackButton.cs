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
        }
    }
}
