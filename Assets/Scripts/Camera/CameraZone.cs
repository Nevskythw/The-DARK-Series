using UnityEngine;

public enum CameraZoneMode
{
    Follow,   // camera follows the player on both axes
    LockX,    // camera X stays at the anchor, follows the player's Y
    LockY,    // camera Y stays at the anchor, follows the player's X
    Static    // camera sits at the anchor, follows nothing
}

[RequireComponent(typeof(BoxCollider2D))]
public class CameraZone : MonoBehaviour
{
    public CameraZoneMode mode = CameraZoneMode.LockX;

    [Tooltip("Higher wins when zones overlap. Equal priority: the one entered last wins.")]
    public int priority;

    [Tooltip("LockX uses its X, LockY uses its Y, Static uses both. Empty = this object's position.")]
    public Transform anchor;

    [Tooltip("Seconds to blend into this zone.")]
    public float blendTime = 0.6f;

    public Vector2 AnchorPosition => anchor ? (Vector2)anchor.position : (Vector2)transform.position;

    private void Reset()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.GetComponentInParent<Player>())
            return;

        CameraZoneController controller = ServiceLocator.Get<CameraZoneController>();
        if (controller)
            controller.Enter(this);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.GetComponentInParent<Player>())
            return;

        CameraZoneController controller = ServiceLocator.Get<CameraZoneController>();
        if (controller)
            controller.Exit(this);
    }

    private void OnDrawGizmos()
    {
        BoxCollider2D box = GetComponent<BoxCollider2D>();
        if (!box)
            return;

        Color c = mode switch
        {
            CameraZoneMode.Follow => Color.green,
            CameraZoneMode.LockX => Color.cyan,
            CameraZoneMode.LockY => Color.yellow,
            _ => Color.red
        };

        Vector3 center = transform.TransformPoint(box.offset);
        Vector3 size = Vector3.Scale(box.size, transform.lossyScale);
        size.z = 0.1f;

        Gizmos.color = new Color(c.r, c.g, c.b, 0.15f);
        Gizmos.DrawCube(center, size);
        Gizmos.color = c;
        Gizmos.DrawWireCube(center, size);

        Vector2 a = AnchorPosition;
        float halfW = Mathf.Abs(size.x) / 2f;
        float halfH = Mathf.Abs(size.y) / 2f;

        if (mode == CameraZoneMode.LockX)
            Gizmos.DrawLine(new Vector3(a.x, center.y - halfH), new Vector3(a.x, center.y + halfH));
        else if (mode == CameraZoneMode.LockY)
            Gizmos.DrawLine(new Vector3(center.x - halfW, a.y), new Vector3(center.x + halfW, a.y));
        else if (mode == CameraZoneMode.Static)
        {
            Gizmos.DrawLine(new Vector3(a.x - 1, a.y), new Vector3(a.x + 1, a.y));
            Gizmos.DrawLine(new Vector3(a.x, a.y - 1), new Vector3(a.x, a.y + 1));
        }
    }
}