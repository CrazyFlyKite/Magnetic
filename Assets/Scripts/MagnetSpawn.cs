using UnityEngine;

[DisallowMultipleComponent]
public class MagnetSpawn : MonoBehaviour
{
    private Vector3 spawnVector;

    public void SpawnMagnet()
    {
        float randomX = Random.Range(-10, 10);
        float randomY = Random.Range(-10, 10);

        spawnVector = new Vector3(randomX, 0.5f, randomY);
        transform.position = spawnVector;
    }
}
