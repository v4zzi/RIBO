using UnityEngine;

public class PossessableBody : MonoBehaviour
{
    [Header("Scripts al Poseer (Movimiento, Combate, etc.)")]
    [SerializeField] public MonoBehaviour[] controlScripts;

    [Header("Scripts al NO Poseer (IA Enemiga)")]
    [SerializeField] public MonoBehaviour[] aiScripts;

    [Header("Cámara")]
    [SerializeField] private Transform cameraFollowTarget;

    [Header("Estado Inicial")]
    [SerializeField] private bool startsPossessed = false;

    public bool IsPossessed { get; private set; }
    public Transform CameraTarget => cameraFollowTarget != null ? cameraFollowTarget : transform;

    private void Awake()
    {
        SetPossessed(startsPossessed);
    }

    public void SetPossessed(bool possessed)
    {
        IsPossessed = possessed;

        if (controlScripts != null)
        {
            foreach (MonoBehaviour script in controlScripts)
            {
                if (script != null) script.enabled = possessed;
            }
        }

        if (aiScripts != null)
        {
            foreach (MonoBehaviour script in aiScripts)
            {
                if (script != null) script.enabled = !possessed;
            }
        }
    }
}