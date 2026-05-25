using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuStubPageController : MonoBehaviour
{
    [TextArea(2, 6)]
    [SerializeField] string bodyText;
    [SerializeField] TMP_Text bodyLabel;

    void Awake()
    {
        if (bodyLabel == null)
        {
            bodyLabel = GetComponentInChildren<TMP_Text>();
        }

        if (bodyLabel != null)
        {
            bodyLabel.text = bodyText;
        }

        MenuUiFonts.ApplyToText(bodyLabel);
    }
}
