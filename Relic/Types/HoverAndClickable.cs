using UnityEngine;

public class HoverAndClickable : Clickable
{
    [SerializeField] private Transform targetTransform;
    [SerializeField] private float hoverHeight;
    [SerializeField] private float hoverSpeed;
    private Vector3 hoverTargetLocation;
    private Vector3 hoverStartLocation;
    private float hoverLerpTime;

    private bool transitioningHover;

    public override void Click()
    {
        
    }

    private void Update()
    {
        if (transitioningHover)
        {
            hoverLerpTime += Time.deltaTime * hoverSpeed;
            if (hoverLerpTime > 1f)
            {
                targetTransform.localPosition = hoverTargetLocation;
                transitioningHover = false;
            }
            else targetTransform.localPosition = Vector3.Lerp(hoverStartLocation, hoverTargetLocation, hoverLerpTime);
        }
    }

    public void ToggleHover(bool isHovering)
    {
        transitioningHover = true;
        hoverLerpTime = 0f;
        hoverStartLocation = targetTransform.localPosition;
        hoverTargetLocation = new Vector3(targetTransform.localPosition.x, isHovering ? hoverHeight : 0, targetTransform.localPosition.z);
    }
}
