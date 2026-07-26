using UnityEngine;
using UnityEngine.UI;

public class DisplayCitation : MonoBehaviour
{
    public Text citationText;
    LoadCitations citationsLoader;

    private float timer = 0f;
    private const float interval = 20f;

    void Start()
    {
        citationsLoader = FindObjectOfType<LoadCitations>();
        ImproveReadability();
        ShowRandomCitation();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= interval)
        {
            ShowRandomCitation();
            timer -= interval;
        }
    }

    void ImproveReadability()
    {
        if (citationText == null)
        {
            return;
        }

        citationText.fontSize = 28;
        citationText.resizeTextForBestFit = true;
        citationText.resizeTextMinSize = 22;
        citationText.resizeTextMaxSize = 36;
        citationText.alignment = TextAnchor.MiddleCenter;
        citationText.horizontalOverflow = HorizontalWrapMode.Wrap;
        citationText.verticalOverflow = VerticalWrapMode.Truncate;
        citationText.color = Color.white;

        Outline outline = citationText.GetComponent<Outline>();
        if (outline == null)
        {
            outline = citationText.gameObject.AddComponent<Outline>();
        }

        outline.effectColor = new Color(0f, 0f, 0f, 0.85f);
        outline.effectDistance = new Vector2(1.5f, -1.5f);

        Shadow shadow = citationText.GetComponent<Shadow>();
        if (shadow == null)
        {
            shadow = citationText.gameObject.AddComponent<Shadow>();
        }

        shadow.effectColor = new Color(0f, 0f, 0f, 0.55f);
        shadow.effectDistance = new Vector2(2f, -2f);
    }

    void ShowRandomCitation()
    {
        if (citationsLoader != null && citationText != null)
        {
            citationText.text = citationsLoader.GetRandomCitation();
        }
    }
}
