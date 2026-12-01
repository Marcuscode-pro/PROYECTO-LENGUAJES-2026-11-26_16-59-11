using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public AudioClip crashSound;
    void onCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            AudioSource.PlayClipAtPoint(crashSound, transform.position);
            GameManager.Instance.GameOver();
        }
    }
    
}
