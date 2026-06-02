using UnityEngine;

public class RoomSetup_CorredorQTE : MonoBehaviour
{
    // Awake garante que o chão existe ANTES do jogador ser teleportado
    void Awake()
    {
        CriarCorredor();
        CriarParedesInvisiveis();
        CriarSpawnPoint();
        CriarZonaQTE();
    }

    void Start()
    {
        ConfigurarCamera();
    }

    // Corredor longo de 40x6 unidades
    void CriarCorredor()
    {
        GameObject chao = GameObject.CreatePrimitive(PrimitiveType.Cube);
        chao.name = "Chao_Corredor";
        chao.transform.parent = transform;
        chao.transform.localPosition = new Vector3(0, -0.05f, 0);
        chao.transform.localScale = new Vector3(40, 0.1f, 6);
        chao.GetComponent<Renderer>().material.color = new Color(0.18f, 0.3f, 0.12f);
    }

    // Paredes invisíveis com 2 unidades de espessura para evitar dash-through
    void CriarParedesInvisiveis()
    {
        CriarParede("Parede_Esquerda", new Vector3(-21f, 2.5f, 0), new Vector3(2f, 5f, 8f));
        CriarParede("Parede_Direita", new Vector3(21f, 2.5f, 0), new Vector3(2f, 5f, 8f));
        CriarParede("Parede_Topo", new Vector3(0, 2.5f, 4f), new Vector3(42f, 5f, 2f));
        CriarParede("Parede_Baixo", new Vector3(0, 2.5f, -4f), new Vector3(42f, 5f, 2f));
    }

    void CriarParede(string nome, Vector3 posicao, Vector3 escala)
    {
        GameObject parede = new GameObject(nome);
        parede.transform.parent = transform;
        parede.transform.localPosition = posicao;
        parede.transform.localScale = escala;
        parede.AddComponent<BoxCollider>();
    }

    // Jogador entra pela esquerda do corredor
    void CriarSpawnPoint()
    {
        GameObject spawn = new GameObject("SpawnPoint");
        spawn.transform.parent = transform;
        spawn.transform.localPosition = new Vector3(-17, 1, 0);
    }

    // Zona do QTE no meio do corredor
    void CriarZonaQTE()
    {
        GameObject qteZone = new GameObject("QTE_Zone");
        qteZone.transform.parent = transform;
        qteZone.transform.localPosition = new Vector3(5, 1, 0);

        BoxCollider triggerCol = qteZone.AddComponent<BoxCollider>();
        triggerCol.isTrigger = true;
        triggerCol.size = new Vector3(3, 3, 6);

        FallingTreeQTE qte = qteZone.AddComponent<FallingTreeQTE>();
        qte.reactionTimeReal = 3.5f;
        qte.damage = 2;
        qte.treeHeight = 8f;
        qte.treeRadius = 0.5f;
    }

    // Câmera dirigida com rotação fixa (segue o jogador sem causar drift no movimento)
    void ConfigurarCamera()
    {
        CameraController cam = Camera.main.GetComponent<CameraController>();
        if (cam == null)
            cam = Camera.main.gameObject.AddComponent<CameraController>();

        cam.SetDirectedMode(
            new Vector3(0, 14, -10),
            new Vector3(55, 0, 0)
        );
    }
}
