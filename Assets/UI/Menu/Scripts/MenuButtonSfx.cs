using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Plays a click sound when the host button is pressed.
/// </summary>
[RequireComponent(typeof(Button))]
public class MenuButtonSfx : MonoBehaviour
{
    Button button;

    void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(MenuAudio.PlayClick);
    }

    void OnDestroy()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(MenuAudio.PlayClick);
        }
    }
}
