using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using BepInEx.Logging;

public class DebugOverlayBehavior : MonoBehaviour
{
    private ManualLogSource _logger;

    public void Initialize(ManualLogSource logger)
    {
        _logger = logger;
        Debug.Log("[Overlay] Initialize()");

        // Hook into scene load
        SceneManager.sceneLoaded += OnSceneLoaded;

        // Also handle whichever scene is already active
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"[Overlay] Scene loaded: {scene.name}");
        CreateOverlayPanel();
    }

    /// <summary>
    ///     Create a panel for which various debugging outputs can be put, such as a text console.
    ///     Also the easiest way to verify that this plugin is working correctly.
    /// </summary>
    private void CreateOverlayPanel()
    {
        // Find the root canvas if it exists, otherwise create one
        Canvas rootCanvas = FindObjectOfType<Canvas>();
        if (rootCanvas == null)
        {
            Debug.Log("[Overlay] No Canvas found — creating one");
            var canvasGO = new GameObject("DebugOverlayCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            rootCanvas = canvasGO.GetComponent<Canvas>();
            rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            rootCanvas.overrideSorting = true;
            rootCanvas.sortingOrder  = short.MaxValue;  // on top of everything
            DontDestroyOnLoad(canvasGO);
        }

        // Create the overlay panel and attach it to the root Canvas
        var panelGO = new GameObject("DebugOverlayPanel", typeof(RectTransform));
        panelGO.transform.SetParent(rootCanvas.transform, false);
        panelGO.transform.SetAsLastSibling();  // ensure it’s above all other UI

        // Define visual aspects of the overlay (color, shape etc)
        var img = panelGO.AddComponent<Image>();
        img.color = new Color(1f, 0f, 0f, 0.5f);  // 50% black
        var rt = panelGO.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        DontDestroyOnLoad(panelGO);
        Debug.Log("[Overlay] UGUI panel created");
    }
}
