using UnityEngine;

public class RoomTransition : MonoBehaviour
{
    [Header("Configuração da Porta")]
    public GameObject nextRoomPrefab;
    public GameObject currentRoom;

    private bool hasTriggered = false; 

    void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;

        if (other.CompareTag("Player"))
        {
            hasTriggered = true;

            GameObject newRoom = Instantiate(nextRoomPrefab, Vector3.zero, Quaternion.identity);

            Transform spawnPoint = newRoom.transform.Find("SpawnPoint");
            
            if (spawnPoint != null)
            {
                other.transform.position = spawnPoint.position;
            }
            else
            {
                Debug.LogWarning("SpawnPoint não encontrado na nova sala!");
            }

            Destroy(currentRoom);
        }
    }
}