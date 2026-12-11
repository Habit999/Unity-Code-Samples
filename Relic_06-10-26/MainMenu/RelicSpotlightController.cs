using UnityEngine;

#if UNITY_EDITOR
[ExecuteAlways]
#endif
public class RelicSpotlightController : MonoBehaviour
{
    [SerializeField] private Transform spotlightTransform;

    private void OnValidate()
    {
        if (spotlightTransform != null)
        {
            spotlightTransform.LookAt(transform);
        }
    }

    private void Update()
    {
        if (spotlightTransform != null)
        {
            spotlightTransform.LookAt(transform);
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        if (spotlightTransform != null)
        {
            Gizmos.DrawLine(transform.position, spotlightTransform.position);
        }
        Gizmos.DrawWireSphere(transform.position, 0.5f);
    }
#endif
}
