using UnityEngine;
using Unity.Cinemachine;

public class BodyTransferController : MonoBehaviour
{
    [Header("Cuerpo Actual")]
    [SerializeField] private PossessableBody currentBody;

    [Header("Detección de Transferencia")]
    [SerializeField] private float transferRadius = 4f;
    [SerializeField] private LayerMask possessableLayer;

    [Header("Referencias de UI y Cámara")]
    [SerializeField] private HUDController hudController;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Vector3 cameraOffset = new Vector3(0f, 1.5f, -10f);
    [SerializeField] private CinemachineCamera cinemachineCam;

    private void Start()
    {
        if (currentBody != null)
        {
            currentBody.SetPossessed(true);
            UpdateCameraAndHUD();
        }
    }

    private void Update()
    {
        // Usamos el mismo sistema de Input que PlayerMovement y PlayerCombat2D
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryTransferBody();
        }
    }

    private void LateUpdate()
    {
        if (currentBody != null && cameraTransform != null && cinemachineCam == null)
        {
            Vector3 targetPos = currentBody.CameraTarget.position + cameraOffset;
            cameraTransform.position = Vector3.Lerp(cameraTransform.position, targetPos, 10f * Time.deltaTime);
        }
    }

    public void TryTransferBody()
    {
        if (currentBody == null) return;

        PossessableBody bestTarget = FindClosestBody();
        if (bestTarget == null || bestTarget == currentBody)
        {
            Debug.Log("No se encontró ningún PossessableBody válido dentro del radio/capa.");
            return;
        }

        currentBody.SetPossessed(false);

        currentBody = bestTarget;
        currentBody.SetPossessed(true);

        UpdateCameraAndHUD();
    }

    private void UpdateCameraAndHUD()
    {
        if (currentBody == null) return;

        if (cinemachineCam != null)
        {
            cinemachineCam.Follow = currentBody.CameraTarget;
        }

        if (hudController != null && currentBody.Combat != null)
        {
            hudController.SetTargetCombat(currentBody.Combat);
        }
    }

    private PossessableBody FindClosestBody()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(currentBody.transform.position, transferRadius, possessableLayer);

        PossessableBody closest = null;
        float minDistance = Mathf.Infinity;

        foreach (Collider2D hit in hits)
        {
            PossessableBody candidate = hit.GetComponentInParent<PossessableBody>();
            if (candidate == null || candidate == currentBody) continue;

            float dist = Vector2.Distance(currentBody.transform.position, candidate.transform.position);
            if (dist < minDistance)
            {
                minDistance = dist;
                closest = candidate;
            }
        }

        return closest;
    }

    private void OnDrawGizmosSelected()
    {
        if (currentBody == null) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(currentBody.transform.position, transferRadius);
    }
}