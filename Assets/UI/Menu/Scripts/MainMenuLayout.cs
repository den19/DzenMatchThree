using UnityEngine;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

/// <summary>
/// Ensures MainMenu canvas has the SlimUI 50/50 layout when opened in the editor.
/// </summary>
[ExecuteAlways]
public class MainMenuLayout : MonoBehaviour
{
    [SerializeField] RectTransform background;
    [SerializeField] RectTransform topHero;
    [SerializeField] RectTransform bottomMenu;
    [SerializeField] GridLayoutGroup buttonGrid;

    void OnEnable()
    {
        ApplyLayout();
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        ApplyLayout();
    }

    [ContextMenu("Apply Main Menu Layout")]
    public void ApplyLayoutMenu()
    {
        ApplyLayout();
        EditorUtility.SetDirty(this);
    }
#endif

    void ApplyLayout()
    {
        if (background != null)
        {
            StretchFull(background);
        }

        if (topHero != null)
        {
            topHero.anchorMin = new Vector2(0f, 0.5f);
            topHero.anchorMax = new Vector2(1f, 1f);
            topHero.offsetMin = Vector2.zero;
            topHero.offsetMax = Vector2.zero;
            topHero.pivot = new Vector2(0.5f, 0.5f);

            var heroImage = topHero.GetComponent<Image>();
            if (heroImage != null)
            {
                heroImage.preserveAspect = true;
                heroImage.raycastTarget = false;
            }
        }

        if (bottomMenu != null)
        {
            bottomMenu.anchorMin = new Vector2(0f, 0f);
            bottomMenu.anchorMax = new Vector2(1f, 0.5f);
            bottomMenu.offsetMin = Vector2.zero;
            bottomMenu.offsetMax = Vector2.zero;
            bottomMenu.pivot = new Vector2(0.5f, 0.5f);
        }

        if (buttonGrid != null)
        {
            buttonGrid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            buttonGrid.constraintCount = 3;
            buttonGrid.cellSize = new Vector2(300f, 100f);
            buttonGrid.spacing = new Vector2(10f, 12f);
            buttonGrid.padding = new RectOffset(20, 20, 20, 24);
            buttonGrid.childAlignment = TextAnchor.MiddleCenter;
        }
    }

    static void StretchFull(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.pivot = new Vector2(0.5f, 0.5f);
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(MainMenuLayout))]
public class MainMenuLayoutEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        if (GUILayout.Button("Apply Main Menu Layout"))
        {
            ((MainMenuLayout)target).ApplyLayoutMenu();
        }
    }
}
#endif
