using UnityEngine;
using System.Collections.Generic;

public class TerrainManager : MonoBehaviour
{
    public GameObject[] terrainPrefabs;
    public int poolSize = 10;
    public float segmentLength = 40f;
    public Transform player;
    // queue = first in, first out (FIFO)
    private Queue<GameObject> terrainPool = new Queue<GameObject>();
    private float nextSpawnZ = 0f;

    void Start()
    {
        // this is called a for-loop
        // it's a loop that runs a fixed number of times
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(
                terrainPrefabs[Random.Range(0, terrainPrefabs.Length)],
                Vector3.forward * nextSpawnZ,
                Quaternion.identity
            );
            terrainPool.Enqueue(obj);
            nextSpawnZ += segmentLength;
        }
    }

    void Update()
    {
        // looks at the next segment in the queue
        GameObject firstSegment = terrainPool.Peek();
        // if the terrain piece closest to the camera is off screen (i.e. if distance btwn player & segment is longer than a segment)
        if (player.position.z - firstSegment.transform.position.z > segmentLength)
        {
            // remove the first segment from the queue, move it furthest from the player, then put it back in the queue
            firstSegment = terrainPool.Dequeue();
            firstSegment.transform.position = Vector3.forward * nextSpawnZ;
            terrainPool.Enqueue(firstSegment);
            nextSpawnZ += segmentLength;
        }
    }
    // none or almost none of this requires actually changing the script...
    // make copies of the ground prefab that have obstacles on them
    // attach them to the same GameObject this script is attached to
}

