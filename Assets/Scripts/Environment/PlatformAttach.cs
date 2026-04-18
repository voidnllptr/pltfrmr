using UnityEngine;

public class PlatformAttach : MonoBehaviour
{
    [Header("Settings")]
    public float checkRadius = 1.5f;

    void Start()
    {
        Collider2D[] objects = Physics2D.OverlapCircleAll(
            transform.position + Vector3.up * 0.5f,
            checkRadius
        );

        foreach (Collider2D obj in objects)
        {
            if (obj.CompareTag("Collectible") || obj.CompareTag("Spike"))
            {
                obj.transform.parent = transform;
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.5f, checkRadius);
    }
}