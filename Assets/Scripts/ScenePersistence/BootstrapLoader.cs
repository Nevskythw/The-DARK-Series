using UnityEngine;
using UnityEngine.SceneManagement;

public static class BootstrapLoader
{
    private const string BootstrapScene = "Bootstrap";
    private const string MainMenuScene = "MainMenu";

    private static bool bootstrapLoading;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        bootstrapLoading = false;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Init()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        EnsureBootstrapLoaded(SceneManager.GetActiveScene());
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        EnsureBootstrapLoaded(scene);
    }

    private static void EnsureBootstrapLoaded(Scene scene)
    {
        if (scene.name == MainMenuScene || scene.name == BootstrapScene)
            return;

        if (bootstrapLoading || SceneManager.GetSceneByName(BootstrapScene).isLoaded)
            return;

        bootstrapLoading = true;

        SceneManager.LoadSceneAsync(BootstrapScene, LoadSceneMode.Additive).completed += _ => bootstrapLoading = false;
    }
}
