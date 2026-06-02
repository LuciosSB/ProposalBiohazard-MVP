using UnityEngine;

public class RoomSetup_Despertar : MonoBehaviour
{
    [Header("Referências")]
    public GameObject nextRoomPrefab;

    // Awake garante que a geometria existe ANTES do jogador ser teleportado pelo RoomTransition
    void Awake()
    {
        CriarClareira();
        CriarCorredor();
        CriarParedesInvisiveis();
        CriarSpawnPoint();
        CriarDoorTrigger();
    }

    void Start()
    {
        ConfigurarCamera();
    }

    // Clareira onde o Caeté "desperta" — chão 15x10
    void CriarClareira()
    {
        GameObject chao = GameObject.CreatePrimitive(PrimitiveType.Cube);
        chao.name = "Chao_Clareira";
        chao.transform.parent = transform;
        chao.transform.localPosition = new Vector3(0, -0.05f, 0);
        chao.transform.localScale = new Vector3(15, 0.1f, 10);
        chao.GetComponent<Renderer>().material.color = new Color(0.2f, 0.35f, 0.15f);
    }

    // Corredor à direita guiando o jogador para a porta — chão 20x5
    void CriarCorredor()
    {
        GameObject corredor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        corredor.name = "Chao_Corredor";
        corredor.transform.parent = transform;
        corredor.transform.localPosition = new Vector3(17.5f, -0.05f, 0);
        corredor.transform.localScale = new Vector3(20, 0.1f, 5);
        corredor.GetComponent<Renderer>().material.color = new Color(0.25f, 0.3f, 0.15f);
    }

    // Paredes invisíveis (BoxCollider sem renderer) com 2 unidades de espessura para evitar dash-through
    void CriarParedesInvisiveis()
    {
        // === CLAREIRA ===
        CriarParede("Parede_Esquerda", new Vector3(-8f, 2.5f, 0), new Vector3(2f, 5f, 12f));
        CriarParede("Parede_Topo_Clareira", new Vector3(0, 2.5f, 6f), new Vector3(17f, 5f, 2f));
        CriarParede("Parede_Baixo_Clareira", new Vector3(0, 2.5f, -6f), new Vector3(17f, 5f, 2f));

        // === TRANSIÇÃO (fecha o gap entre clareira e corredor) ===
        CriarParede("Parede_Trans_Topo", new Vector3(7.5f, 2.5f, 3.75f), new Vector3(2f, 5f, 2.5f));
        CriarParede("Parede_Trans_Baixo", new Vector3(7.5f, 2.5f, -3.75f), new Vector3(2f, 5f, 2.5f));

        // === CORREDOR ===
        CriarParede("Parede_Topo_Corredor", new Vector3(17.5f, 2.5f, 3.5f), new Vector3(22f, 5f, 2f));
        CriarParede("Parede_Baixo_Corredor", new Vector3(17.5f, 2.5f, -3.5f), new Vector3(22f, 5f, 2f));
    }

    void CriarParede(string nome, Vector3 posicao, Vector3 escala)
    {
        GameObject parede = new GameObject(nome);
        parede.transform.parent = transform;
        parede.transform.localPosition = posicao;
        parede.transform.localScale = escala;
        parede.AddComponent<BoxCollider>();
    }

    // Ponto onde o jogador aparece ao entrar na sala
    void CriarSpawnPoint()
    {
        GameObject spawn = new GameObject("SpawnPoint");
        spawn.transform.parent = transform;
        spawn.transform.localPosition = new Vector3(-3, 1, 0);
    }

    // Gatilho no final do corredor para a Sala 2
    void CriarDoorTrigger()
    {
        GameObject door = GameObject.CreatePrimitive(PrimitiveType.Cube);
        door.name = "DoorTrigger";
        door.transform.parent = transform;
        door.transform.localPosition = new Vector3(27f, 1.5f, 0);
        door.transform.localScale = new Vector3(1f, 3f, 5f);

        Renderer rend = door.GetComponent<Renderer>();
        Color corPorta = new Color(0.5f, 0.75f, 0.35f, 0.4f);
        rend.material.color = corPorta;

        Material mat = rend.material;
        mat.SetFloat("_Mode", 3);
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);
        mat.DisableKeyword("_ALPHATEST_ON");
        mat.EnableKeyword("_ALPHABLEND_ON");
        mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        mat.renderQueue = 3000;

        BoxCollider col = door.GetComponent<BoxCollider>();
        col.isTrigger = true;

        RoomTransition transition = door.AddComponent<RoomTransition>();
        transition.nextRoomPrefab = nextRoomPrefab;
        transition.currentRoom = gameObject;
    }

    // Câmera fixa com visão da clareira e corredor
    void ConfigurarCamera()
    {
        CameraController cam = Camera.main.GetComponent<CameraController>();
        if (cam == null)
            cam = Camera.main.gameObject.AddComponent<CameraController>();

        cam.SetFixedMode(
            new Vector3(10f, 15f, -10f),
            new Vector3(10f, 0f, 0f)
        );
    }
}
