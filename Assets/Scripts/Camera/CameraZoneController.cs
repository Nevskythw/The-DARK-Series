using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class CameraZoneController : MonoBehaviour
{
    [SerializeField] private CinemachineCamera vCam;

    private Transform player;
    private Transform proxy;

    private readonly List<CameraZone> active = new List<CameraZone>();

    private float weightX;   // 0 = follow the player, 1 = locked
    private float weightY;
    private float lockedX;
    private float lockedY;
    private float blendTime = 0.6f;

    private void Awake()
    {
        ServiceLocator.Registe<CameraZoneController>(this);

        proxy = new GameObject("CameraTargetProxy").transform;
        proxy.SetParent(transform);
    }

    private void Start()
    {
        Player p = ServiceLocator.Get<Player>();
        if (p)
            player = p.transform;

        if (player)
            proxy.position = player.position;

        vCam.Follow = proxy;
    }

    public void Enter(CameraZone zone)
    {
        if (!active.Contains(zone))
            active.Add(zone);
    }

    public void Exit(CameraZone zone)
    {
        active.Remove(zone);
    }

    // Call after teleporting the player (room change) so the camera does not glide.
    public void SnapNow()
    {
        Tick(true);
        vCam.PreviousStateIsValid = false;
    }

    private void LateUpdate() => Tick(false);

    private void Tick(bool instant)
    {
        if (!player)
            return;

        active.RemoveAll(z => !z);   // zones from an unloaded room

        bool lockX = false, lockY = false;
        CameraZone zone = GetTopZone();

        if (zone)
        {
            Vector2 a = zone.AnchorPosition;
            blendTime = zone.blendTime;

            switch (zone.mode)
            {
                case CameraZoneMode.LockX:
                    lockX = true;
                    lockedX = a.x;
                    break;
                case CameraZoneMode.LockY:
                    lockY = true;
                    lockedY = a.y;
                    break;
                case CameraZoneMode.Static:
                    lockX = lockY = true;
                    lockedX = a.x;
                    lockedY = a.y;
                    break;
            }
        }

        float step = instant ? 1f : Time.deltaTime / Mathf.Max(0.01f, blendTime);
        weightX = Mathf.MoveTowards(weightX, lockX ? 1f : 0f, step);
        weightY = Mathf.MoveTowards(weightY, lockY ? 1f : 0f, step);

        Vector2 p = player.position;
        float x = Mathf.Lerp(p.x, lockedX, Mathf.SmoothStep(0f, 1f, weightX));
        float y = Mathf.Lerp(p.y, lockedY, Mathf.SmoothStep(0f, 1f, weightY));

        proxy.position = new Vector3(x, y, 0f);
    }

    private CameraZone GetTopZone()
    {
        CameraZone best = null;

        foreach (CameraZone z in active)
        {
            if (best == null || z.priority >= best.priority)
                best = z;
        }

        return best;
    }
}