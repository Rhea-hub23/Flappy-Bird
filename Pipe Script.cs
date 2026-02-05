using UnityEngine;

public class PipeScript : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float respawnX = 60f;
    public float resetX = -60f;

    [Header("Gap Settings")]
    public float minY = -2f;
    public float maxY = 2f;
    public float gapSize = 25.5f;   // Actual flying gap

    [Header("References")]
    public Transform topPipe;
    public Transform bottomPipe;

    // Height of one pipe sprite
    private float pipeHeight;

    void Start()
    {
        // Auto-detect sprite height
        pipeHeight = topPipe.GetComponent<SpriteRenderer>().bounds.size.y;
        Respawn();
    }

    void Update()
    {
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        if (transform.position.x < resetX)
        {
            Respawn();
        }
    }

    void Respawn()
    {
        float centerY = Random.Range(minY, maxY);

        // Move whole pipe group to right
        transform.position = new Vector3(respawnX, 0f, 0f);

        // Correct Flappy Bird positioning
        topPipe.position = new Vector3(respawnX, centerY + (gapSize / 2f) + (pipeHeight / 2f), 0f);
        bottomPipe.position = new Vector3(respawnX, centerY - (gapSize / 2f) - (pipeHeight / 2f), 0f);
    }
}
