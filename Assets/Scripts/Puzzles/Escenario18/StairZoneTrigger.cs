using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider2D))]
public class StairZoneTrigger : MonoBehaviour
{
    [Header("Depth Target")]
    [SerializeField] private DepthLevel myLevel = DepthLevel.FrontBottom;
    [SerializeField, Min(0f)] private float targetScale = 0f;
    [SerializeField] private string sortingLayerName = string.Empty;

    [Header("Filter")]
    [SerializeField] private string playerTag = "Player";

    private void Reset()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col == null || !col.CompareTag(playerTag))
        {
            return;
        }

        PlayerDepthController depthController = col.GetComponentInParent<PlayerDepthController>();
        if (depthController == null)
        {
            return;
        }

        float scaleOverride = targetScale > 0f ? targetScale : -1f;
        depthController.SetDepth(myLevel, scaleOverride, sortingLayerName);
    }
}
