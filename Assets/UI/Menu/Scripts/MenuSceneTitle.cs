using TMPro;
using UnityEngine;

public class MenuSceneTitle : MonoBehaviour
{
    [SerializeField] string title = "MENU";
    [SerializeField] TMP_Text titleText;

    void Awake()
    {
        if (titleText == null)
        {
            titleText = GetComponent<TMP_Text>();
        }

        if (titleText != null)
        {
            titleText.text = title;
        }

        MenuUiFonts.ApplyToText(titleText);
    }
}
