using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Android back / Escape: sub-menus return to MainMenu, MainMenu quits the app.
/// </summary>
public class MenuBackInput : MonoBehaviour
{
    void Update()
    {
        if (MenuTransition.IsTransitioning)
        {
            return;
        }

        if (!Input.GetKeyDown(KeyCode.Escape))
        {
            return;
        }

        string activeScene = SceneManager.GetActiveScene().name;
        if (activeScene == MenuNavigation.MainMenu)
        {
            MenuNavigation.Quit();
            return;
        }

        MenuNavigation.GoToMainMenu();
    }
}
