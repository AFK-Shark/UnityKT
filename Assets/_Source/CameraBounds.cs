using UnityEngine;

public class CameraBounds : MonoBehaviour
{
    public float topLimit = 8f;
    public float bottomLimit = -8f;

    void Update()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null) return;

        if (player.transform.position.y > topLimit || player.transform.position.y < bottomLimit)
        {
            FindObjectOfType<GameManager>()?.PlayerDied();
        }
    }
}