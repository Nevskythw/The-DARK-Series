using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class CameraZoneController : MonoBehaviour
{
    [SerializeField] private CinemachineCamera vCam;

    [SerializeField] private float catchUpSpeed = 30f;

    private Transform player;
    private Transform proxy;
    private Vector2 proxyPos;

    private readonly List<CameraZone> active = new List<CameraZone>();

    private float lockedX;
    private float lockedY;
    private float lockSpeed = 18f;

    private CinemachinePositionComposer composer;

    private void Awake()
    {
        ServiceLocator.Registe<CameraZoneController>(this);

        proxy = new GameObject("CameraTargetProxy").transform;
        proxy.SetParent(transform);
    }

    private void Start()
    {
        composer = vCam.GetComponent<CinemachinePositionComposer>();

        Player p = ServiceLocator.Get<Player>();
        if (p)
            player = p.transform;

        if (player)
        {
            proxyPos = player.position;
            proxy.position = proxyPos;
        }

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

    // Call after teleporting the player (room change) so the camera does not slide.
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
            lockSpeed = zone.blendSpeed;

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

        Vector2 p = player.position;
        Vector3 offset = composer ? composer.TargetOffset : Vector3.zero;
        float targetX = lockX ? lockedX - offset.x : p.x;
        float targetY = lockY ? lockedY - offset.y : p.y;

        if (instant)
        {
            proxyPos = new Vector2(targetX, targetY);
        }
        else
        {
            float speedX = (lockX ? lockSpeed : catchUpSpeed) * Time.deltaTime;
            float speedY = (lockY ? lockSpeed : catchUpSpeed) * Time.deltaTime;

            proxyPos.x = Mathf.MoveTowards(proxyPos.x, targetX, speedX);
            proxyPos.y = Mathf.MoveTowards(proxyPos.y, targetY, speedY);
        }

        proxy.position = new Vector3(proxyPos.x, proxyPos.y, 0f);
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
