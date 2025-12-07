using System;
using UnityEngine;

public class DeathPlane : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject[] checkpoints;
    
    public static DeathPlane instance;

    private void Start()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    private void FixedUpdate()
    {
        CheckPlayerIsBelowDeathplane();
    }

    private int GetClosestCheckpoint()
    {
        int closestCheckpoint = 0;
        for (int i = 1; i < checkpoints.Length; i++)
        {
            if (checkpoints[i].transform.position.x < player.transform.position.x
                && IsCloserThanCurrentCheckpoint(i, closestCheckpoint))
            {
                closestCheckpoint = i;
            }
        }
        return closestCheckpoint;
    }

    private bool IsCloserThanCurrentCheckpoint(int newCheckpointIndex, int currentCheckpointIndex)
    {
        float vector2DistanceNew = Vector2.Distance(checkpoints[newCheckpointIndex].transform.position, player.transform.position);
        float vector2DistanceCurrent = Vector2.Distance(checkpoints[currentCheckpointIndex].transform.position, player.transform.position);
        return vector2DistanceNew < vector2DistanceCurrent;
    }

    private void CheckPlayerIsBelowDeathplane()
    {
        if (player.transform.position.y < transform.position.y)
        {
            RespawnPlayer();
        }
    }

    public void RespawnPlayer()
    {
        GameManager.Instance.DecrementLives();
        player.transform.position = checkpoints[GetClosestCheckpoint()].transform.position;
        player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Vector3 pos = transform.position;
        Gizmos.DrawLine(new Vector3(-1000, pos.y, pos.z), new Vector3(1000, pos.y, pos.z));
    }
}
