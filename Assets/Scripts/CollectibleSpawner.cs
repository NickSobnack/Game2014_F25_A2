using UnityEngine;

public class CollectibleSpawner : MonoBehaviour
{
    public enum ClusterPattern
    {
        LeftToRight,
        RightToLeft,
        DiagonalLeft,
        DiagonalRight, 
        DownToUp,     
        UpToDown
    }

    [Header("Spawn Settings")]
    public GameObject collectiblePrefab;
    public int totalCollectibles = 50;      // Total collectibles per level.
    public int minClusterSize = 3;          // Min amount at a spawn node.
    public int maxClusterSize = 5;          // Max amount at a spawn node so 10 spawners max per level.
    public float spacing = 1.5f; 
    public float diagonalBend = 1f;         // Angle at which bend happens.
    public ClusterPattern pattern = ClusterPattern.LeftToRight;

    private static int spawnedCount = 0;

    // Call in game manager.
    public void SpawnCluster()
    {
        if (spawnedCount >= totalCollectibles) return;

        int clusterSize = Random.Range(minClusterSize, maxClusterSize + 1);

        if (spawnedCount + clusterSize > totalCollectibles)
            clusterSize = totalCollectibles - spawnedCount;

        for (int i = 0; i < clusterSize; i++)
        {
            Vector3 offset = Vector3.zero;

            switch (pattern)
            {
                case ClusterPattern.LeftToRight:
                    offset = new Vector3(spacing * i, 0f, 0f);
                    break;
                case ClusterPattern.RightToLeft:
                    offset = new Vector3(-spacing * i, 0f, 0f);
                    break;
                case ClusterPattern.DiagonalLeft:
                    offset = new Vector3(-1f, diagonalBend, 0f).normalized * (spacing * i);
                    break;
                case ClusterPattern.DiagonalRight:
                    offset = new Vector3(1f, diagonalBend, 0f).normalized * (spacing * i);
                    break;
                case ClusterPattern.DownToUp:   
                    offset = new Vector3(0f, spacing * i, 0f);
                    break;
                case ClusterPattern.UpToDown:   
                    offset = new Vector3(0f, -spacing * i, 0f);
                    break;
            }

            Vector3 finalPos = transform.position + offset;
            Instantiate(collectiblePrefab, finalPos, Quaternion.identity);
            spawnedCount++;
        }
    }
}