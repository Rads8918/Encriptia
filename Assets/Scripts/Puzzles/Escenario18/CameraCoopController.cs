using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
public class CameraCoopController : MonoBehaviour
{
    [Header("Players")]
    [SerializeField] private Transform player1;
    [SerializeField] private Transform player2;

    [Header("Follow")]
    [SerializeField, Min(0.1f)] private float followSpeed = 3f;
    [SerializeField] private bool lockX = true;
    [SerializeField] private float fixedX = 0f;
    [SerializeField] private bool allowZoneControlledX = true;
    [SerializeField] private bool onlyMoveUp = true;
    [SerializeField] private float cameraZ = -10f;

    [Header("Zones")]
    [SerializeField] private CameraZone[] cameraZones;

    [Header("View")]
    [SerializeField] private bool forceSolidBackgroundColor = true;
    [SerializeField] private Color backgroundColor = new Color(0.427451f, 0.3803922f, 0.36078432f, 1f);

    private int currentZoneIndex;
    private float highestYReached;
    private Camera targetCamera;

    private void Awake()
    {
        targetCamera = GetComponent<Camera>();

        if (lockX)
        {
            fixedX = transform.position.x;
        }

        highestYReached = transform.position.y;

        if (forceSolidBackgroundColor && targetCamera != null)
        {
            targetCamera.clearFlags = CameraClearFlags.SolidColor;
            targetCamera.backgroundColor = backgroundColor;
        }
    }

    private void LateUpdate()
    {
        if (player1 == null || player2 == null)
        {
            return;
        }

        UpdateZoneProgress();

        float trailingPlayerY = Mathf.Min(player1.position.y, player2.position.y);
        float zoneTargetY = GetCurrentZoneTargetY();
        float desiredY = Mathf.Max(trailingPlayerY, zoneTargetY);

        if (onlyMoveUp)
        {
            highestYReached = Mathf.Max(highestYReached, desiredY);
            desiredY = highestYReached;
        }

        float targetX = GetDesiredX();
        Vector3 target = new Vector3(targetX, desiredY, cameraZ);

        transform.position = Vector3.Lerp(
            transform.position,
            target,
            followSpeed * Time.deltaTime
        );
    }

    public void NotifyZoneStateChanged(CameraZone _)
    {
        UpdateZoneProgress();
    }

    private void UpdateZoneProgress()
    {
        if (cameraZones == null || cameraZones.Length == 0)
        {
            return;
        }

        int safeCurrent = Mathf.Clamp(currentZoneIndex, 0, cameraZones.Length - 1);
        currentZoneIndex = safeCurrent;

        while (currentZoneIndex + 1 < cameraZones.Length)
        {
            CameraZone nextZone = cameraZones[currentZoneIndex + 1];
            if (nextZone == null || !nextZone.ContainsPlayer(player1) || !nextZone.ContainsPlayer(player2))
            {
                break;
            }

            currentZoneIndex++;
        }
    }

    private float GetCurrentZoneTargetY()
    {
        if (cameraZones == null || cameraZones.Length == 0)
        {
            return float.NegativeInfinity;
        }

        int index = Mathf.Clamp(currentZoneIndex, 0, cameraZones.Length - 1);
        CameraZone zone = cameraZones[index];
        return zone != null ? zone.GetTargetY() : float.NegativeInfinity;
    }

    private float GetDesiredX()
    {
        float baseX = lockX ? fixedX : transform.position.x;
        if (!allowZoneControlledX || cameraZones == null || cameraZones.Length == 0)
        {
            return baseX;
        }

        int index = Mathf.Clamp(currentZoneIndex, 0, cameraZones.Length - 1);
        CameraZone zone = cameraZones[index];
        if (zone == null)
        {
            return baseX;
        }

        return zone.GetTargetX();
    }
}
