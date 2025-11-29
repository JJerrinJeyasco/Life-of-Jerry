using UnityEngine;

public class camfollow : MonoBehaviour
{
    public Transform target;      // player
    public float smoothSpeed = 5f;
    public Vector3 offset;        // e.g. (0, 0, -10)

    private float fixedY;

    void Start()
    {
        fixedY = transform.position.y;   // remember starting Y
    }

    void LateUpdate()
    {
        if (target == null) return;

        float targetX = target.position.x + offset.x;

        Vector3 desiredPos = new Vector3(
            targetX,
            fixedY + offset.y,
            transform.position.z
        );

        transform.position = Vector3.Lerp(transform.position, desiredPos, smoothSpeed * Time.deltaTime);
    }
}