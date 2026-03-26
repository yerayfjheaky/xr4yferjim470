using UnityEngine;

public class BulletCollision : MonoBehaviour
{
    public int points = 10;

    private void OnCollisionEnter(Collision other)
    {
        if (other.collider.CompareTag("target"))
        {
            GameManager gm = FindObjectOfType<GameManager>();

            if (gm != null)
            {
                gm.AddScore(points);
            }

            Destroy(other.gameObject);
        }

        Destroy(gameObject);
    }
}