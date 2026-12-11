using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RoomTransitionManager : MonoBehaviour
{
    [SerializeField] private SceneFader screenFader;
    [SerializeField] private CameraManager camManager;
    private string currentRoom = "";

    void Start()
    {
        EnterRoom("", "");
    }

    public void EnterRoom(string sceneName, string spawnID)
    {
        StartCoroutine(Transition(sceneName, spawnID));
    }

    private IEnumerator Transition(string sceneName, string spawnID)
    {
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
        SetupRoom(spawnID);
        SetupCameraConfiner();
        yield return screenFader.Fade(1f, 0f, 1f);
    }

    private void SetupRoom(string spawnID)
    {
        SpawnPoint[] spawns = FindObjectsByType<SpawnPoint>();
        SpawnPoint spawnToUse = spawns[0];

        if (!string.IsNullOrEmpty(currentRoom))
        {
            foreach(SpawnPoint spawn in spawns)
            {
                if(spawn.spawnID == spawnID)
                {
                    spawnToUse = spawn;
                    transform.position = spawnToUse.transform.position;
                    break;
                }
            }
        }
    }

    private void SetupCameraConfiner()
    {
        CameraConfinerProvider provider = FindAnyObjectByType<CameraConfinerProvider>();
        camManager.SetConfiner(provider.confiner);
    }
}
