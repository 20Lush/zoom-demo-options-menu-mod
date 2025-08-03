using BepInEx;
using BepInEx.Logging;
using UnityEngine;
using UnityEngine.InputSystem;

[BepInPlugin("com.20lush.optionsmenu", "Zoom (Demo) Options Menu Mod", "0.0.0")]
public class OptionsMenuMod : BaseUnityPlugin
{
    private void Awake()
    {
        // Initialize debugging overlay module
        var debugOverlayGO = new GameObject("DebugOverlay");
        var overlay = debugOverlayGO.AddComponent<DebugOverlayBehavior>();
        debugOverlayGO.SetActive(true);
        overlay.Initialize(Logger);
        DontDestroyOnLoad(debugOverlayGO);

        // Initialize main options menu module (defined below)
        GameObject modHost = new GameObject("OptionsMenuHost");
        modHost.AddComponent<OptionsMenuBehaviour>();
        DontDestroyOnLoad(modHost);
    }

}

public class OptionsMenuBehaviour : MonoBehaviour
{
    private void Start()
    {

    }

    private void Update()
    {

    }
}