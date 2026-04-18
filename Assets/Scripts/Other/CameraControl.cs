using UnityEngine;

public class CameraControl : MonoBehaviour
{
    [Header("Settings")]
    public GameObject target;
    public float deadZone = 2f;
    public float followSpeed = 8f;
    public float minX = -100f;
    public float maxX = 100f;

    private float originalY;
    private float originalZ;

    private void Awake()
    {
        target = GameObject.FindGameObjectWithTag("Player");
        if (target == null)
            Debug.LogError("No object with tag 'Player' found");

        originalY = transform.position.y;
        originalZ = transform.position.z;
    }

    private void Start()
    {
        if (target != null)
        {
            transform.position = new Vector3(target.transform.position.x, originalY, originalZ);
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        float targetX = transform.position.x;
        float distance = Mathf.Abs(transform.position.x - target.transform.position.x);

        if (distance > deadZone)
        {
            targetX = Mathf.Lerp(transform.position.x, target.transform.position.x, followSpeed * Time.deltaTime);
            targetX = Mathf.Clamp(targetX, minX, maxX);
        }

        transform.position = new Vector3(targetX, originalY, originalZ);
    }
}