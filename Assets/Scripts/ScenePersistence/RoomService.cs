using System.Collections.Generic;
using UnityEngine;

public class RoomService : MonoBehaviour
{
    public CameraConfinerProvider provider;
    public Parallax parallax;
    public List<SpawnPoint> spawns;

    private void Awake()
    {
        ServiceLocator.Registe<RoomService>(this);
    }

    public SpawnPoint GetSpawn(string id)
    {
        return spawns.Find(spawn => spawn.spawnID == id);
    }
}
