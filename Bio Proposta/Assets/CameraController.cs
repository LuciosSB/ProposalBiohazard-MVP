using UnityEngine;

public enum CameraMode
{
    Fixed,
    Directed
}

public class CameraController : MonoBehaviour
{
    [Header("Modo da Câmera")]
    public CameraMode currentMode = CameraMode.Fixed;

    [Header("Configuração Fixa")]
    public Vector3 fixedPosition = new Vector3(0, 15, -10);
    public Vector3 fixedLookAt = Vector3.zero;

    [Header("Configuração Dirigida")]
    public Transform target;
    public Vector3 directedOffset = new Vector3(0, 12, -8);
    public Vector3 directedRotation = new Vector3(55, 0, 0);
    public float followSpeed = 5f;

    void Start()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                target = player.transform;
        }
    }

    void LateUpdate()
    {
        if (currentMode == CameraMode.Fixed)
        {
            transform.position = fixedPosition;
            transform.LookAt(fixedLookAt);
        }
        else if (currentMode == CameraMode.Directed && target != null)
        {
            // Câmera segue o jogador sem rotacionar (rotação fixa evita o feedback loop com o movimento)
            Vector3 desiredPos = target.position + directedOffset;
            transform.position = Vector3.Lerp(transform.position, desiredPos, followSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Euler(directedRotation);
        }
    }

    public void SetFixedMode(Vector3 position, Vector3 lookAt)
    {
        currentMode = CameraMode.Fixed;
        fixedPosition = position;
        fixedLookAt = lookAt;
    }

    public void SetDirectedMode(Vector3 offset, Vector3 rotation)
    {
        currentMode = CameraMode.Directed;
        directedOffset = offset;
        directedRotation = rotation;

        if (target != null)
        {
            transform.position = target.position + offset;
            transform.rotation = Quaternion.Euler(rotation);
        }
    }
}
