using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RoomTransitionManager : MonoBehaviour
{
    [SerializeField] private SceneFader screenFader;
    [SerializeField] private CameraManager camManager;
    private string currentRoom = "";
    private bool isTransitioning;

    void Start()
    {
        EnterRoom("", "");
    }

    public void EnterRoom(string sceneName, string spawnID)
    {
        if (isTransitioning)
            return;
        StartCoroutine(Transition(sceneName, spawnID));
    }

    private IEnumerator Transition(string sceneName, string spawnID)
    {
        isTransitioning = true;

        Player player = ServiceLocator.Get<Player>();
        player.isControlLocked = true;

        if (!string.IsNullOrEmpty(spawnID))
            yield return screenFader.Fade(0f, 1f, 0.5f);

        if (!string.IsNullOrEmpty(currentRoom))
        {
            yield return SceneManager.UnloadSceneAsync(currentRoom);
            yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        }

        Scene newScene = SceneManager.GetSceneByName(sceneName);

        if (newScene.IsValid())
            SceneManager.SetActiveScene(newScene);

        currentRoom = SceneManager.GetActiveScene().name;

        yield return null;
        RoomService service = ServiceLocator.Get<RoomService>();

        SetupRoom(service, spawnID);

        yield return new WaitForFixedUpdate();
        CameraZoneController zones = ServiceLocator.Get<CameraZoneController>();
        if (zones) zones.SnapNow();

        SetupCameraConfiner(service);
        ResetParallax(service);

        isTransitioning = false;
        player.isControlLocked = false;

        yield return new WaitForSeconds(.5f);
        if (!string.IsNullOrEmpty(spawnID))
            yield return screenFader.Fade(1f, 0f, 1f);
    }

    private void SetupRoom(RoomService service, string spawnID)
    {
        if (string.IsNullOrEmpty(spawnID))
            return;

        SpawnPoint spawnToUse = service.GetSpawn(spawnID);

        if(spawnToUse != null)
            transform.position = spawnToUse.transform.position;
    }

    private void SetupCameraConfiner(RoomService service)
    {
        Collider2D shape = service.provider != null ? service.provider.confiner : null;
        camManager.SetConfiner(shape);
    }

    private void ResetParallax(RoomService service)
    {
        if (service.parallax != null)
            service.parallax.Initialize(camManager.transform);
    }
}
